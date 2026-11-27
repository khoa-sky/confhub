using ConfHub.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ConfHub.Infrastructure.Data;

/// <summary>
/// Application user account extending ASP.NET Core Identity with DisplayName and institutional Affiliation (Chapter 5.3).
/// </summary>
public class AppUser : IdentityUser<Guid>
{
    /// <summary>Full display name of the user.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Institutional affiliation/organization used for Conflict-of-Interest checks in Topic 19.</summary>
    public string Affiliation { get; set; } = string.Empty;
}

/// <summary>
/// Application role extending ASP.NET Core Identity with a Guid primary key.
/// </summary>
public class AppRole : IdentityRole<Guid>
{
}

/// <summary>
/// Entity Framework Core database context for ConfHub, configured purely via Fluent API (Chapter 4.1).
/// </summary>
public class ConfHubDbContext(DbContextOptions<ConfHubDbContext> options)
    : IdentityDbContext<AppUser, AppRole, Guid>(options)
{
    /// <summary>Conferences table.</summary>
    public DbSet<Conference> Conferences => Set<Conference>();

    /// <summary>Submitted scientific papers table.</summary>
    public DbSet<Paper> Papers => Set<Paper>();

    /// <summary>Blind review assignments and one-time invitation tokens table.</summary>
    public DbSet<ReviewAssignment> ReviewAssignments => Set<ReviewAssignment>();

    /// <summary>Submitted blind peer reviews table.</summary>
    public DbSet<Review> Reviews => Set<Review>();

    /// <summary>Refresh tokens table for token rotation and replay detection.</summary>
    public DbSet<RefreshTokenRecord> RefreshTokens => Set<RefreshTokenRecord>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(b =>
        {
            b.Property(x => x.DisplayName).HasMaxLength(150).IsRequired();
            b.Property(x => x.Affiliation).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<Conference>(b =>
        {
            b.ToTable("conferences");
            b.HasKey(x => x.Id);
            b.Property(x => x.Acronym).HasMaxLength(50).IsRequired();
            b.Property(x => x.Name).HasMaxLength(250).IsRequired();
            b.Property(x => x.Description).HasMaxLength(2000);
            b.HasIndex(x => x.Acronym).IsUnique();
        });

        modelBuilder.Entity<Paper>(b =>
        {
            b.ToTable("papers");
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(300).IsRequired();
            b.Property(x => x.Abstract).HasMaxLength(4000).IsRequired();
            b.Property(x => x.Keywords).HasMaxLength(500);
            b.Property(x => x.ManuscriptUrl).HasMaxLength(500).IsRequired();
            b.Property(x => x.AuthorName).HasMaxLength(150).IsRequired();
            b.Property(x => x.AuthorEmail).HasMaxLength(200).IsRequired();
            b.Property(x => x.AuthorAffiliation).HasMaxLength(200).IsRequired();
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();

            b.HasOne<Conference>()
                .WithMany()
                .HasForeignKey(x => x.ConferenceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReviewAssignment>(b =>
        {
            b.ToTable("review_assignments");
            b.HasKey(x => x.Id);
            b.Property(x => x.ReviewerName).HasMaxLength(150).IsRequired();
            b.Property(x => x.ReviewerEmail).HasMaxLength(200).IsRequired();
            b.Property(x => x.ReviewerAffiliation).HasMaxLength(200).IsRequired();
            b.Property(x => x.InvitationTokenHash).HasMaxLength(128).IsRequired();
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();

            // Composite unique index: each reviewer can only be assigned once per paper
            b.HasIndex(x => new { x.PaperId, x.ReviewerId }).IsUnique();

            // Unique index on one-time invitation token hash
            b.HasIndex(x => x.InvitationTokenHash).IsUnique();

            b.HasOne<Paper>()
                .WithMany()
                .HasForeignKey(x => x.PaperId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Review>(b =>
        {
            b.ToTable("reviews");
            b.HasKey(x => x.Id);
            b.Property(x => x.Score).IsRequired();
            b.Property(x => x.Recommendation).HasConversion<string>().HasMaxLength(30).IsRequired();
            b.Property(x => x.CommentsForAuthor).HasMaxLength(4000).IsRequired();
            b.Property(x => x.ConfidentialCommentsForChair).HasMaxLength(4000);

            // Unique index: each review assignment can only produce one submitted review (1-to-1)
            b.HasIndex(x => x.ReviewAssignmentId).IsUnique();

            b.HasOne<ReviewAssignment>()
                .WithMany()
                .HasForeignKey(x => x.ReviewAssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne<Paper>()
                .WithMany()
                .HasForeignKey(x => x.PaperId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefreshTokenRecord>(b =>
        {
            b.ToTable("refresh_tokens");
            b.HasKey(x => x.Id);
            b.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
            b.HasIndex(x => x.TokenHash).IsUnique();
        });
    }
}
