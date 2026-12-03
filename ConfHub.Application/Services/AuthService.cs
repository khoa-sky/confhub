using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Constants;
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
    /// <summary>
    /// Đăng ký tài khoản mới (Author, Reviewer, Chair) có lưu kèm Đơn vị công tác (Affiliation).
    /// </summary>
    public Task<AuthTokensDto> RegisterAsync(RegisterUserCommand command, CancellationToken ct = default)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // 1. Kiểm tra command.Affiliation không được rỗng (nếu rỗng ném BusinessRuleException).
        // 2. Kiểm tra Role hợp lệ (Chair, Author, Reviewer).
        // 3. Gọi userAccounts.RegisterAsync(...) để lưu user với mật khẩu băm Argon2id.
        // 4. Phát hành cặp AccessToken (JWT) + RefreshToken, lưu bản băm RefreshToken vào DB qua refreshTokens.Add(...) + unitOfWork.SaveChangesAsync(ct).
        _ = (userAccounts, passwordHasher, jwtTokens, refreshTokens, unitOfWork, logger);
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt AuthService.RegisterAsync(...)");
    }

    /// <summary>
    /// Đăng nhập bằng Email và Mật khẩu (kiểm tra bằng Argon2id), trả về cặp JWT Access Token + Refresh Token.
    /// </summary>
    public Task<AuthTokensDto> LoginAsync(LoginCommand command, CancellationToken ct = default)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // 1. Tìm user theo email qua userAccounts.FindByEmailWithHashAsync(...).
        // 2. Kiểm tra mật khẩu bằng passwordHasher.Verify(command.Password, passwordHash).
        // 3. Nếu sai email hoặc sai mật khẩu -> Ném CÙNG một lỗi UnauthorizedAccessException("Email hoặc mật khẩu không đúng.").
        // 4. Phát hành cặp AccessToken + RefreshToken mới.
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt AuthService.LoginAsync(...)");
    }

    /// <summary>
    /// Xoay vòng Refresh Token (Refresh Token Rotation) và phát hiện dùng lại token cũ (Replay Detection - Chương 5.2.7).
    /// </summary>
    public Task<AuthTokensDto> RefreshAsync(RefreshTokenCommand command, CancellationToken ct = default)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // 1. Băm command.RefreshToken và tìm bản ghi trong refreshTokens.FindByHashAsync(...).
        // 2. Nếu stored.IsRevoked == true (Token cũ bị mang ra dùng lại!) -> Gọi refreshTokens.RevokeAllForUserAsync(...) để thu hồi cả phiên và ném UnauthorizedAccessException.
        // 3. Nếu stored.IsExpired(DateTime.UtcNow) -> Ném UnauthorizedAccessException.
        // 4. Gọi stored.Revoke(DateTime.UtcNow) để hủy token hiện tại (chỉ dùng 1 lần) và phát cặp token mới.
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt AuthService.RefreshAsync(...)");
    }

    /// <summary>
    /// Lấy thông tin tài khoản của người dùng hiện tại theo userId từ JWT claims.
    /// </summary>
    public async Task<UserAccountDto> MeAsync(Guid userId, CancellationToken ct = default)
    {
        var userDto = await userAccounts.FindByIdAsync(userId, ct);
        if (userDto is null)
        {
            throw new BusinessRuleException($"User with id {userId} not found.");
        }
        return userDto;
    }

    /// <summary>
    /// Hủy đăng ký (revoke refresh token) cho người dùng hiện tại.
    /// </summary>
    public Task LogoutAsync(RefreshTokenCommand command, CancellationToken ct = default)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // 1. Băm refresh token và tìm bản ghi trong DB.
        // 2. Nếu token tồn tại và chưa bị thu hồi -> đánh dấu IsRevoked = true và SaveChangesAsync.
        // 3. Nếu token không tồn tại -> throwBusinessRuleException("Refresh token không hợp lệ").
        _ = (command, ct);
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt AuthService.LogoutAsync(...)");
    }
}
