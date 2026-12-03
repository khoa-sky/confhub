using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Interfaces;
using ConfHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ConfHub.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUnitOfWork"/> (Chapter 4.3).
/// </summary>
public sealed class EfUnitOfWork(ConfHubDbContext db) : IUnitOfWork
{
    /// <inheritdoc />
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}

/// <summary>
/// EF Core implementation of <see cref="IConferenceRepository"/>.
/// </summary>
public sealed class EfConferenceRepository(ConfHubDbContext db) : IConferenceRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Conference>> GetAllAsync(CancellationToken ct = default) =>
        await db.Conferences
            .AsNoTracking()
            .OrderBy(c => c.SubmissionDeadlineUtc)
            .ThenBy(c => c.Id)
            .ToListAsync(ct);

    /// <inheritdoc />
    public Task<Conference?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Conferences.FirstOrDefaultAsync(c => c.Id == id, ct);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        db.Conferences.AnyAsync(c => c.Id == id, ct);

    /// <inheritdoc />
    public void Add(Conference conference) => db.Conferences.Add(conference);
}

/// <summary>
/// EF Core implementation of <see cref="IPaperRepository"/> with SQL-level IQueryable pagination (Chapter 4.4).
/// </summary>
public sealed class EfPaperRepository(ConfHubDbContext db) : IPaperRepository
{
    /// <inheritdoc />
    public async Task<(IReadOnlyList<Paper> Items, int TotalCount)> SearchAsync(
        Guid? conferenceId,
        PaperStatus? status,
        string? search,
        int skip,
        int take,
        CancellationToken ct = default)
    {
        IQueryable<Paper> query = db.Papers.AsNoTracking();

        if (conferenceId is not null)
            query = query.Where(p => p.ConferenceId == conferenceId);

        if (status is not null)
            query = query.Where(p => p.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Title.ToLower().Contains(term) ||
                p.Keywords.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(p => p.SubmittedAtUtc)
            .ThenBy(p => p.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    /// <inheritdoc />
    public Task<Paper?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Papers.FirstOrDefaultAsync(p => p.Id == id, ct);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Paper>> GetByAuthorIdAsync(Guid authorId, CancellationToken ct = default) =>
        await db.Papers
            .AsNoTracking()
            .Where(p => p.AuthorId == authorId)
            .OrderByDescending(p => p.SubmittedAtUtc)
            .ToListAsync(ct);

    /// <inheritdoc />
    public void Add(Paper paper) => db.Papers.Add(paper);

    /// <inheritdoc />
    public void Remove(Paper paper) => db.Papers.Remove(paper);
}

/// <summary>
/// Decorator Pattern (Structural) wrapping <see cref="IPaperRepository"/> to add structured logging without modifying <see cref="EfPaperRepository"/> (Chapter 2.2).
/// </summary>
public sealed class LoggingPaperRepository(
    EfPaperRepository inner,
    ILogger<LoggingPaperRepository> logger) : IPaperRepository
{
    /// <inheritdoc />
    public async Task<(IReadOnlyList<Paper> Items, int TotalCount)> SearchAsync(
        Guid? conferenceId,
        PaperStatus? status,
        string? search,
        int skip,
        int take,
        CancellationToken ct = default)
    {
        logger.LogDebug("[DECORATOR-REPO] SearchAsync Papers starting (ConferenceId={ConferenceId}, Status={Status}, Search='{Search}', Skip={Skip}, Take={Take})",
            conferenceId, status, search, skip, take);
        var result = await inner.SearchAsync(conferenceId, status, search, skip, take, ct);
        logger.LogDebug("[DECORATOR-REPO] SearchAsync Papers completed (ReturnedCount={ReturnedCount}, TotalCount={TotalCount})",
            result.Items.Count, result.TotalCount);
        return result;
    }

    /// <inheritdoc />
    public async Task<Paper?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        logger.LogDebug("[DECORATOR-REPO] GetByIdAsync Paper {PaperId} starting", id);
        var paper = await inner.GetByIdAsync(id, ct);
        logger.LogDebug("[DECORATOR-REPO] GetByIdAsync Paper {PaperId} completed (Found={Found})", id, paper is not null);
        return paper;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Paper>> GetByAuthorIdAsync(Guid authorId, CancellationToken ct = default)
    {
        logger.LogDebug("[DECORATOR-REPO] GetByAuthorIdAsync Author {AuthorId} starting", authorId);
        var items = await inner.GetByAuthorIdAsync(authorId, ct);
        logger.LogDebug("[DECORATOR-REPO] GetByAuthorIdAsync Author {AuthorId} completed (Count={Count})", authorId, items.Count);
        return items;
    }

    /// <inheritdoc />
    public void Add(Paper paper)
    {
        logger.LogInformation("[DECORATOR-REPO] Staging new Paper '{Title}' ({PaperId}) by '{Affiliation}'",
            paper.Title, paper.Id, paper.AuthorAffiliation);
        inner.Add(paper);
        logger.LogDebug("[DECORATOR-REPO] Staged new Paper {PaperId} in underlying repository", paper.Id);
    }

    /// <inheritdoc />
    public void Remove(Paper paper)
    {
        logger.LogInformation("[DECORATOR-REPO] Staging removal of Paper {PaperId}", paper.Id);
        inner.Remove(paper);
        logger.LogDebug("[DECORATOR-REPO] Staged removal of Paper {PaperId} in underlying repository", paper.Id);
    }
}

/// <summary>
/// EF Core implementation of <see cref="IReviewAssignmentRepository"/>.
/// </summary>
public sealed class EfReviewAssignmentRepository(ConfHubDbContext db) : IReviewAssignmentRepository
{
    /// <inheritdoc />
    public Task<ReviewAssignment?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.ReviewAssignments.FirstOrDefaultAsync(a => a.Id == id, ct);

    /// <inheritdoc />
    public Task<ReviewAssignment?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default) =>
        db.ReviewAssignments.FirstOrDefaultAsync(a => a.InvitationTokenHash == tokenHash, ct);

    /// <inheritdoc />
    public async Task<IReadOnlyList<ReviewAssignment>> GetByPaperIdAsync(Guid paperId, CancellationToken ct = default) =>
        await db.ReviewAssignments
            .AsNoTracking()
            .Where(a => a.PaperId == paperId)
            .OrderBy(a => a.AssignedAtUtc)
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<IReadOnlyList<ReviewAssignment>> GetByReviewerIdAsync(Guid reviewerId, CancellationToken ct = default) =>
        await db.ReviewAssignments
            .AsNoTracking()
            .Where(a => a.ReviewerId == reviewerId)
            .OrderByDescending(a => a.AssignedAtUtc)
            .ToListAsync(ct);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(Guid paperId, Guid reviewerId, CancellationToken ct = default) =>
        db.ReviewAssignments.AnyAsync(a => a.PaperId == paperId && a.ReviewerId == reviewerId, ct);

    /// <inheritdoc />
    public Task<int> CountActiveByPaperIdAsync(Guid paperId, CancellationToken ct = default) =>
        db.ReviewAssignments.CountAsync(
            a => a.PaperId == paperId && a.Status != InvitationStatus.Declined,
            ct);

    /// <inheritdoc />
    public void Add(ReviewAssignment assignment) => db.ReviewAssignments.Add(assignment);
}

/// <summary>
/// EF Core implementation of <see cref="IReviewRepository"/>.
/// </summary>
public sealed class EfReviewRepository(ConfHubDbContext db) : IReviewRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Review>> GetByPaperIdAsync(Guid paperId, CancellationToken ct = default) =>
        await db.Reviews
            .AsNoTracking()
            .Where(r => r.PaperId == paperId)
            .OrderBy(r => r.ReviewedAtUtc)
            .ToListAsync(ct);

    /// <inheritdoc />
    public Task<bool> ExistsByAssignmentIdAsync(Guid assignmentId, CancellationToken ct = default) =>
        db.Reviews.AnyAsync(r => r.ReviewAssignmentId == assignmentId, ct);

    /// <inheritdoc />
    public void Add(Review review) => db.Reviews.Add(review);
}

/// <summary>
/// EF Core implementation of <see cref="IRefreshTokenRepository"/>.
/// </summary>
public sealed class EfRefreshTokenRepository(ConfHubDbContext db) : IRefreshTokenRepository
{
    /// <inheritdoc />
    public Task<RefreshTokenRecord?> FindByHashAsync(string tokenHash, CancellationToken ct = default) =>
        db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    /// <inheritdoc />
    public async Task RevokeAllForUserAsync(Guid userId, DateTime revokedAtUtc, CancellationToken ct = default)
    {
        var activeTokens = await db.RefreshTokens
            .Where(t => t.UserId == userId && !t.IsRevoked)
            .ToListAsync(ct);

        foreach (var token in activeTokens)
        {
            token.Revoke(revokedAtUtc);
        }
    }

    /// <inheritdoc />
    public void Add(RefreshTokenRecord record) => db.RefreshTokens.Add(record);
}
