using ConfHub.Domain.Constants;
using ConfHub.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
public sealed class UsersController(UserManager<AppUser> userManager) : ControllerBase
{
    /// <summary>
    /// Lists users filtered by role (e.g., ?role=Reviewer) for Chair assignment dropdowns.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserSummaryDto>>> GetUsers(
        [FromQuery] string? role = null,
        CancellationToken ct = default)
    {
        IList<AppUser> users;
        if (!string.IsNullOrWhiteSpace(role))
        {
            users = await userManager.GetUsersInRoleAsync(role.Trim());
        }
        else
        {
            users = await userManager.Users.AsNoTracking().ToListAsync(ct);
        }

        var result = new List<UserSummaryDto>(users.Count);
        foreach (var user in users.OrderBy(u => u.DisplayName, StringComparer.OrdinalIgnoreCase))
        {
            var roles = await userManager.GetRolesAsync(user);
            result.Add(new UserSummaryDto(
                user.Id,
                user.Email ?? string.Empty,
                user.DisplayName,
                user.Affiliation,
                roles.ToList()));
        }

        return Ok(result);
    }
}
