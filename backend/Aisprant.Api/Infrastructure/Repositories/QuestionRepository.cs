using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Questions;
using Aisprant.Api.Domain.Entities;
using Aisprant.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Infrastructure.Repositories;

public sealed class QuestionRepository(AppDbContext dbContext) : IQuestionRepository
{
    public async Task<PagedResult<QuestionPracticeDto>> GetByTopicAsync(
        Guid topicId,
        Difficulty? difficulty,
        int page,
        int pageSize,
        string language,
        CancellationToken cancellationToken)
    {
        var hi = IsHindi(language);
        var questions = QueryPracticeQuestions(topicId, difficulty);
        var total = await questions.CountAsync(cancellationToken);
        var items = await questions
            .OrderBy(question => question.Difficulty)
            .ThenBy(question => question.Text)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(question => new QuestionPracticeDto(
                question.Id,
                question.TopicId,
                question.Topic.Name,
                hi ? question.TextHi : question.Text,
                new[]
                {
                    new QuestionOptionDto("A", hi ? question.OptionAHi : question.OptionA),
                    new QuestionOptionDto("B", hi ? question.OptionBHi : question.OptionB),
                    new QuestionOptionDto("C", hi ? question.OptionCHi : question.OptionC),
                    new QuestionOptionDto("D", hi ? question.OptionDHi : question.OptionD)
                },
                question.Difficulty))
            .ToListAsync(cancellationToken);

        return new PagedResult<QuestionPracticeDto>(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<QuestionPracticeDto>> GetRandomPracticeSetAsync(
        Guid topicId,
        int count,
        string language,
        CancellationToken cancellationToken)
    {
        var hi = IsHindi(language);
        var items = await QueryPracticeQuestions(topicId, difficulty: null)
            .OrderBy(_ => EF.Functions.Random())
            .Take(count)
            .Select(question => new QuestionPracticeDto(
                question.Id,
                question.TopicId,
                question.Topic.Name,
                hi ? question.TextHi : question.Text,
                new[]
                {
                    new QuestionOptionDto("A", hi ? question.OptionAHi : question.OptionA),
                    new QuestionOptionDto("B", hi ? question.OptionBHi : question.OptionB),
                    new QuestionOptionDto("C", hi ? question.OptionCHi : question.OptionC),
                    new QuestionOptionDto("D", hi ? question.OptionDHi : question.OptionD)
                },
                question.Difficulty))
            .ToListAsync(cancellationToken);

        return items;
    }

    private IQueryable<Question> QueryPracticeQuestions(Guid topicId, Difficulty? difficulty)
    {
        var questions = dbContext.Questions
            .AsNoTracking()
            .Include(question => question.Topic)
            .Where(question => question.TopicId == topicId && !question.IsDeleted && !question.Topic.IsDeleted);

        if (difficulty is not null)
        {
            questions = questions.Where(question => question.Difficulty == difficulty);
        }

        return questions;
    }

    private static bool IsHindi(string language) =>
        language.Equals("hi", StringComparison.OrdinalIgnoreCase) ||
        language.StartsWith("hi-", StringComparison.OrdinalIgnoreCase);
}
