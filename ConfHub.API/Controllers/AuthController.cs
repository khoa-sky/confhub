using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ConfHub.Application.DTOs;
using ConfHub.Application.Services;
using ConfHub.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ConfHub.API.Controllers;

/// <summary>Request DTO for registering a new user account.</summary>
public sealed class RegisterRequest
{
    /// <summary>User email address.</summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(200)]
    public string Email { get; init; } = string.Empty;

    /// <summary>User password (minimum 8 chars, uppercase, lowercase, digit).</summary>
    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
    public string Password { get; init; } = string.Empty;

    /// <summary>Full display name.</summary>
    [Required(ErrorMessage = "DisplayName is required.")]
    [StringLength(150)]
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>Institutional affiliation/organization (required for Conflict-of-Interest validation in Topic 19).</summary>
    [Required(ErrorMessage = "Affiliation is required.")]
    [StringLength(200)]
    public string Affiliation { get; init; } = string.Empty;

    /// <summary>User role: Author, Reviewer, or Chair.</summary>
    [StringLength(30)]
    public string Role { get; init; } = Roles.Author;
}

/// <summary>Request DTO for logging in.</summary>
public sealed class LoginRequest
{
    /// <summary>Registered email address.</summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    /// <summary>Account password.</summary>
    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; init; } = string.Empty;
}

/// <summary>Request DTO for rotating a refresh token.</summary>
public sealed class RefreshTokenRequest
{
    /// <summary>One-time refresh token issued during login or previous refresh.</summary>
    [Required(ErrorMessage = "RefreshToken is required.")]
    public string RefreshToken { get; init; } = string.Empty;
}

/// <summary>Request DTO for logging out and revoking a refresh token.</summary>
public sealed class LogoutRequest
{
    /// <summary>Optional refresh token to revoke.</summary>
    public string? RefreshToken { get; init; }
}

/// <summary>
/// Authentication endpoints supporting Argon2id password verification, JWT issuance,
/// Refresh Token rotation with reuse detection, and Rate Limiting (Member 2 - Chapter 5).
/// </summary>
[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    /// <summary>
    /// Registers a new user account (Author, Reviewer, or Chair) with Argon2id password hashing.
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthTokensDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthTokensDto>> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        var result = await authService.RegisterAsync(
            new RegisterUserCommand(req.Email, req.Password, req.DisplayName, req.Affiliation, req.Role),
            ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Authenticates a user and returns a short-lived JWT access token (1 hour) and rotatable refresh token (7 days).
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthTokensDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthTokensDto>> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var result = await authService.LoginAsync(new LoginCommand(req.Email, req.Password), ct);
        return Ok(result);
    }

    /// <summary>
    /// Rotates a refresh token. Reusing an already consumed refresh token revokes the entire user session (401).
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthTokensDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthTokensDto>> Refresh([FromBody] RefreshTokenRequest req, CancellationToken ct)
    {
        var result = await authService.RefreshAsync(new RefreshTokenCommand(req.RefreshToken), ct);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves the currently authenticated user's profile and roles (`GET /api/auth/me`).
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserAccountDto>> GetMe(CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var user = await authService.GetCurrentUserAsync(userId, ct);
        return Ok(user);
    }

    /// <summary>
    /// Logs out the current user and revokes the provided refresh token (`POST /api/auth/logout`).
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest? req, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        await authService.LogoutAsync(userId, req?.RefreshToken, ct);
        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}
