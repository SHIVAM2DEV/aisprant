using Aisprant.Api.Domain.Entities;

namespace Aisprant.Api.Application.Questions;

public sealed record QuestionOptionDto(string Key, string Text);

public sealed record QuestionPracticeDto(
    Guid Id,
    Guid TopicId,
    string TopicName,
    string Text,
    IReadOnlyList<QuestionOptionDto> Options,
    Difficulty Difficulty);

public sealed record QuestionAdminDto(
    Guid Id,
    Guid TopicId,
    string TopicName,
    string Text,
    string TextHi,
    IReadOnlyList<QuestionOptionDto> Options,
    IReadOnlyList<QuestionOptionDto> OptionsHi,
    AnswerOption CorrectAnswer,
    string Explanation,
    string ExplanationHi,
    Difficulty Difficulty);
public sealed record UpsertQuestionRequest(
    Guid TopicId,
    string Text,
    string TextHi,
    string OptionA,
    string OptionAHi,
    string OptionB,
    string OptionBHi,
    string OptionC,
    string OptionCHi,
    string OptionD,
    string OptionDHi,
    AnswerOption CorrectAnswer,
    string Explanation,
    string ExplanationHi,
    Difficulty Difficulty,
    string? Tags);

public sealed record QuestionQueryRequest(
    Guid TopicId,
    int Count = 20,
    Difficulty? Difficulty = null,
    int Page = 1,
    int PageSize = 20);
