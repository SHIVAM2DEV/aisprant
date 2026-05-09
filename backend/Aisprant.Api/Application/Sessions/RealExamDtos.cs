using Aisprant.Api.Application.Questions;
using Aisprant.Api.Domain.Entities;

namespace Aisprant.Api.Application.Sessions;

public sealed record StartRealExamSessionRequest(Guid TopicId, int Count);

public sealed record RealExamSessionDto(
    Guid Id,
    Guid TopicId,
    string TopicName,
    int RequestedQuestionCount,
    int AnsweredCount,
    int MarkedForReviewCount,
    int TotalSeconds,
    DateTimeOffset StartedAt,
    DateTimeOffset? SubmittedAt,
    IReadOnlyList<RealExamQuestionDto> Questions);

public sealed record RealExamQuestionDto(
    Guid Id,
    Guid QuestionId,
    string Text,
    IReadOnlyList<QuestionOptionDto> Options,
    Difficulty Difficulty,
    AnswerOption? SelectedAnswer,
    bool IsMarkedForReview,
    int TimeSpentSeconds);

public sealed record SaveRealExamAnswerRequest(
    Guid QuestionId,
    AnswerOption? SelectedAnswer,
    int TimeSpentSeconds);

public sealed record MarkRealExamQuestionRequest(Guid QuestionId, bool IsMarkedForReview);

public sealed record RealExamSessionResultDto(
    Guid SessionId,
    int TotalQuestions,
    int AnsweredCount,
    int SkippedCount,
    int CorrectCount,
    int WrongCount,
    int MarkedForReviewCount,
    decimal Score,
    decimal AccuracyPercent,
    int TotalSeconds,
    decimal AverageSecondsPerQuestion);
