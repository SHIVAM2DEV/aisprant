using Aisprant.Api.Application.Common;

namespace Aisprant.Api.Application.Topics;

public interface ITopicService
{
    Task<PagedResult<TopicDto>> SearchAsync(TopicSearchRequest request, CancellationToken cancellationToken);
    Task<TopicDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
