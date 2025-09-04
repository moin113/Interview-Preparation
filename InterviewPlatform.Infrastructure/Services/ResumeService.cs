using InterviewPlatform.Application.DTOs;
using InterviewPlatform.Application.Interfaces;
using InterviewPlatform.Domain.Entities;
using InterviewPlatform.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace InterviewPlatform.Infrastructure.Services;

public class ResumeService : IResumeService
{
    private readonly IResumeRepository _resumeRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IFileParsingService _fileParsingService;

    public ResumeService(
        IResumeRepository resumeRepository,
        IFileStorageService fileStorageService,
        IFileParsingService fileParsingService)
    {
        _resumeRepository = resumeRepository;
        _fileStorageService = fileStorageService;
        _fileParsingService = fileParsingService;
    }

    public async Task<ResumeDto> UploadResumeAsync(int userId, IFormFile file)
    {
        // Save file to storage
        var filePath = await _fileStorageService.SaveFileAsync(file, userId.ToString());

        // Create resume entity
        var resume = new Resume
        {
            UserId = userId,
            FilePath = filePath,
            OriginalFileName = file.FileName,
            UploadedAt = DateTime.UtcNow,
            IsProcessed = false
        };

        // Save to database
        var savedResume = await _resumeRepository.CreateAsync(resume);

        // Parse resume in background (for now, we'll do it synchronously)
        try
        {
            var parsedData = await ParseResumeAsync(filePath);
            
            // Update resume with parsed data
            savedResume.Skills = JsonSerializer.Serialize(parsedData.Skills);
            savedResume.Experience = JsonSerializer.Serialize(parsedData.Experience);
            savedResume.Projects = JsonSerializer.Serialize(parsedData.Projects);
            savedResume.RawText = parsedData.RawText;
            savedResume.IsProcessed = true;

            await _resumeRepository.UpdateAsync(savedResume);
        }
        catch (Exception ex)
        {
            // Log error but don't fail the upload
            // In production, you'd want to queue this for retry
            Console.WriteLine($"Failed to parse resume: {ex.Message}");
        }

        return MapToResumeDto(savedResume);
    }

    public async Task<ResumeDto?> GetUserResumeAsync(int userId)
    {
        var resume = await _resumeRepository.GetByUserIdAsync(userId);
        return resume != null ? MapToResumeDto(resume) : null;
    }

    public async Task<IEnumerable<ResumeDto>> GetUserResumesAsync(int userId)
    {
        var resumes = await _resumeRepository.GetAllByUserIdAsync(userId);
        return resumes.Select(MapToResumeDto);
    }

    public async Task<ParsedResumeDataDto> ParseResumeAsync(string filePath)
    {
        string text;
        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        switch (extension)
        {
            case ".pdf":
                text = await _fileParsingService.ExtractTextFromPdfAsync(filePath);
                break;
            case ".docx":
                text = await _fileParsingService.ExtractTextFromDocxAsync(filePath);
                break;
            default:
                throw new ArgumentException($"Unsupported file type: {extension}");
        }

        return _fileParsingService.ParseResumeText(text);
    }

    public async Task DeleteResumeAsync(int resumeId, int userId)
    {
        var resume = await _resumeRepository.GetByIdAsync(resumeId);
        
        if (resume == null || resume.UserId != userId)
        {
            throw new UnauthorizedAccessException("Resume not found or access denied");
        }

        // Delete file from storage
        await _fileStorageService.DeleteFileAsync(resume.FilePath);

        // Delete from database
        await _resumeRepository.DeleteAsync(resumeId);
    }

    private ResumeDto MapToResumeDto(Resume resume)
    {
        var skills = new List<string>();
        var experience = new List<ExperienceDto>();
        var projects = new List<ProjectDto>();

        try
        {
            if (!string.IsNullOrEmpty(resume.Skills))
                skills = JsonSerializer.Deserialize<List<string>>(resume.Skills) ?? new List<string>();
            
            if (!string.IsNullOrEmpty(resume.Experience))
                experience = JsonSerializer.Deserialize<List<ExperienceDto>>(resume.Experience) ?? new List<ExperienceDto>();
            
            if (!string.IsNullOrEmpty(resume.Projects))
                projects = JsonSerializer.Deserialize<List<ProjectDto>>(resume.Projects) ?? new List<ProjectDto>();
        }
        catch (JsonException)
        {
            // Handle parsing errors gracefully
        }

        return new ResumeDto
        {
            Id = resume.Id,
            UserId = resume.UserId,
            OriginalFileName = resume.OriginalFileName,
            Skills = skills,
            Experience = experience,
            Projects = projects,
            UploadedAt = resume.UploadedAt,
            IsProcessed = resume.IsProcessed
        };
    }
}
