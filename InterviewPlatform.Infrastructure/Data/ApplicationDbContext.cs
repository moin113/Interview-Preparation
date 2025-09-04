using InterviewPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InterviewPlatform.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Resume> Resumes { get; set; }
    public DbSet<InterviewSession> InterviewSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User entity configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.SubscriptionLevel).HasConversion<int>();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
        });

        // Resume entity configuration
        modelBuilder.Entity<Resume>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.OriginalFileName).HasMaxLength(255);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("datetime('now')");
            
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Resumes)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // InterviewSession entity configuration
        modelBuilder.Entity<InterviewSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.OverallScore).HasColumnType("decimal(5,2)");
            
            entity.HasOne(e => e.User)
                  .WithMany(u => u.InterviewSessions)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.NoAction);
                  
            entity.HasOne(e => e.Resume)
                  .WithMany()
                  .HasForeignKey(e => e.ResumeId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
