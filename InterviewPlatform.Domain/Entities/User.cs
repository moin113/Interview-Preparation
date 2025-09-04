using System.ComponentModel.DataAnnotations;

namespace InterviewPlatform.Domain.Entities;

public class User
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public SubscriptionLevel SubscriptionLevel { get; set; } = SubscriptionLevel.Free;
    
    public int MockCount { get; set; } = 0;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Resume> Resumes { get; set; } = new List<Resume>();
    public virtual ICollection<InterviewSession> InterviewSessions { get; set; } = new List<InterviewSession>();
}

public enum SubscriptionLevel
{
    Free = 0,
    Pro = 1
}
