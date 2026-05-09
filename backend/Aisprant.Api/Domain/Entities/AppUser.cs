namespace Aisprant.Api.Domain.Entities;

public sealed class AppUser
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Student;
    public int Xp { get; set; }
    public int Level { get; set; } = 1;
    public int DailyGoalQuestions { get; set; } = 20;
    public DateTimeOffset? LastSeenAt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ICollection<PracticeSession> PracticeSessions { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
