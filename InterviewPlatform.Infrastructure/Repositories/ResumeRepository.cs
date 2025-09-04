using InterviewPlatform.Domain.Entities;
using InterviewPlatform.Domain.Interfaces;
using InterviewPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InterviewPlatform.Infrastructure.Repositories;

public class ResumeRepository : IResumeRepository
{
    private readonly ApplicationDbContext _context;

    public ResumeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Resume?> GetByIdAsync(int id)
    {
        return await _context.Resumes
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Resume?> GetByUserIdAsync(int userId)
    {
        return await _context.Resumes
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.UploadedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Resume>> GetAllByUserIdAsync(int userId)
    {
        return await _context.Resumes
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.UploadedAt)
            .ToListAsync();
    }

    public async Task<Resume> CreateAsync(Resume resume)
    {
        _context.Resumes.Add(resume);
        await _context.SaveChangesAsync();
        return resume;
    }

    public async Task<Resume> UpdateAsync(Resume resume)
    {
        _context.Resumes.Update(resume);
        await _context.SaveChangesAsync();
        return resume;
    }

    public async Task DeleteAsync(int id)
    {
        var resume = await _context.Resumes.FindAsync(id);
        if (resume != null)
        {
            _context.Resumes.Remove(resume);
            await _context.SaveChangesAsync();
        }
    }
}
