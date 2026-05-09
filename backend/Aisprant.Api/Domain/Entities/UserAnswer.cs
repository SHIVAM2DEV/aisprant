namespace Aisprant.Api.Domain.Entities;

public sealed class UserAnswer
{
    public Guid Id { get; set; }
    public Guid PracticeSessionId { get; set; }
    public PracticeSession PracticeSession { get; set; } = null!;
    public Guid QuestionId { get; set; }
    public Question Question { get; set; } = null!;
    public AnswerOption? SelectedAnswer { get; set; }
    public bool IsCorrect { get; set; }
    public bool IsMarkedForReview { get; set; }
    public int TimeSpentSeconds { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
