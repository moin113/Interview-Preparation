namespace InterviewPlatform.Application.Interfaces;

public interface ISubscriptionService
{
    Task<bool> CanUserTakeMockInterviewAsync(int userId);
    Task<int> GetRemainingMockCountAsync(int userId);
    Task IncrementMockUsageAsync(int userId);
    Task<bool> IsUserSubscriptionValidAsync(int userId);
}
