using InterviewPlatform.Application.DTOs;
using InterviewPlatform.Application.Interfaces;
using InterviewPlatform.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System.Text.Json;

namespace InterviewPlatform.Infrastructure.Services;

public class QuestionGenerationService : IQuestionGenerationService
{
    private readonly ChatClient _chatClient;
    private readonly IResumeRepository _resumeRepository;
    private readonly IConfiguration _configuration;

    public QuestionGenerationService(IResumeRepository resumeRepository, IConfiguration configuration)
    {
        _resumeRepository = resumeRepository;
        _configuration = configuration;

        // Initialize OpenAI client with proper error handling
        var apiKey = _configuration["OpenAI:ApiKey"];
        if (!string.IsNullOrEmpty(apiKey) && apiKey != "dummy-key")
        {
            try
            {
                _chatClient = new ChatClient("gpt-3.5-turbo", apiKey);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to initialize OpenAI client: {ex.Message}");
                _chatClient = null!;
            }
        }
        else
        {
            Console.WriteLine("OpenAI API key not configured or is dummy key. Using mock responses.");
            _chatClient = null!;
        }
    }

    public async Task<List<QuestionDto>> GenerateHRQuestionsAsync()
    {
        var prompt = @"Generate 5 HR interview questions for a software developer position. 
Focus on soft skills, career goals, teamwork, and personality assessment.
Return the response as a JSON array with this structure:
[
  {
    ""text"": ""Tell me about yourself and your career journey"",
    ""category"": ""Introduction"",
    ""difficulty"": ""Easy"",
    ""expectedKeywords"": [""background"", ""experience"", ""goals""]
  }
]

Make sure the questions are professional, relevant, and help assess cultural fit.";

        // Use OpenAI if available, otherwise use mock data
        if (_chatClient == null)
        {
            Console.WriteLine("Using mock HR questions - OpenAI client not available");
            return GenerateRandomHRQuestions();
        }

        try
        {
            var response = await _chatClient.CompleteChatAsync(prompt);
            return ParseQuestionsFromResponse(response.Value.Content[0].Text, QuestionType.HR);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"OpenAI API call failed: {ex.Message}. Using fallback questions.");
            // Return fallback questions if OpenAI fails
            return GenerateRandomHRQuestions();
        }
    }

    public async Task<List<QuestionDto>> GenerateTechnicalQuestionsAsync(List<string> skills)
    {
        var skillsText = string.Join(", ", skills);
        var prompt = $@"Generate 10 technical interview questions for a software developer with these skills: {skillsText}

Include a mix of:
- Conceptual questions about the technologies
- Problem-solving scenarios
- Best practices and design patterns
- Code review and debugging scenarios

Return the response as a JSON array with this structure:
[
  {{
    ""text"": ""Explain the difference between abstract classes and interfaces in C#"",
    ""category"": ""C#"",
    ""difficulty"": ""Medium"",
    ""expectedKeywords"": [""inheritance"", ""implementation"", ""multiple inheritance""]
  }}
]

Vary the difficulty levels (Easy, Medium, Hard) and make questions specific to the mentioned skills.";

        // Use OpenAI if available, otherwise use mock data
        if (_chatClient == null)
        {
            Console.WriteLine($"Using mock technical questions for skills: {skillsText} - OpenAI client not available");
            return GenerateRandomTechnicalQuestions(skills);
        }

        try
        {
            var response = await _chatClient.CompleteChatAsync(prompt);
            return ParseQuestionsFromResponse(response.Value.Content[0].Text, QuestionType.Technical);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"OpenAI API call failed for technical questions: {ex.Message}. Using fallback questions.");
            // Return fallback questions if OpenAI fails
            return GenerateRandomTechnicalQuestions(skills);
        }
    }

    public async Task<List<QuestionDto>> GenerateInterviewQuestionsAsync(int resumeId)
    {
        var resume = await _resumeRepository.GetByIdAsync(resumeId);
        if (resume == null)
            throw new ArgumentException("Resume not found");

        var skills = new List<string>();
        if (!string.IsNullOrEmpty(resume.Skills))
        {
            try
            {
                skills = JsonSerializer.Deserialize<List<string>>(resume.Skills) ?? new List<string>();
            }
            catch (JsonException)
            {
                skills = new List<string>();
            }
        }

        var hrQuestions = await GenerateHRQuestionsAsync();
        var technicalQuestions = await GenerateTechnicalQuestionsAsync(skills);

        var allQuestions = new List<QuestionDto>();
        allQuestions.AddRange(hrQuestions);
        allQuestions.AddRange(technicalQuestions);

        return allQuestions;
    }

    public async Task<List<QuestionDto>> GenerateInterviewQuestionsWithJobDescriptionAsync(int resumeId, JobDescriptionDto jobDescription)
    {
        var resume = await _resumeRepository.GetByIdAsync(resumeId);
        if (resume == null)
            throw new ArgumentException("Resume not found");

        var skills = new List<string>();
        if (!string.IsNullOrEmpty(resume.Skills))
        {
            try
            {
                skills = JsonSerializer.Deserialize<List<string>>(resume.Skills) ?? new List<string>();
            }
            catch (JsonException)
            {
                skills = new List<string>();
            }
        }

        // Combine resume skills with job description skills
        var allSkills = skills.Union(jobDescription.KeySkills).ToList();

        // Generate HR questions with job context
        var hrQuestions = await GenerateHRQuestionsWithJobContextAsync(jobDescription);

        // Generate technical questions with combined skills
        var technicalQuestions = await GenerateTechnicalQuestionsAsync(allSkills);

        var allQuestions = new List<QuestionDto>();
        allQuestions.AddRange(hrQuestions);
        allQuestions.AddRange(technicalQuestions);

        return allQuestions;
    }

    private async Task<List<QuestionDto>> GenerateHRQuestionsWithJobContextAsync(JobDescriptionDto jobDescription)
    {
        var prompt = $@"Generate 5 HR interview questions for a {jobDescription.Title} position at {jobDescription.Company} in the {jobDescription.Industry} industry.
The role is at {jobDescription.Level} level.

Job Description Context:
{jobDescription.Description}

Focus on:
- Role-specific behavioral questions
- Company culture fit
- Industry-specific challenges
- Experience level appropriate questions
- Career motivation and goals

Return the response as a JSON array with this structure:
[
  {{
    ""text"": ""Why are you interested in working as a {jobDescription.Title} at {jobDescription.Company}?"",
    ""category"": ""Motivation"",
    ""difficulty"": ""Easy"",
    ""expectedKeywords"": [""interest"", ""company"", ""role""]
  }}
]

Make sure the questions are specific to the job and company mentioned.";

        // Use OpenAI if available, otherwise use mock data
        if (_chatClient == null)
        {
            Console.WriteLine($"Using mock HR questions for job: {jobDescription.Title} at {jobDescription.Company} - OpenAI client not available");
            return new List<QuestionDto>
            {
                new() { Text = $"Why are you interested in working as a {jobDescription.Title} at {jobDescription.Company}?", Type = QuestionType.HR, Category = "Motivation", Difficulty = DifficultyLevel.Easy },
                new() { Text = $"What attracts you to the {jobDescription.Industry} industry?", Type = QuestionType.HR, Category = "Industry Knowledge", Difficulty = DifficultyLevel.Easy },
                new() { Text = $"How do you see yourself contributing to {jobDescription.Company}'s success?", Type = QuestionType.HR, Category = "Value Proposition", Difficulty = DifficultyLevel.Medium },
                new() { Text = "Describe a challenging project that aligns with this role's requirements", Type = QuestionType.HR, Category = "Experience", Difficulty = DifficultyLevel.Medium },
                new() { Text = $"What do you know about {jobDescription.Company} and why do you want to work here?", Type = QuestionType.HR, Category = "Company Research", Difficulty = DifficultyLevel.Easy }
            };
        }

        try
        {
            var response = await _chatClient.CompleteChatAsync(prompt);
            return ParseQuestionsFromResponse(response.Value.Content[0].Text, QuestionType.HR);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"OpenAI API call failed for HR questions with job context: {ex.Message}. Using fallback questions.");
            // Return fallback questions if OpenAI fails
            return new List<QuestionDto>
            {
                new() { Id = Guid.NewGuid().ToString(), Text = $"Why are you interested in working as a {jobDescription.Title} at {jobDescription.Company}?", Type = QuestionType.HR, Category = "Motivation", Difficulty = DifficultyLevel.Easy },
                new() { Id = Guid.NewGuid().ToString(), Text = $"What attracts you to the {jobDescription.Industry} industry?", Type = QuestionType.HR, Category = "Industry Knowledge", Difficulty = DifficultyLevel.Easy },
                new() { Id = Guid.NewGuid().ToString(), Text = $"How do you see yourself contributing to {jobDescription.Company}'s success?", Type = QuestionType.HR, Category = "Value Proposition", Difficulty = DifficultyLevel.Medium },
                new() { Id = Guid.NewGuid().ToString(), Text = "Describe a challenging project that aligns with this role's requirements", Type = QuestionType.HR, Category = "Experience", Difficulty = DifficultyLevel.Medium },
                new() { Id = Guid.NewGuid().ToString(), Text = $"What do you know about {jobDescription.Company} and why do you want to work here?", Type = QuestionType.HR, Category = "Company Research", Difficulty = DifficultyLevel.Easy }
            };
        }
    }

    private List<QuestionDto> ParseQuestionsFromResponse(string response, QuestionType type)
    {
        try
        {
            // Clean the response to extract JSON
            var jsonStart = response.IndexOf('[');
            var jsonEnd = response.LastIndexOf(']');
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonContent = response.Substring(jsonStart, jsonEnd - jsonStart + 1);
                var questions = JsonSerializer.Deserialize<List<dynamic>>(jsonContent);
                
                var result = new List<QuestionDto>();
                foreach (var q in questions)
                {
                    var questionElement = (JsonElement)q;
                    var question = new QuestionDto
                    {
                        Id = Guid.NewGuid().ToString(),
                        Text = questionElement.GetProperty("text").GetString() ?? "",
                        Type = type,
                        Category = questionElement.TryGetProperty("category", out var cat) ? cat.GetString() ?? "" : "",
                        Difficulty = ParseDifficulty(questionElement.TryGetProperty("difficulty", out var diff) ? diff.GetString() : "Medium"),
                        ExpectedKeywords = ParseKeywords(questionElement.TryGetProperty("expectedKeywords", out var keywords) ? keywords : default)
                    };
                    result.Add(question);
                }
                
                return result;
            }
        }
        catch (Exception ex)
        {
            // Log error and return fallback questions
            Console.WriteLine($"Failed to parse OpenAI response: {ex.Message}");
        }

        // Fallback questions if parsing fails
        return GetFallbackQuestions(type);
    }

    private DifficultyLevel ParseDifficulty(string? difficulty)
    {
        return difficulty?.ToLower() switch
        {
            "easy" => DifficultyLevel.Easy,
            "hard" => DifficultyLevel.Hard,
            _ => DifficultyLevel.Medium
        };
    }

    private List<string> ParseKeywords(JsonElement keywordsElement)
    {
        var keywords = new List<string>();
        if (keywordsElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var keyword in keywordsElement.EnumerateArray())
            {
                if (keyword.GetString() is string keywordStr)
                    keywords.Add(keywordStr);
            }
        }
        return keywords;
    }

    private List<QuestionDto> GetFallbackQuestions(QuestionType type)
    {
        if (type == QuestionType.HR)
        {
            return GenerateRandomHRQuestions();
        }
        else
        {
            return GenerateRandomTechnicalQuestions(new List<string>());
        }
    }

    private List<QuestionDto> GenerateRandomHRQuestions()
    {
        var allHRQuestions = new List<QuestionDto>
        {
            new() { Id = Guid.NewGuid().ToString(), Text = "Tell me about yourself and your career journey", Type = QuestionType.HR, Category = "Introduction", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "Why are you interested in this position?", Type = QuestionType.HR, Category = "Motivation", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "Describe a challenging project you worked on", Type = QuestionType.HR, Category = "Experience", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "How do you handle tight deadlines and pressure?", Type = QuestionType.HR, Category = "Stress Management", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "Where do you see yourself in 5 years?", Type = QuestionType.HR, Category = "Career Goals", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "What motivates you in your work?", Type = QuestionType.HR, Category = "Motivation", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "Describe a time when you had to work with a difficult team member", Type = QuestionType.HR, Category = "Teamwork", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "How do you handle constructive criticism?", Type = QuestionType.HR, Category = "Professional Growth", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "What are your greatest strengths and weaknesses?", Type = QuestionType.HR, Category = "Self Assessment", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "Describe a time when you had to learn something new quickly", Type = QuestionType.HR, Category = "Learning Ability", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "How do you prioritize your work when you have multiple deadlines?", Type = QuestionType.HR, Category = "Time Management", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "Tell me about a time you made a mistake and how you handled it", Type = QuestionType.HR, Category = "Problem Solving", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "What interests you most about working for our company?", Type = QuestionType.HR, Category = "Company Interest", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "How do you stay updated with industry trends?", Type = QuestionType.HR, Category = "Professional Development", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "Describe your ideal work environment", Type = QuestionType.HR, Category = "Work Preferences", Difficulty = DifficultyLevel.Easy }
        };

        // Randomly select 5 questions for faster processing
        var random = new Random();
        return allHRQuestions.OrderBy(x => random.Next()).Take(5).ToList();
    }

    private List<QuestionDto> GenerateRandomTechnicalQuestions(List<string> skills)
    {
        var allTechnicalQuestions = new List<QuestionDto>
        {
            new() { Id = Guid.NewGuid().ToString(), Text = "Explain the concept of Object-Oriented Programming", Type = QuestionType.Technical, Category = "Programming Concepts", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "What is the difference between SQL and NoSQL databases?", Type = QuestionType.Technical, Category = "Databases", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "Describe the MVC architectural pattern", Type = QuestionType.Technical, Category = "Architecture", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "How would you optimize a slow-performing web application?", Type = QuestionType.Technical, Category = "Performance", Difficulty = DifficultyLevel.Hard },
            new() { Id = Guid.NewGuid().ToString(), Text = "Explain RESTful API design principles", Type = QuestionType.Technical, Category = "Web APIs", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "What are the SOLID principles in software development?", Type = QuestionType.Technical, Category = "Design Principles", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "Explain the difference between synchronous and asynchronous programming", Type = QuestionType.Technical, Category = "Programming Concepts", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "How do you handle error handling in your applications?", Type = QuestionType.Technical, Category = "Error Handling", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "What is dependency injection and why is it useful?", Type = QuestionType.Technical, Category = "Design Patterns", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "Explain the concept of microservices architecture", Type = QuestionType.Technical, Category = "Architecture", Difficulty = DifficultyLevel.Hard },
            new() { Id = Guid.NewGuid().ToString(), Text = "How do you ensure code quality in your projects?", Type = QuestionType.Technical, Category = "Code Quality", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "What is the difference between unit testing and integration testing?", Type = QuestionType.Technical, Category = "Testing", Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid().ToString(), Text = "Explain how you would design a scalable system", Type = QuestionType.Technical, Category = "System Design", Difficulty = DifficultyLevel.Hard },
            new() { Id = Guid.NewGuid().ToString(), Text = "What are design patterns and can you give examples?", Type = QuestionType.Technical, Category = "Design Patterns", Difficulty = DifficultyLevel.Medium },
            new() { Id = Guid.NewGuid().ToString(), Text = "How do you approach debugging a complex issue?", Type = QuestionType.Technical, Category = "Problem Solving", Difficulty = DifficultyLevel.Medium }
        };

        // Add skill-specific questions if skills are provided
        if (skills.Any())
        {
            foreach (var skill in skills.Take(3)) // Add up to 3 skill-specific questions
            {
                allTechnicalQuestions.Add(new QuestionDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Text = $"Explain your experience with {skill} and how you've used it in projects",
                    Type = QuestionType.Technical,
                    Category = "Skill-Specific",
                    Difficulty = DifficultyLevel.Medium
                });
            }
        }

        // Randomly select 8 questions for faster processing
        var random = new Random();
        return allTechnicalQuestions.OrderBy(x => random.Next()).Take(8).ToList();
    }
}
