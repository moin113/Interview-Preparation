using InterviewPlatform.Application.Interfaces;
using InterviewPlatform.Domain.Entities;
using InterviewPlatform.Domain.Interfaces;

namespace InterviewPlatform.Infrastructure.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly IUserRepository _userRepository;
    private readonly IInterviewSessionRepository _interviewSessionRepository;
    private const int FREE_MONTHLY_LIMIT = 10;

    public SubscriptionService(IUserRepository userRepository, IInterviewSessionRepository interviewSessionRepository)
    {
        _userRepository = userRepository;
        _interviewSessionRepository = interviewSessionRepository;
    }

    public async Task<bool> CanUserTakeMockInterviewAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return false;

        // Pro users have unlimited access
        if (user.SubscriptionLevel == SubscriptionLevel.Pro)
            return true;

        // Check monthly limit for free users
        var currentMonth = DateTime.UtcNow;
        var monthlyCount = await _interviewSessionRepository.GetMonthlySessionCountAsync(userId, currentMonth);
        
        return monthlyCount < FREE_MONTHLY_LIMIT;
    }

    public async Task<int> GetRemainingMockCountAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return 0;

        // Pro users have unlimited access
        if (user.SubscriptionLevel == SubscriptionLevel.Pro)
            return int.MaxValue;

        // Calculate remaining for free users
        var currentMonth = DateTime.UtcNow;
        var monthlyCount = await _interviewSessionRepository.GetMonthlySessionCountAsync(userId, currentMonth);
        
        return Math.Max(0, FREE_MONTHLY_LIMIT - monthlyCount);
    }

    public async Task IncrementMockUsageAsync(int userId)
    {
        await _userRepository.IncrementMockCountAsync(userId);
    }

    public async Task<bool> IsUserSubscriptionValidAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        return user != null;
    }
}
