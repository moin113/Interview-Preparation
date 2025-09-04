using InterviewPlatform.Domain.Entities;

namespace InterviewPlatform.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email);
    Task<int> GetMonthlyMockCountAsync(int userId, DateTime month);
    Task IncrementMockCountAsync(int userId);
}
