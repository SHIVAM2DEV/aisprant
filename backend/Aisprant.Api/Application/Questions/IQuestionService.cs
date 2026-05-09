using Aisprant.Api.Application.Common;

namespace Aisprant.Api.Application.Questions;

public interface IQuestionService
{
    Task<PagedResult<QuestionPracticeDto>> GetByTopicAsync(
        QuestionQueryRequest request,
        string language,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<QuestionPracticeDto>> GetPracticeSetAsync(
        Guid topicId,
        int count,
        string language,
        CancellationToken cancellationToken);
}
