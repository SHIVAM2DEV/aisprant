using Aisprant.Api.Application.Sessions;

namespace Aisprant.Api.Infrastructure.Repositories;

public interface IPreparationSessionRepository
{
    Task<PreparationSessionDto> StartAsync(
        Guid userId,
        Guid topicId,
        int count,
        CancellationToken cancellationToken);

    Task<PreparationSessionDto?> GetAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);

    Task<PreparationAnswerFeedbackDto?> SubmitAnswerAsync(
        Guid userId,
        Guid sessionId,
        SubmitPreparationAnswerRequest request,
        CancellationToken cancellationToken);

    Task<PreparationSessionResultDto?> SubmitAsync(
        Guid userId,
        Guid sessionId,
        int totalSeconds,
        CancellationToken cancellationToken);
}
