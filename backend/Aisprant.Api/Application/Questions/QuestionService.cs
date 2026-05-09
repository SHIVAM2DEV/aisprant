using Aisprant.Api.Application.Common;
using Aisprant.Api.Infrastructure.Repositories;

namespace Aisprant.Api.Application.Questions;

public sealed class QuestionService(IQuestionRepository questions, ITopicRepository topics) : IQuestionService
{
    public async Task<PagedResult<QuestionPracticeDto>> GetByTopicAsync(
        QuestionQueryRequest request,
        string language,
        CancellationToken cancellationToken)
    {
        await EnsureTopicExistsAsync(request.TopicId, cancellationToken);

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);
        return await questions.GetByTopicAsync(
            request.TopicId,
            request.Difficulty,
            page,
            pageSize,
            language,
            cancellationToken);
    }

    public async Task<IReadOnlyList<QuestionPracticeDto>> GetPracticeSetAsync(
        Guid topicId,
        int count,
        string language,
        CancellationToken cancellationToken)
    {
        await EnsureTopicExistsAsync(topicId, cancellationToken);

        var requestedCount = Math.Clamp(count, 1, 100);
        return await questions.GetRandomPracticeSetAsync(topicId, requestedCount, language, cancellationToken);
    }

    private async Task EnsureTopicExistsAsync(Guid topicId, CancellationToken cancellationToken)
    {
        if (!await topics.ExistsAsync(topicId, cancellationToken))
        {
            throw new AppException("Topic not found.", StatusCodes.Status404NotFound);
        }
    }
}
