using Aisprant.Api.Application.Analytics;

namespace Aisprant.Api.Infrastructure.Repositories;

public interface IAnalyticsRepository
{
    Task<SessionAnalyticsDto?> GenerateForSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<SessionAnalyticsDto?> GetSessionAnalyticsAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<DashboardAnalyticsDto> GetDashboardAsync(Guid userId, CancellationToken cancellationToken);
}
