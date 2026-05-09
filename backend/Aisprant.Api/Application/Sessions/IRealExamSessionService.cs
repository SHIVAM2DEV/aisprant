namespace Aisprant.Api.Application.Sessions;

public interface IRealExamSessionService
{
    Task<RealExamSessionDto> StartAsync(
        Guid userId,
        StartRealExamSessionRequest request,
        CancellationToken cancellationToken);

    Task<RealExamSessionDto> GetAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);

    Task<RealExamSessionDto> SaveAnswerAsync(
        Guid userId,
        Guid sessionId,
        SaveRealExamAnswerRequest request,
        CancellationToken cancellationToken);

    Task<RealExamSessionDto> MarkForReviewAsync(
        Guid userId,
        Guid sessionId,
        MarkRealExamQuestionRequest request,
        CancellationToken cancellationToken);

    Task<RealExamSessionResultDto> SubmitAsync(
        Guid userId,
        Guid sessionId,
        SubmitPreparationSessionRequest request,
        CancellationToken cancellationToken);
}
