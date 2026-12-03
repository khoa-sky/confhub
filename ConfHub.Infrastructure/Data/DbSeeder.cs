using System.Security.Claims;
using ConfHub.Domain.Constants;
using ConfHub.Domain.Entities;
using ConfHub.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ConfHub.Infrastructure;

/// <summary>
/// [THÀNH VIÊN 1 - TEAM LEAD] Khởi tạo dữ liệu mẫu (Data Seeding) khi ứng dụng chạy lần đầu (Chương 4.1.16).
/// </summary>
public static class DbSeeder
{
    /// <summary>Mật khẩu mặc định cho các tài khoản mẫu trong README.md.</summary>
    public const string DefaultDemoPassword = "Password123";

    /// <summary>
    /// Tự động chạy Migration và tạo dữ liệu mẫu (Idempotent - chạy nhiều lần không nhân đôi dữ liệu).
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ConfHubDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        if (db.Database.IsRelational())
        {
            await db.Database.MigrateAsync(ct);
        }
        else
        {
            await db.Database.EnsureCreatedAsync(ct);
        }

        // 1. Seed 3 system roles idempotently
        string[] roles = [Roles.Chair, Roles.Author, Roles.Reviewer];
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new AppRole
                {
                    Id = Guid.NewGuid(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                });
            }
        }

        // 2. Seed 5 sample accounts matching README.md idempotently
        var chairUser = await EnsureDemoUserAsync(
            db,
            userManager,
            id: Guid.Parse("10000000-0000-0000-0000-000000000001"),
            email: "chair@confhub.local",
            displayName: "PGS.TS. Nguyen Tuan Kiet",
            affiliation: "Dong Thap University",
            role: Roles.Chair,
            hasAssignPermissionClaim: true,
            ct: ct);

        var authorUser = await EnsureDemoUserAsync(
            db,
            userManager,
            id: Guid.Parse("10000000-0000-0000-0000-000000000002"),
            email: "author@dthu.edu.vn",
            displayName: "Dinh Le Anh Khoa",
            affiliation: "Dong Thap University",
            role: Roles.Author,
            hasAssignPermissionClaim: false,
            ct: ct);

        _ = await EnsureDemoUserAsync(
            db,
            userManager,
            id: Guid.Parse("10000000-0000-0000-0000-000000000003"),
            email: "reviewer1@ctu.edu.vn",
            displayName: "TS. Le Hoang Nam",
            affiliation: "Can Tho University",
            role: Roles.Reviewer,
            hasAssignPermissionClaim: false,
            ct: ct);

        _ = await EnsureDemoUserAsync(
            db,
            userManager,
            id: Guid.Parse("10000000-0000-0000-0000-000000000004"),
            email: "reviewer2@hcmut.edu.vn",
            displayName: "TS. Pham Quoc Bao",
            affiliation: "HCMUT - VNU",
            role: Roles.Reviewer,
            hasAssignPermissionClaim: false,
            ct: ct);

        _ = await EnsureDemoUserAsync(
            db,
            userManager,
            id: Guid.Parse("10000000-0000-0000-0000-000000000005"),
            email: "reviewer.dthu@dthu.edu.vn",
            displayName: "ThS. Vo Van Hung",
            affiliation: "Dong Thap University",
            role: Roles.Reviewer,
            hasAssignPermissionClaim: false,
            ct: ct);

        _ = chairUser;

        // 3. Seed 2 Conferences and 2 Papers if Conferences table is empty
        if (!await db.Conferences.AnyAsync(ct))
        {
            var conf1 = Conference.Create(
                acronym: "DTHU-ICCS 2026",
                name: "Dong Thap University International Conference on Computer Science 2026",
                description: "Annual conference on software engineering, clean architecture, cybersecurity, and AI systems.",
                submissionDeadlineUtc: DateTime.UtcNow.AddDays(45));

            var conf2 = Conference.Create(
                acronym: "VN-SESYM 2026",
                name: "Vietnam Software Engineering and Distributed Systems Symposium 2026",
                description: "Symposium on modern object-oriented software development, microservices, and double-blind peer review.",
                submissionDeadlineUtc: DateTime.UtcNow.AddDays(60));

            db.Conferences.AddRange(conf1, conf2);

            var paper1 = Paper.Create(
                conferenceId: conf1.Id,
                authorId: authorUser.Id,
                authorName: authorUser.DisplayName,
                authorEmail: authorUser.Email!,
                authorAffiliation: authorUser.Affiliation,
                title: "Double-Blind Peer Review Security Using One-Time HMAC-SHA256 Invitation Tokens",
                @abstract: "This paper proposes a conflict-of-interest-resilient double-blind review workflow enforcing institutional affiliation separation and single-use cryptographic invitation links.",
                keywords: "blind-review, hmac-sha256, clean-architecture, conflict-of-interest",
                manuscriptUrl: "https://confhub.dthu.edu.vn/manuscripts/paper-01-anonymous.pdf");

            var paper2 = Paper.Create(
                conferenceId: conf2.Id,
                authorId: authorUser.Id,
                authorName: authorUser.DisplayName,
                authorEmail: authorUser.Email!,
                authorAffiliation: authorUser.Affiliation,
                title: "Clean Architecture and Domain Invariants in Academic Conference Management Systems",
                @abstract: "An empirical evaluation of four-layer Clean Architecture with EF Core, Dapper reporting queries, and design patterns on .NET 10.",
                keywords: "dotnet10, clean-architecture, design-patterns, dapper",
                manuscriptUrl: "https://confhub.dthu.edu.vn/manuscripts/paper-02-anonymous.pdf");

            db.Papers.AddRange(paper1, paper2);
            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task<AppUser> EnsureDemoUserAsync(
        ConfHubDbContext db,
        UserManager<AppUser> userManager,
        Guid id,
        string email,
        string displayName,
        string affiliation,
        string role,
        bool hasAssignPermissionClaim,
        CancellationToken ct)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            return existing;
        }

        var user = new AppUser
        {
            Id = id,
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            EmailConfirmed = true,
            DisplayName = displayName,
            Affiliation = affiliation,
            SecurityStamp = Guid.NewGuid().ToString("N")
        };

        var result = await userManager.CreateAsync(user, DefaultDemoPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
            throw new InvalidOperationException(
                $"Failed to create seed user '{email}'. {errors}");
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join("; ", roleResult.Errors.Select(e => $"{e.Code}: {e.Description}"));
                throw new InvalidOperationException(
                    $"Failed to add seed user '{email}' to role '{role}'. {errors}");
            }
        }

        if (hasAssignPermissionClaim)
        {
            var claims = await userManager.GetClaimsAsync(user);
            if (!claims.Any(c => c.Type == Policies.PermissionClaimType && c.Value == Policies.AssignReviewerPermission))
            {
                await userManager.AddClaimAsync(user, new Claim(Policies.PermissionClaimType, Policies.AssignReviewerPermission));
            }
        }

        return user;
    }
}
