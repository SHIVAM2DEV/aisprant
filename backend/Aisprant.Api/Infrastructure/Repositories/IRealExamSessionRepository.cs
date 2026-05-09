using Aisprant.Api.Application.Sessions;

namespace Aisprant.Api.Infrastructure.Repositories;

public interface IRealExamSessionRepository
{
    Task<RealExamSessionDto> StartAsync(
        Guid userId,
        Guid topicId,
        int count,
        CancellationToken cancellationToken);

    Task<RealExamSessionDto?> GetAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);

    Task<RealExamSessionDto?> SaveAnswerAsync(
        Guid userId,
        Guid sessionId,
        SaveRealExamAnswerRequest request,
        CancellationToken cancellationToken);

    Task<RealExamSessionDto?> MarkForReviewAsync(
        Guid userId,
        Guid sessionId,
        MarkRealExamQuestionRequest request,
        CancellationToken cancellationToken);

    Task<RealExamSessionResultDto?> SubmitAsync(
        Guid userId,
        Guid sessionId,
        int totalSeconds,
        CancellationToken cancellationToken);
}
