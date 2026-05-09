using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Topics;
using Aisprant.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Infrastructure.Repositories;

public sealed class TopicRepository(AppDbContext dbContext) : ITopicRepository
{
    public async Task<PagedResult<TopicDto>> SearchAsync(
        string? query,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var topics = dbContext.Topics.AsNoTracking().Where(topic => !topic.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var pattern = $"%{query.Trim()}%";
            topics = topics.Where(topic =>
                EF.Functions.ILike(topic.Name, pattern) ||
                (topic.ParentTopic != null && EF.Functions.ILike(topic.ParentTopic, pattern)));
        }

        var total = await topics.CountAsync(cancellationToken);
        var items = await topics
            .OrderBy(topic => topic.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(topic => new TopicDto(
                topic.Id,
                topic.Name,
                topic.Slug,
                topic.ParentTopic,
                topic.Questions.Count(question => !question.IsDeleted)))
            .ToListAsync(cancellationToken);

        return new PagedResult<TopicDto>(items, page, pageSize, total);
    }

    public Task<TopicDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Topics
            .AsNoTracking()
            .Where(topic => topic.Id == id && !topic.IsDeleted)
            .Select(topic => new TopicDto(
                topic.Id,
                topic.Name,
                topic.Slug,
                topic.ParentTopic,
                topic.Questions.Count(question => !question.IsDeleted)))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Topics.AnyAsync(topic => topic.Id == id && !topic.IsDeleted, cancellationToken);
}
