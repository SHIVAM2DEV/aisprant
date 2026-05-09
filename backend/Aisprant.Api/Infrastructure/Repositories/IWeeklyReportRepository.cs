using Aisprant.Api.Application.WeeklyReports;

namespace Aisprant.Api.Infrastructure.Repositories;

public interface IWeeklyReportRepository
{
    Task<WeeklyReportDto> GenerateAsync(Guid userId, DateOnly weekStartDate, CancellationToken cancellationToken);
}
