namespace Aisprant.Api.Domain.Entities;

public sealed class Question
{
    public Guid Id { get; set; }
    public Guid TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
    public string Text { get; set; } = string.Empty;
    public string TextHi { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionAHi { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionBHi { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionCHi { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public string OptionDHi { get; set; } = string.Empty;
    public AnswerOption CorrectAnswer { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public string ExplanationHi { get; set; } = string.Empty;
    public Difficulty Difficulty { get; set; }
    public string Tags { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ICollection<UserAnswer> UserAnswers { get; set; } = [];
}
