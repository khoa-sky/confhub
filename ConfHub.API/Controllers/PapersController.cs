using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ConfHub.Application.DTOs;
using ConfHub.Application.Services;
using ConfHub.Application.Validation;
using ConfHub.Domain.Constants;
using ConfHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfHub.API.Controllers;

/// <summary>Request DTO for creating a new conference.</summary>
public sealed class CreateConferenceRequest
{
    /// <summary>Short acronym of the conference (e.g., "DTHU-ICCS 2026").</summary>
    [Required(ErrorMessage = "Conference acronym is required.")]
    [StringLength(50)]
    public string Acronym { get; init; } = string.Empty;

    /// <summary>Full conference name.</summary>
    [Required(ErrorMessage = "Conference name is required.")]
    [StringLength(250)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Call-for-papers description.</summary>
    [StringLength(2000)]
    public string Description { get; init; } = string.Empty;

    /// <summary>Submission deadline in UTC (must be in the future).</summary>
    [FutureDate]
    public DateTime SubmissionDeadlineUtc { get; init; } = DateTime.UtcNow.AddDays(30);
}

/// <summary>Request DTO for submitting a new paper.</summary>
public sealed class SubmitPaperRequest
{
    /// <summary>Target conference ID.</summary>
    [Required]
    public Guid ConferenceId { get; init; }

    /// <summary>Paper title.</summary>
    [Required(ErrorMessage = "Paper title is required.")]
    [StringLength(300)]
    public string Title { get; init; } = string.Empty;

    /// <summary>Scientific abstract.</summary>
    [Required(ErrorMessage = "Paper abstract is required.")]
    [StringLength(4000)]
    public string Abstract { get; init; } = string.Empty;

    /// <summary>Comma-separated keywords.</summary>
    [StringLength(500)]
    public string Keywords { get; init; } = string.Empty;

    /// <summary>Anonymized PDF manuscript URL.</summary>
    [StringLength(500)]
    public string ManuscriptUrl { get; init; } = "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf";
}

/// <summary>Request DTO for updating an existing paper submission.</summary>
public sealed class UpdatePaperRequest
{
    /// <summary>Updated paper title.</summary>
    [Required(ErrorMessage = "Paper title is required.")]
    [StringLength(300)]
    public string Title { get; init; } = string.Empty;

    /// <summary>Updated scientific abstract.</summary>
    [Required(ErrorMessage = "Paper abstract is required.")]
    [StringLength(4000)]
    public string Abstract { get; init; } = string.Empty;

    /// <summary>Updated keywords.</summary>
    [StringLength(500)]
    public string Keywords { get; init; } = string.Empty;

    /// <summary>Updated anonymized PDF manuscript URL.</summary>
    [StringLength(500)]
    public string ManuscriptUrl { get; init; } = string.Empty;
}

/// <summary>
/// Endpoints for managing conferences and scientific paper submissions with pagination,
/// IDOR protection, and Blind Review anonymized views (Member 3 - Chapters 3 &amp; 4).
/// </summary>
[ApiController]
[Route("api/papers")]
public sealed class PapersController(PaperService paperService) : ControllerBase
{
    /// <summary>Lists all open and past conferences.</summary>
    [HttpGet("conferences")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ConferenceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ConferenceDto>>> GetConferences(CancellationToken ct) =>
        Ok(await paperService.GetConferencesAsync(ct));

    /// <summary>Creates a new academic conference (Chair only).</summary>
    [HttpPost("conferences")]
    [Authorize(Policy = Policies.ChairOnly)]
    [ProducesResponseType(typeof(ConferenceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConferenceDto>> CreateConference(
        [FromBody] CreateConferenceRequest req,
        CancellationToken ct)
    {
        var dto = await paperService.CreateConferenceAsync(
            new CreateConferenceCommand(req.Acronym, req.Name, req.Description, req.SubmissionDeadlineUtc),
            ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    /// <summary>
    /// Searches and paginates submitted papers using IQueryable filter -> order -> skip/take.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{Roles.Author},{Roles.Chair}")]
    [ProducesResponseType(typeof(PagedResult<PaperDetailDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PaperDetailDto>>> GetAll(
        [FromQuery] Guid? conferenceId,
        [FromQuery] PaperStatus? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default) =>
        Ok(await paperService.SearchPapersAsync(
            new GetPapersQuery(conferenceId, status, search, page, pageSize, User.IsInRole(Roles.Chair) ? null : GetCurrentUserId()),
            ct));

    /// <summary>
    /// Retrieves full paper details by ID (Chair or the paper's own Author; enforces OWASP A01 IDOR protection).
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(PaperDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaperDetailDto>> GetById(Guid id, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var isChair = User.IsInRole(Roles.Chair);
        return Ok(await paperService.GetPaperByIdForAuthorOrChairAsync(id, userId, isChair, ct));
    }

    /// <summary>
    /// Retrieves an anonymized Blind Review view of a paper for an assigned Reviewer (hides AuthorName, AuthorEmail, and AuthorAffiliation).
    /// </summary>
    [HttpGet("{id:guid}/blind-view")]
    [Authorize(Roles = $"{Roles.Reviewer},{Roles.Chair}")]
    [ProducesResponseType(typeof(BlindPaperDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BlindPaperDto>> GetBlindView(Guid id, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var isChair = User.IsInRole(Roles.Chair);
        return Ok(await paperService.GetBlindPaperForReviewerAsync(id, userId, isChair, ct));
    }

    /// <summary>
    /// Submits a new scientific paper (Author or Chair). Automatically records the Author's Affiliation from JWT claims.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{Roles.Author},{Roles.Chair}")]
    [ProducesResponseType(typeof(PaperDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaperDetailDto>> Submit([FromBody] SubmitPaperRequest req, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var email = User.FindFirstValue("email") ?? User.FindFirstValue(ClaimTypes.Email) ?? "author@confhub.local";
        var name = User.FindFirstValue("name") ?? email;
        var affiliation = User.FindFirstValue("affiliation") ?? "Unknown Affiliation";

        var dto = await paperService.SubmitPaperAsync(
            new SubmitPaperCommand(
                req.ConferenceId,
                userId,
                name,
                email,
                affiliation,
                req.Title,
                req.Abstract,
                req.Keywords,
                req.ManuscriptUrl),
            ct);

        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    /// <summary>
    /// Updates a paper submission if owned by the current Author and still in Submitted status.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{Roles.Author},{Roles.Chair}")]
    [ProducesResponseType(typeof(PaperDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaperDetailDto>> Update(
        Guid id,
        [FromBody] UpdatePaperRequest req,
        CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var isChair = User.IsInRole(Roles.Chair);
        var dto = await paperService.UpdatePaperAsync(
            new UpdatePaperCommand(id, userId, isChair, req.Title, req.Abstract, req.Keywords, req.ManuscriptUrl),
            ct);
        return Ok(dto);
    }

    /// <summary>
    /// Deletes a paper submission.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{Roles.Author},{Roles.Chair}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var isChair = User.IsInRole(Roles.Chair);
        await paperService.DeletePaperAsync(id, userId, isChair, ct);
        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}
