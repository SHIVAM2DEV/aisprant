using Aisprant.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<PracticeSession> PracticeSessions => Set<PracticeSession>();
    public DbSet<UserAnswer> UserAnswers => Set<UserAnswer>();
    public DbSet<PerformanceAnalytics> PerformanceAnalytics => Set<PerformanceAnalytics>();
    public DbSet<WeeklyReport> WeeklyReports => Set<WeeklyReport>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AdminAuditLog> AdminAuditLogs => Set<AdminAuditLog>();
    public DbSet<DailyQuiz> DailyQuizzes => Set<DailyQuiz>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.UserId).IsUnique();
            entity.Property(x => x.UserId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.Property(x => x.Role).HasDefaultValue(UserRole.Student).HasSentinel((UserRole)0);
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.Property(x => x.Level).HasDefaultValue(1);
            entity.Property(x => x.DailyGoalQuestions).HasDefaultValue(20);
            entity.HasIndex(x => new { x.Role, x.IsActive });
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.HasIndex(x => x.Name);
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Slug).HasMaxLength(140).IsRequired();
            entity.Property(x => x.ParentTopic).HasMaxLength(120);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.TopicId, x.Difficulty });
            entity.Property(x => x.Text).IsRequired();
            entity.Property(x => x.TextHi).IsRequired();
            entity.Property(x => x.OptionA).HasMaxLength(500).IsRequired();
            entity.Property(x => x.OptionAHi).HasMaxLength(500).IsRequired();
            entity.Property(x => x.OptionB).HasMaxLength(500).IsRequired();
            entity.Property(x => x.OptionBHi).HasMaxLength(500).IsRequired();
            entity.Property(x => x.OptionC).HasMaxLength(500).IsRequired();
            entity.Property(x => x.OptionCHi).HasMaxLength(500).IsRequired();
            entity.Property(x => x.OptionD).HasMaxLength(500).IsRequired();
            entity.Property(x => x.OptionDHi).HasMaxLength(500).IsRequired();
            entity.Property(x => x.Explanation).HasMaxLength(1200).IsRequired();
            entity.Property(x => x.ExplanationHi).HasMaxLength(1200).IsRequired();
            entity.Property(x => x.Tags).HasMaxLength(500);
            entity.HasOne(x => x.Topic).WithMany(x => x.Questions).HasForeignKey(x => x.TopicId);
        });

        modelBuilder.Entity<PracticeSession>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserId, x.StartedAt });
            entity.Property(x => x.AccuracyPercent).HasPrecision(5, 2);
            entity.HasOne(x => x.User).WithMany(x => x.PracticeSessions).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<UserAnswer>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PracticeSessionId, x.QuestionId }).IsUnique();
            entity.HasIndex(x => new { x.QuestionId, x.IsCorrect });
            entity.HasOne(x => x.PracticeSession).WithMany(x => x.Answers).HasForeignKey(x => x.PracticeSessionId);
            entity.HasOne(x => x.Question).WithMany(x => x.UserAnswers).HasForeignKey(x => x.QuestionId);
        });

        modelBuilder.Entity<PerformanceAnalytics>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.PracticeSessionId).IsUnique();
            entity.HasIndex(x => new { x.UserId, x.CreatedAt });
            entity.Property(x => x.AccuracyPercent).HasPrecision(5, 2);
            entity.Property(x => x.AverageSecondsPerQuestion).HasPrecision(8, 2);
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            entity.HasOne(x => x.PracticeSession).WithOne(x => x.Analytics).HasForeignKey<PerformanceAnalytics>(x => x.PracticeSessionId);
        });

        modelBuilder.Entity<WeeklyReport>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserId, x.WeekStartDate }).IsUnique();
            entity.Property(x => x.AccuracyTrendPercent).HasPrecision(5, 2);
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasIndex(x => new { x.UserId, x.RevokedAt, x.ExpiresAt });
            entity.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
            entity.Property(x => x.DeviceName).HasMaxLength(180);
            entity.Property(x => x.IpAddress).HasMaxLength(64);
            entity.HasOne(x => x.User).WithMany(x => x.RefreshTokens).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<AdminAuditLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.AdminUserId, x.CreatedAt });
            entity.HasIndex(x => new { x.Action, x.CreatedAt });
            entity.Property(x => x.EntityName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.EntityId).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Details).HasMaxLength(1200);
            entity.Property(x => x.IpAddress).HasMaxLength(64);
            entity.HasOne(x => x.AdminUser).WithMany().HasForeignKey(x => x.AdminUserId);
        });

        modelBuilder.Entity<DailyQuiz>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.QuizDate).IsUnique();
            entity.HasOne(x => x.Topic).WithMany().HasForeignKey(x => x.TopicId);
        });

        SeedData.Apply(modelBuilder);
    }
}
