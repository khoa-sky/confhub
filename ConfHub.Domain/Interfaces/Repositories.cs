using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;

namespace ConfHub.Domain.Interfaces;

/// <summary>
/// Unit of Work contract to persist all pending domain changes in a single database transaction.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Commits all tracked changes asynchronously.</summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>
/// Repository contract for managing <see cref="Conference"/> entities.
/// </summary>
public interface IConferenceRepository
{
    /// <summary>Retrieves all conferences ordered by submission deadline.</summary>
    Task<IReadOnlyList<Conference>> GetAllAsync(CancellationToken ct = default);

    /// <summary>Retrieves a conference by its unique identifier.</summary>
    Task<Conference?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Checks whether a conference with the specified ID exists.</summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);

    /// <summary>Stages a new conference for insertion.</summary>
    void Add(Conference conference);
}

/// <summary>
/// Repository contract for managing <see cref="Paper"/> submissions.
/// </summary>
public interface IPaperRepository
{
    /// <summary>Searches and paginates papers using database-level IQueryable filtering.</summary>
    Task<(IReadOnlyList<Paper> Items, int TotalCount)> SearchAsync(
        Guid? conferenceId,
        PaperStatus? status,
        string? search,
        int skip,
        int take,
        CancellationToken ct = default);

    /// <summary>Retrieves a paper by its unique identifier.</summary>
    Task<Paper?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Retrieves all papers submitted by a specific author.</summary>
    Task<IReadOnlyList<Paper>> GetByAuthorIdAsync(Guid authorId, CancellationToken ct = default);

    /// <summary>Stages a new paper for insertion.</summary>
    void Add(Paper paper);

    /// <summary>Stages an existing paper for removal.</summary>
    void Remove(Paper paper);
}

/// <summary>
/// Repository contract for managing blind <see cref="ReviewAssignment"/> records and one-time invitations.
/// </summary>
public interface IReviewAssignmentRepository
{
    /// <summary>Retrieves an assignment by its unique identifier.</summary>
    Task<ReviewAssignment?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Retrieves an assignment by the SHA-256 hash of its one-time invitation token.</summary>
    Task<ReviewAssignment?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default);

    /// <summary>Retrieves all assignments for a specific paper.</summary>
    Task<IReadOnlyList<ReviewAssignment>> GetByPaperIdAsync(Guid paperId, CancellationToken ct = default);

    /// <summary>Retrieves all assignments assigned to a specific reviewer.</summary>
    Task<IReadOnlyList<ReviewAssignment>> GetByReviewerIdAsync(Guid reviewerId, CancellationToken ct = default);

    /// <summary>Checks whether a specific reviewer is already assigned to the paper.</summary>
    Task<bool> ExistsAsync(Guid paperId, Guid reviewerId, CancellationToken ct = default);

    /// <summary>Counts active (Pending or Accepted) assignments for a paper (Topic 19 rule: max 2).</summary>
    Task<int> CountActiveByPaperIdAsync(Guid paperId, CancellationToken ct = default);

    /// <summary>Stages a new review assignment for insertion.</summary>
    void Add(ReviewAssignment assignment);
}

/// <summary>
/// Repository contract for managing blind peer <see cref="Review"/> submissions.
/// </summary>
public interface IReviewRepository
{
    /// <summary>Retrieves all submitted reviews for a specific paper.</summary>
    Task<IReadOnlyList<Review>> GetByPaperIdAsync(Guid paperId, CancellationToken ct = default);

    /// <summary>Checks whether a review has already been submitted for the given assignment.</summary>
    Task<bool> ExistsByAssignmentIdAsync(Guid assignmentId, CancellationToken ct = default);

    /// <summary>Stages a new review for insertion.</summary>
    void Add(Review review);
}

/// <summary>
/// Repository contract for managing <see cref="RefreshTokenRecord"/> rotation and revocation.
/// </summary>
public interface IRefreshTokenRepository
{
    /// <summary>Finds a stored refresh token record by its SHA-256 hash.</summary>
    Task<RefreshTokenRecord?> FindByHashAsync(string tokenHash, CancellationToken ct = default);

    /// <summary>Revokes all active refresh tokens belonging to a user when token reuse is detected.</summary>
    Task RevokeAllForUserAsync(Guid userId, DateTime revokedAtUtc, CancellationToken ct = default);

    /// <summary>Stages a new refresh token record for insertion.</summary>
    void Add(RefreshTokenRecord record);
}
