namespace Aisprant.Api.Domain.Entities;

public sealed class PerformanceAnalytics
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public Guid PracticeSessionId { get; set; }
    public PracticeSession PracticeSession { get; set; } = null!;
    public decimal AccuracyPercent { get; set; }
    public decimal AverageSecondsPerQuestion { get; set; }
    public string StrongTopicsJson { get; set; } = "[]";
    public string WeakTopicsJson { get; set; } = "[]";
    public string ImprovementTopicsJson { get; set; } = "[]";
    public string MostMistakesArea { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
