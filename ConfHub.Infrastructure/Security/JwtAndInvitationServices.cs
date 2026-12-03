using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Constants;
using ConfHub.Domain.Exceptions;
using ConfHub.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ConfHub.Infrastructure.Security;

/// <summary>
/// [THÀNH VIÊN 2 - AUTH &amp; SECURITY] Dịch vụ phát hành JWT Access Token (1 giờ) và Refresh Token (7 ngày) (Chương 5.2).
/// </summary>
public sealed class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    private const int AccessTokenLifetimeSeconds = 3600;
    private const int RefreshTokenLifetimeDays = 7;

    /// <inheritdoc />
    public (string AccessToken, int ExpiresInSeconds) GenerateAccessToken(UserAccountDto user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var jwtSection = configuration.GetSection("JwtSettings");
        var secret = jwtSection["Secret"] ?? "ConfHub_Default_Dev_Jwt_Secret_Key_At_Least_32_Bytes_Long_2026!";
        var issuer = jwtSection["Issuer"] ?? "ConfHub.API";
        var audience = jwtSection["Audience"] ?? "ConfHub.Client";

        var now = DateTime.UtcNow;
        var expires = now.AddSeconds(AccessTokenLifetimeSeconds);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("name", user.DisplayName),
            new("affiliation", user.Affiliation),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in user.Roles.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            claims.Add(new Claim("role", role));
            if (string.Equals(role, Roles.Chair, StringComparison.OrdinalIgnoreCase))
            {
                claims.Add(new Claim(Policies.PermissionClaimType, Policies.AssignReviewerPermission));
            }
        }

        foreach (var (type, value) in user.Claims)
        {
            if (!claims.Any(c => string.Equals(c.Type, type, StringComparison.OrdinalIgnoreCase) &&
                                 string.Equals(c.Value, value, StringComparison.Ordinal)))
            {
                claims.Add(new Claim(type, value));
            }
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return (tokenString, AccessTokenLifetimeSeconds);
    }

    /// <inheritdoc />
    public (string RawToken, string TokenHash, DateTime ExpiresAtUtc) GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(32);
        var rawToken = Base64UrlEncode(randomBytes);
        var tokenHash = HashRefreshToken(rawToken);
        var expiresAtUtc = DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays);

        return (rawToken, tokenHash, expiresAtUtc);
    }

    /// <inheritdoc />
    public string HashRefreshToken(string rawToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rawToken);
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    internal static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    internal static bool TryBase64UrlDecode(string input, out byte[] bytes)
    {
        bytes = [];
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var padded = input.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2:
                padded += "==";
                break;
            case 3:
                padded += "=";
                break;
            case 1:
                return false;
        }

        try
        {
            bytes = Convert.FromBase64String(padded);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

/// <summary>
/// [THÀNH VIÊN 4 - BLIND ASSIGNMENT &amp; INVITATION] Dịch vụ tạo và kiểm tra Liên kết mời phản biện
/// có chữ ký số HMAC-SHA256 chỉ dùng 1 lần (Chức năng đặc thù ĐT19 - Chương 5.6).
/// </summary>
public sealed class HmacInvitationTokenService(IConfiguration configuration) : IInvitationTokenService
{
    private const int DefaultExpirationDays = 7;

    /// <inheritdoc />
    public (string RawSignedToken, string TokenHash, DateTime ExpiresAtUtc) GenerateToken(Guid paperId, Guid reviewerId)
    {
        var issuedAt = DateTimeOffset.UtcNow;
        var expiresAt = issuedAt.AddDays(DefaultExpirationDays);

        var payload = new InvitationTokenPayload(
            paperId,
            reviewerId,
            issuedAt.ToUnixTimeSeconds(),
            expiresAt.ToUnixTimeSeconds());

        var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(payload);
        var body = JwtTokenService.Base64UrlEncode(jsonBytes);

        var signatureBytes = ComputeHmacSha256(body);
        var signature = JwtTokenService.Base64UrlEncode(signatureBytes);

        var rawSignedToken = $"{body}.{signature}";
        var tokenHash = ComputeSha256Hex(rawSignedToken);

        return (rawSignedToken, tokenHash, expiresAt.UtcDateTime);
    }

    /// <inheritdoc />
    public (InvitationTokenValidationResult Result, InvitationTokenPayload? Payload, string TokenHash) ValidateToken(string rawSignedToken)
    {
        if (string.IsNullOrWhiteSpace(rawSignedToken))
        {
            return (InvitationTokenValidationResult.InvalidSignature, null, string.Empty);
        }

        var tokenHash = ComputeSha256Hex(rawSignedToken);
        var parts = rawSignedToken.Split('.');
        if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
        {
            return (InvitationTokenValidationResult.InvalidSignature, null, tokenHash);
        }

        var body = parts[0];
        var signaturePart = parts[1];

        if (!JwtTokenService.TryBase64UrlDecode(signaturePart, out var providedSignature))
        {
            return (InvitationTokenValidationResult.InvalidSignature, null, tokenHash);
        }

        var expectedSignature = ComputeHmacSha256(body);

        // Always verify HMAC-SHA256 signature FIRST in constant time before decoding or checking expiration
        if (!CryptographicOperations.FixedTimeEquals(providedSignature, expectedSignature))
        {
            return (InvitationTokenValidationResult.InvalidSignature, null, tokenHash);
        }

        if (!JwtTokenService.TryBase64UrlDecode(body, out var payloadBytes))
        {
            return (InvitationTokenValidationResult.InvalidSignature, null, tokenHash);
        }

        InvitationTokenPayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize<InvitationTokenPayload>(payloadBytes);
        }
        catch (JsonException)
        {
            return (InvitationTokenValidationResult.InvalidSignature, null, tokenHash);
        }

        if (payload is null)
        {
            return (InvitationTokenValidationResult.InvalidSignature, null, tokenHash);
        }

        var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (nowUnix > payload.ExpiresAtUnixSeconds)
        {
            return (InvitationTokenValidationResult.Expired, payload, tokenHash);
        }

        return (InvitationTokenValidationResult.Valid, payload, tokenHash);
    }

    private byte[] ComputeHmacSha256(string body)
    {
        var secret = configuration["InvitationSettings:Secret"]
            ?? "ConfHub_Default_Dev_Invitation_Hmac_Secret_Key_32_Bytes_2026!";
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var bodyBytes = Encoding.UTF8.GetBytes(body);
        return HMACSHA256.HashData(keyBytes, bodyBytes);
    }

    private static string ComputeSha256Hex(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

/// <summary>
/// [THÀNH VIÊN 2 - AUTH &amp; SECURITY] Dịch vụ quản lý người dùng qua UserManager và RoleManager của ASP.NET Core Identity.
/// </summary>
public sealed class IdentityUserAccountService(
    UserManager<AppUser> userManager,
    RoleManager<AppRole> roleManager) : IUserAccountService
{
    /// <inheritdoc />
    public async Task<UserAccountDto> RegisterAsync(
        string email,
        string password,
        string displayName,
        string affiliation,
        string role,
        CancellationToken ct = default)
    {
        var normalizedEmail = email.Trim();
        var existing = await userManager.FindByEmailAsync(normalizedEmail);
        if (existing is not null)
        {
            throw new ConflictException($"A user account with email '{normalizedEmail}' already exists.");
        }

        var targetRole = string.IsNullOrWhiteSpace(role) ? Roles.Author : role.Trim();
        if (!await roleManager.RoleExistsAsync(targetRole))
        {
            var roleResult = await roleManager.CreateAsync(new AppRole { Name = targetRole });
            if (!roleResult.Succeeded)
            {
                var roleErrors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                throw new BusinessRuleException($"Failed to create role '{targetRole}': {roleErrors}");
            }
        }

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = normalizedEmail,
            Email = normalizedEmail,
            EmailConfirmed = true,
            DisplayName = displayName.Trim(),
            Affiliation = affiliation.Trim()
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            if (createResult.Errors.Any(e => e.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflictException($"A user account with email '{normalizedEmail}' already exists.");
            }

            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            throw new BusinessRuleException($"User registration failed: {errors}");
        }

        var addRoleResult = await userManager.AddToRoleAsync(user, targetRole);
        if (!addRoleResult.Succeeded)
        {
            var errors = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
            throw new BusinessRuleException($"Failed to assign role '{targetRole}': {errors}");
        }

        if (string.Equals(targetRole, Roles.Chair, StringComparison.OrdinalIgnoreCase))
        {
            await userManager.AddClaimAsync(user, new Claim(Policies.PermissionClaimType, Policies.AssignReviewerPermission));
        }

        return await BuildUserAccountDtoAsync(user);
    }

    /// <inheritdoc />
    public async Task<(UserAccountDto? User, string? PasswordHash)> FindByEmailWithHashAsync(string email, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return (null, null);
        }

        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            return (null, null);
        }

        var dto = await BuildUserAccountDtoAsync(user);
        return (dto, user.PasswordHash);
    }

    /// <inheritdoc />
    public async Task<UserAccountDto?> FindByIdAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null)
        {
            return null;
        }

        return await BuildUserAccountDtoAsync(user);
    }

    private async Task<UserAccountDto> BuildUserAccountDtoAsync(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var claims = await userManager.GetClaimsAsync(user);

        return new UserAccountDto(
            user.Id,
            user.Email ?? string.Empty,
            user.DisplayName,
            user.Affiliation,
            roles.ToList(),
            claims.Select(c => (c.Type, c.Value)).ToList());
    }
}
