using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using InterviewPlatform.Application.Interfaces;
using InterviewPlatform.Application.DTOs;
using InterviewPlatform.Domain.Entities;
using InterviewPlatform.Domain.Interfaces;
using System.Security.Claims;
using System.Text.Json;

namespace InterviewPlatform.API.Hubs;

[Authorize]
public class InterviewHub : Hub
{
    private readonly IQuestionGenerationService _questionService;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IInterviewSessionRepository _sessionRepository;
    private readonly ILogger<InterviewHub> _logger;

    public InterviewHub(
        IQuestionGenerationService questionService,
        ISubscriptionService subscriptionService,
        IInterviewSessionRepository sessionRepository,
        ILogger<InterviewHub> logger)
    {
        _questionService = questionService;
        _subscriptionService = subscriptionService;
        _sessionRepository = sessionRepository;
        _logger = logger;
    }

    public async Task StartInterview(int resumeId)
    {
        try
        {
            var userId = GetCurrentUserId();
            
            // Check if user can take mock interview
            if (!await _subscriptionService.CanUserTakeMockInterviewAsync(userId))
            {
                await Clients.Caller.SendAsync("InterviewError", "Monthly mock interview limit reached. Please upgrade to Pro for unlimited access.");
                return;
            }

            // Generate questions (optimized for speed)
            var questions = await _questionService.GenerateInterviewQuestionsAsync(resumeId);

            // Limit questions for faster processing (5 HR + 8 Technical max)
            var hrQuestions = questions.Where(q => q.Type == QuestionType.HR).Take(5).ToList();
            var techQuestions = questions.Where(q => q.Type == QuestionType.Technical).Take(8).ToList();
            questions = hrQuestions.Concat(techQuestions).ToList();

            // Create interview session
            var session = new InterviewSession
            {
                UserId = userId,
                ResumeId = resumeId,
                Questions = JsonSerializer.Serialize(questions),
                Status = InterviewStatus.InProgress,
                CreatedAt = DateTime.UtcNow
            };

            var createdSession = await _sessionRepository.CreateAsync(session);

            // Store session and questions in connection context
            Context.Items["SessionId"] = createdSession.Id;
            Context.Items["Questions"] = questions;
            Context.Items["CurrentQuestionIndex"] = 0;
            Context.Items["Answers"] = new List<InterviewAnswerDto>();

            // Send first question
            await SendNextQuestion();
            
            _logger.LogInformation("Interview started for user {UserId} with resume {ResumeId}", userId, resumeId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting interview");
            await Clients.Caller.SendAsync("InterviewError", "Failed to start interview. Please try again.");
        }
    }

    public async Task SubmitAnswer(string answer)
    {
        try
        {
            var userId = GetCurrentUserId();
            _logger.LogInformation("User {UserId} submitting answer: {Answer}", userId, answer?.Substring(0, Math.Min(50, answer?.Length ?? 0)));

            var questions = Context.Items["Questions"] as List<QuestionDto>;
            var currentIndex = (int)(Context.Items["CurrentQuestionIndex"] ?? 0);
            var answers = Context.Items["Answers"] as List<InterviewAnswerDto> ?? new List<InterviewAnswerDto>();

            _logger.LogInformation("Current question index: {CurrentIndex}, Total questions: {TotalQuestions}", currentIndex, questions?.Count ?? 0);

            if (questions == null || currentIndex >= questions.Count)
            {
                _logger.LogWarning("Invalid interview state - questions: {QuestionsNull}, currentIndex: {CurrentIndex}, questionsCount: {QuestionsCount}",
                    questions == null, currentIndex, questions?.Count ?? 0);
                await Clients.Caller.SendAsync("InterviewError", "Invalid interview state");
                return;
            }

            // Store the answer
            var currentQuestion = questions[currentIndex];
            var answerDto = new InterviewAnswerDto
            {
                QuestionId = currentQuestion.Id,
                QuestionText = currentQuestion.Text,
                Answer = answer,
                AnsweredAt = DateTime.UtcNow
            };
            
            answers.Add(answerDto);
            Context.Items["Answers"] = answers;

            // Move to next question
            Context.Items["CurrentQuestionIndex"] = currentIndex + 1;

            // Send next question or complete interview
            if (currentIndex + 1 < questions.Count)
            {
                _logger.LogInformation("Sending next question (index {NextIndex})", currentIndex + 1);
                await SendNextQuestion();
            }
            else
            {
                _logger.LogInformation("Interview completed - sending completion message");
                await CompleteInterview();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting answer");
            await Clients.Caller.SendAsync("InterviewError", "Failed to submit answer. Please try again.");
        }
    }

    private async Task SendNextQuestion()
    {
        var questions = Context.Items["Questions"] as List<QuestionDto>;
        var currentIndex = (int)(Context.Items["CurrentQuestionIndex"] ?? 0);

        _logger.LogInformation("SendNextQuestion called - currentIndex: {CurrentIndex}, questionsCount: {QuestionsCount}", currentIndex, questions?.Count ?? 0);

        if (questions != null && currentIndex < questions.Count)
        {
            var question = questions[currentIndex];
            var questionData = new
            {
                QuestionNumber = currentIndex + 1,
                TotalQuestions = questions.Count,
                Question = question,
                Progress = (double)(currentIndex + 1) / questions.Count * 100
            };

            _logger.LogInformation("Sending question {QuestionNumber}/{TotalQuestions}: {QuestionText}",
                questionData.QuestionNumber, questionData.TotalQuestions, question.Text?.Substring(0, Math.Min(50, question.Text?.Length ?? 0)));

            await Clients.Caller.SendAsync("NextQuestion", questionData);
        }
        else
        {
            _logger.LogWarning("Cannot send next question - questions is null: {QuestionsNull}, currentIndex: {CurrentIndex}, questionsCount: {QuestionsCount}",
                questions == null, currentIndex, questions?.Count ?? 0);
        }
    }

    private async Task CompleteInterview()
    {
        var answers = Context.Items["Answers"] as List<InterviewAnswerDto> ?? new List<InterviewAnswerDto>();
        var sessionId = Context.Items["SessionId"] as int?;

        if (sessionId.HasValue)
        {
            // Update the interview session
            var session = await _sessionRepository.GetByIdAsync(sessionId.Value);
            if (session != null)
            {
                session.Answers = JsonSerializer.Serialize(answers);
                session.CompletedAt = DateTime.UtcNow;
                session.Status = InterviewStatus.Completed;
                await _sessionRepository.UpdateAsync(session);
            }
        }

        await Clients.Caller.SendAsync("InterviewCompleted", new
        {
            Message = "Interview completed successfully!",
            TotalQuestions = answers.Count,
            Answers = answers,
            SessionId = sessionId
        });

        // Increment user's mock count
        var userId = GetCurrentUserId();
        await _subscriptionService.IncrementMockUsageAsync(userId);

        _logger.LogInformation("Interview completed for user {UserId}, session {SessionId}", userId, sessionId);
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user token");
        }
        return userId;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = GetCurrentUserId();
        _logger.LogInformation("User {UserId} connected to interview hub", userId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetCurrentUserId();
        _logger.LogInformation("User {UserId} disconnected from interview hub", userId);
        await base.OnDisconnectedAsync(exception);
    }
}


