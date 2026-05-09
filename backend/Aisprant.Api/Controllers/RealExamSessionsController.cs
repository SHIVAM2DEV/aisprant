using System.Security.Claims;
using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aisprant.Api.Controllers;

[Authorize(Policy = "StudentOnly")]
[ApiController]
[Route("api/real-exam-sessions")]
public sealed class RealExamSessionsController(IRealExamSessionService sessions) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RealExamSessionDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<RealExamSessionDto>>> Start(
        StartRealExamSessionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sessions.StartAsync(GetUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, new ApiResponse<RealExamSessionDto>(result, "Real exam session started."));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<RealExamSessionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<RealExamSessionDto>>> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await sessions.GetAsync(GetUserId(), id, cancellationToken);
        return Ok(new ApiResponse<RealExamSessionDto>(result));
    }

    [HttpPost("{id:guid}/answers")]
    [ProducesResponseType(typeof(ApiResponse<RealExamSessionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<RealExamSessionDto>>> SaveAnswer(
        Guid id,
        SaveRealExamAnswerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sessions.SaveAnswerAsync(GetUserId(), id, request, cancellationToken);
        return Ok(new ApiResponse<RealExamSessionDto>(result));
    }

    [HttpPost("{id:guid}/mark-review")]
    [ProducesResponseType(typeof(ApiResponse<RealExamSessionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<RealExamSessionDto>>> MarkForReview(
        Guid id,
        MarkRealExamQuestionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sessions.MarkForReviewAsync(GetUserId(), id, request, cancellationToken);
        return Ok(new ApiResponse<RealExamSessionDto>(result));
    }

    [HttpPost("{id:guid}/submit")]
    [ProducesResponseType(typeof(ApiResponse<RealExamSessionResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<RealExamSessionResultDto>>> Submit(
        Guid id,
        SubmitPreparationSessionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sessions.SubmitAsync(GetUserId(), id, request, cancellationToken);
        return Ok(new ApiResponse<RealExamSessionResultDto>(result));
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
