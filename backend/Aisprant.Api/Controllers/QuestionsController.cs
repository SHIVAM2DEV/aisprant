using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Questions;
using Aisprant.Api.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aisprant.Api.Controllers;

[Authorize(Policy = "StudentOnly")]
[ApiController]
[Route("api/questions")]
public sealed class QuestionsController(IQuestionService questions) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<QuestionPracticeDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<QuestionPracticeDto>>>> GetByTopic(
        [FromQuery] Guid topicId,
        [FromQuery] Difficulty? difficulty,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await questions.GetByTopicAsync(
            new QuestionQueryRequest(topicId, Page: page, PageSize: pageSize, Difficulty: difficulty),
            GetLanguage(),
            cancellationToken);

        return Ok(new ApiResponse<PagedResult<QuestionPracticeDto>>(result));
    }

    [HttpGet("practice-set")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<QuestionPracticeDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<QuestionPracticeDto>>>> GetPracticeSet(
        [FromQuery] Guid topicId,
        [FromQuery] int count = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await questions.GetPracticeSetAsync(topicId, count, GetLanguage(), cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<QuestionPracticeDto>>(result));
    }

    private string GetLanguage() =>
        Request.Headers.AcceptLanguage.FirstOrDefault()?.Split(',')[0] ?? "en";
}
