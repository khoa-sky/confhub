using ConfHub.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfHub.API.Controllers;

/// <summary>Public user summary DTO returned for reviewer assignment dropdowns.</summary>
public sealed record UserSummaryDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Affiliation,
    IReadOnlyList<string> Roles);

/// <summary>
/// User lookup endpoints for Program Chair reviewer assignment (BE-1).
/// </summary>
[ApiController]
[Route("api/users")]
[Authorize(Policy = Policies.ChairOnly)]
public sealed class UsersController : ControllerBase
{
    /// <summary>
    /// Lists users filtered by role (e.g., ?role=Reviewer) for Chair assignment dropdowns.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserSummaryDto>), StatusCodes.Status200OK)]
    public Task<ActionResult<IReadOnlyList<UserSummaryDto>>> GetUsers(
        [FromQuery] string? role = null,
        CancellationToken ct = default)
    {
        // TODO [BE-1]: Query ASP.NET Core Identity users filtered by role (no PasswordHash) and return UserSummaryDto list.
        throw new NotImplementedException("TODO [BE-1]: Implement GET /api/users?role=Reviewer");
    }
}
