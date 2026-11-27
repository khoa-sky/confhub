using ConfHub.Application.DTOs;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;

namespace ConfHub.Application.Interfaces;

/// <summary>
/// Abstraction for Argon2id password hashing and constant-time verification (Chapter 5.1).
/// </summary>
public interface IArgon2PasswordHasher
{
    /// <summary>Hashes a plaintext password using Argon2id with a random 16-byte salt.</summary>
    string Hash(string password);

    /// <summary>Verifies a plaintext password against a stored base64(salt):base64(hash) string in constant time.</summary>
    bool Verify(string password, string storedHash);
}

/// <summary>
/// Abstraction for generating JWT access tokens and cryptographic refresh tokens (Chapter 5.2).
/// </summary>
public interface IJwtTokenService
{
    /// <summary>Generates a signed JWT access token containing user claims, roles, and affiliation.</summary>
    (string AccessToken, int ExpiresInSeconds) GenerateAccessToken(UserAccountDto user);

    /// <summary>Generates a cryptographically secure random refresh token and its SHA-256 hash.</summary>
    (string RawToken, string TokenHash, DateTime ExpiresAtUtc) GenerateRefreshToken();

    /// <summary>Computes the SHA-256 hash of a raw refresh token string.</summary>
    string HashRefreshToken(string rawToken);
}

/// <summary>
/// Result of validating a signed HMAC one-time invitation token.
/// </summary>
public enum InvitationTokenValidationResult
{
    /// <summary>Signature is valid and token has not expired.</summary>
    Valid = 0,

    /// <summary>Signature is invalid, tampered with, or malformed.</summary>
    InvalidSignature = 1,

    /// <summary>Signature is valid, but the embedded expiration timestamp has passed.</summary>
    Expired = 2
}

/// <summary>
/// Payload extracted from a verified HMAC one-time review invitation token.
/// </summary>
public record InvitationTokenPayload(Guid PaperId, Guid ReviewerId, long IssuedAtUnixSeconds, long ExpiresAtUnixSeconds);

/// <summary>
/// Abstraction for generating and verifying HMAC-SHA256 signed one-time review invitation links (Topic 19 Special Feature).
/// </summary>
public interface IInvitationTokenService
{
    /// <summary>Generates a signed base64url(payload).base64url(signature) invitation token and its SHA-256 storage hash.</summary>
    (string RawSignedToken, string TokenHash, DateTime ExpiresAtUtc) GenerateToken(Guid paperId, Guid reviewerId);

    /// <summary>Verifies the HMAC-SHA256 signature FIRST, then checks expiration, and computes the storage hash.</summary>
    (InvitationTokenValidationResult Result, InvitationTokenPayload? Payload, string TokenHash) ValidateToken(string rawSignedToken);
}

/// <summary>
/// Identity user management abstraction to keep Application layer independent of ASP.NET Core Identity.
/// </summary>
public interface IUserAccountService
{
    /// <summary>Registers a new user account with Argon2id password hashing and role assignment.</summary>
    Task<UserAccountDto> RegisterAsync(
        string email,
        string password,
        string displayName,
        string affiliation,
        string role,
        CancellationToken ct = default);

    /// <summary>Finds a user account by email address.</summary>
    Task<(UserAccountDto? User, string? PasswordHash)> FindByEmailWithHashAsync(string email, CancellationToken ct = default);

    /// <summary>Finds a user account by unique identifier.</summary>
    Task<UserAccountDto?> FindByIdAsync(Guid userId, CancellationToken ct = default);
}

/// <summary>
/// Dapper read-only report query contract (Chapter 4.2).
/// </summary>
public interface IPaperReportQuery
{
    /// <summary>Executes a parameterized raw SQL query with LEFT JOIN and GROUP BY to summarize conference papers and reviews.</summary>
    Task<IReadOnlyList<PaperReportRow>> GetPaperReviewSummaryAsync(
        int minCompletedReviews = 0,
        CancellationToken ct = default);
}

/// <summary>
/// Notification service contract used by the Factory pattern (Chapter 2.2).
/// </summary>
public interface INotificationService
{
    /// <summary>Channel name.</summary>
    NotificationChannel Channel { get; }

    /// <summary>Sends a notification message to a recipient.</summary>
    Task SendAsync(string recipient, string subject, string message, CancellationToken ct = default);
}

/// <summary>
/// Factory pattern contract for creating <see cref="INotificationService"/> instances dynamically (Chapter 2.2).
/// </summary>
public interface INotificationServiceFactory
{
    /// <summary>Creates the notification service corresponding to the specified channel.</summary>
    INotificationService Create(NotificationChannel channel);
}

/// <summary>
/// Strategy pattern contract for rendering conference reports into different formats such as CSV or JSON (Chapter 2.2).
/// </summary>
public interface IReportExportStrategy
{
    /// <summary>Format identifier (e.g., "CSV", "JSON").</summary>
    string FormatName { get; }

    /// <summary>MIME Content-Type for HTTP response.</summary>
    string ContentType { get; }

    /// <summary>Renders the report rows into a formatted string.</summary>
    string Render(IReadOnlyList<PaperReportRow> rows);
}

/// <summary>
/// Observer pattern contract notified whenever a blind review is submitted or a paper reaches 2 reviews (Chapter 2.2).
/// </summary>
public interface IReviewObserver
{
    /// <summary>Triggered when a reviewer submits a blind review for a paper.</summary>
    Task OnReviewSubmittedAsync(Paper paper, Review review, int totalReviewsForPaper, CancellationToken ct = default);
}
