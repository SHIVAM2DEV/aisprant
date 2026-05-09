using Aisprant.Api.Application.Common;
using Aisprant.Api.Infrastructure.Repositories;

namespace Aisprant.Api.Application.Analytics;

public sealed class AnalyticsService(IAnalyticsRepository analytics) : IAnalyticsService
{
    public async Task<SessionAnalyticsDto> GenerateForSessionAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        return await analytics.GenerateForSessionAsync(userId, sessionId, cancellationToken)
            ?? throw new AppException("Session analytics could not be generated.", StatusCodes.Status404NotFound);
    }

    public async Task<SessionAnalyticsDto> GetSessionAnalyticsAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        return await analytics.GetSessionAnalyticsAsync(userId, sessionId, cancellationToken)
            ?? await GenerateForSessionAsync(userId, sessionId, cancellationToken);
    }

    public Task<DashboardAnalyticsDto> GetDashboardAsync(Guid userId, CancellationToken cancellationToken) =>
        analytics.GetDashboardAsync(userId, cancellationToken);
}
