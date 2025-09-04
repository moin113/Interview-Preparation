using Microsoft.AspNetCore.Mvc;

namespace InterviewPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new {
            Status = "Healthy",
            Message = "InterviewAI API is running successfully!",
            Timestamp = DateTime.UtcNow
        });
    }

    [HttpGet("/")]
    public IActionResult Root()
    {
        return Ok(new {
            Message = "Welcome to InterviewAI API",
            Status = "Running",
            Version = "1.0.0",
            Timestamp = DateTime.UtcNow
        });
    }

    [HttpGet("version")]
    public IActionResult GetVersion()
    {
        return Ok(new { 
            Version = "1.0.0", 
            Environment = "Development",
            Database = "SQLite"
        });
    }
}
