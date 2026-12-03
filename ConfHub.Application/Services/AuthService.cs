using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Constants;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Exceptions;
using ConfHub.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConfHub.Application.Services;

/// <summary>Lệnh đăng ký tài khoản mới.</summary>
public record RegisterUserCommand(
    string Email,
    string Password,
    string DisplayName,
    string Affiliation,
    string Role = Roles.Author);

/// <summary>Lệnh đăng nhập.</summary>
public record LoginCommand(string Email, string Password);

/// <summary>Lệnh làm mới cặp token bằng Refresh Token.</summary>
public record RefreshTokenCommand(string RefreshToken);

/// <summary>
/// [THÀNH VIÊN 2 - AUTH &amp; SECURITY] Dịch vụ xử lý Đăng ký, Đăng nhập Argon2id,
/// phát hành JWT và Xoay vòng Refresh Token (Chương 5).
/// </summary>
public sealed class AuthService(
    IUserAccountService userAccounts,
    IArgon2PasswordHasher passwordHasher,
    IJwtTokenService jwtTokens,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    ILogger<AuthService> logger)
{
    private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        Roles.Chair,
        Roles.Author,
        Roles.Reviewer
    };

    /// <summary>
    /// Đăng ký tài khoản mới (Author, Reviewer, Chair) có lưu kèm Đơn vị công tác (Affiliation).
    /// </summary>
    public async Task<AuthTokensDto> RegisterAsync(RegisterUserCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Email))
        {
            throw new BusinessRuleException("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(command.Password))
        {
            throw new BusinessRuleException("Password is required.");
        }

        if (string.IsNullOrWhiteSpace(command.DisplayName))
        {
            throw new BusinessRuleException("DisplayName is required.");
        }

        if (string.IsNullOrWhiteSpace(command.Affiliation))
        {
            throw new BusinessRuleException("Affiliation is required for Conflict-of-Interest validation.");
        }

        var rawRole = string.IsNullOrWhiteSpace(command.Role) ? Roles.Author : command.Role.Trim();
        if (!AllowedRoles.Contains(rawRole))
        {
            throw new BusinessRuleException($"Invalid role '{rawRole}'. Allowed roles are: Chair, Author, Reviewer.");
        }

        var normalizedRole = AllowedRoles.First(r => string.Equals(r, rawRole, StringComparison.OrdinalIgnoreCase));

        var user = await userAccounts.RegisterAsync(
            command.Email.Trim(),
            command.Password,
            command.DisplayName.Trim(),
            command.Affiliation.Trim(),
            normalizedRole,
            ct);

        logger.LogInformation("Registered new user {UserId} ({Email}) with role {Role} and affiliation '{Affiliation}'.",
            user.Id, user.Email, normalizedRole, user.Affiliation);

        return await IssueTokensForUserAsync(user, ct);
    }

    /// <summary>
    /// Đăng nhập bằng Email và Mật khẩu (kiểm tra bằng Argon2id), trả về cặp JWT Access Token + Refresh Token.
    /// </summary>
    public async Task<AuthTokensDto> LoginAsync(LoginCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.Password))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var (user, passwordHash) = await userAccounts.FindByEmailWithHashAsync(command.Email.Trim(), ct);
        if (user is null || string.IsNullOrWhiteSpace(passwordHash) || !passwordHasher.Verify(command.Password, passwordHash))
        {
            logger.LogWarning("Failed login attempt for email '{Email}'.", command.Email);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        logger.LogInformation("User {UserId} ({Email}) logged in successfully.", user.Id, user.Email);
        return await IssueTokensForUserAsync(user, ct);
    }

    /// <summary>
    /// Xoay vòng Refresh Token (Refresh Token Rotation) và phát hiện dùng lại token cũ (Replay Detection - Chương 5.2.7).
    /// </summary>
    public async Task<AuthTokensDto> RefreshAsync(RefreshTokenCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.RefreshToken))
        {
            throw new UnauthorizedAccessException("Refresh token is required.");
        }

        var tokenHash = jwtTokens.HashRefreshToken(command.RefreshToken.Trim());
        var stored = await refreshTokens.FindByHashAsync(tokenHash, ct);
        if (stored is null)
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        var now = DateTime.UtcNow;

        if (stored.IsRevoked)
        {
            logger.LogWarning("Detected reuse of revoked refresh token {TokenId} for user {UserId}. Revoking all active user tokens.",
                stored.Id, stored.UserId);
            await refreshTokens.RevokeAllForUserAsync(stored.UserId, now, ct);
            await unitOfWork.SaveChangesAsync(ct);
            throw new UnauthorizedAccessException("Refresh token has already been used or revoked. All active sessions have been terminated.");
        }

        if (stored.IsExpired(now))
        {
            stored.Revoke(now);
            await unitOfWork.SaveChangesAsync(ct);
            throw new UnauthorizedAccessException("Refresh token has expired.");
        }

        var user = await userAccounts.FindByIdAsync(stored.UserId, ct);
        if (user is null)
        {
            throw new UnauthorizedAccessException("User account associated with this refresh token was not found.");
        }

        stored.Revoke(now);
        return await IssueTokensForUserAsync(user, ct);
    }

    /// <summary>
    /// Alias cho <see cref="RefreshAsync"/> phục vụ tương thích tên hàm RefreshTokenAsync.
    /// </summary>
    public Task<AuthTokensDto> RefreshTokenAsync(RefreshTokenCommand command, CancellationToken ct = default) =>
        RefreshAsync(command, ct);

    /// <summary>
    /// Lấy thông tin tài khoản người dùng đang đăng nhập (`GET /api/auth/me`).
    /// </summary>
    public async Task<UserAccountDto> GetCurrentUserAsync(Guid userId, CancellationToken ct = default)
    {
        if (userId == Guid.Empty)
        {
            throw new UnauthorizedAccessException("Authenticated user ID is missing or invalid.");
        }

        var user = await userAccounts.FindByIdAsync(userId, ct);
        if (user is null)
        {
            throw new NotFoundException($"User with ID '{userId}' was not found.");
        }

        return user;
    }

    /// <summary>
    /// Đăng xuất và thu hồi Refresh Token hiện tại hoặc toàn bộ phiên của người dùng (`POST /api/auth/logout`).
    /// </summary>
    public async Task LogoutAsync(Guid userId, string? refreshToken, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            var tokenHash = jwtTokens.HashRefreshToken(refreshToken.Trim());
            var stored = await refreshTokens.FindByHashAsync(tokenHash, ct);
            if (stored is not null && stored.UserId == userId && !stored.IsRevoked)
            {
                stored.Revoke(now);
            }
        }
        else if (userId != Guid.Empty)
        {
            await refreshTokens.RevokeAllForUserAsync(userId, now, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
        logger.LogInformation("User {UserId} logged out and revoked refresh token.", userId);
    }

    private async Task<AuthTokensDto> IssueTokensForUserAsync(UserAccountDto user, CancellationToken ct)
    {
        var (accessToken, expiresInSeconds) = jwtTokens.GenerateAccessToken(user);
        var (rawRefreshToken, refreshTokenHash, expiresAtUtc) = jwtTokens.GenerateRefreshToken();

        var record = RefreshTokenRecord.Create(user.Id, refreshTokenHash, expiresAtUtc);
        refreshTokens.Add(record);
        await unitOfWork.SaveChangesAsync(ct);

        return new AuthTokensDto(
            AccessToken: accessToken,
            RefreshToken: rawRefreshToken,
            ExpiresIn: expiresInSeconds,
            TokenType: "Bearer",
            User: user);
    }
}
