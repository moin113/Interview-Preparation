using InterviewPlatform.Domain.Entities;
using InterviewPlatform.Domain.Interfaces;
using InterviewPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InterviewPlatform.Infrastructure.Repositories;

public class InterviewSessionRepository : IInterviewSessionRepository
{
    private readonly ApplicationDbContext _context;

    public InterviewSessionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<InterviewSession?> GetByIdAsync(int id)
    {
        return await _context.InterviewSessions
            .Include(s => s.User)
            .Include(s => s.Resume)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<InterviewSession>> GetByUserIdAsync(int userId)
    {
        return await _context.InterviewSessions
            .Where(s => s.UserId == userId)
            .Include(s => s.Resume)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<InterviewSession> CreateAsync(InterviewSession session)
    {
        _context.InterviewSessions.Add(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task<InterviewSession> UpdateAsync(InterviewSession session)
    {
        _context.InterviewSessions.Update(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task DeleteAsync(int id)
    {
        var session = await _context.InterviewSessions.FindAsync(id);
        if (session != null)
        {
            _context.InterviewSessions.Remove(session);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetMonthlySessionCountAsync(int userId, DateTime month)
    {
        var startOfMonth = new DateTime(month.Year, month.Month, 1);
        var endOfMonth = startOfMonth.AddMonths(1);

        return await _context.InterviewSessions
            .CountAsync(s => s.UserId == userId && 
                           s.CreatedAt >= startOfMonth && 
                           s.CreatedAt < endOfMonth);
    }
}
