using Aisprant.Api.Infrastructure.Repositories;

namespace Aisprant.Api.Application.WeeklyReports;

public sealed class WeeklyReportService(IWeeklyReportRepository weeklyReports) : IWeeklyReportService
{
    public Task<WeeklyReportDto> GetCurrentWeekAsync(Guid userId, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return weeklyReports.GenerateAsync(userId, StartOfWeek(today), cancellationToken);
    }

    public Task<WeeklyReportDto> GetByWeekAsync(
        Guid userId,
        DateOnly weekStartDate,
        CancellationToken cancellationToken) =>
        weeklyReports.GenerateAsync(userId, StartOfWeek(weekStartDate), cancellationToken);

    private static DateOnly StartOfWeek(DateOnly date)
    {
        var diff = ((int)date.DayOfWeek + 6) % 7;
        return date.AddDays(-diff);
    }
}
