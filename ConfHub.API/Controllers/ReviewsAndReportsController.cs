using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using ConfHub.Application.DTOs;
using ConfHub.Application.Services;
using ConfHub.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfHub.API.Controllers;

/// <summary>Request DTO for submitting a blind review for an assigned paper.</summary>
public sealed class SubmitReviewRequest
{
    /// <summary>Numeric score from 1 (Strong Reject) to 5 (Strong Accept).</summary>
    [Range(1, 5, ErrorMessage = "Điểm phản biện phải nằm trong khoảng từ 1 đến 5.")]
    public int Score { get; init; }

    /// <summary>Constructive feedback shared anonymously with the paper author.</summary>
    [Required(ErrorMessage = "Nhận xét dành cho tác giả không được để trống.")]
    [StringLength(4000)]
    public string CommentsForAuthor { get; init; } = string.Empty;

    /// <summary>Confidential comments visible only to the Program Chair.</summary>
    [StringLength(4000)]
    public string? ConfidentialCommentsForChair { get; init; }
}

/// <summary>
/// Endpoints for submitting and viewing blind peer reviews (Member 5 - Topic 19).
/// </summary>
[ApiController]
[Route("api/papers/{paperId:guid}/reviews")]
[Authorize]
public sealed class ReviewsController(ReviewService reviewService) : ControllerBase
{
    /// <summary>
    /// Submits a blind peer review for a paper (Reviewer only; requires Accepted one-time invitation).
    /// When the 2nd review is submitted, automatically transitions paper status to Accepted or Rejected and notifies observers.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = Roles.Reviewer)]
    [ProducesResponseType(typeof(AnonymousReviewDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AnonymousReviewDto>> SubmitReview(
        Guid paperId,
        [FromBody] SubmitReviewRequest req,
        CancellationToken ct)
    {
        var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        var reviewerId = Guid.TryParse(sub, out var id) ? id : Guid.Empty;

        var dto = await reviewService.SubmitReviewAsync(
            new SubmitReviewCommand(paperId, reviewerId, req.Score, req.CommentsForAuthor, req.ConfidentialCommentsForChair),
            ct);

        return StatusCode(StatusCodes.Status201Created, dto);
    }

    /// <summary>
    /// Retrieves anonymized blind reviews for a paper (Author sees Reviewer #1, Reviewer #2 without reviewer names or confidential remarks).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AnonymousReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AnonymousReviewDto>>> GetAnonymousReviews(
        Guid paperId,
        CancellationToken ct)
    {
        var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userId = Guid.TryParse(sub, out var id) ? id : Guid.Empty;
        var isChair = User.IsInRole(Roles.Chair);

        return Ok(await reviewService.GetAnonymousReviewsForPaperAsync(paperId, userId, isChair, ct));
    }

    /// <summary>
    /// Retrieves unmasked reviews including reviewer names and confidential remarks (Program Chair only).
    /// </summary>
    [HttpGet("chair-view")]
    [Authorize(Policy = Policies.ChairOnly)]
    [ProducesResponseType(typeof(IReadOnlyList<ChairReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ChairReviewDto>>> GetFullReviewsForChair(
        Guid paperId,
        CancellationToken ct) =>
        Ok(await reviewService.GetFullReviewsForChairAsync(paperId, ct));
}

/// <summary>
/// Endpoints for conference reporting using Dapper parameterized SQL and Strategy Pattern export (Member 5 - Chapter 4.2 &amp; 2.2).
/// </summary>
[ApiController]
[Route("api/reports")]
[Authorize(Policy = Policies.ChairOnly)]
public sealed class ReportsController(ReviewService reviewService) : ControllerBase
{
    /// <summary>
    /// Retrieves the conference paper &amp; review summary report using Dapper raw SQL (LEFT JOIN, GROUP BY, HAVING).
    /// </summary>
    [HttpGet("papers")]
    [ProducesResponseType(typeof(IReadOnlyList<PaperReportRow>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PaperReportRow>>> GetPaperSummaryReport(
        [FromQuery] int minCompletedReviews = 0,
        CancellationToken ct = default) =>
        Ok(await reviewService.GetPaperReviewReportAsync(minCompletedReviews, ct));

    /// <summary>
    /// Exports the conference summary report using the Strategy Pattern (format = "CSV" or "JSON").
    /// </summary>
    [HttpGet("papers/export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExportPaperSummaryReport(
        [FromQuery] string format = "CSV",
        [FromQuery] int minCompletedReviews = 0,
        CancellationToken ct = default)
    {
        var (content, contentType, fileName) = await reviewService.ExportReportAsync(format, minCompletedReviews, ct);
        return File(Encoding.UTF8.GetBytes(content), contentType, fileName);
    }
}
