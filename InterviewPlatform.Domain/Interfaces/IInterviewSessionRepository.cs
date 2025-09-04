using InterviewPlatform.Domain.Entities;

namespace InterviewPlatform.Domain.Interfaces;

public interface IInterviewSessionRepository
{
    Task<InterviewSession?> GetByIdAsync(int id);
    Task<IEnumerable<InterviewSession>> GetByUserIdAsync(int userId);
    Task<InterviewSession> CreateAsync(InterviewSession session);
    Task<InterviewSession> UpdateAsync(InterviewSession session);
    Task DeleteAsync(int id);
    Task<int> GetMonthlySessionCountAsync(int userId, DateTime month);
}
