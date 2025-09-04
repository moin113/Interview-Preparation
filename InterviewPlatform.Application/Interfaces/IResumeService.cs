using InterviewPlatform.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace InterviewPlatform.Application.Interfaces;

public interface IResumeService
{
    Task<ResumeDto> UploadResumeAsync(int userId, IFormFile file);
    Task<ResumeDto?> GetUserResumeAsync(int userId);
    Task<IEnumerable<ResumeDto>> GetUserResumesAsync(int userId);
    Task<ParsedResumeDataDto> ParseResumeAsync(string filePath);
    Task DeleteResumeAsync(int resumeId, int userId);
}

public interface IFileParsingService
{
    Task<string> ExtractTextFromPdfAsync(string filePath);
    Task<string> ExtractTextFromDocxAsync(string filePath);
    ParsedResumeDataDto ParseResumeText(string text);
}

public interface IFileStorageService
{
    Task<string> SaveFileAsync(IFormFile file, string userId);
    Task DeleteFileAsync(string filePath);
    bool IsValidFileType(IFormFile file);
}
