using System.ComponentModel.DataAnnotations;

namespace InterviewPlatform.Domain.Entities;

public class InterviewSession
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public int? ResumeId { get; set; }
    
    public string Questions { get; set; } = string.Empty; // JSON string of generated questions
    
    public string Answers { get; set; } = string.Empty; // JSON string of user answers
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? CompletedAt { get; set; }
    
    public InterviewStatus Status { get; set; } = InterviewStatus.InProgress;
    
    public string? FeedbackReport { get; set; } // JSON string of AI feedback
    
    public decimal? OverallScore { get; set; }
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Resume? Resume { get; set; }
}

public enum InterviewStatus
{
    InProgress = 0,
    Completed = 1,
    Abandoned = 2
}
