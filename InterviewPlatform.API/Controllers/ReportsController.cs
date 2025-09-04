using InterviewPlatform.Application.DTOs;
using InterviewPlatform.Application.Interfaces;
using InterviewPlatform.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InterviewPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IEvaluationService _evaluationService;
    private readonly IInterviewSessionRepository _sessionRepository;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(
        IEvaluationService evaluationService,
        IInterviewSessionRepository sessionRepository,
        ILogger<ReportsController> logger)
    {
        _evaluationService = evaluationService;
        _sessionRepository = sessionRepository;
        _logger = logger;
    }

    [HttpGet("{sessionId}")]
    public async Task<ActionResult<InterviewReportDto>> GetReport(int sessionId)
    {
        try
        {
            var userId = GetCurrentUserId();
            var session = await _sessionRepository.GetByIdAsync(sessionId);
            
            if (session == null || session.UserId != userId)
            {
                return NotFound(new { message = "Interview session not found" });
            }

            var report = await _evaluationService.GenerateReportAsync(sessionId);
            return Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating report for session {SessionId}", sessionId);
            return StatusCode(500, new { message = "An error occurred while generating the report" });
        }
    }

    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<InterviewSessionDto>>> GetInterviewHistory()
    {
        try
        {
            var userId = GetCurrentUserId();
            var sessions = await _sessionRepository.GetByUserIdAsync(userId);
            
            var sessionDtos = sessions.Select(s => new InterviewSessionDto
            {
                Id = s.Id,
                UserId = s.UserId,
                ResumeId = s.ResumeId,
                CreatedAt = s.CreatedAt,
                CompletedAt = s.CompletedAt,
                Status = s.Status.ToString(),
                OverallScore = s.OverallScore
            });

            return Ok(sessionDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving interview history for user");
            return StatusCode(500, new { message = "An error occurred while retrieving interview history" });
        }
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        try
        {
            var userId = GetCurrentUserId();
            var sessions = await _sessionRepository.GetByUserIdAsync(userId);
            
            var completedSessions = sessions.Where(s => s.Status == Domain.Entities.InterviewStatus.Completed).ToList();
            var averageScore = completedSessions.Any() ? completedSessions.Average(s => s.OverallScore ?? 0) : 0;
            var totalInterviews = completedSessions.Count;
            var thisMonthCount = await _sessionRepository.GetMonthlySessionCountAsync(userId, DateTime.UtcNow);

            var dashboard = new DashboardDto
            {
                TotalInterviews = totalInterviews,
                AverageScore = averageScore,
                ThisMonthCount = thisMonthCount,
                RemainingThisMonth = Math.Max(0, 10 - thisMonthCount), // Free limit
                RecentSessions = completedSessions.Take(5).Select(s => new InterviewSessionDto
                {
                    Id = s.Id,
                    CreatedAt = s.CreatedAt,
                    CompletedAt = s.CompletedAt,
                    OverallScore = s.OverallScore,
                    Status = s.Status.ToString()
                }).ToList()
            };

            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating dashboard for user");
            return StatusCode(500, new { message = "An error occurred while generating dashboard" });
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

public class DashboardDto
{
    public int TotalInterviews { get; set; }
    public decimal AverageScore { get; set; }
    public int ThisMonthCount { get; set; }
    public int RemainingThisMonth { get; set; }
    public List<InterviewSessionDto> RecentSessions { get; set; } = new();
}
