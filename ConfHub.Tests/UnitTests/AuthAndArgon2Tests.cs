using ConfHub.Application.DTOs;
using ConfHub.Application.Services;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;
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
        var signatureBytes = Convert.FromBase64String(parts[1].Replace('-', '+').Replace('_', '/') + new string('=', (4 - parts[1].Length % 4) % 4));
        signatureBytes[0] ^= 1;
        var tamperedSig = Convert.ToBase64String(signatureBytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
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

    private AuthService CreateAuthService() => new(
        _userAccounts.Object, _passwordHasher.Object, _jwtTokens.Object,
        _refreshTokens.Object, _unitOfWork.Object, NullLogger<AuthService>.Instance);

    private static UserAccountDto CreateUser() => new(Guid.NewGuid(), "author@example.test",
        "Test Author", "Test University", ["Author"], []);

    [Fact]
    public async Task Login_WhenPasswordInvalid_ThrowsUnauthorizedWithoutSavingTokens()
    {
        // Arrange
        var user = CreateUser();
        _userAccounts.Setup(x => x.FindByEmailWithHashAsync(user.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((user, "stored-hash"));
        _passwordHasher.Setup(x => x.Verify("wrong", "stored-hash")).Returns(false);
        // Act
        var action = () => CreateAuthService().LoginAsync(new LoginCommand(user.Email, "wrong"));
        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(action);
        _refreshTokens.Verify(x => x.Add(It.IsAny<RefreshTokenRecord>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Refresh_WhenTokenAlreadyRevoked_RevokesAllSessionsAndRejectsReuse()
    {
        // Arrange
        var token = RefreshTokenRecord.Create(Guid.NewGuid(), "hash", DateTime.UtcNow.AddDays(1));
        token.Revoke(DateTime.UtcNow);
        _jwtTokens.Setup(x => x.HashRefreshToken("old-token")).Returns("hash");
        _refreshTokens.Setup(x => x.FindByHashAsync("hash", It.IsAny<CancellationToken>())).ReturnsAsync(token);
        // Act
        var action = () => CreateAuthService().RefreshAsync(new RefreshTokenCommand("old-token"));
        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(action);
        _refreshTokens.Verify(x => x.RevokeAllForUserAsync(token.UserId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _refreshTokens.Verify(x => x.Add(It.IsAny<RefreshTokenRecord>()), Times.Never);
    }

    [Fact]
    public async Task Refresh_WhenTokenValid_RevokesOldTokenAndStoresReplacement()
    {
        // Arrange
        var user = CreateUser();
        var token = RefreshTokenRecord.Create(user.Id, "old-hash", DateTime.UtcNow.AddDays(1));
        _jwtTokens.Setup(x => x.HashRefreshToken("old-token")).Returns("old-hash");
        _refreshTokens.Setup(x => x.FindByHashAsync("old-hash", It.IsAny<CancellationToken>())).ReturnsAsync(token);
        _userAccounts.Setup(x => x.FindByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _jwtTokens.Setup(x => x.GenerateAccessToken(user)).Returns(("access", 3600));
        _jwtTokens.Setup(x => x.GenerateRefreshToken()).Returns(("replacement", "new-hash", DateTime.UtcNow.AddDays(7)));
        // Act
        var result = await CreateAuthService().RefreshAsync(new RefreshTokenCommand("old-token"));
        // Assert
        Assert.True(token.IsRevoked);
        Assert.Equal("replacement", result.RefreshToken);
        _refreshTokens.Verify(x => x.Add(It.Is<RefreshTokenRecord>(t => t.TokenHash == "new-hash" && t.UserId == user.Id)), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Refresh_WhenTokenExpired_RevokesTokenAndRejectsWithoutIssuingReplacement()
    {
        // Arrange
        var user = CreateUser();
        var token = RefreshTokenRecord.Create(user.Id, "expired-hash", DateTime.UtcNow.AddMinutes(-1));
        _jwtTokens.Setup(x => x.HashRefreshToken("expired-token")).Returns("expired-hash");
        _refreshTokens.Setup(x => x.FindByHashAsync("expired-hash", It.IsAny<CancellationToken>())).ReturnsAsync(token);
        // Act
        var action = () => CreateAuthService().RefreshAsync(new RefreshTokenCommand("expired-token"));
        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(action);
        Assert.True(token.IsRevoked);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _refreshTokens.Verify(x => x.Add(It.IsAny<RefreshTokenRecord>()), Times.Never);
        _refreshTokens.Verify(x => x.RevokeAllForUserAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenRoleIsNotAllowed_ThrowsBusinessRuleExceptionWithoutCreatingUser()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "new@example.test", "Password123!", "New User", "Test University", "Administrator");
        // Act
        var action = () => CreateAuthService().RegisterAsync(command);
        // Assert
        await Assert.ThrowsAsync<BusinessRuleException>(action);
        _userAccounts.Verify(x => x.RegisterAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _refreshTokens.Verify(x => x.Add(It.IsAny<RefreshTokenRecord>()), Times.Never);
    }

    [Fact]
    public async Task Logout_WhenRefreshTokenProvided_RevokesMatchingToken()
    {
        // Arrange
        var user = CreateUser();
        var token = RefreshTokenRecord.Create(user.Id, "logout-hash", DateTime.UtcNow.AddDays(1));
        _jwtTokens.Setup(x => x.HashRefreshToken("logout-token")).Returns("logout-hash");
        _refreshTokens.Setup(x => x.FindByHashAsync("logout-hash", It.IsAny<CancellationToken>())).ReturnsAsync(token);
        // Act
        await CreateAuthService().LogoutAsync(user.Id, "logout-token");
        // Assert
        Assert.True(token.IsRevoked);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _refreshTokens.Verify(x => x.RevokeAllForUserAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact]
    public async Task GetCurrentUser_WhenUserExists_ReturnsUserDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expectedUser = new UserAccountDto(userId, "author@example.test",
            "Test Author", "Test University", ["Author"], []);
        _userAccounts.Setup(x => x.FindByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(expectedUser);

        // Act
        var result = await CreateAuthService().GetCurrentUserAsync(userId, It.IsAny<CancellationToken>());

        // Assert
        Assert.Equal(expectedUser.Id, result.Id);
        Assert.Equal(expectedUser.Email, result.Email);
        Assert.Equal(expectedUser.DisplayName, result.DisplayName);
    }

    [Fact]
    public async Task GetCurrentUser_WhenUserNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userAccounts.Setup(x => x.FindByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync((UserAccountDto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => CreateAuthService().GetCurrentUserAsync(userId, It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task Logout_WhenTokenValid_RevokesToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var refreshToken = "valid-refresh-token";
        var tokenHash = JwtHash(refreshToken);
        _jwtTokens.Setup(x => x.HashRefreshToken(refreshToken)).Returns(tokenHash);
        var token = RefreshTokenRecord.Create(userId, tokenHash, DateTime.UtcNow.AddDays(1));
        _refreshTokens.Setup(x => x.FindByHashAsync(tokenHash, It.IsAny<CancellationToken>())).ReturnsAsync(token);
        _userAccounts.Setup(x => x.FindByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(CreateUser());

        // Act
        await CreateAuthService().LogoutAsync(userId, refreshToken, It.IsAny<CancellationToken>());

        // Assert
        Assert.True(token.IsRevoked);
    }

    [Fact]
    public async Task Logout_WhenTokenNotProvided_RevokesAllUserTokens()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _refreshTokens.Setup(x => x.FindByHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((RefreshTokenRecord?)null);
        _userAccounts.Setup(x => x.FindByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(CreateUser());

        // Act
        await CreateAuthService().LogoutAsync(userId, null, It.IsAny<CancellationToken>());

        // Assert
        _refreshTokens.Verify(x => x.RevokeAllForUserAsync(userId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static string JwtHash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
}
