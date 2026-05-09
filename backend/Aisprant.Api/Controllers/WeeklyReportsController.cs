using System.Security.Claims;
using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.WeeklyReports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aisprant.Api.Controllers;

[Authorize(Policy = "StudentOnly")]
[ApiController]
[Route("api/weekly-reports")]
public sealed class WeeklyReportsController(IWeeklyReportService weeklyReports) : ControllerBase
{
    [HttpGet("current")]
    [ProducesResponseType(typeof(ApiResponse<WeeklyReportDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<WeeklyReportDto>>> Current(CancellationToken cancellationToken)
    {
        var result = await weeklyReports.GetCurrentWeekAsync(GetUserId(), cancellationToken);
        return Ok(new ApiResponse<WeeklyReportDto>(result));
    }

    [HttpGet("{weekStartDate}")]
    [ProducesResponseType(typeof(ApiResponse<WeeklyReportDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<WeeklyReportDto>>> ByWeek(
        DateOnly weekStartDate,
        CancellationToken cancellationToken)
    {
        var result = await weeklyReports.GetByWeekAsync(GetUserId(), weekStartDate, cancellationToken);
        return Ok(new ApiResponse<WeeklyReportDto>(result));
    }

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(value, out var userId))
        {
            throw new AppException("Invalid user token.", StatusCodes.Status401Unauthorized);
        }

        return userId;
    }
}
