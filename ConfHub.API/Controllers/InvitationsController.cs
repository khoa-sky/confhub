using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ConfHub.Application.DTOs;
using ConfHub.Application.Services;
using ConfHub.Domain.Constants;
using ConfHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ConfHub.API.Controllers;

/// <summary>Request DTO for assigning a blind reviewer to a paper.</summary>
public sealed class AssignReviewerRequest
{
    /// <summary>Target paper ID.</summary>
    [Required]
    public Guid PaperId { get; init; }

    /// <summary>Reviewer user ID.</summary>
    [Required]
    public Guid ReviewerId { get; init; }

    /// <summary>Notification channel to deliver the one-time invitation link (Email, Console, Slack).</summary>
    public NotificationChannel NotificationChannel { get; init; } = NotificationChannel.Email;
}

/// <summary>Request DTO for responding to a one-time HMAC review invitation link.</summary>
public sealed class RespondToInvitationRequest
{
    /// <summary>Signed HMAC-SHA256 one-time invitation token (base64url(payload).base64url(signature)).</summary>
    [Required(ErrorMessage = "InvitationToken không được để trống.")]
    public string InvitationToken { get; init; } = string.Empty;

    /// <summary>True to accept the review assignment, false to decline.</summary>
    public bool Accept { get; init; } = true;
}

/// <summary>
/// Endpoints for Program Chair blind reviewer assignment and one-time HMAC-SHA256 invitation link consumption (Member 4 - Topic 19 Special Feature).
/// </summary>
[ApiController]
[Route("api/invitations")]
public sealed class InvitationsController(ReviewAssignmentService assignmentService) : ControllerBase
{
    /// <summary>
    /// Program Chair assigns a blind reviewer to a paper and generates a one-time HMAC-SHA256 invitation link.
    /// Enforces Topic 19 rules: max 2 reviewers per paper, and Reviewer Affiliation != Author Affiliation.
    /// </summary>
    [HttpPost("assign")]
    [Authorize(Policy = Policies.CanAssignReviewer)]
    [ProducesResponseType(typeof(ReviewAssignmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReviewAssignmentDto>> AssignReviewer(
        [FromBody] AssignReviewerRequest req,
        CancellationToken ct)
    {
        var dto = await assignmentService.AssignReviewerAsync(
            new AssignReviewerCommand(req.PaperId, req.ReviewerId, req.NotificationChannel),
            ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    /// <summary>
    /// Consumes a one-time HMAC-SHA256 invitation link to accept or decline a blind review assignment.
    /// Reusing the same token a second time returns 409 Conflict; tampered or expired tokens return 400 Bad Request.
    /// </summary>
    [HttpPost("respond")]
    [AllowAnonymous]
    [EnableRateLimiting("invitation")]
    [ProducesResponseType(typeof(ReviewAssignmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReviewAssignmentDto>> Respond(
        [FromBody] RespondToInvitationRequest req,
        CancellationToken ct)
    {
        var dto = await assignmentService.RespondToInvitationAsync(
            new RespondToInvitationCommand(req.InvitationToken, req.Accept),
            ct);
        return Ok(dto);
    }

    /// <summary>Lists all review assignments and invitation statuses for a specific paper (Chair only).</summary>
    [HttpGet("paper/{paperId:guid}")]
    [Authorize(Policy = Policies.ChairOnly)]
    [ProducesResponseType(typeof(IReadOnlyList<ReviewAssignmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReviewAssignmentDto>>> GetByPaper(Guid paperId, CancellationToken ct) =>
        Ok(await assignmentService.GetAssignmentsByPaperAsync(paperId, ct));

    /// <summary>Lists all review assignments assigned to the currently authenticated reviewer.</summary>
    [HttpGet("my-assignments")]
    [Authorize(Roles = $"{Roles.Reviewer},{Roles.Chair}")]
    [ProducesResponseType(typeof(IReadOnlyList<ReviewAssignmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReviewAssignmentDto>>> GetMyAssignments(CancellationToken ct)
    {
        var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        var reviewerId = Guid.TryParse(sub, out var id) ? id : Guid.Empty;
        return Ok(await assignmentService.GetAssignmentsForReviewerAsync(reviewerId, ct));
    }
}
