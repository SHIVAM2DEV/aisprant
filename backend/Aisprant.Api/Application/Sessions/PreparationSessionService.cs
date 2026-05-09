using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Analytics;
using Aisprant.Api.Domain.Entities;
using Aisprant.Api.Infrastructure.Repositories;

namespace Aisprant.Api.Application.Sessions;

public sealed class PreparationSessionService(
    IPreparationSessionRepository sessions,
    ITopicRepository topics,
    IAnalyticsService analytics) : IPreparationSessionService
{
    public async Task<PreparationSessionDto> StartAsync(
        Guid userId,
        StartPreparationSessionRequest request,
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

    public async Task<PreparationSessionDto> GetAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await sessions.GetAsync(userId, sessionId, cancellationToken);
        return session ?? throw new AppException("Session not found.", StatusCodes.Status404NotFound);
    }

    public async Task<PreparationAnswerFeedbackDto> SubmitAnswerAsync(
        Guid userId,
        Guid sessionId,
        SubmitPreparationAnswerRequest request,
        CancellationToken cancellationToken)
    {
        if (request.TimeSpentSeconds < 0)
        {
            throw new AppException("Time spent cannot be negative.");
        }

        return await sessions.SubmitAnswerAsync(userId, sessionId, request, cancellationToken)
            ?? throw new AppException("Question is not part of this session.", StatusCodes.Status404NotFound);
    }

    public async Task<PreparationSessionResultDto> SubmitAsync(
        Guid userId,
        Guid sessionId,
        SubmitPreparationSessionRequest request,
        CancellationToken cancellationToken)
    {
        var totalSeconds = Math.Max(0, request.TotalSeconds);
        var result = await sessions.SubmitAsync(userId, sessionId, totalSeconds, cancellationToken)
            ?? throw new AppException("Session not found.", StatusCodes.Status404NotFound);
        await analytics.GenerateForSessionAsync(userId, sessionId, cancellationToken);
        return result;
    }
}
