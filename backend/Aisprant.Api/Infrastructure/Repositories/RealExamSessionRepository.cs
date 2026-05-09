using Aisprant.Api.Application.Questions;
using Aisprant.Api.Application.Sessions;
using Aisprant.Api.Domain.Entities;
using Aisprant.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Infrastructure.Repositories;

public sealed class RealExamSessionRepository(AppDbContext dbContext) : IRealExamSessionRepository
{
    public async Task<RealExamSessionDto> StartAsync(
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
            Mode = PracticeMode.RealExam,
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

    public async Task<RealExamSessionDto?> GetAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var rows = await QueryRows(userId, sessionId)
            .OrderBy(answer => answer.CreatedAt)
            .Select(answer => new ExamQuestionRow(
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
                answer.IsMarkedForReview,
                answer.TimeSpentSeconds))
            .ToListAsync(cancellationToken);

        return rows.Count == 0 ? null : MapSession(rows);
    }

    public async Task<RealExamSessionDto?> SaveAnswerAsync(
        Guid userId,
        Guid sessionId,
        SaveRealExamAnswerRequest request,
        CancellationToken cancellationToken)
    {
        var answer = await QueryMutableAnswer(userId, sessionId, request.QuestionId, cancellationToken);
        if (answer is null || answer.PracticeSession.SubmittedAt is not null)
        {
            return null;
        }

        answer.SelectedAnswer = request.SelectedAnswer;
        answer.TimeSpentSeconds += request.TimeSpentSeconds;
        await dbContext.SaveChangesAsync(cancellationToken);

        return await GetAsync(userId, sessionId, cancellationToken);
    }

    public async Task<RealExamSessionDto?> MarkForReviewAsync(
        Guid userId,
        Guid sessionId,
        MarkRealExamQuestionRequest request,
        CancellationToken cancellationToken)
    {
        var answer = await QueryMutableAnswer(userId, sessionId, request.QuestionId, cancellationToken);
        if (answer is null || answer.PracticeSession.SubmittedAt is not null)
        {
            return null;
        }

        answer.IsMarkedForReview = request.IsMarkedForReview;
        await dbContext.SaveChangesAsync(cancellationToken);

        return await GetAsync(userId, sessionId, cancellationToken);
    }

    public async Task<RealExamSessionResultDto?> SubmitAsync(
        Guid userId,
        Guid sessionId,
        int totalSeconds,
        CancellationToken cancellationToken)
    {
        var session = await dbContext.PracticeSessions
            .FirstOrDefaultAsync(item =>
                item.Id == sessionId &&
                item.UserId == userId &&
                item.Mode == PracticeMode.RealExam,
                cancellationToken);

        if (session is null)
        {
            return null;
        }

        var answers = await dbContext.UserAnswers
            .Include(answer => answer.Question)
            .Where(answer => answer.PracticeSessionId == sessionId)
            .ToListAsync(cancellationToken);

        foreach (var answer in answers.Where(answer => answer.SelectedAnswer is not null))
        {
            answer.IsCorrect = answer.SelectedAnswer == answer.Question.CorrectAnswer;
        }

        var totalQuestions = answers.Count;
        var answeredCount = answers.Count(answer => answer.SelectedAnswer is not null);
        var correctCount = answers.Count(answer => answer.SelectedAnswer is not null && answer.IsCorrect);
        var wrongCount = answeredCount - correctCount;
        var skippedCount = totalQuestions - answeredCount;
        var markedCount = answers.Count(answer => answer.IsMarkedForReview);
        var accuracy = answeredCount == 0 ? 0 : Math.Round(correctCount * 100m / answeredCount, 2);

        session.SubmittedAt = DateTimeOffset.UtcNow;
        session.Score = correctCount;
        session.AccuracyPercent = accuracy;
        session.TotalSeconds = totalSeconds;
        var user = await dbContext.Users.FirstAsync(x => x.Id == userId, cancellationToken);
        user.Xp += answeredCount + (correctCount * 2);
        user.Level = Math.Max(1, (user.Xp / 100) + 1);
        user.LastSeenAt = DateTimeOffset.UtcNow;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        return new RealExamSessionResultDto(
            session.Id,
            totalQuestions,
            answeredCount,
            skippedCount,
            correctCount,
            wrongCount,
            markedCount,
            correctCount,
            accuracy,
            totalSeconds,
            answeredCount == 0 ? 0 : Math.Round(totalSeconds / (decimal)answeredCount, 2));
    }

    private IQueryable<UserAnswer> QueryRows(Guid userId, Guid sessionId) =>
        dbContext.UserAnswers
            .AsNoTracking()
            .Include(answer => answer.PracticeSession)
            .Include(answer => answer.Question)
            .ThenInclude(question => question.Topic)
            .Where(answer =>
                answer.PracticeSessionId == sessionId &&
                answer.PracticeSession.UserId == userId &&
                answer.PracticeSession.Mode == PracticeMode.RealExam);

    private Task<UserAnswer?> QueryMutableAnswer(
        Guid userId,
        Guid sessionId,
        Guid questionId,
        CancellationToken cancellationToken) =>
        dbContext.UserAnswers
            .Include(answer => answer.PracticeSession)
            .FirstOrDefaultAsync(answer =>
                answer.PracticeSessionId == sessionId &&
                answer.QuestionId == questionId &&
                answer.PracticeSession.UserId == userId &&
                answer.PracticeSession.Mode == PracticeMode.RealExam,
                cancellationToken);

    private static RealExamSessionDto MapSession(IReadOnlyList<ExamQuestionRow> rows)
    {
        var first = rows[0];
        var questions = rows
            .Select(row => new RealExamQuestionDto(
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
                row.IsMarkedForReview,
                row.TimeSpentSeconds))
            .ToList();

        return new RealExamSessionDto(
            first.SessionId,
            first.TopicId,
            first.TopicName,
            first.RequestedQuestionCount,
            questions.Count(question => question.SelectedAnswer is not null),
            questions.Count(question => question.IsMarkedForReview),
            first.TotalSeconds,
            first.StartedAt,
            first.SubmittedAt,
            questions);
    }

    private sealed record ExamQuestionRow(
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
        bool IsMarkedForReview,
        int TimeSpentSeconds);
}
