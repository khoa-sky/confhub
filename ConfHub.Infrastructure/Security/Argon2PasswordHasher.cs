using ConfHub.Application.Interfaces;
using ConfHub.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace ConfHub.Infrastructure.Security;

/// <summary>
/// [THÀNH VIÊN 2 - AUTH &amp; SECURITY] Dịch vụ băm mật khẩu bằng Argon2id (Memory 64MB, Iterations 4, Parallelism 2, Salt 16-byte)
/// và so sánh thời gian hằng số chống Timing Attack (Chương 5.1).
/// </summary>
public sealed class Argon2PasswordHasher : IArgon2PasswordHasher
{
    /// <inheritdoc />
    public string Hash(string password)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // 1. Sinh salt ngẫu nhiên 16 byte bằng RandomNumberGenerator.GetBytes(16).
        // 2. Dùng lớp Argon2id (gói Konscious.Security.Cryptography.Argon2) với MemorySize = 65536, Iterations = 4, DegreeOfParallelism = 2.
        // 3. Trả về chuỗi định dạng $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}".
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt Argon2PasswordHasher.Hash(...)");
    }

    /// <inheritdoc />
    public bool Verify(string password, string storedHash)
    {
        // TODO [Thành viên 2 (feature/m2-auth-security)]:
        // 1. Tách salt và hash từ chuỗi storedHash.Split(':').
        // 2. Băm lại password với cùng salt.
        // 3. So sánh bằng CryptographicOperations.FixedTimeEquals(actual, expected).
        throw new NotImplementedException("TODO [M2 - Auth & Security]: Cài đặt Argon2PasswordHasher.Verify(...)");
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
