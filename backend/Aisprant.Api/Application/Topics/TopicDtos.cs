namespace Aisprant.Api.Application.Topics;

public sealed record TopicDto(
    Guid Id,
    string Name,
    string Slug,
    string? ParentTopic,
    int QuestionCount);

public sealed record TopicSearchRequest(string? Query, int Page = 1, int PageSize = 20);
