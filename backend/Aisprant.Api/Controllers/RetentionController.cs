using System.Security.Claims;
using Aisprant.Api.Application.Common;
using Aisprant.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Controllers;

[Authorize(Policy = "StudentOnly")]
[ApiController]
[Route("api/retention")]
public sealed class RetentionController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<RetentionSummaryDto>>> Summary(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await dbContext.Users.AsNoTracking().FirstAsync(x => x.Id == userId, cancellationToken);
        var today = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
        var last14 = DateTimeOffset.UtcNow.AddDays(-14);
        var answers = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(x => x.PracticeSession.UserId == userId && x.PracticeSession.SubmittedAt != null)
            .ToListAsync(cancellationToken);
        var weakTopics = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(x => x.PracticeSession.UserId == userId && x.PracticeSession.SubmittedAt != null && x.SelectedAnswer != null)
            .GroupBy(x => x.Question.Topic.Name)
            .Select(x => new
            {
                Topic = x.Key,
                Total = x.Count(),
                Correct = x.Count(answer => answer.IsCorrect),
                Seconds = x.Sum(answer => answer.TimeSpentSeconds)
            })
            .Where(x => x.Total >= 2)
            .OrderBy(x => x.Correct * 1.0 / x.Total)
            .Take(3)
            .ToListAsync(cancellationToken);
        var heatmap = await dbContext.PracticeSessions
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.StartedAt >= last14 && x.SubmittedAt != null)
            .GroupBy(x => x.StartedAt.Date)
            .Select(x => new HeatmapPointDto(DateOnly.FromDateTime(x.Key), x.Sum(session => session.Answers.Count)))
            .ToListAsync(cancellationToken);
        var wrongQueueCount = await dbContext.UserAnswers
            .AsNoTracking()
            .CountAsync(x => x.PracticeSession.UserId == userId && x.SelectedAnswer != null && !x.IsCorrect, cancellationToken);
        var todaySolved = await dbContext.UserAnswers
            .AsNoTracking()
            .CountAsync(x => x.PracticeSession.UserId == userId && x.PracticeSession.StartedAt >= today && x.SelectedAnswer != null, cancellationToken);

        var totalAnswered = answers.Count(x => x.SelectedAnswer != null);
        var correct = answers.Count(x => x.SelectedAnswer != null && x.IsCorrect);
        var accuracy = totalAnswered == 0 ? 0 : Math.Round(correct * 100m / totalAnswered, 2);
        var mockReadiness = Math.Clamp((int)Math.Round((accuracy * 0.7m) + Math.Min(totalAnswered, 200) / 200m * 30m), 0, 100);
        var badges = new List<string>();
        if (totalAnswered >= 50) badges.Add("50 questions");
        if (accuracy >= 75) badges.Add("Accuracy builder");
        if (heatmap.Count >= 3) badges.Add("Consistent practice");

        return Ok(new ApiResponse<RetentionSummaryDto>(new RetentionSummaryDto(
            user.DailyGoalQuestions,
            todaySolved,
            user.Xp,
            user.Level,
            badges,
            heatmap,
            weakTopics.Select(x => new WeakTopicDto(
                x.Topic,
                x.Total == 0 ? 0 : Math.Round(x.Correct * 100m / x.Total, 2),
                x.Total == 0 ? 0 : Math.Round(x.Seconds / (decimal)x.Total, 2))).ToList(),
            wrongQueueCount,
            weakTopics.FirstOrDefault()?.Topic ?? "Keep practicing mixed topics",
            mockReadiness,
            totalAnswered == 0 ? "Complete one quiz to unlock weekly report insights." : "Review weak topics and retry wrong answers.")));
    }
}

public sealed record RetentionSummaryDto(
    int DailyGoalQuestions,
    int TodaySolved,
    int Xp,
    int Level,
    IReadOnlyList<string> Badges,
    IReadOnlyList<HeatmapPointDto> PracticeHeatmap,
    IReadOnlyList<WeakTopicDto> WeakTopics,
    int RevisionQueueCount,
    string RecommendedTopic,
    int MockReadinessScore,
    string ComebackReminder);

public sealed record HeatmapPointDto(DateOnly Date, int QuestionsSolved);
public sealed record WeakTopicDto(string TopicName, decimal AccuracyPercent, decimal AverageSecondsPerQuestion);
