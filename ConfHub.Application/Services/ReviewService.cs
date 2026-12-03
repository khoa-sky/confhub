using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;
using ConfHub.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConfHub.Application.Services;

/// <summary>Command for submitting a blind peer review.</summary>
public record SubmitReviewCommand(
    Guid PaperId,
    Guid ReviewerId,
    int Score,
    string CommentsForAuthor,
    string? ConfidentialCommentsForChair);

/// <summary>
/// [OOP-4 - BLIND REVIEW, OBSERVER &amp; STRATEGY PATTERNS] Service for submitting blind peer reviews,
/// automatically finalizing paper decisions and triggering Observer Pattern when 2 reviews are completed,
/// and exporting conference reports via Strategy Pattern.
/// </summary>
public sealed class ReviewService(
    IPaperRepository papers,
    IReviewAssignmentRepository assignments,
    IReviewRepository reviews,
    IEnumerable<IReviewObserver> observers,
    IEnumerable<IReportExportStrategy> exportStrategies,
    IPaperReportQuery reportQuery,
    IUnitOfWork unitOfWork,
    ILogger<ReviewService> logger)
{
    /// <summary>
    /// Submits a blind peer review score and comments for a paper.
    /// When the paper receives 2 completed reviews, automatically finalizes Accepted/Rejected status and notifies all IReviewObserver instances.
    /// </summary>
    public async Task<AnonymousReviewDto> SubmitReviewAsync(SubmitReviewCommand cmd, CancellationToken ct = default)
    {
        var paper = await papers.GetByIdAsync(cmd.PaperId, ct)
            ?? throw new NotFoundException($"Paper with ID '{cmd.PaperId}' was not found.");

        var paperAssignments = await assignments.GetByPaperIdAsync(cmd.PaperId, ct);
        var assignment = paperAssignments.FirstOrDefault(a => a.ReviewerId == cmd.ReviewerId)
            ?? throw new ForbiddenAccessException("You are not assigned as a reviewer for this paper.");

        if (assignment.Status != InvitationStatus.Accepted)
        {
            throw new BusinessRuleException("You must accept the one-time review invitation before submitting a review.");
        }

        if (await reviews.ExistsByAssignmentIdAsync(assignment.Id, ct))
        {
            throw new ConflictException("A review has already been submitted for this assignment.");
        }

        var review = Review.Create(
            assignment.Id,
            paper.Id,
            cmd.ReviewerId,
            cmd.Score,
            cmd.CommentsForAuthor,
            cmd.ConfidentialCommentsForChair);

        reviews.Add(review);

        var existingReviews = await reviews.GetByPaperIdAsync(paper.Id, ct);
        var allReviews = existingReviews.Any(r => r.Id == review.Id)
            ? existingReviews.ToList()
            : [.. existingReviews, review];

        var totalReviewsForPaper = allReviews.Count;
        if (totalReviewsForPaper >= Paper.RequiredReviewersCount)
        {
            var allScores = allReviews.Select(r => r.Score).ToList();
            paper.FinalizeDecisionFromReviews(allScores);
        }

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Reviewer {ReviewerId} submitted blind review {ReviewId} (score {Score}) for paper {PaperId}. Total reviews: {TotalReviews}. Paper status: {PaperStatus}",
            cmd.ReviewerId, review.Id, review.Score, paper.Id, totalReviewsForPaper, paper.Status);

        foreach (var observer in observers)
        {
            await observer.OnReviewSubmittedAsync(paper, review, totalReviewsForPaper, ct);
        }

        return review.ToAnonymousDto(totalReviewsForPaper);
    }

    /// <summary>
    /// Retrieves anonymized blind reviews for a paper (Author sees Reviewer #1, Reviewer #2 without reviewer identity or confidential comments).
    /// </summary>
    public async Task<IReadOnlyList<AnonymousReviewDto>> GetAnonymousReviewsForPaperAsync(
        Guid paperId,
        Guid requestingUserId,
        bool isChair,
        CancellationToken ct = default)
    {
        var paper = await papers.GetByIdAsync(paperId, ct)
            ?? throw new NotFoundException($"Paper with ID '{paperId}' was not found.");

        if (!isChair && paper.AuthorId != requestingUserId)
        {
            throw new ForbiddenAccessException("You are not authorized to view reviews for this paper.");
        }

        var paperReviews = await reviews.GetByPaperIdAsync(paperId, ct);
        return paperReviews
            .OrderBy(r => r.ReviewedAtUtc)
            .Select((r, idx) => r.ToAnonymousDto(idx + 1))
            .ToList();
    }

    /// <summary>Retrieves full review details (including reviewer identity and confidential comments) for the Program Chair.</summary>
    public async Task<IReadOnlyList<ChairReviewDto>> GetFullReviewsForChairAsync(Guid paperId, CancellationToken ct = default)
    {
        _ = await papers.GetByIdAsync(paperId, ct)
            ?? throw new NotFoundException($"Paper with ID '{paperId}' was not found.");

        var paperReviews = await reviews.GetByPaperIdAsync(paperId, ct);
        var paperAssignments = await assignments.GetByPaperIdAsync(paperId, ct);
        var reviewerNamesByAssignment = paperAssignments.ToDictionary(a => a.Id, a => a.ReviewerName);

        return paperReviews
            .OrderBy(r => r.ReviewedAtUtc)
            .Select(r => new ChairReviewDto(
                r.Id,
                r.ReviewAssignmentId,
                r.PaperId,
                r.ReviewerId,
                reviewerNamesByAssignment.GetValueOrDefault(r.ReviewAssignmentId, "Unknown Reviewer"),
                r.Score,
                r.Recommendation.ToString(),
                r.CommentsForAuthor,
                r.ConfidentialCommentsForChair,
                r.ReviewedAtUtc))
            .ToList();
    }

    /// <summary>Alias for <see cref="GetFullReviewsForChairAsync"/>.</summary>
    public Task<IReadOnlyList<ChairReviewDto>> GetChairReviewsForPaperAsync(Guid paperId, CancellationToken ct = default) =>
        GetFullReviewsForChairAsync(paperId, ct);

    /// <summary>Retrieves the aggregated conference paper review summary report via Dapper.</summary>
    public async Task<IReadOnlyList<PaperReportRow>> GetPaperReviewReportAsync(
        int minCompletedReviews = 0,
        CancellationToken ct = default)
    {
        return await reportQuery.GetPaperReviewSummaryAsync(Math.Max(0, minCompletedReviews), ct);
    }

    /// <summary>Alias for <see cref="GetPaperReviewReportAsync"/>.</summary>
    public Task<IReadOnlyList<PaperReportRow>> GetPaperReportAsync(
        int minCompletedReviews = 0,
        CancellationToken ct = default) =>
        GetPaperReviewReportAsync(minCompletedReviews, ct);

    /// <summary>Exports the conference summary report to CSV or JSON using the Strategy Pattern.</summary>
    public async Task<(string Content, string ContentType, string FileName)> ExportReportAsync(
        string format,
        int minCompletedReviews = 0,
        CancellationToken ct = default)
    {
        var normalizedFormat = (format ?? string.Empty).Trim();
        var strategy = exportStrategies.FirstOrDefault(s =>
            string.Equals(s.FormatName, normalizedFormat, StringComparison.OrdinalIgnoreCase))
            ?? throw new BusinessRuleException($"Unsupported report export format '{format}'. Supported formats are CSV and JSON.");

        var rows = await GetPaperReviewReportAsync(minCompletedReviews, ct);
        var content = strategy.Render(rows);
        var extension = strategy.FormatName.ToLowerInvariant();
        var fileName = $"confhub-papers-report.{extension}";

        return (content, strategy.ContentType, fileName);
    }

    /// <summary>Alias for <see cref="ExportReportAsync"/>.</summary>
    public Task<(string Content, string ContentType, string FileName)> ExportPaperReportAsync(
        string format,
        int minCompletedReviews = 0,
        CancellationToken ct = default) =>
        ExportReportAsync(format, minCompletedReviews, ct);
}
