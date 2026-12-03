using System.Text;
using System.Text.Json;
using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace ConfHub.Application.Patterns;

/// <summary>
/// Email notification implementation (Chapter 2.2 - Factory Pattern).
/// </summary>
public sealed class EmailNotificationService(ILogger<EmailNotificationService> logger) : INotificationService
{
    /// <inheritdoc />
    public NotificationChannel Channel => NotificationChannel.Email;

    /// <inheritdoc />
    public Task SendAsync(string recipient, string subject, string message, CancellationToken ct = default)
    {
        logger.LogInformation("[EMAIL] To: {Recipient} | Subject: {Subject} | Body: {Message}", recipient, subject, message);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Console notification implementation (Chapter 2.2 - Factory Pattern).
/// </summary>
public sealed class ConsoleNotificationService(ILogger<ConsoleNotificationService> logger) : INotificationService
{
    /// <inheritdoc />
    public NotificationChannel Channel => NotificationChannel.Console;

    /// <inheritdoc />
    public Task SendAsync(string recipient, string subject, string message, CancellationToken ct = default)
    {
        logger.LogInformation("[CONSOLE] To: {Recipient} | {Subject}: {Message}", recipient, subject, message);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Slack notification implementation (Chapter 2.2 - Factory Pattern).
/// </summary>
public sealed class SlackNotificationService(ILogger<SlackNotificationService> logger) : INotificationService
{
    /// <inheritdoc />
    public NotificationChannel Channel => NotificationChannel.Slack;

    /// <inheritdoc />
    public Task SendAsync(string recipient, string subject, string message, CancellationToken ct = default)
    {
        logger.LogInformation("[SLACK] Channel/User: {Recipient} | *{Subject}*: {Message}", recipient, subject, message);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Factory Pattern (Creational) implementation that selects the appropriate <see cref="INotificationService"/> at runtime (Chapter 2.2).
/// </summary>
public sealed class NotificationServiceFactory(
    EmailNotificationService emailService,
    ConsoleNotificationService consoleService,
    SlackNotificationService slackService) : INotificationServiceFactory
{
    /// <inheritdoc />
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => emailService,
        NotificationChannel.Console => consoleService,
        NotificationChannel.Slack => slackService,
        _ => throw new ArgumentOutOfRangeException(nameof(channel), $"Notification channel '{channel}' is not supported.")
    };
}

/// <summary>
/// CSV export strategy implementation (Chapter 2.2 - Strategy Pattern).
/// </summary>
public sealed class CsvReportExportStrategy : IReportExportStrategy
{
    /// <inheritdoc />
    public string FormatName => "CSV";

    /// <inheritdoc />
    public string ContentType => "text/csv";

    /// <inheritdoc />
    public string Render(IReadOnlyList<PaperReportRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("PaperId,Title,ConferenceAcronym,AuthorAffiliation,Status,AssignedReviewers,CompletedReviews,AverageScore");
        foreach (var r in rows)
        {
            var escapedTitle = r.Title.Replace("\"", "\"\"");
            var escapedAff = r.AuthorAffiliation.Replace("\"", "\"\"");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture,
                $"{r.PaperId},\"{escapedTitle}\",{r.ConferenceAcronym},\"{escapedAff}\",{r.Status},{r.AssignedReviewers},{r.CompletedReviews},{r.AverageScore:F2}");
        }
        return sb.ToString().TrimEnd();
    }
}

/// <summary>
/// JSON export strategy implementation (Chapter 2.2 - Strategy Pattern).
/// </summary>
public sealed class JsonReportExportStrategy : IReportExportStrategy
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    /// <inheritdoc />
    public string FormatName => "JSON";

    /// <inheritdoc />
    public string ContentType => "application/json";

    /// <inheritdoc />
    public string Render(IReadOnlyList<PaperReportRow> rows) =>
        JsonSerializer.Serialize(rows, Options);
}

/// <summary>
/// Observer Pattern (Behavioral) implementation that logs structured audit events when reviews are submitted (Chapter 2.2).
/// </summary>
public sealed class AuditLogReviewObserver(ILogger<AuditLogReviewObserver> logger) : IReviewObserver
{
    /// <inheritdoc />
    public Task OnReviewSubmittedAsync(Paper paper, Review review, int totalReviewsForPaper, CancellationToken ct = default)
    {
        logger.LogInformation(
            "[OBSERVER-AUDIT] Paper {PaperId} ('{Title}') received review #{ReviewCount}/2 with score {Score}/5. Current status: {Status}",
            paper.Id, paper.Title, totalReviewsForPaper, review.Score, paper.Status);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Observer Pattern (Behavioral) implementation that sends an email notification to the author once all 2 blind reviews are completed (Chapter 2.2).
/// </summary>
public sealed class AuthorDecisionEmailObserver(INotificationServiceFactory notificationFactory) : IReviewObserver
{
    /// <inheritdoc />
    public async Task OnReviewSubmittedAsync(Paper paper, Review review, int totalReviewsForPaper, CancellationToken ct = default)
    {
        if (totalReviewsForPaper >= Paper.RequiredReviewersCount)
        {
            var emailNotifier = notificationFactory.Create(NotificationChannel.Email);
            await emailNotifier.SendAsync(
                paper.AuthorEmail,
                $"[ConfHub] Final Peer Review Decision for Paper: {paper.Title}",
                $"Your paper '{paper.Title}' has completed {totalReviewsForPaper} blind peer reviews. Final decision: {paper.Status}.",
                ct);
        }
    }
}
