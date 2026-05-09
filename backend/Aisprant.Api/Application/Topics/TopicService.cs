using Aisprant.Api.Application.Common;
using Aisprant.Api.Infrastructure.Repositories;

namespace Aisprant.Api.Application.Topics;

public sealed class TopicService(ITopicRepository topics) : ITopicService
{
    public Task<PagedResult<TopicDto>> SearchAsync(TopicSearchRequest request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);
        return topics.SearchAsync(request.Query?.Trim(), page, pageSize, cancellationToken);
    }

    public async Task<TopicDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var topic = await topics.GetByIdAsync(id, cancellationToken);
        return topic ?? throw new AppException("Topic not found.", StatusCodes.Status404NotFound);
    }
}
