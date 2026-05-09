namespace Aisprant.Api.Application.Sessions;

public interface IPreparationSessionService
{
    Task<PreparationSessionDto> StartAsync(
        Guid userId,
        StartPreparationSessionRequest request,
        CancellationToken cancellationToken);

    Task<PreparationSessionDto> GetAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);

    Task<PreparationAnswerFeedbackDto> SubmitAnswerAsync(
        Guid userId,
        Guid sessionId,
        SubmitPreparationAnswerRequest request,
        CancellationToken cancellationToken);

    Task<PreparationSessionResultDto> SubmitAsync(
        Guid userId,
        Guid sessionId,
        SubmitPreparationSessionRequest request,
        CancellationToken cancellationToken);
}
