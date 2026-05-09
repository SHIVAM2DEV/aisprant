namespace Aisprant.Api.Domain.Entities;

public sealed class DailyQuiz
{
    public Guid Id { get; set; }
    public DateOnly QuizDate { get; set; }
    public Guid TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
    public int QuestionCount { get; set; }
    public Difficulty? Difficulty { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
