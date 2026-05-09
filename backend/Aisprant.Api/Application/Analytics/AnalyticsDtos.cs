using Aisprant.Api.Domain.Entities;

namespace Aisprant.Api.Application.Analytics;

public sealed record TopicPerformanceDto(
    string TopicName,
    int TotalQuestions,
    int CorrectCount,
    int WrongCount,
    decimal AccuracyPercent,
    decimal AverageSecondsPerQuestion);

public sealed record SessionAnalyticsDto(
    Guid SessionId,
    PracticeMode Mode,
    decimal AccuracyPercent,
    decimal AverageSecondsPerQuestion,
    IReadOnlyList<TopicPerformanceDto> StrongTopics,
    IReadOnlyList<TopicPerformanceDto> WeakTopics,
    IReadOnlyList<TopicPerformanceDto> TopicsNeedingImprovement,
    string MostMistakesArea,
    DateTimeOffset CreatedAt);

public sealed record RecentSessionDto(
    Guid SessionId,
    string TopicName,
    PracticeMode Mode,
    int Score,
    int TotalQuestions,
    decimal AccuracyPercent,
    int TotalSeconds,
    DateTimeOffset StartedAt);

public sealed record DashboardAnalyticsDto(
    int TotalQuestionsSolved,
    decimal AccuracyPercent,
    int PracticeStreakDays,
    IReadOnlyList<TopicPerformanceDto> WeakTopics,
    IReadOnlyList<TopicPerformanceDto> StrongTopics,
    IReadOnlyList<RecentSessionDto> RecentSessions,
    string MostMistakesArea,
    decimal AverageSecondsPerQuestion,
    string WeeklyGrowthSummary);
