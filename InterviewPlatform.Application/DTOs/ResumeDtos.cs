using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace InterviewPlatform.Application.DTOs;

public class ResumeUploadDto
{
    [Required]
    public IFormFile File { get; set; } = null!;
}

public class ResumeDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public List<ExperienceDto> Experience { get; set; } = new();
    public List<ProjectDto> Projects { get; set; } = new();
    public DateTime UploadedAt { get; set; }
    public bool IsProcessed { get; set; }
}

public class ExperienceDto
{
    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class ProjectDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Technologies { get; set; } = new();
}

public class ParsedResumeDataDto
{
    public List<string> Skills { get; set; } = new();
    public List<ExperienceDto> Experience { get; set; } = new();
    public List<ProjectDto> Projects { get; set; } = new();
    public string RawText { get; set; } = string.Empty;
}
