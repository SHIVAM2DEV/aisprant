using Aisprant.Api.Application.Questions;
using Aisprant.Api.Domain.Entities;

namespace Aisprant.Api.Application.Sessions;

public sealed record StartPreparationSessionRequest(Guid TopicId, int Count);

public sealed record PreparationSessionDto(
    Guid Id,
    Guid TopicId,
    string TopicName,
    int RequestedQuestionCount,
    int AnsweredCount,
    int CorrectCount,
    int TotalSeconds,
    DateTimeOffset StartedAt,
    DateTimeOffset? SubmittedAt,
    IReadOnlyList<PreparationQuestionDto> Questions);

public sealed record PreparationQuestionDto(
    Guid Id,
    Guid QuestionId,
    string Text,
    IReadOnlyList<QuestionOptionDto> Options,
    Difficulty Difficulty,
    AnswerOption? SelectedAnswer,
    bool? IsCorrect,
    int TimeSpentSeconds);

public sealed record SubmitPreparationAnswerRequest(
    Guid QuestionId,
    AnswerOption SelectedAnswer,
    int TimeSpentSeconds);

public sealed record PreparationAnswerFeedbackDto(
    Guid QuestionId,
    AnswerOption SelectedAnswer,
    AnswerOption CorrectAnswer,
    bool IsCorrect,
    string Explanation,
    int CorrectCount,
    int AnsweredCount);

public sealed record SubmitPreparationSessionRequest(int TotalSeconds);

public sealed record PreparationSessionResultDto(
    Guid SessionId,
    int TotalQuestions,
    int AnsweredCount,
    int CorrectCount,
    int WrongCount,
    decimal AccuracyPercent,
    int TotalSeconds,
    decimal AverageSecondsPerQuestion);
