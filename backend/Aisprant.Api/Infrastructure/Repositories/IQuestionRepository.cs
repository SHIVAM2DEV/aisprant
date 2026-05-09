using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Questions;
using Aisprant.Api.Domain.Entities;

namespace Aisprant.Api.Infrastructure.Repositories;

public interface IQuestionRepository
{
    Task<PagedResult<QuestionPracticeDto>> GetByTopicAsync(
        Guid topicId,
        Difficulty? difficulty,
        int page,
        int pageSize,
        string language,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<QuestionPracticeDto>> GetRandomPracticeSetAsync(
        Guid topicId,
        int count,
        string language,
        CancellationToken cancellationToken);
}
