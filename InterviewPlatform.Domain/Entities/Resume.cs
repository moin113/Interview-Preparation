using System.ComponentModel.DataAnnotations;

namespace InterviewPlatform.Domain.Entities;

public class Resume
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;
    
    public string Skills { get; set; } = string.Empty; // JSON string of extracted skills
    
    public string Experience { get; set; } = string.Empty; // JSON string of experience details
    
    public string Projects { get; set; } = string.Empty; // JSON string of project details
    
    public string RawText { get; set; } = string.Empty; // Full extracted text
    
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    
    public bool IsProcessed { get; set; } = false;
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
}
