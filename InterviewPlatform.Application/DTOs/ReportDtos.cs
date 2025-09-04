namespace InterviewPlatform.Application.DTOs;

public class InterviewAnswerDto
{
    public string QuestionId { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public DateTime AnsweredAt { get; set; }
}

public class InterviewReportDto
{
    public int SessionId { get; set; }
    public decimal OverallScore { get; set; }
    public string OverallFeedback { get; set; } = string.Empty;
    public List<AnswerEvaluationDto> AnswerEvaluations { get; set; } = new();
    public List<SkillAssessmentDto> SkillAssessments { get; set; } = new();
    public List<string> StrengthAreas { get; set; } = new();
    public List<string> ImprovementAreas { get; set; } = new();
    public DateTime GeneratedAt { get; set; }
}

public class AnswerEvaluationDto
{
    public string QuestionId { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public List<string> KeywordsCovered { get; set; } = new();
    public List<string> MissedKeywords { get; set; } = new();
    public string Tone { get; set; } = string.Empty;
    public string Clarity { get; set; } = string.Empty;
}

public class SkillAssessmentDto
{
    public string SkillName { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public string Level { get; set; } = string.Empty; // Beginner, Intermediate, Advanced
    public string Feedback { get; set; } = string.Empty;
}

public class InterviewSessionDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? ResumeId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal? OverallScore { get; set; }
    public InterviewReportDto? Report { get; set; }
}
