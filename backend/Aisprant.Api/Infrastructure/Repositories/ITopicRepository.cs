using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Topics;

namespace Aisprant.Api.Infrastructure.Repositories;

public interface ITopicRepository
{
    Task<PagedResult<TopicDto>> SearchAsync(string? query, int page, int pageSize, CancellationToken cancellationToken);
    Task<TopicDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
}
