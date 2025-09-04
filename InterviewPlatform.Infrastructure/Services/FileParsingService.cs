using InterviewPlatform.Application.DTOs;
using InterviewPlatform.Application.Interfaces;
using UglyToad.PdfPig;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;
using System.Text.RegularExpressions;

namespace InterviewPlatform.Infrastructure.Services;

public class FileParsingService : IFileParsingService
{
    public async Task<string> ExtractTextFromPdfAsync(string filePath)
    {
        try
        {
            using var document = PdfDocument.Open(filePath);
            var text = new StringBuilder();

            foreach (var page in document.GetPages())
            {
                var pageText = page.Text;
                text.AppendLine(pageText);
            }

            return text.ToString();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to extract text from PDF: {ex.Message}", ex);
        }
    }

    public async Task<string> ExtractTextFromDocxAsync(string filePath)
    {
        try
        {
            using var document = WordprocessingDocument.Open(filePath, false);
            var body = document.MainDocumentPart?.Document?.Body;
            
            if (body == null)
                return string.Empty;

            var text = new StringBuilder();
            foreach (var paragraph in body.Elements<Paragraph>())
            {
                text.AppendLine(paragraph.InnerText);
            }

            return text.ToString();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to extract text from DOCX: {ex.Message}", ex);
        }
    }

    public ParsedResumeDataDto ParseResumeText(string text)
    {
        var result = new ParsedResumeDataDto
        {
            RawText = text,
            Skills = ExtractSkills(text),
            Experience = ExtractExperience(text),
            Projects = ExtractProjects(text)
        };

        return result;
    }

    private List<string> ExtractSkills(string text)
    {
        var skills = new List<string>();
        var skillKeywords = new[]
        {
            // Programming Languages
            "C#", "Java", "Python", "JavaScript", "TypeScript", "C++", "C", "PHP", "Ruby", "Go", "Rust", "Swift", "Kotlin",
            
            // Web Technologies
            "HTML", "CSS", "React", "Angular", "Vue", "Node.js", "Express", "ASP.NET", "MVC", "Web API",
            
            // Databases
            "SQL Server", "MySQL", "PostgreSQL", "MongoDB", "Oracle", "SQLite", "Redis", "Elasticsearch",
            
            // Cloud & DevOps
            "AWS", "Azure", "GCP", "Docker", "Kubernetes", "Jenkins", "Git", "CI/CD", "DevOps",
            
            // Frameworks & Libraries
            ".NET", "Spring", "Django", "Flask", "Laravel", "Bootstrap", "jQuery", "Entity Framework",
            
            // Other Technologies
            "REST API", "GraphQL", "Microservices", "Machine Learning", "AI", "Data Science", "Agile", "Scrum"
        };

        foreach (var skill in skillKeywords)
        {
            if (text.Contains(skill, StringComparison.OrdinalIgnoreCase))
            {
                skills.Add(skill);
            }
        }

        return skills.Distinct().ToList();
    }

    private List<ExperienceDto> ExtractExperience(string text)
    {
        var experiences = new List<ExperienceDto>();
        
        // Simple pattern matching for experience sections
        var experiencePatterns = new[]
        {
            @"(?i)(experience|work\s+experience|employment|professional\s+experience)",
            @"(?i)(software\s+engineer|developer|programmer|analyst|consultant)",
            @"(?i)(\d{4}\s*-\s*\d{4}|\d{4}\s*-\s*present|present)"
        };

        // This is a basic implementation - in a real scenario, you'd use more sophisticated NLP
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            
            // Look for job titles or company patterns
            if (Regex.IsMatch(line, @"(?i)(software\s+engineer|developer|programmer|analyst|consultant)", RegexOptions.IgnoreCase))
            {
                var experience = new ExperienceDto
                {
                    Position = line,
                    Company = i + 1 < lines.Length ? lines[i + 1].Trim() : "",
                    Duration = ExtractDurationFromText(text, i),
                    Description = ExtractDescriptionFromText(lines, i)
                };
                
                experiences.Add(experience);
            }
        }

        return experiences;
    }

    private List<ProjectDto> ExtractProjects(string text)
    {
        var projects = new List<ProjectDto>();
        
        // Simple pattern matching for project sections
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            
            // Look for project indicators
            if (Regex.IsMatch(line, @"(?i)(project|application|system|platform|website)", RegexOptions.IgnoreCase) &&
                line.Length < 100) // Likely a project title
            {
                var project = new ProjectDto
                {
                    Name = line,
                    Description = ExtractDescriptionFromText(lines, i),
                    Technologies = ExtractTechnologiesFromText(lines, i)
                };
                
                projects.Add(project);
            }
        }

        return projects;
    }

    private string ExtractDurationFromText(string text, int startIndex)
    {
        var durationPattern = @"\d{4}\s*-\s*(\d{4}|present)";
        var match = Regex.Match(text, durationPattern, RegexOptions.IgnoreCase);
        return match.Success ? match.Value : "";
    }

    private string ExtractDescriptionFromText(string[] lines, int startIndex)
    {
        var description = new StringBuilder();
        
        // Look at the next few lines for description
        for (int i = startIndex + 1; i < Math.Min(startIndex + 4, lines.Length); i++)
        {
            var line = lines[i].Trim();
            if (!string.IsNullOrEmpty(line) && line.Length > 20)
            {
                description.AppendLine(line);
            }
        }

        return description.ToString().Trim();
    }

    private List<string> ExtractTechnologiesFromText(string[] lines, int startIndex)
    {
        var technologies = new List<string>();
        var techKeywords = new[]
        {
            "C#", "Java", "Python", "JavaScript", "React", "Angular", "Node.js", "SQL", ".NET", "HTML", "CSS"
        };

        // Look at surrounding lines for technologies
        for (int i = Math.Max(0, startIndex - 2); i < Math.Min(startIndex + 3, lines.Length); i++)
        {
            var line = lines[i];
            foreach (var tech in techKeywords)
            {
                if (line.Contains(tech, StringComparison.OrdinalIgnoreCase))
                {
                    technologies.Add(tech);
                }
            }
        }

        return technologies.Distinct().ToList();
    }
}
