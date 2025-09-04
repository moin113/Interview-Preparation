namespace InterviewPlatform.Application.DTOs;

public class QuestionDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public string Category { get; set; } = string.Empty;
    public DifficultyLevel Difficulty { get; set; }
    public List<string> ExpectedKeywords { get; set; } = new();
    public string? FollowUpQuestion { get; set; }
}

public class InterviewQuestionsDto
{
    public List<QuestionDto> HRQuestions { get; set; } = new();
    public List<QuestionDto> TechnicalQuestions { get; set; } = new();
    public int TotalQuestions => HRQuestions.Count + TechnicalQuestions.Count;
}

public class GenerateQuestionsRequestDto
{
    public int ResumeId { get; set; }
    public int HRQuestionCount { get; set; } = 5;
    public int TechnicalQuestionCount { get; set; } = 10;
}

public class GenerateQuestionsWithJobRequestDto
{
    public int ResumeId { get; set; }
    public JobDescriptionDto JobDescription { get; set; } = new();
    public int HRQuestionCount { get; set; } = 5;
    public int TechnicalQuestionCount { get; set; } = 10;
}

public class JobDescriptionDto
{
    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> KeySkills { get; set; } = new();
}

public enum QuestionType
{
    HR = 0,
    Technical = 1,
    Behavioral = 2
}

public enum DifficultyLevel
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}
