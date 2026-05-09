namespace Aisprant.Api.Application.WeeklyReports;

public interface IWeeklyReportService
{
    Task<WeeklyReportDto> GetCurrentWeekAsync(Guid userId, CancellationToken cancellationToken);
    Task<WeeklyReportDto> GetByWeekAsync(Guid userId, DateOnly weekStartDate, CancellationToken cancellationToken);
}
