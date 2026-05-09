using Aisprant.Api.Application.Questions;
using Aisprant.Api.Application.Sessions;
using Aisprant.Api.Domain.Entities;
using Aisprant.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Infrastructure.Repositories;

public sealed class PreparationSessionRepository(AppDbContext dbContext) : IPreparationSessionRepository
{
    public async Task<PreparationSessionDto> StartAsync(
        Guid userId,
        Guid topicId,
        int count,
        CancellationToken cancellationToken)
    {
        var questions = await dbContext.Questions
            .AsNoTracking()
            .Where(question => question.TopicId == topicId)
            .OrderBy(_ => EF.Functions.Random())
            .Take(count)
            .Select(question => question.Id)
            .ToListAsync(cancellationToken);

        var session = new PracticeSession
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Mode = PracticeMode.Preparation,
            StartedAt = DateTimeOffset.UtcNow,
            RequestedQuestionCount = count,
            Answers = questions.Select(questionId => new UserAnswer
            {
                Id = Guid.NewGuid(),
                QuestionId = questionId,
                CreatedAt = DateTimeOffset.UtcNow
            }).ToList()
        };

        dbContext.PracticeSessions.Add(session);
        await dbContext.SaveChangesAsync(cancellationToken);

        return (await GetAsync(userId, session.Id, cancellationToken))!;
    }

    public async Task<PreparationSessionDto?> GetAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var rows = await dbContext.UserAnswers
            .AsNoTracking()
            .Include(answer => answer.PracticeSession)
            .Include(answer => answer.Question)
            .ThenInclude(question => question.Topic)
            .Where(answer =>
                answer.PracticeSessionId == sessionId &&
                answer.PracticeSession.UserId == userId &&
                answer.PracticeSession.Mode == PracticeMode.Preparation)
            .OrderBy(answer => answer.CreatedAt)
            .Select(answer => new SessionQuestionRow(
                answer.PracticeSession.Id,
                answer.PracticeSession.RequestedQuestionCount,
                answer.PracticeSession.StartedAt,
                answer.PracticeSession.SubmittedAt,
                answer.PracticeSession.TotalSeconds,
                answer.Question.TopicId,
                answer.Question.Topic.Name,
                answer.Id,
                answer.QuestionId,
                answer.Question.Text,
                answer.Question.OptionA,
                answer.Question.OptionB,
                answer.Question.OptionC,
                answer.Question.OptionD,
                answer.Question.Difficulty,
                answer.SelectedAnswer,
                answer.SelectedAnswer == null ? null : answer.IsCorrect,
                answer.TimeSpentSeconds))
            .ToListAsync(cancellationToken);

        return rows.Count == 0 ? null : MapSession(rows);
    }

    public async Task<PreparationAnswerFeedbackDto?> SubmitAnswerAsync(
        Guid userId,
        Guid sessionId,
        SubmitPreparationAnswerRequest request,
        CancellationToken cancellationToken)
    {
        var answer = await dbContext.UserAnswers
            .Include(item => item.PracticeSession)
            .Include(item => item.Question)
            .FirstOrDefaultAsync(item =>
                item.PracticeSessionId == sessionId &&
                item.QuestionId == request.QuestionId &&
                item.PracticeSession.UserId == userId &&
                item.PracticeSession.Mode == PracticeMode.Preparation,
                cancellationToken);

        if (answer is null)
        {
            return null;
        }

        if (answer.PracticeSession.SubmittedAt is not null)
        {
            return null;
        }

        var isCorrect = answer.Question.CorrectAnswer == request.SelectedAnswer;
        answer.SelectedAnswer = request.SelectedAnswer;
        answer.IsCorrect = isCorrect;
        answer.TimeSpentSeconds = request.TimeSpentSeconds;

        await dbContext.SaveChangesAsync(cancellationToken);

        var stats = await GetStatsAsync(sessionId, cancellationToken);
        return new PreparationAnswerFeedbackDto(
            request.QuestionId,
            request.SelectedAnswer,
            answer.Question.CorrectAnswer,
            isCorrect,
            answer.Question.Explanation,
            stats.CorrectCount,
            stats.AnsweredCount);
    }

    public async Task<PreparationSessionResultDto?> SubmitAsync(
        Guid userId,
        Guid sessionId,
        int totalSeconds,
        CancellationToken cancellationToken)
    {
        var session = await dbContext.PracticeSessions
            .FirstOrDefaultAsync(item =>
                item.Id == sessionId &&
                item.UserId == userId &&
                item.Mode == PracticeMode.Preparation,
                cancellationToken);

        if (session is null)
        {
            return null;
        }

        var stats = await GetStatsAsync(sessionId, cancellationToken);
        var accuracy = stats.AnsweredCount == 0
            ? 0
            : Math.Round(stats.CorrectCount * 100m / stats.AnsweredCount, 2);

        session.SubmittedAt = DateTimeOffset.UtcNow;
        session.Score = stats.CorrectCount;
        session.AccuracyPercent = accuracy;
        session.TotalSeconds = totalSeconds;
        await UpdateUserProgressAsync(userId, stats.AnsweredCount, stats.CorrectCount, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new PreparationSessionResultDto(
            session.Id,
            stats.TotalQuestions,
            stats.AnsweredCount,
            stats.CorrectCount,
            stats.AnsweredCount - stats.CorrectCount,
            accuracy,
            totalSeconds,
            stats.AnsweredCount == 0 ? 0 : Math.Round(totalSeconds / (decimal)stats.AnsweredCount, 2));
    }

    private static PreparationSessionDto MapSession(IReadOnlyList<SessionQuestionRow> rows)
    {
        var first = rows[0];
        var questions = rows
            .Select(row => new PreparationQuestionDto(
                row.AnswerId,
                row.QuestionId,
                row.Text,
                [
                    new QuestionOptionDto("A", row.OptionA),
                    new QuestionOptionDto("B", row.OptionB),
                    new QuestionOptionDto("C", row.OptionC),
                    new QuestionOptionDto("D", row.OptionD)
                ],
                row.Difficulty,
                row.SelectedAnswer,
                row.IsCorrect,
                row.TimeSpentSeconds))
            .ToList();

        return new PreparationSessionDto(
            first.SessionId,
            first.TopicId,
            first.TopicName,
            first.RequestedQuestionCount,
            questions.Count(question => question.SelectedAnswer is not null),
            questions.Count(question => question.IsCorrect == true),
            first.TotalSeconds,
            first.StartedAt,
            first.SubmittedAt,
            questions);
    }

    private async Task<SessionStats> GetStatsAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var answers = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(answer => answer.PracticeSessionId == sessionId)
            .Select(answer => new { answer.SelectedAnswer, answer.IsCorrect })
            .ToListAsync(cancellationToken);

        return new SessionStats(
            answers.Count,
            answers.Count(answer => answer.SelectedAnswer != null),
            answers.Count(answer => answer.SelectedAnswer != null && answer.IsCorrect));
    }

    private async Task UpdateUserProgressAsync(Guid userId, int answeredCount, int correctCount, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.FirstAsync(x => x.Id == userId, cancellationToken);
        user.Xp += answeredCount + (correctCount * 2);
        user.Level = Math.Max(1, (user.Xp / 100) + 1);
        user.LastSeenAt = DateTimeOffset.UtcNow;
        user.UpdatedAt = DateTimeOffset.UtcNow;
    }

    private sealed record SessionStats(int TotalQuestions, int AnsweredCount, int CorrectCount);

    private sealed record SessionQuestionRow(
        Guid SessionId,
        int RequestedQuestionCount,
        DateTimeOffset StartedAt,
        DateTimeOffset? SubmittedAt,
        int TotalSeconds,
        Guid TopicId,
        string TopicName,
        Guid AnswerId,
        Guid QuestionId,
        string Text,
        string OptionA,
        string OptionB,
        string OptionC,
        string OptionD,
        Difficulty Difficulty,
        AnswerOption? SelectedAnswer,
        bool? IsCorrect,
        int TimeSpentSeconds);
}
