using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace ConfHub.Infrastructure.Security;

/// <summary>
/// [THÀNH VIÊN 2 - AUTH &amp; SECURITY] Dịch vụ phát hành JWT Access Token (1 giờ) và Refresh Token (7 ngày) (Chương 5.2).
/// </summary>
public sealed class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    /// <inheritdoc />
    public (string AccessToken, int ExpiresInSeconds) GenerateAccessToken(UserAccountDto user)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // 1. Đọc JwtSettings:Secret, Issuer, Audience từ configuration.
        // 2. Tạo danh sách Claim: sub, email, name, affiliation, jti, và các role/permission claims.
        // 3. Ký token bằng HmacSha256 với hạn dùng 3600 giây (1 giờ).
        _ = configuration;
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt JwtTokenService.GenerateAccessToken(...)");
    }

    /// <inheritdoc />
    public (string RawToken, string TokenHash, DateTime ExpiresAtUtc) GenerateRefreshToken()
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // Sinh chuỗi ngẫu nhiên 32 byte (Base64Url), băm SHA-256 để lưu DB, hạn dùng 7 ngày.
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt JwtTokenService.GenerateRefreshToken()");
    }

    /// <inheritdoc />
    public string HashRefreshToken(string rawToken)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // Băm SHA-256 chuỗi rawToken.
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt JwtTokenService.HashRefreshToken(...)");
    }
}

/// <summary>
/// [THÀNH VIÊN 4 - BLIND ASSIGNMENT &amp; INVITATION] Dịch vụ tạo và kiểm tra Liên kết mời phản biện
/// có chữ ký số HMAC-SHA256 chỉ dùng 1 lần (Chức năng đặc thù ĐT19 - Chương 5.6).
/// </summary>
public sealed class HmacInvitationTokenService(IConfiguration configuration) : IInvitationTokenService
{
    /// <inheritdoc />
    public (string RawSignedToken, string TokenHash, DateTime ExpiresAtUtc) GenerateToken(Guid paperId, Guid reviewerId)
    {
        // TODO [Thành viên 4 (feature/m4-blind-assignment-invitation)]:
        // 1. Đóng gói InvitationTokenPayload(paperId, reviewerId, issuedAt, expiresAt) sang JSON rồi mã hóa Base64Url -> body.
        // 2. Ký HMACSHA256(secret, body) rồi mã hóa Base64Url -> signature.
        // 3. Ghép thành $"{body}.{signature}" và tính mã băm SHA-256 để lưu vào cột InvitationTokenHash.
        _ = configuration;
        throw new NotImplementedException("TODO [M4 - Blind Assignment & Invitation]: Cài đặt HmacInvitationTokenService.GenerateToken(...)");
    }

    /// <inheritdoc />
    public (InvitationTokenValidationResult Result, InvitationTokenPayload? Payload, string TokenHash) ValidateToken(string rawSignedToken)
    {
        // TODO [Thành viên 4 (feature/m4-blind-assignment-invitation)]:
        // 1. Tách chuỗi theo dấu chấm '.' (parts[0] là body, parts[1] là signature).
        // 2. BẮT BUỘC kiểm tra chữ ký HMAC-SHA256 TRƯỚC bằng CryptographicOperations.FixedTimeEquals.
        //    Nếu sai chữ ký trả về InvitationTokenValidationResult.InvalidSignature.
        // 3. Giải mã JSON payload và kiểm tra hạn dùng (ExpiresAtUnixSeconds).
        //    Nếu quá hạn trả về InvitationTokenValidationResult.Expired.
        // 4. Hợp lệ trả về InvitationTokenValidationResult.Valid kèm payload và tokenHash.
        throw new NotImplementedException("TODO [M4 - Blind Assignment & Invitation]: Cài đặt HmacInvitationTokenService.ValidateToken(...)");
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
    public Task<UserAccountDto> RegisterAsync(
        string email,
        string password,
        string displayName,
        string affiliation,
        string role,
        CancellationToken ct = default)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // Tạo AppUser qua userManager.CreateAsync(user, password), gán role qua userManager.AddToRoleAsync(user, role).
        _ = (userManager, roleManager);
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt IdentityUserAccountService.RegisterAsync(...)");
    }

    /// <inheritdoc />
    public Task<(UserAccountDto? User, string? PasswordHash)> FindByEmailWithHashAsync(string email, CancellationToken ct = default)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // Tìm user theo email và trả về UserAccountDto kèm PasswordHash.
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt FindByEmailWithHashAsync(...)");
    }

    /// <inheritdoc />
    public Task<UserAccountDto?> FindByIdAsync(Guid userId, CancellationToken ct = default)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // Tìm user theo userId.
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt FindByIdAsync(...)");
    }
}
