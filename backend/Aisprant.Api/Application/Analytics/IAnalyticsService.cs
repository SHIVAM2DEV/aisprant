namespace Aisprant.Api.Application.Analytics;

public interface IAnalyticsService
{
    Task<SessionAnalyticsDto> GenerateForSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<SessionAnalyticsDto> GetSessionAnalyticsAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<DashboardAnalyticsDto> GetDashboardAsync(Guid userId, CancellationToken cancellationToken);
}
