using System.Security.Cryptography;
using System.Text;
using ConfHub.Application.Interfaces;
using ConfHub.Infrastructure.Data;
using Konscious.Security.Cryptography;
using Microsoft.AspNetCore.Identity;

namespace ConfHub.Infrastructure.Security;

/// <summary>
/// [THÀNH VIÊN 2 - AUTH &amp; SECURITY] Dịch vụ băm mật khẩu bằng Argon2id (Memory 64MB, Iterations 4, Parallelism 2, Salt 16-byte)
/// và so sánh thời gian hằng số chống Timing Attack (Chương 5.1).
/// </summary>
public sealed class Argon2PasswordHasher : IArgon2PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int MemorySizeKb = 65536; // 64 MB
    private const int Iterations = 4;
    private const int DegreeOfParallelism = 2;

    /// <inheritdoc />
    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = ComputeArgon2id(password, salt);

        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    /// <inheritdoc />
    public bool Verify(string password, string storedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash))
        {
            return false;
        }

        var parts = storedHash.Split(':');
        if (parts.Length != 2)
        {
            return false;
        }

        byte[] salt;
        byte[] expectedHash;
        try
        {
            salt = Convert.FromBase64String(parts[0]);
            expectedHash = Convert.FromBase64String(parts[1]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (salt.Length != SaltSize || expectedHash.Length == 0)
        {
            return false;
        }

        var actualHash = ComputeArgon2id(password, salt, expectedHash.Length);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static byte[] ComputeArgon2id(string password, byte[] salt, int outputLength = HashSize)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            MemorySize = MemorySizeKb,
            Iterations = Iterations,
            DegreeOfParallelism = DegreeOfParallelism
        };

        return argon2.GetBytes(outputLength);
    }
}

/// <summary>
/// Adapter tích hợp <see cref="IArgon2PasswordHasher"/> vào ASP.NET Core Identity.
/// </summary>
public sealed class IdentityArgon2PasswordHasher(IArgon2PasswordHasher argon2Hasher) : IPasswordHasher<AppUser>
{
    /// <inheritdoc />
    public string HashPassword(AppUser user, string password) =>
        argon2Hasher.Hash(password);

    /// <inheritdoc />
    public PasswordVerificationResult VerifyHashedPassword(AppUser user, string hashedPassword, string providedPassword) =>
        argon2Hasher.Verify(providedPassword, hashedPassword)
            ? PasswordVerificationResult.Success
            : PasswordVerificationResult.Failed;
}
