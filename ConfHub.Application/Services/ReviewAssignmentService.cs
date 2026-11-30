using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;
using ConfHub.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConfHub.Application.Services;

/// <summary>Command for assigning a blind reviewer to a paper (Chair).</summary>
public record AssignReviewerCommand(
    Guid PaperId,
    Guid ReviewerId,
    NotificationChannel NotificationChannel = NotificationChannel.Email);

/// <summary>Command for responding (Accept / Decline) to a one-time review invitation link.</summary>
public record RespondToInvitationCommand(
    string InvitationToken,
    bool Accept);

/// <summary>
/// [OOP-3 - BLIND ASSIGNMENT &amp; ONE-TIME INVITATION] Service for assigning blind reviewers
/// and processing HMAC-SHA256 signed one-time invitation links (Topic 19 Special Feature).
/// </summary>
public sealed class ReviewAssignmentService(
    IPaperRepository papers,
    IReviewAssignmentRepository assignments,
    IUserAccountService userAccounts,
    IInvitationTokenService invitationTokens,
    INotificationServiceFactory notificationFactory,
    IUnitOfWork unitOfWork,
    ILogger<ReviewAssignmentService> logger)
{
    private const string InvitationBaseUrl = "http://localhost:8080/invitations/respond?token=";

    /// <summary>
    /// Assigns a blind reviewer to a paper and generates a one-time HMAC-SHA256 invitation link.
    /// Enforces Topic 19 rules:
    /// - No duplicate reviewer assignment for the same paper (409 Conflict).
    /// - Maximum 2 active reviewers per paper (409 Conflict).
    /// - Reviewer cannot have the same affiliation as the author (400 Bad Request).
    /// </summary>
    public async Task<ReviewAssignmentDto> AssignReviewerAsync(AssignReviewerCommand cmd, CancellationToken ct = default)
    {
        var paper = await papers.GetByIdAsync(cmd.PaperId, ct)
            ?? throw new NotFoundException($"Paper '{cmd.PaperId}' was not found.");

        var reviewer = await userAccounts.FindByIdAsync(cmd.ReviewerId, ct)
            ?? throw new NotFoundException($"Reviewer user '{cmd.ReviewerId}' was not found.");

        if (await assignments.ExistsAsync(cmd.PaperId, cmd.ReviewerId, ct))
        {
            throw new ConflictException($"Reviewer '{reviewer.Email}' is already assigned to paper '{paper.Title}'.");
        }

        var currentActiveCount = await assignments.CountActiveByPaperIdAsync(cmd.PaperId, ct);
        paper.EnsureCanAssignReviewer(reviewer.Id, reviewer.Affiliation, currentActiveCount);

        var (rawSignedToken, tokenHash, expiresAtUtc) = invitationTokens.GenerateToken(paper.Id, reviewer.Id);

        var assignment = ReviewAssignment.Create(
            paper.Id,
            reviewer.Id,
            reviewer.DisplayName,
            reviewer.Email,
            reviewer.Affiliation,
            tokenHash,
            expiresAtUtc);

        assignments.Add(assignment);
        paper.MarkUnderReview();

        await unitOfWork.SaveChangesAsync(ct);

        var invitationUrl = $"{InvitationBaseUrl}{Uri.EscapeDataString(rawSignedToken)}";

        var notifier = notificationFactory.Create(cmd.NotificationChannel);
        await notifier.SendAsync(
            reviewer.Email,
            $"[ConfHub] Blind Review Invitation: {paper.Title}",
            $"You have been invited to review '{paper.Title}'. One-time invitation link (valid until {expiresAtUtc:u}): {invitationUrl}",
            ct);

        logger.LogInformation(
            "Assigned blind reviewer {ReviewerId} ({ReviewerAffiliation}) to paper {PaperId} via channel {Channel}",
            reviewer.Id, reviewer.Affiliation, paper.Id, cmd.NotificationChannel);

        return assignment.ToDto(paper.Title, rawSignedToken, invitationUrl);
    }

    /// <summary>
    /// Validates and consumes a one-time HMAC-SHA256 review invitation link.
    /// Verifies the HMAC-SHA256 signature FIRST, then checks expiration, and finally checks IsInvitationUsed in DB.
    /// </summary>
    public async Task<ReviewAssignmentDto> RespondToInvitationAsync(RespondToInvitationCommand cmd, CancellationToken ct = default)
    {
        var (validationResult, _, tokenHash) = invitationTokens.ValidateToken(cmd.InvitationToken);

        if (validationResult == InvitationTokenValidationResult.InvalidSignature)
        {
            throw new BusinessRuleException("Invalid or tampered one-time invitation token signature.");
        }

        if (validationResult == InvitationTokenValidationResult.Expired)
        {
            throw new BusinessRuleException("One-time invitation token has expired.");
        }

        var assignment = await assignments.GetByTokenHashAsync(tokenHash, ct)
            ?? throw new NotFoundException("Review invitation record was not found.");

        assignment.ConsumeOneTimeInvitation(cmd.Accept, DateTime.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);

        var paper = await papers.GetByIdAsync(assignment.PaperId, ct);
        var paperTitle = paper?.Title ?? string.Empty;

        logger.LogInformation(
            "Reviewer {ReviewerId} responded to one-time invitation for paper {PaperId}: Status={Status}",
            assignment.ReviewerId, assignment.PaperId, assignment.Status);

        return assignment.ToDto(paperTitle);
    }

    /// <summary>Lists all review assignments for a specific paper (Chair).</summary>
    public Task<IReadOnlyList<ReviewAssignmentDto>> GetAssignmentsForPaperAsync(Guid paperId, CancellationToken ct = default) =>
        GetAssignmentsByPaperAsync(paperId, ct);

    /// <summary>Lists all review assignments for a specific paper (Chair).</summary>
    public async Task<IReadOnlyList<ReviewAssignmentDto>> GetAssignmentsByPaperAsync(Guid paperId, CancellationToken ct = default)
    {
        var paper = await papers.GetByIdAsync(paperId, ct)
            ?? throw new NotFoundException($"Paper '{paperId}' was not found.");

        var list = await assignments.GetByPaperIdAsync(paperId, ct);
        return list.Select(a => a.ToDto(paper.Title)).ToList();
    }

    /// <summary>Lists all review assignments assigned to the current reviewer.</summary>
    public Task<IReadOnlyList<ReviewAssignmentDto>> GetMyAssignmentsAsync(Guid reviewerId, CancellationToken ct = default) =>
        GetAssignmentsForReviewerAsync(reviewerId, ct);

    /// <summary>Lists all review assignments assigned to the current reviewer.</summary>
    public async Task<IReadOnlyList<ReviewAssignmentDto>> GetAssignmentsForReviewerAsync(Guid reviewerId, CancellationToken ct = default)
    {
        var list = await assignments.GetByReviewerIdAsync(reviewerId, ct);
        var results = new List<ReviewAssignmentDto>(list.Count);

        foreach (var assignment in list)
        {
            var paper = await papers.GetByIdAsync(assignment.PaperId, ct);
            results.Add(assignment.ToDto(paper?.Title ?? string.Empty));
        }

        return results;
    }
}
