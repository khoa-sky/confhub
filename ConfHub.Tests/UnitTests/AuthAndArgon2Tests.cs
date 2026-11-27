using ConfHub.Application.Interfaces;
using ConfHub.Domain.Interfaces;
using Moq;

namespace ConfHub.Tests.UnitTests;

/// <summary>
/// [THÀNH VIÊN 2 - AUTH &amp; SECURITY] Bộ kiểm thử đơn vị (Unit Test) với xUnit + Moq
/// cho Argon2id Password Hasher, Đăng nhập JWT và Xoay vòng Refresh Token (Chương 5 &amp; 6).
/// </summary>
public sealed class AuthAndArgon2Tests
{
    private readonly Mock<IUserAccountService> _userAccounts = new();
    private readonly Mock<IArgon2PasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenService> _jwtTokens = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokens = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    // TODO [Thành viên 2 (feature/m2-auth-security)]:
    // Viết tối thiểu 4 Unit Test theo mẫu Arrange - Act - Assert:
    // 1. Argon2Hash_AndVerify_WithCorrectPassword_ReturnsTrue()
    // 2. Argon2Verify_WithWrongPassword_ReturnsFalse()
    // 3. Login_WithInvalidPassword_ThrowsUnauthorizedAccessException()
    // 4. Refresh_WhenTokenAlreadyRevoked_RevokesAllUserTokensAndThrowsUnauthorized()
}
