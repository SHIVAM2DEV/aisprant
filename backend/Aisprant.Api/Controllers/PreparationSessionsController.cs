using System.Security.Claims;
using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aisprant.Api.Controllers;

[Authorize(Policy = "StudentOnly")]
[ApiController]
[Route("api/preparation-sessions")]
public sealed class PreparationSessionsController(IPreparationSessionService sessions) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PreparationSessionDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<PreparationSessionDto>>> Start(
        StartPreparationSessionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sessions.StartAsync(GetUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, new ApiResponse<PreparationSessionDto>(result, "Preparation session started."));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PreparationSessionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PreparationSessionDto>>> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await sessions.GetAsync(GetUserId(), id, cancellationToken);
        return Ok(new ApiResponse<PreparationSessionDto>(result));
    }

    [HttpPost("{id:guid}/answers")]
    [ProducesResponseType(typeof(ApiResponse<PreparationAnswerFeedbackDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PreparationAnswerFeedbackDto>>> SubmitAnswer(
        Guid id,
        SubmitPreparationAnswerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sessions.SubmitAnswerAsync(GetUserId(), id, request, cancellationToken);
        return Ok(new ApiResponse<PreparationAnswerFeedbackDto>(result));
    }

    [HttpPost("{id:guid}/submit")]
    [ProducesResponseType(typeof(ApiResponse<PreparationSessionResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PreparationSessionResultDto>>> Submit(
        Guid id,
        SubmitPreparationSessionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sessions.SubmitAsync(GetUserId(), id, request, cancellationToken);
        return Ok(new ApiResponse<PreparationSessionResultDto>(result));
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
