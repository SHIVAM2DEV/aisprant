using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Analytics;
using Aisprant.Api.Infrastructure.Repositories;

namespace Aisprant.Api.Application.Sessions;

public sealed class RealExamSessionService(
    IRealExamSessionRepository sessions,
    ITopicRepository topics,
    IAnalyticsService analytics) : IRealExamSessionService
{
    public async Task<RealExamSessionDto> StartAsync(
        Guid userId,
        StartRealExamSessionRequest request,
        CancellationToken cancellationToken)
    {
        if (!await topics.ExistsAsync(request.TopicId, cancellationToken))
        {
            throw new AppException("Topic not found.", StatusCodes.Status404NotFound);
        }

        var count = Math.Clamp(request.Count, 1, 100);
        var session = await sessions.StartAsync(userId, request.TopicId, count, cancellationToken);
        if (session.Questions.Count == 0)
        {
            throw new AppException("No questions are available for this topic.", StatusCodes.Status404NotFound);
        }

        return session;
    }

    public async Task<RealExamSessionDto> GetAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await sessions.GetAsync(userId, sessionId, cancellationToken);
        return session ?? throw new AppException("Exam session not found.", StatusCodes.Status404NotFound);
    }

    public async Task<RealExamSessionDto> SaveAnswerAsync(
        Guid userId,
        Guid sessionId,
        SaveRealExamAnswerRequest request,
        CancellationToken cancellationToken)
    {
        if (request.TimeSpentSeconds < 0)
        {
            throw new AppException("Time spent cannot be negative.");
        }

        return await sessions.SaveAnswerAsync(userId, sessionId, request, cancellationToken)
            ?? throw new AppException("Question is not part of this exam.", StatusCodes.Status404NotFound);
    }

    public async Task<RealExamSessionDto> MarkForReviewAsync(
        Guid userId,
        Guid sessionId,
        MarkRealExamQuestionRequest request,
        CancellationToken cancellationToken)
    {
        return await sessions.MarkForReviewAsync(userId, sessionId, request, cancellationToken)
            ?? throw new AppException("Question is not part of this exam.", StatusCodes.Status404NotFound);
    }

    public async Task<RealExamSessionResultDto> SubmitAsync(
        Guid userId,
        Guid sessionId,
        SubmitPreparationSessionRequest request,
        CancellationToken cancellationToken)
    {
        var totalSeconds = Math.Max(0, request.TotalSeconds);
        var result = await sessions.SubmitAsync(userId, sessionId, totalSeconds, cancellationToken)
            ?? throw new AppException("Exam session not found.", StatusCodes.Status404NotFound);
        await analytics.GenerateForSessionAsync(userId, sessionId, cancellationToken);
        return result;
    }
}
