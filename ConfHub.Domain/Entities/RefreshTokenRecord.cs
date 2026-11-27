namespace ConfHub.Domain.Entities;

/// <summary>
/// Represents a stored refresh token hash supporting token rotation and replay detection (Chapter 5).
/// </summary>
public class RefreshTokenRecord
{
    /// <summary>Unique identifier of the refresh token record.</summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>Foreign key referencing the user account.</summary>
    public Guid UserId { get; private set; }

    /// <summary>SHA-256 hash of the raw refresh token string.</summary>
    public string TokenHash { get; private set; } = string.Empty;

    /// <summary>Expiration timestamp in UTC (default 7 days).</summary>
    public DateTime ExpiresAtUtc { get; private set; }

    /// <summary>Indicates whether this refresh token has already been used or revoked.</summary>
    public bool IsRevoked { get; private set; }

    /// <summary>Timestamp when the token was revoked in UTC.</summary>
    public DateTime? RevokedAtUtc { get; private set; }

    /// <summary>Timestamp when the token was issued in UTC.</summary>
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    private RefreshTokenRecord() { }

    /// <summary>
    /// Creates a new <see cref="RefreshTokenRecord"/>.
    /// </summary>
    public static RefreshTokenRecord Create(Guid userId, string tokenHash, DateTime expiresAtUtc)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId không hợp lệ.", nameof(userId));
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("TokenHash không được để trống.", nameof(tokenHash));

        return new RefreshTokenRecord
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAtUtc = expiresAtUtc,
            IsRevoked = false,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>Checks whether the token has expired at the given UTC time.</summary>
    public bool IsExpired(DateTime currentUtc) => currentUtc >= ExpiresAtUtc;

    /// <summary>Revokes the token immediately (used during one-time refresh token rotation).</summary>
    public void Revoke(DateTime currentUtc)
    {
        IsRevoked = true;
        RevokedAtUtc = currentUtc;
    }
}
