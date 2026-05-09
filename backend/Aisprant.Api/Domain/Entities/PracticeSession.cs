namespace Aisprant.Api.Domain.Entities;

public sealed class PracticeSession
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public PracticeMode Mode { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public int RequestedQuestionCount { get; set; }
    public int Score { get; set; }
    public decimal AccuracyPercent { get; set; }
    public int TotalSeconds { get; set; }
    public ICollection<UserAnswer> Answers { get; set; } = [];
    public PerformanceAnalytics? Analytics { get; set; }
}
