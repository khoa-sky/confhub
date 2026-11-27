using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;

namespace ConfHub.Application.DTOs;

/// <summary>
/// Normalized pagination parameters (Chapter 4).
/// </summary>
public readonly record struct PageRequest(int Page, int PageSize)
{
    /// <summary>Maximum allowed page size.</summary>
    public const int MaxPageSize = 100;

    /// <summary>Normalizes raw page and pageSize query parameters.</summary>
    public static PageRequest Of(int page, int pageSize) =>
        new(Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize));

    /// <summary>Number of rows to skip in SQL.</summary>
    public int Skip => (Page - 1) * PageSize;
}

/// <summary>
/// Standardized paginated response wrapper (Chapter 4).
/// </summary>
public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    /// <summary>Total number of pages available.</summary>
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

/// <summary>
/// Represents an authenticated user account summary in the Application layer.
/// </summary>
public record UserAccountDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Affiliation,
    IReadOnlyList<string> Roles,
    IReadOnlyList<(string Type, string Value)> Claims);

/// <summary>
/// Token pair returned upon successful login or refresh token rotation (Chapter 5).
/// </summary>
public record AuthTokensDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    string TokenType,
    UserAccountDto User);

/// <summary>
/// Conference response DTO.
/// </summary>
public record ConferenceDto(
    Guid Id,
    string Acronym,
    string Name,
    string Description,
    DateTime SubmissionDeadlineUtc,
    DateTime CreatedAtUtc);

/// <summary>
/// Full paper DTO visible to the Program Chair and the paper's own Author.
/// </summary>
public record PaperDetailDto(
    Guid Id,
    Guid ConferenceId,
    Guid AuthorId,
    string AuthorName,
    string AuthorEmail,
    string AuthorAffiliation,
    string Title,
    string Abstract,
    string Keywords,
    string ManuscriptUrl,
    string Status,
    DateTime SubmittedAtUtc);

/// <summary>
/// Blind paper DTO visible to assigned Reviewers (Topic 19: hides AuthorId, AuthorName, AuthorEmail, and AuthorAffiliation).
/// </summary>
public record BlindPaperDto(
    Guid Id,
    Guid ConferenceId,
    string Title,
    string Abstract,
    string Keywords,
    string ManuscriptUrl,
    string Status,
    DateTime SubmittedAtUtc);

/// <summary>
/// Review assignment and one-time invitation response DTO.
/// </summary>
public record ReviewAssignmentDto(
    Guid Id,
    Guid PaperId,
    string PaperTitle,
    Guid ReviewerId,
    string ReviewerName,
    string ReviewerEmail,
    string ReviewerAffiliation,
    string Status,
    bool IsInvitationUsed,
    DateTime InvitationExpiresAtUtc,
    DateTime AssignedAtUtc,
    string? OneTimeInvitationToken = null,
    string? OneTimeInvitationUrl = null);

/// <summary>
/// Blind review response DTO for Authors (hides ReviewerId, ReviewerName, and ConfidentialCommentsForChair).
/// </summary>
public record AnonymousReviewDto(
    Guid Id,
    Guid PaperId,
    int ReviewerIndex,
    int Score,
    string Recommendation,
    string CommentsForAuthor,
    DateTime ReviewedAtUtc);

/// <summary>
/// Full review response DTO for Program Chair (includes reviewer identity and confidential comments).
/// </summary>
public record ChairReviewDto(
    Guid Id,
    Guid ReviewAssignmentId,
    Guid PaperId,
    Guid ReviewerId,
    string ReviewerName,
    int Score,
    string Recommendation,
    string CommentsForAuthor,
    string ConfidentialCommentsForChair,
    DateTime ReviewedAtUtc);

/// <summary>
/// Dapper aggregation row for conference paper &amp; review summary report (Chapter 4.2).
/// </summary>
public record PaperReportRow(
    Guid PaperId,
    string Title,
    string ConferenceAcronym,
    string AuthorAffiliation,
    string Status,
    int AssignedReviewers,
    int CompletedReviews,
    double AverageScore);

/// <summary>
/// Extension methods for manual Entity-to-DTO mapping (Chapter 4.4).
/// </summary>
public static class MappingExtensions
{
    /// <summary>Maps a <see cref="Conference"/> entity to <see cref="ConferenceDto"/>.</summary>
    public static ConferenceDto ToDto(this Conference c) =>
        new(c.Id, c.Acronym, c.Name, c.Description, c.SubmissionDeadlineUtc, c.CreatedAtUtc);

    /// <summary>Maps a <see cref="Paper"/> entity to full <see cref="PaperDetailDto"/>.</summary>
    public static PaperDetailDto ToDetailDto(this Paper p) =>
        new(p.Id, p.ConferenceId, p.AuthorId, p.AuthorName, p.AuthorEmail, p.AuthorAffiliation,
            p.Title, p.Abstract, p.Keywords, p.ManuscriptUrl, p.Status.ToString(), p.SubmittedAtUtc);

    /// <summary>Maps a <see cref="Paper"/> entity to <see cref="BlindPaperDto"/> (strips author identity and affiliation).</summary>
    public static BlindPaperDto ToBlindDto(this Paper p) =>
        new(p.Id, p.ConferenceId, p.Title, p.Abstract, p.Keywords, p.ManuscriptUrl, p.Status.ToString(), p.SubmittedAtUtc);

    /// <summary>Maps a <see cref="ReviewAssignment"/> entity to <see cref="ReviewAssignmentDto"/>.</summary>
    public static ReviewAssignmentDto ToDto(this ReviewAssignment a, string paperTitle, string? rawToken = null, string? url = null) =>
        new(a.Id, a.PaperId, paperTitle, a.ReviewerId, a.ReviewerName, a.ReviewerEmail, a.ReviewerAffiliation,
            a.Status.ToString(), a.IsInvitationUsed, a.InvitationExpiresAtUtc, a.AssignedAtUtc, rawToken, url);

    /// <summary>Maps a <see cref="Review"/> entity to <see cref="AnonymousReviewDto"/> for blind review visibility.</summary>
    public static AnonymousReviewDto ToAnonymousDto(this Review r, int index) =>
        new(r.Id, r.PaperId, index, r.Score, r.Recommendation.ToString(), r.CommentsForAuthor, r.ReviewedAtUtc);
}
