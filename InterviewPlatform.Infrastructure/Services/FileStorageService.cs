using InterviewPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace InterviewPlatform.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly IConfiguration _configuration;
    private readonly string _uploadPath;
    private readonly long _maxFileSizeInBytes;
    private readonly string[] _allowedExtensions;

    public FileStorageService(IConfiguration configuration)
    {
        _configuration = configuration;
        _uploadPath = _configuration["FileStorage:UploadPath"] ?? "uploads/resumes";
        _maxFileSizeInBytes = (long.Parse(_configuration["FileStorage:MaxFileSizeInMB"] ?? "10")) * 1024 * 1024;
        var allowedExtensionsSection = _configuration.GetSection("FileStorage:AllowedExtensions");
        _allowedExtensions = allowedExtensionsSection.GetChildren().Select(x => x.Value).ToArray() ?? new[] { ".pdf", ".docx" };
        
        // Ensure upload directory exists
        Directory.CreateDirectory(_uploadPath);
    }

    public async Task<string> SaveFileAsync(IFormFile file, string userId)
    {
        if (!IsValidFileType(file))
        {
            throw new ArgumentException("Invalid file type. Only PDF and DOCX files are allowed.");
        }

        if (file.Length > _maxFileSizeInBytes)
        {
            throw new ArgumentException($"File size exceeds the maximum limit of {_maxFileSizeInBytes / (1024 * 1024)} MB.");
        }

        // Generate unique filename
        var fileExtension = Path.GetExtension(file.FileName);
        var uniqueFileName = $"{userId}_{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(_uploadPath, uniqueFileName);

        // Save file to disk
        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return filePath;
    }

    public async Task DeleteFileAsync(string filePath)
    {
        if (File.Exists(filePath))
        {
            await Task.Run(() => File.Delete(filePath));
        }
    }

    public bool IsValidFileType(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return false;

        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return _allowedExtensions.Contains(fileExtension);
    }
}
