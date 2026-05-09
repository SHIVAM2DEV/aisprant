using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Topics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aisprant.Api.Controllers;

[Authorize(Policy = "StudentOnly")]
[ApiController]
[Route("api/topics")]
public sealed class TopicsController(ITopicService topics) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<TopicDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<TopicDto>>>> Search(
        [FromQuery] string? query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await topics.SearchAsync(new TopicSearchRequest(query, page, pageSize), cancellationToken);
        return Ok(new ApiResponse<PagedResult<TopicDto>>(result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<TopicDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<TopicDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await topics.GetByIdAsync(id, cancellationToken);
        return Ok(new ApiResponse<TopicDto>(result));
    }
}
