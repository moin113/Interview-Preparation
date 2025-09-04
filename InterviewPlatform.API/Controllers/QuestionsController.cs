using InterviewPlatform.Application.DTOs;
using InterviewPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InterviewPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionGenerationService _questionService;
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogger<QuestionsController> _logger;

    public QuestionsController(
        IQuestionGenerationService questionService,
        ISubscriptionService subscriptionService,
        ILogger<QuestionsController> logger)
    {
        _questionService = questionService;
        _subscriptionService = subscriptionService;
        _logger = logger;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<InterviewQuestionsDto>> GenerateQuestions([FromBody] GenerateQuestionsRequestDto request)
    {
        try
        {
            var userId = GetCurrentUserId();
            
            // Check if user can take mock interview
            if (!await _subscriptionService.CanUserTakeMockInterviewAsync(userId))
            {
                return BadRequest(new { message = "Monthly mock interview limit reached. Please upgrade to Pro for unlimited access." });
            }

            var questions = await _questionService.GenerateInterviewQuestionsAsync(request.ResumeId);
            
            var result = new InterviewQuestionsDto
            {
                HRQuestions = questions.Where(q => q.Type == QuestionType.HR).ToList(),
                TechnicalQuestions = questions.Where(q => q.Type == QuestionType.Technical).ToList()
            };

            _logger.LogInformation("Generated {Count} questions for user {UserId}", result.TotalQuestions, userId);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Question generation failed: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating questions");
            return StatusCode(500, new { message = "An error occurred while generating questions" });
        }
    }

    [HttpGet("hr")]
    public async Task<ActionResult<List<QuestionDto>>> GetHRQuestions()
    {
        try
        {
            var questions = await _questionService.GenerateHRQuestionsAsync();
            return Ok(questions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating HR questions");
            return StatusCode(500, new { message = "An error occurred while generating HR questions" });
        }
    }

    [HttpPost("technical")]
    public async Task<ActionResult<List<QuestionDto>>> GetTechnicalQuestions([FromBody] List<string> skills)
    {
        try
        {
            var questions = await _questionService.GenerateTechnicalQuestionsAsync(skills);
            return Ok(questions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating technical questions");
            return StatusCode(500, new { message = "An error occurred while generating technical questions" });
        }
    }

    [HttpPost("generate-with-job")]
    public async Task<ActionResult<InterviewQuestionsDto>> GenerateQuestionsWithJobDescription([FromBody] GenerateQuestionsWithJobRequestDto request)
    {
        try
        {
            var userId = GetCurrentUserId();

            // Check if user can take mock interview
            if (!await _subscriptionService.CanUserTakeMockInterviewAsync(userId))
            {
                return BadRequest(new { message = "Monthly mock interview limit reached. Please upgrade to Pro for unlimited access." });
            }

            var questions = await _questionService.GenerateInterviewQuestionsWithJobDescriptionAsync(request.ResumeId, request.JobDescription);

            var result = new InterviewQuestionsDto
            {
                HRQuestions = questions.Where(q => q.Type == QuestionType.HR).ToList(),
                TechnicalQuestions = questions.Where(q => q.Type == QuestionType.Technical).ToList()
            };

            _logger.LogInformation("Generated {Count} questions with job description for user {UserId}", result.TotalQuestions, userId);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Question generation with job description failed: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating questions with job description");
            return StatusCode(500, new { message = "An error occurred while generating questions with job description" });
        }
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user token");
        }
        return userId;
    }
}
