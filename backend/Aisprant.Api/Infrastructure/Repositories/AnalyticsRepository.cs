using System.Text.Json;
using Aisprant.Api.Application.Analytics;
using Aisprant.Api.Domain.Entities;
using Aisprant.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Infrastructure.Repositories;

public sealed class AnalyticsRepository(AppDbContext dbContext) : IAnalyticsRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<SessionAnalyticsDto?> GenerateForSessionAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var session = await dbContext.PracticeSessions
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.Id == sessionId &&
                item.UserId == userId &&
                item.SubmittedAt != null,
                cancellationToken);

        if (session is null)
        {
            return null;
        }

        var topics = await BuildTopicPerformanceAsync(userId, sessionId, sessionOnly: true, cancellationToken);
        var answeredCount = topics.Sum(topic => topic.TotalQuestions);
        var correctCount = topics.Sum(topic => topic.CorrectCount);
        var totalSeconds = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(answer => answer.PracticeSessionId == sessionId && answer.SelectedAnswer != null)
            .SumAsync(answer => answer.TimeSpentSeconds, cancellationToken);

        var strong = topics.Where(topic => topic.AccuracyPercent >= 75).OrderByDescending(topic => topic.AccuracyPercent).ToList();
        var weak = topics.Where(topic => topic.AccuracyPercent < 60).OrderBy(topic => topic.AccuracyPercent).ToList();
        var improvement = topics
            .Where(topic => topic.AccuracyPercent >= 60 && topic.AccuracyPercent < 75)
            .OrderBy(topic => topic.AccuracyPercent)
            .ToList();
        var mostMistakesArea = topics
            .OrderByDescending(topic => topic.WrongCount)
            .ThenBy(topic => topic.AccuracyPercent)
            .FirstOrDefault(topic => topic.WrongCount > 0)
            ?.TopicName ?? "No mistakes yet";

        var entity = await dbContext.PerformanceAnalytics
            .FirstOrDefaultAsync(item => item.PracticeSessionId == sessionId, cancellationToken);

        if (entity is null)
        {
            entity = new PerformanceAnalytics
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                PracticeSessionId = sessionId,
                CreatedAt = DateTimeOffset.UtcNow
            };
            dbContext.PerformanceAnalytics.Add(entity);
        }

        entity.AccuracyPercent = answeredCount == 0 ? 0 : Math.Round(correctCount * 100m / answeredCount, 2);
        entity.AverageSecondsPerQuestion = answeredCount == 0 ? 0 : Math.Round(totalSeconds / (decimal)answeredCount, 2);
        entity.StrongTopicsJson = JsonSerializer.Serialize(strong, JsonOptions);
        entity.WeakTopicsJson = JsonSerializer.Serialize(weak, JsonOptions);
        entity.ImprovementTopicsJson = JsonSerializer.Serialize(improvement, JsonOptions);
        entity.MostMistakesArea = mostMistakesArea;

        await dbContext.SaveChangesAsync(cancellationToken);

        return new SessionAnalyticsDto(
            sessionId,
            session.Mode,
            entity.AccuracyPercent,
            entity.AverageSecondsPerQuestion,
            strong,
            weak,
            improvement,
            entity.MostMistakesArea,
            entity.CreatedAt);
    }

    public async Task<SessionAnalyticsDto?> GetSessionAnalyticsAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var row = await dbContext.PerformanceAnalytics
            .AsNoTracking()
            .Include(item => item.PracticeSession)
            .FirstOrDefaultAsync(item =>
                item.UserId == userId &&
                item.PracticeSessionId == sessionId,
                cancellationToken);

        if (row is null)
        {
            return null;
        }

        return new SessionAnalyticsDto(
            row.PracticeSessionId,
            row.PracticeSession.Mode,
            row.AccuracyPercent,
            row.AverageSecondsPerQuestion,
            DeserializeTopics(row.StrongTopicsJson),
            DeserializeTopics(row.WeakTopicsJson),
            DeserializeTopics(row.ImprovementTopicsJson),
            row.MostMistakesArea,
            row.CreatedAt);
    }

    public async Task<DashboardAnalyticsDto> GetDashboardAsync(Guid userId, CancellationToken cancellationToken)
    {
        var topics = await BuildTopicPerformanceAsync(userId, sessionId: null, sessionOnly: false, cancellationToken);
        var totalQuestions = topics.Sum(topic => topic.TotalQuestions);
        var correctCount = topics.Sum(topic => topic.CorrectCount);
        var totalSeconds = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(answer =>
                answer.PracticeSession.UserId == userId &&
                answer.PracticeSession.SubmittedAt != null &&
                answer.SelectedAnswer != null)
            .SumAsync(answer => answer.TimeSpentSeconds, cancellationToken);

        var recent = await dbContext.PracticeSessions
            .AsNoTracking()
            .Where(session => session.UserId == userId && session.SubmittedAt != null)
            .OrderByDescending(session => session.StartedAt)
            .Take(5)
            .Select(session => new RecentSessionDto(
                session.Id,
                session.Answers.Select(answer => answer.Question.Topic.Name).FirstOrDefault() ?? "Practice",
                session.Mode,
                session.Score,
                session.Answers.Count,
                session.AccuracyPercent,
                session.TotalSeconds,
                session.StartedAt))
            .ToListAsync(cancellationToken);

        var strong = topics.Where(topic => topic.AccuracyPercent >= 75).OrderByDescending(topic => topic.AccuracyPercent).Take(5).ToList();
        var weak = topics.Where(topic => topic.AccuracyPercent < 60).OrderBy(topic => topic.AccuracyPercent).Take(5).ToList();
        var mostMistakesArea = topics
            .OrderByDescending(topic => topic.WrongCount)
            .ThenBy(topic => topic.AccuracyPercent)
            .FirstOrDefault(topic => topic.WrongCount > 0)
            ?.TopicName ?? "No mistakes yet";

        return new DashboardAnalyticsDto(
            totalQuestions,
            totalQuestions == 0 ? 0 : Math.Round(correctCount * 100m / totalQuestions, 2),
            await CalculateStreakAsync(userId, cancellationToken),
            weak,
            strong,
            recent,
            mostMistakesArea,
            totalQuestions == 0 ? 0 : Math.Round(totalSeconds / (decimal)totalQuestions, 2),
            BuildWeeklyGrowthSummary(recent));
    }

    private async Task<List<TopicPerformanceDto>> BuildTopicPerformanceAsync(
        Guid userId,
        Guid? sessionId,
        bool sessionOnly,
        CancellationToken cancellationToken)
    {
        var rows = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(answer =>
                answer.PracticeSession.UserId == userId &&
                answer.PracticeSession.SubmittedAt != null &&
                answer.SelectedAnswer != null &&
                (!sessionOnly || answer.PracticeSessionId == sessionId))
            .GroupBy(answer => answer.Question.Topic.Name)
            .Select(group => new
            {
                TopicName = group.Key,
                TotalQuestions = group.Count(),
                CorrectCount = group.Count(answer => answer.IsCorrect),
                TotalSeconds = group.Sum(answer => answer.TimeSpentSeconds)
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(row =>
            {
                var wrongCount = row.TotalQuestions - row.CorrectCount;
                return new TopicPerformanceDto(
                    row.TopicName,
                    row.TotalQuestions,
                    row.CorrectCount,
                    wrongCount,
                    row.TotalQuestions == 0 ? 0 : Math.Round(row.CorrectCount * 100m / row.TotalQuestions, 2),
                    row.TotalQuestions == 0 ? 0 : Math.Round(row.TotalSeconds / (decimal)row.TotalQuestions, 2));
            })
            .ToList();
    }

    private async Task<int> CalculateStreakAsync(Guid userId, CancellationToken cancellationToken)
    {
        var dates = await dbContext.PracticeSessions
            .AsNoTracking()
            .Where(session => session.UserId == userId && session.SubmittedAt != null)
            .Select(session => session.StartedAt.Date)
            .Distinct()
            .OrderByDescending(date => date)
            .ToListAsync(cancellationToken);

        var streak = 0;
        var cursor = DateTimeOffset.UtcNow.Date;
        foreach (var date in dates)
        {
            if (date == cursor)
            {
                streak++;
                cursor = cursor.AddDays(-1);
            }
            else if (streak == 0 && date == cursor.AddDays(-1))
            {
                streak++;
                cursor = cursor.AddDays(-2);
            }
            else
            {
                break;
            }
        }

        return streak;
    }

    private static string BuildWeeklyGrowthSummary(IReadOnlyList<RecentSessionDto> recent)
    {
        if (recent.Count == 0)
        {
            return "Complete a session to start tracking weekly growth.";
        }

        var average = Math.Round(recent.Average(session => session.AccuracyPercent), 2);
        return $"Recent average accuracy is {average}%.";
    }

    private static IReadOnlyList<TopicPerformanceDto> DeserializeTopics(string json) =>
        JsonSerializer.Deserialize<List<TopicPerformanceDto>>(json, JsonOptions) ?? [];
}
