using System.Text.Json;
using Aisprant.Api.Application.Analytics;
using Aisprant.Api.Application.WeeklyReports;
using Aisprant.Api.Domain.Entities;
using Aisprant.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Infrastructure.Repositories;

public sealed class WeeklyReportRepository(AppDbContext dbContext) : IWeeklyReportRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<WeeklyReportDto> GenerateAsync(
        Guid userId,
        DateOnly weekStartDate,
        CancellationToken cancellationToken)
    {
        var weekEndDate = weekStartDate.AddDays(6);
        var weekStart = weekStartDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var weekEndExclusive = weekEndDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var previousStart = weekStartDate.AddDays(-7).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var rows = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(answer =>
                answer.PracticeSession.UserId == userId &&
                answer.PracticeSession.SubmittedAt != null &&
                answer.SelectedAnswer != null &&
                answer.PracticeSession.StartedAt >= weekStart &&
                answer.PracticeSession.StartedAt < weekEndExclusive)
            .Select(answer => new
            {
                answer.IsCorrect,
                answer.TimeSpentSeconds,
                TopicName = answer.Question.Topic.Name,
                StartedAt = answer.PracticeSession.StartedAt
            })
            .ToListAsync(cancellationToken);

        var previousRows = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(answer =>
                answer.PracticeSession.UserId == userId &&
                answer.PracticeSession.SubmittedAt != null &&
                answer.SelectedAnswer != null &&
                answer.PracticeSession.StartedAt >= previousStart &&
                answer.PracticeSession.StartedAt < weekStart)
            .Select(answer => new
            {
                answer.IsCorrect,
                TopicName = answer.Question.Topic.Name
            })
            .ToListAsync(cancellationToken);

        var topicProgress = rows
            .GroupBy(row => row.TopicName)
            .Select(group =>
            {
                var total = group.Count();
                var correct = group.Count(row => row.IsCorrect);
                var seconds = group.Sum(row => row.TimeSpentSeconds);
                return new TopicPerformanceDto(
                    group.Key,
                    total,
                    correct,
                    total - correct,
                    total == 0 ? 0 : Math.Round(correct * 100m / total, 2),
                    total == 0 ? 0 : Math.Round(seconds / (decimal)total, 2));
            })
            .OrderBy(topic => topic.AccuracyPercent)
            .ToList();

        var trend = Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var date = weekStartDate.AddDays(offset);
                var dayRows = rows.Where(row => DateOnly.FromDateTime(row.StartedAt.UtcDateTime) == date).ToList();
                var questions = dayRows.Count;
                var correct = dayRows.Count(row => row.IsCorrect);
                return new WeeklyTrendPointDto(
                    date,
                    questions,
                    questions == 0 ? 0 : Math.Round(correct * 100m / questions, 2),
                    dayRows.Sum(row => row.TimeSpentSeconds));
            })
            .ToList();

        var previousTopicAccuracy = previousRows
            .GroupBy(row => row.TopicName)
            .ToDictionary(
                group => group.Key,
                group => group.Count() == 0 ? 0 : Math.Round(group.Count(row => row.IsCorrect) * 100m / group.Count(), 2));

        var movement = topicProgress
            .Where(topic => previousTopicAccuracy.ContainsKey(topic.TopicName))
            .Select(topic =>
            {
                var previous = previousTopicAccuracy[topic.TopicName];
                var delta = topic.AccuracyPercent - previous;
                var label = delta >= 15 ? "Weak to strong" : delta > 0 ? "Improving" : delta < 0 ? "Needs attention" : "Stable";
                return new WeakToStrongMovementDto(topic.TopicName, previous, topic.AccuracyPercent, label);
            })
            .OrderByDescending(item => item.CurrentAccuracyPercent - item.PreviousAccuracyPercent)
            .ToList();

        var totalQuestions = rows.Count;
        var correctCount = rows.Count(row => row.IsCorrect);
        var totalSeconds = rows.Sum(row => row.TimeSpentSeconds);
        var accuracy = totalQuestions == 0 ? 0 : Math.Round(correctCount * 100m / totalQuestions, 2);

        var entity = await dbContext.WeeklyReports
            .FirstOrDefaultAsync(
                report => report.UserId == userId && report.WeekStartDate == weekStartDate,
                cancellationToken);

        if (entity is null)
        {
            entity = new WeeklyReport
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                WeekStartDate = weekStartDate,
                WeekEndDate = weekEndDate,
                CreatedAt = DateTimeOffset.UtcNow
            };
            dbContext.WeeklyReports.Add(entity);
        }

        entity.WeekEndDate = weekEndDate;
        entity.TotalQuestionsSolved = totalQuestions;
        entity.TotalPracticeSeconds = totalSeconds;
        entity.AccuracyTrendPercent = accuracy;
        entity.TopicProgressJson = JsonSerializer.Serialize(topicProgress, JsonOptions);
        entity.WeakToStrongMovementJson = JsonSerializer.Serialize(movement, JsonOptions);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new WeeklyReportDto(
            entity.Id,
            weekStartDate,
            weekEndDate,
            totalQuestions,
            totalSeconds,
            accuracy,
            topicProgress,
            trend,
            movement,
            entity.CreatedAt);
    }
}
