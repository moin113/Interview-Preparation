using InterviewPlatform.Domain.Entities;

namespace InterviewPlatform.Domain.Interfaces;

public interface IResumeRepository
{
    Task<Resume?> GetByIdAsync(int id);
    Task<Resume?> GetByUserIdAsync(int userId);
    Task<IEnumerable<Resume>> GetAllByUserIdAsync(int userId);
    Task<Resume> CreateAsync(Resume resume);
    Task<Resume> UpdateAsync(Resume resume);
    Task DeleteAsync(int id);
}
