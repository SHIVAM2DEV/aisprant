using Aisprant.Api.Application.Analytics;

namespace Aisprant.Api.Application.WeeklyReports;

public sealed record WeeklyTrendPointDto(
    DateOnly Date,
    int QuestionsSolved,
    decimal AccuracyPercent,
    int PracticeSeconds);

public sealed record WeakToStrongMovementDto(
    string TopicName,
    decimal PreviousAccuracyPercent,
    decimal CurrentAccuracyPercent,
    string Movement);

public sealed record WeeklyReportDto(
    Guid Id,
    DateOnly WeekStartDate,
    DateOnly WeekEndDate,
    int TotalQuestionsSolved,
    int TotalPracticeSeconds,
    decimal AccuracyTrendPercent,
    IReadOnlyList<TopicPerformanceDto> TopicProgress,
    IReadOnlyList<WeeklyTrendPointDto> ImprovementGraph,
    IReadOnlyList<WeakToStrongMovementDto> WeakToStrongMovement,
    DateTimeOffset CreatedAt);
