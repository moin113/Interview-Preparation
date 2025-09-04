using InterviewPlatform.Application.DTOs;
using InterviewPlatform.Application.Interfaces;
using InterviewPlatform.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System.Text.Json;

namespace InterviewPlatform.Infrastructure.Services;

public class EvaluationService : IEvaluationService
{
    private readonly ChatClient _chatClient;
    private readonly IInterviewSessionRepository _sessionRepository;
    private readonly IConfiguration _configuration;

    public EvaluationService(IInterviewSessionRepository sessionRepository, IConfiguration configuration)
    {
        _sessionRepository = sessionRepository;
        _configuration = configuration;
        
        var apiKey = _configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not configured");
        _chatClient = new ChatClient("gpt-3.5-turbo", apiKey);
    }

    public async Task<InterviewReportDto> EvaluateInterviewAsync(List<InterviewAnswerDto> answers)
    {
        var evaluations = new List<AnswerEvaluationDto>();
        var skillAssessments = new Dictionary<string, List<decimal>>();

        // Evaluate each answer
        foreach (var answer in answers)
        {
            var question = new QuestionDto { Text = answer.QuestionText, Id = answer.QuestionId };
            var evaluation = await EvaluateAnswerAsync(question, answer.Answer);
            evaluations.Add(evaluation);

            // Track skill assessments
            var skillCategory = ExtractSkillCategory(answer.QuestionText);
            if (!string.IsNullOrEmpty(skillCategory))
            {
                if (!skillAssessments.ContainsKey(skillCategory))
                    skillAssessments[skillCategory] = new List<decimal>();
                skillAssessments[skillCategory].Add(evaluation.Score);
            }
        }

        // Calculate overall score
        var overallScore = evaluations.Any() ? evaluations.Average(e => e.Score) : 0;

        // Generate overall feedback
        var overallFeedback = await GenerateOverallFeedbackAsync(evaluations);

        // Create skill assessments
        var skillAssessmentDtos = skillAssessments.Select(sa => new SkillAssessmentDto
        {
            SkillName = sa.Key,
            Score = sa.Value.Average(),
            Level = GetSkillLevel(sa.Value.Average()),
            Feedback = GenerateSkillFeedback(sa.Key, sa.Value.Average())
        }).ToList();

        return new InterviewReportDto
        {
            OverallScore = overallScore,
            OverallFeedback = overallFeedback,
            AnswerEvaluations = evaluations,
            SkillAssessments = skillAssessmentDtos,
            StrengthAreas = ExtractStrengthAreas(evaluations),
            ImprovementAreas = ExtractImprovementAreas(evaluations),
            GeneratedAt = DateTime.UtcNow
        };
    }

    public async Task<AnswerEvaluationDto> EvaluateAnswerAsync(QuestionDto question, string answer)
    {
        var prompt = $@"Evaluate this interview answer on a scale of 0-10:

Question: {question.Text}
Answer: {answer}

Provide evaluation in this JSON format:
{{
  ""score"": 7.5,
  ""feedback"": ""Good answer that demonstrates understanding..."",
  ""keywordsCovered"": [""keyword1"", ""keyword2""],
  ""missedKeywords"": [""keyword3""],
  ""tone"": ""Professional"",
  ""clarity"": ""Clear""
}}

Consider:
- Technical accuracy (if applicable)
- Completeness of answer
- Communication clarity
- Professional tone
- Relevant examples/experience";

        try
        {
            var response = await _chatClient.CompleteChatAsync(prompt);
            var evaluation = ParseEvaluationResponse(response.Value.Content[0].Text);
            
            evaluation.QuestionId = question.Id;
            evaluation.QuestionText = question.Text;
            evaluation.Answer = answer;
            
            return evaluation;
        }
        catch (Exception ex)
        {
            // Return fallback evaluation
            return new AnswerEvaluationDto
            {
                QuestionId = question.Id,
                QuestionText = question.Text,
                Answer = answer,
                Score = 5.0m,
                Feedback = "Unable to evaluate answer automatically. Please review manually.",
                Tone = "Unknown",
                Clarity = "Unknown"
            };
        }
    }

    public async Task<InterviewReportDto> GenerateReportAsync(int sessionId)
    {
        var session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session == null)
            throw new ArgumentException("Interview session not found");

        var answers = new List<InterviewAnswerDto>();
        if (!string.IsNullOrEmpty(session.Answers))
        {
            try
            {
                answers = JsonSerializer.Deserialize<List<InterviewAnswerDto>>(session.Answers) ?? new List<InterviewAnswerDto>();
            }
            catch (JsonException)
            {
                answers = new List<InterviewAnswerDto>();
            }
        }

        var report = await EvaluateInterviewAsync(answers);
        report.SessionId = sessionId;

        return report;
    }

    private AnswerEvaluationDto ParseEvaluationResponse(string response)
    {
        try
        {
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}');
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonContent = response.Substring(jsonStart, jsonEnd - jsonStart + 1);
                var evaluation = JsonSerializer.Deserialize<JsonElement>(jsonContent);
                
                return new AnswerEvaluationDto
                {
                    Score = evaluation.TryGetProperty("score", out var score) ? score.GetDecimal() : 5.0m,
                    Feedback = evaluation.TryGetProperty("feedback", out var feedback) ? feedback.GetString() ?? "" : "",
                    KeywordsCovered = ParseStringArray(evaluation, "keywordsCovered"),
                    MissedKeywords = ParseStringArray(evaluation, "missedKeywords"),
                    Tone = evaluation.TryGetProperty("tone", out var tone) ? tone.GetString() ?? "Unknown" : "Unknown",
                    Clarity = evaluation.TryGetProperty("clarity", out var clarity) ? clarity.GetString() ?? "Unknown" : "Unknown"
                };
            }
        }
        catch (Exception)
        {
            // Fall through to default evaluation
        }

        return new AnswerEvaluationDto
        {
            Score = 5.0m,
            Feedback = "Standard evaluation",
            Tone = "Professional",
            Clarity = "Clear"
        };
    }

    private List<string> ParseStringArray(JsonElement element, string propertyName)
    {
        var result = new List<string>();
        if (element.TryGetProperty(propertyName, out var arrayElement) && arrayElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in arrayElement.EnumerateArray())
            {
                if (item.GetString() is string str)
                    result.Add(str);
            }
        }
        return result;
    }

    private async Task<string> GenerateOverallFeedbackAsync(List<AnswerEvaluationDto> evaluations)
    {
        var avgScore = evaluations.Average(e => e.Score);
        var strengths = evaluations.Where(e => e.Score >= 7).Select(e => e.QuestionText).ToList();
        var weaknesses = evaluations.Where(e => e.Score < 5).Select(e => e.QuestionText).ToList();

        var prompt = $@"Generate overall interview feedback based on these results:
Average Score: {avgScore:F1}/10
Strong Areas: {string.Join(", ", strengths)}
Weak Areas: {string.Join(", ", weaknesses)}

Provide constructive feedback in 2-3 paragraphs focusing on:
- Overall performance summary
- Key strengths to leverage
- Specific areas for improvement
- Actionable recommendations";

        try
        {
            var response = await _chatClient.CompleteChatAsync(prompt);
            return response.Value.Content[0].Text;
        }
        catch
        {
            return $"Overall Score: {avgScore:F1}/10. Review individual question feedback for detailed insights.";
        }
    }

    private string ExtractSkillCategory(string questionText)
    {
        var skillKeywords = new Dictionary<string, string[]>
        {
            ["Programming"] = new[] { "code", "programming", "algorithm", "data structure" },
            ["Database"] = new[] { "SQL", "database", "query", "table" },
            ["Web Development"] = new[] { "HTML", "CSS", "JavaScript", "web", "API" },
            ["Communication"] = new[] { "tell me about", "describe", "explain", "experience" },
            ["Problem Solving"] = new[] { "challenge", "problem", "solution", "approach" }
        };

        foreach (var skill in skillKeywords)
        {
            if (skill.Value.Any(keyword => questionText.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
            {
                return skill.Key;
            }
        }

        return "General";
    }

    private string GetSkillLevel(decimal score)
    {
        return score switch
        {
            >= 8 => "Advanced",
            >= 6 => "Intermediate",
            >= 4 => "Beginner",
            _ => "Needs Improvement"
        };
    }

    private string GenerateSkillFeedback(string skill, decimal score)
    {
        return score switch
        {
            >= 8 => $"Excellent {skill} skills demonstrated. Keep up the great work!",
            >= 6 => $"Good {skill} knowledge shown. Consider deepening expertise in advanced topics.",
            >= 4 => $"Basic {skill} understanding evident. Focus on practical application and examples.",
            _ => $"{skill} needs significant improvement. Consider additional study and practice."
        };
    }

    private List<string> ExtractStrengthAreas(List<AnswerEvaluationDto> evaluations)
    {
        return evaluations
            .Where(e => e.Score >= 7)
            .Select(e => ExtractSkillCategory(e.QuestionText))
            .Distinct()
            .ToList();
    }

    private List<string> ExtractImprovementAreas(List<AnswerEvaluationDto> evaluations)
    {
        return evaluations
            .Where(e => e.Score < 5)
            .Select(e => ExtractSkillCategory(e.QuestionText))
            .Distinct()
            .ToList();
    }
}
