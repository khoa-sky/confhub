using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Interfaces;
using ConfHub.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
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

    [Fact]
    public void Argon2Hash_AndVerify_WithCorrectPassword_ReturnsTrue()
    {
        // Arrange
        var hasher = new Argon2PasswordHasher();
        const string password = "Password123!";

        // Act
        var storedHash = hasher.Hash(password);
        var isValid = hasher.Verify(password, storedHash);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(storedHash));
        Assert.Contains(":", storedHash);
        Assert.True(isValid);
    }

    [Fact]
    public void Argon2Verify_WithWrongPassword_ReturnsFalse()
    {
        // Arrange
        var hasher = new Argon2PasswordHasher();
        var storedHash = hasher.Hash("Password123!");

        // Act
        var isValid = hasher.Verify("WrongPassword999!", storedHash);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void HmacInvitationToken_GenerateAndValidate_WithValidToken_ReturnsValidResult()
    {
        // Arrange
        var config = CreateTestConfiguration();
        var service = new HmacInvitationTokenService(config);
        var paperId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();

        // Act
        var (rawToken, tokenHash, _) = service.GenerateToken(paperId, reviewerId);
        var (result, payload, validatedHash) = service.ValidateToken(rawToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.Valid, result);
        Assert.NotNull(payload);
        Assert.Equal(paperId, payload!.PaperId);
        Assert.Equal(reviewerId, payload.ReviewerId);
        Assert.Equal(tokenHash, validatedHash);
    }

    [Fact]
    public void HmacInvitationToken_Validate_WhenSignatureTampered_ReturnsInvalidSignature()
    {
        // Arrange
        var config = CreateTestConfiguration();
        var service = new HmacInvitationTokenService(config);
        var (rawToken, _, _) = service.GenerateToken(Guid.NewGuid(), Guid.NewGuid());
        var parts = rawToken.Split('.');
        var tamperedSig = parts[1][..^1] + (parts[1][^1] == 'A' ? 'B' : 'A');
        var tamperedToken = $"{parts[0]}.{tamperedSig}";

        // Act
        var (result, payload, _) = service.ValidateToken(tamperedToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.InvalidSignature, result);
        Assert.Null(payload);
    }

    [Fact]
    public void HmacInvitationToken_Validate_WhenExpired_ReturnsExpiredResult()
    {
        // Arrange
        const string secret = "Test_Invitation_Hmac_Secret_Key_At_Least_32_Bytes_2026!";
        var config = CreateTestConfiguration(secret);
        var service = new HmacInvitationTokenService(config);

        var expiredPayload = new InvitationTokenPayload(
            Guid.NewGuid(),
            Guid.NewGuid(),
            IssuedAtUnixSeconds: DateTimeOffset.UtcNow.AddDays(-10).ToUnixTimeSeconds(),
            ExpiresAtUnixSeconds: DateTimeOffset.UtcNow.AddSeconds(-60).ToUnixTimeSeconds());

        var body = Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(expiredPayload))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var sigBytes = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body));
        var signature = Convert.ToBase64String(sigBytes)
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var rawExpiredToken = $"{body}.{signature}";

        // Act
        var (result, payload, _) = service.ValidateToken(rawExpiredToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.Expired, result);
        Assert.NotNull(payload);
    }

    private static IConfiguration CreateTestConfiguration(
        string secret = "Test_Invitation_Hmac_Secret_Key_At_Least_32_Bytes_2026!") =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["InvitationSettings:Secret"] = secret,
                ["JwtSettings:Secret"] = "Test_Jwt_Secret_Key_At_Least_32_Bytes_Long_For_Unit_Tests_2026!",
                ["JwtSettings:Issuer"] = "ConfHub.API",
                ["JwtSettings:Audience"] = "ConfHub.Client"
            })
            .Build();

    // TODO [Thành viên 2 (feature/m2-auth-security)]:
    // Viết thêm các Unit Test cho AuthService theo mẫu Arrange - Act - Assert:
    // 3. Login_WithInvalidPassword_ThrowsUnauthorizedAccessException()
    // 4. Refresh_WhenTokenAlreadyRevoked_RevokesAllUserTokensAndThrowsUnauthorized()
}
