using System.Security.Claims;
using Aisprant.Api.Application.Analytics;
using Aisprant.Api.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aisprant.Api.Controllers;

[Authorize(Policy = "StudentOnly")]
[ApiController]
[Route("api/analytics")]
public sealed class AnalyticsController(IAnalyticsService analytics) : ControllerBase
{
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(ApiResponse<DashboardAnalyticsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<DashboardAnalyticsDto>>> Dashboard(CancellationToken cancellationToken)
    {
        var result = await analytics.GetDashboardAsync(GetUserId(), cancellationToken);
        return Ok(new ApiResponse<DashboardAnalyticsDto>(result));
    }

    [HttpGet("sessions/{sessionId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<SessionAnalyticsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SessionAnalyticsDto>>> Session(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var result = await analytics.GetSessionAnalyticsAsync(GetUserId(), sessionId, cancellationToken);
        return Ok(new ApiResponse<SessionAnalyticsDto>(result));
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
