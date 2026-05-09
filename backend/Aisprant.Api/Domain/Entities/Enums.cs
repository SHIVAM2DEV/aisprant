namespace Aisprant.Api.Domain.Entities;

public enum AnswerOption
{
    A = 1,
    B = 2,
    C = 3,
    D = 4
}

public enum Difficulty
{
    Easy = 1,
    Medium = 2,
    Hard = 3,
    Tough = 3
}

public enum PracticeMode
{
    Preparation = 1,
    RealExam = 2
}

public enum UserRole
{
    Student = 1,
    Admin = 2
}

public enum AuditAction
{
    QuestionCreated = 1,
    QuestionUpdated = 2,
    QuestionDeleted = 3,
    UserUpdated = 4,
    TopicCreated = 5,
    TopicUpdated = 6,
    TopicDeleted = 7,
    DailyQuizUpdated = 8
}
