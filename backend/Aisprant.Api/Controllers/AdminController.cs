using System.Security.Claims;
using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Questions;
using Aisprant.Api.Application.Topics;
using Aisprant.Api.Domain.Entities;
using Aisprant.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Controllers;

[Authorize(Policy = "AdminOnly")]
[ApiController]
[Route("api/admin")]
public sealed class AdminController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet("monitoring")]
    public async Task<ActionResult<ApiResponse<AdminMonitoringDto>>> Monitoring(CancellationToken cancellationToken)
    {
        var today = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
        var sevenDaysAgo = DateTimeOffset.UtcNow.AddDays(-7);
        var totalUsers = await dbContext.Users.CountAsync(cancellationToken);
        var dailyActive = await dbContext.PracticeSessions
            .Where(x => x.StartedAt >= today)
            .Select(x => x.UserId)
            .Distinct()
            .CountAsync(cancellationToken);
        var liveOnline = await dbContext.Users.CountAsync(x => x.LastSeenAt != null && x.LastSeenAt >= DateTimeOffset.UtcNow.AddMinutes(-10), cancellationToken);
        var participation = await dbContext.PracticeSessions.CountAsync(x => x.StartedAt >= sevenDaysAgo, cancellationToken);
        var topicPopularityRows = await dbContext.UserAnswers
            .AsNoTracking()
            .Where(x => x.PracticeSession.StartedAt >= sevenDaysAgo)
            .GroupBy(x => x.Question.Topic.Name)
            .Select(x => new { Name = x.Key, Count = x.Count() })
            .OrderByDescending(x => x.Count)
            .Take(8)
            .ToListAsync(cancellationToken);
        var topicPopularity = topicPopularityRows
            .Select(x => new NameCountDto(x.Name, x.Count))
            .ToList();

        return Ok(new ApiResponse<AdminMonitoringDto>(new AdminMonitoringDto(
            totalUsers,
            dailyActive,
            liveOnline,
            participation,
            topicPopularity)));
    }

    [HttpGet("questions")]
    public async Task<ActionResult<ApiResponse<PagedResult<QuestionAdminDto>>>> Questions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = dbContext.Questions.AsNoTracking().IgnoreQueryFilters().Where(x => !x.IsDeleted);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new QuestionAdminDto(
                x.Id,
                x.TopicId,
                x.Topic.Name,
                x.Text,
                x.TextHi,
                new[] { new QuestionOptionDto("A", x.OptionA), new QuestionOptionDto("B", x.OptionB), new QuestionOptionDto("C", x.OptionC), new QuestionOptionDto("D", x.OptionD) },
                new[] { new QuestionOptionDto("A", x.OptionAHi), new QuestionOptionDto("B", x.OptionBHi), new QuestionOptionDto("C", x.OptionCHi), new QuestionOptionDto("D", x.OptionDHi) },
                x.CorrectAnswer,
                x.Explanation,
                x.ExplanationHi,
                x.Difficulty))
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<PagedResult<QuestionAdminDto>>(new PagedResult<QuestionAdminDto>(items, page, pageSize, total)));
    }

    [HttpPost("questions")]
    public async Task<ActionResult<ApiResponse<QuestionAdminDto>>> CreateQuestion(UpsertQuestionRequest request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var question = new Question
        {
            Id = Guid.NewGuid(),
            TopicId = request.TopicId,
            Text = Require(request.Text),
            TextHi = Require(request.TextHi),
            OptionA = Require(request.OptionA),
            OptionAHi = Require(request.OptionAHi),
            OptionB = Require(request.OptionB),
            OptionBHi = Require(request.OptionBHi),
            OptionC = Require(request.OptionC),
            OptionCHi = Require(request.OptionCHi),
            OptionD = Require(request.OptionD),
            OptionDHi = Require(request.OptionDHi),
            CorrectAnswer = request.CorrectAnswer,
            Explanation = Require(request.Explanation),
            ExplanationHi = Require(request.ExplanationHi),
            Difficulty = request.Difficulty,
            Tags = request.Tags?.Trim() ?? string.Empty,
            CreatedAt = now,
            UpdatedAt = now
        };
        dbContext.Questions.Add(question);
        AddAudit(AuditAction.QuestionCreated, "Question", question.Id.ToString(), question.Text);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Questions), new ApiResponse<QuestionAdminDto>(await MapQuestion(question.Id, cancellationToken), "Question created."));
    }

    [HttpPost("questions/bulk")]
    public async Task<ActionResult<ApiResponse<BulkUploadResultDto>>> BulkCreateQuestions(
        IReadOnlyList<UpsertQuestionRequest> requests,
        CancellationToken cancellationToken)
    {
        var created = 0;
        foreach (var request in requests.Take(500))
        {
            var now = DateTimeOffset.UtcNow;
            var question = new Question
            {
                Id = Guid.NewGuid(),
                TopicId = request.TopicId,
                Text = Require(request.Text),
                TextHi = Require(request.TextHi),
                OptionA = Require(request.OptionA),
                OptionAHi = Require(request.OptionAHi),
                OptionB = Require(request.OptionB),
                OptionBHi = Require(request.OptionBHi),
                OptionC = Require(request.OptionC),
                OptionCHi = Require(request.OptionCHi),
                OptionD = Require(request.OptionD),
                OptionDHi = Require(request.OptionDHi),
                CorrectAnswer = request.CorrectAnswer,
                Explanation = Require(request.Explanation),
                ExplanationHi = Require(request.ExplanationHi),
                Difficulty = request.Difficulty,
                Tags = request.Tags?.Trim() ?? string.Empty,
                CreatedAt = now,
                UpdatedAt = now
            };
            dbContext.Questions.Add(question);
            AddAudit(AuditAction.QuestionCreated, "Question", question.Id.ToString(), $"Bulk upload: {question.Text}");
            created++;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<BulkUploadResultDto>(new BulkUploadResultDto(created), "Bulk upload completed."));
    }

    [HttpPut("questions/{id:guid}")]
    public async Task<ActionResult<ApiResponse<QuestionAdminDto>>> UpdateQuestion(Guid id, UpsertQuestionRequest request, CancellationToken cancellationToken)
    {
        var question = await dbContext.Questions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Question not found.", StatusCodes.Status404NotFound);
        question.TopicId = request.TopicId;
        question.Text = Require(request.Text);
        question.TextHi = Require(request.TextHi);
        question.OptionA = Require(request.OptionA);
        question.OptionAHi = Require(request.OptionAHi);
        question.OptionB = Require(request.OptionB);
        question.OptionBHi = Require(request.OptionBHi);
        question.OptionC = Require(request.OptionC);
        question.OptionCHi = Require(request.OptionCHi);
        question.OptionD = Require(request.OptionD);
        question.OptionDHi = Require(request.OptionDHi);
        question.CorrectAnswer = request.CorrectAnswer;
        question.Explanation = Require(request.Explanation);
        question.ExplanationHi = Require(request.ExplanationHi);
        question.Difficulty = request.Difficulty;
        question.Tags = request.Tags?.Trim() ?? string.Empty;
        question.UpdatedAt = DateTimeOffset.UtcNow;
        AddAudit(AuditAction.QuestionUpdated, "Question", question.Id.ToString(), question.Text);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<QuestionAdminDto>(await MapQuestion(id, cancellationToken), "Question updated."));
    }

    [HttpDelete("questions/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteQuestion(Guid id, CancellationToken cancellationToken)
    {
        var question = await dbContext.Questions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Question not found.", StatusCodes.Status404NotFound);
        question.IsDeleted = true;
        question.UpdatedAt = DateTimeOffset.UtcNow;
        AddAudit(AuditAction.QuestionDeleted, "Question", question.Id.ToString(), question.Text);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(new { }, "Question deleted."));
    }

    [HttpGet("topics")]
    public async Task<ActionResult<ApiResponse<PagedResult<TopicDto>>>> Topics(
        [FromQuery] string? query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var topics = dbContext.Topics.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var pattern = $"%{query.Trim()}%";
            topics = topics.Where(x =>
                EF.Functions.ILike(x.Name, pattern) ||
                (x.ParentTopic != null && EF.Functions.ILike(x.ParentTopic, pattern)));
        }

        var total = await topics.CountAsync(cancellationToken);
        var items = await topics
            .OrderBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new TopicDto(x.Id, x.Name, x.Slug, x.ParentTopic, x.Questions.Count(q => !q.IsDeleted)))
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<PagedResult<TopicDto>>(new PagedResult<TopicDto>(items, page, pageSize, total)));
    }

    [HttpPost("topics")]
    public async Task<ActionResult<ApiResponse<TopicDto>>> CreateTopic(UpsertTopicRequest request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var topic = new Topic
        {
            Id = Guid.NewGuid(),
            Name = Require(request.Name),
            Slug = Slugify(request.Slug ?? request.Name),
            ParentTopic = string.IsNullOrWhiteSpace(request.ParentTopic) ? null : request.ParentTopic.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };
        dbContext.Topics.Add(topic);
        AddAudit(AuditAction.TopicCreated, "Topic", topic.Id.ToString(), topic.Name);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Topics), new ApiResponse<TopicDto>(new TopicDto(topic.Id, topic.Name, topic.Slug, topic.ParentTopic, 0), "Topic created."));
    }

    [HttpPut("topics/{id:guid}")]
    public async Task<ActionResult<ApiResponse<TopicDto>>> UpdateTopic(Guid id, UpsertTopicRequest request, CancellationToken cancellationToken)
    {
        var topic = await dbContext.Topics.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken)
            ?? throw new AppException("Topic not found.", StatusCodes.Status404NotFound);
        topic.Name = Require(request.Name);
        topic.Slug = Slugify(request.Slug ?? request.Name);
        topic.ParentTopic = string.IsNullOrWhiteSpace(request.ParentTopic) ? null : request.ParentTopic.Trim();
        topic.UpdatedAt = DateTimeOffset.UtcNow;
        AddAudit(AuditAction.TopicUpdated, "Topic", topic.Id.ToString(), topic.Name);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<TopicDto>(new TopicDto(topic.Id, topic.Name, topic.Slug, topic.ParentTopic, await dbContext.Questions.CountAsync(x => x.TopicId == topic.Id && !x.IsDeleted, cancellationToken)), "Topic updated."));
    }

    [HttpDelete("topics/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteTopic(Guid id, CancellationToken cancellationToken)
    {
        var topic = await dbContext.Topics.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken)
            ?? throw new AppException("Topic not found.", StatusCodes.Status404NotFound);
        topic.IsDeleted = true;
        topic.UpdatedAt = DateTimeOffset.UtcNow;
        AddAudit(AuditAction.TopicDeleted, "Topic", topic.Id.ToString(), topic.Name);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(new { }, "Topic deleted."));
    }

    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<PagedResult<AdminUserDto>>>> Users(
        [FromQuery] string? query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var users = dbContext.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query))
        {
            var pattern = $"%{query.Trim()}%";
            users = users.Where(x => EF.Functions.ILike(x.UserId, pattern) || EF.Functions.ILike(x.DisplayName, pattern));
        }

        var total = await users.CountAsync(cancellationToken);
        var items = await users
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AdminUserDto(x.Id, x.UserId, x.DisplayName, x.Role.ToString(), x.IsActive, x.DailyGoalQuestions, x.Xp, x.Level, x.LastSeenAt, x.CreatedAt))
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<PagedResult<AdminUserDto>>(new PagedResult<AdminUserDto>(items, page, pageSize, total)));
    }

    [HttpPut("users/{id:guid}")]
    public async Task<ActionResult<ApiResponse<AdminUserDto>>> UpdateUser(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("User not found.", StatusCodes.Status404NotFound);
        user.DisplayName = Require(request.DisplayName);
        user.Role = request.Role;
        user.IsActive = request.IsActive;
        user.DailyGoalQuestions = Math.Clamp(request.DailyGoalQuestions, 1, 200);
        user.UpdatedAt = DateTimeOffset.UtcNow;
        AddAudit(AuditAction.UserUpdated, "User", user.Id.ToString(), $"{user.UserId} updated");
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new ApiResponse<AdminUserDto>(new AdminUserDto(user.Id, user.UserId, user.DisplayName, user.Role.ToString(), user.IsActive, user.DailyGoalQuestions, user.Xp, user.Level, user.LastSeenAt, user.CreatedAt), "User updated."));
    }

    [HttpGet("audit-logs")]
    public async Task<ActionResult<ApiResponse<PagedResult<AuditLogDto>>>> AuditLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 30,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = dbContext.AdminAuditLogs.AsNoTracking().OrderByDescending(x => x.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AuditLogDto(x.Id, x.AdminUser.UserId, x.Action.ToString(), x.EntityName, x.EntityId, x.Details, x.CreatedAt))
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<PagedResult<AuditLogDto>>(new PagedResult<AuditLogDto>(items, page, pageSize, total)));
    }

    [HttpPost("daily-quiz")]
    public async Task<ActionResult<ApiResponse<object>>> UpsertDailyQuiz(UpsertDailyQuizRequest request, CancellationToken cancellationToken)
    {
        var quiz = await dbContext.DailyQuizzes.FirstOrDefaultAsync(x => x.QuizDate == request.QuizDate, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        if (quiz is null)
        {
            quiz = new DailyQuiz { Id = Guid.NewGuid(), QuizDate = request.QuizDate, CreatedAt = now };
            dbContext.DailyQuizzes.Add(quiz);
        }
        quiz.TopicId = request.TopicId;
        quiz.QuestionCount = Math.Clamp(request.QuestionCount, 1, 100);
        quiz.Difficulty = request.Difficulty;
        quiz.UpdatedAt = now;
        AddAudit(AuditAction.DailyQuizUpdated, "DailyQuiz", quiz.QuizDate.ToString("O"), "Daily quiz updated");
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(new { }, "Daily quiz saved."));
    }

    private async Task<QuestionAdminDto> MapQuestion(Guid id, CancellationToken cancellationToken) =>
        await dbContext.Questions
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new QuestionAdminDto(
                x.Id,
                x.TopicId,
                x.Topic.Name,
                x.Text,
                x.TextHi,
                new[] { new QuestionOptionDto("A", x.OptionA), new QuestionOptionDto("B", x.OptionB), new QuestionOptionDto("C", x.OptionC), new QuestionOptionDto("D", x.OptionD) },
                new[] { new QuestionOptionDto("A", x.OptionAHi), new QuestionOptionDto("B", x.OptionBHi), new QuestionOptionDto("C", x.OptionCHi), new QuestionOptionDto("D", x.OptionDHi) },
                x.CorrectAnswer,
                x.Explanation,
                x.ExplanationHi,
                x.Difficulty))
            .FirstAsync(cancellationToken);

    private void AddAudit(AuditAction action, string entityName, string entityId, string details)
    {
        dbContext.AdminAuditLogs.Add(new AdminAuditLog
        {
            Id = Guid.NewGuid(),
            AdminUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
            CreatedAt = DateTimeOffset.UtcNow
        });
    }

    private static string Require(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new AppException("Required fields cannot be empty.");
        }

        return value.Trim();
    }

    private static string Slugify(string value) =>
        string.Join('-', Require(value).ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}

public sealed record AdminMonitoringDto(
    int TotalRegisteredUsers,
    int DailyActiveUsers,
    int LiveOnlineStudents,
    int QuizParticipationLast7Days,
    IReadOnlyList<NameCountDto> TopicPopularity);

public sealed record NameCountDto(string Name, int Count);
public sealed record UpsertDailyQuizRequest(DateOnly QuizDate, Guid TopicId, int QuestionCount, Difficulty? Difficulty);
public sealed record BulkUploadResultDto(int CreatedCount);
public sealed record UpsertTopicRequest(string Name, string? Slug, string? ParentTopic);
public sealed record AdminUserDto(Guid Id, string UserId, string DisplayName, string Role, bool IsActive, int DailyGoalQuestions, int Xp, int Level, DateTimeOffset? LastSeenAt, DateTimeOffset CreatedAt);
public sealed record UpdateUserRequest(string DisplayName, UserRole Role, bool IsActive, int DailyGoalQuestions);
public sealed record AuditLogDto(Guid Id, string AdminUserId, string Action, string EntityName, string EntityId, string Details, DateTimeOffset CreatedAt);
