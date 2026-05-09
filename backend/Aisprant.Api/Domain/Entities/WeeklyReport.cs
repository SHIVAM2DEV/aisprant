namespace Aisprant.Api.Domain.Entities;

public sealed class WeeklyReport
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public DateOnly WeekStartDate { get; set; }
    public DateOnly WeekEndDate { get; set; }
    public int TotalQuestionsSolved { get; set; }
    public int TotalPracticeSeconds { get; set; }
    public decimal AccuracyTrendPercent { get; set; }
    public string TopicProgressJson { get; set; } = "{}";
    public string WeakToStrongMovementJson { get; set; } = "[]";
    public DateTimeOffset CreatedAt { get; set; }
}
