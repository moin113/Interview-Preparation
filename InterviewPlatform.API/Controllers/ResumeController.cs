using InterviewPlatform.Application.DTOs;
using InterviewPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InterviewPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResumeController : ControllerBase
{
    private readonly IResumeService _resumeService;
    private readonly ILogger<ResumeController> _logger;

    public ResumeController(IResumeService resumeService, ILogger<ResumeController> logger)
    {
        _resumeService = resumeService;
        _logger = logger;
    }

    [HttpPost("upload")]
    public async Task<ActionResult<ResumeDto>> UploadResume([FromForm] ResumeUploadDto uploadDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _resumeService.UploadResumeAsync(userId, uploadDto.File);
            
            _logger.LogInformation("Resume uploaded successfully for user {UserId}", userId);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Resume upload failed: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during resume upload");
            return StatusCode(500, new { message = "An error occurred during resume upload" });
        }
    }

    [HttpGet]
    public async Task<ActionResult<ResumeDto>> GetUserResume()
    {
        try
        {
            var userId = GetCurrentUserId();
            var resume = await _resumeService.GetUserResumeAsync(userId);
            
            if (resume == null)
                return NotFound(new { message = "No resume found" });

            return Ok(resume);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user resume");
            return StatusCode(500, new { message = "An error occurred while retrieving resume" });
        }
    }

    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<ResumeDto>>> GetUserResumes()
    {
        try
        {
            var userId = GetCurrentUserId();
            var resumes = await _resumeService.GetUserResumesAsync(userId);
            
            return Ok(resumes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user resumes");
            return StatusCode(500, new { message = "An error occurred while retrieving resumes" });
        }
    }

    [HttpDelete("{resumeId}")]
    public async Task<ActionResult> DeleteResume(int resumeId)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _resumeService.DeleteResumeAsync(resumeId, userId);
            
            _logger.LogInformation("Resume {ResumeId} deleted successfully for user {UserId}", resumeId, userId);
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized resume deletion attempt: {Message}", ex.Message);
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting resume");
            return StatusCode(500, new { message = "An error occurred while deleting resume" });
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
