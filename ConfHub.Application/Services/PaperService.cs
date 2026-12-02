using ConfHub.Application.DTOs;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;
using ConfHub.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConfHub.Application.Services;

/// <summary>Lệnh tạo hội nghị khoa học mới.</summary>
public record CreateConferenceCommand(
    string Acronym,
    string Name,
    string Description,
    DateTime SubmissionDeadlineUtc);

/// <summary>Lệnh nộp bài báo mới của Tác giả.</summary>
public record SubmitPaperCommand(
    Guid ConferenceId,
    Guid AuthorId,
    string AuthorName,
    string AuthorEmail,
    string AuthorAffiliation,
    string Title,
    string Abstract,
    string Keywords,
    string ManuscriptUrl);

/// <summary>Lệnh cập nhật bản thảo bài báo.</summary>
public record UpdatePaperCommand(
    Guid PaperId,
    Guid RequestingUserId,
    bool IsChair,
    string Title,
    string Abstract,
    string Keywords,
    string ManuscriptUrl);

/// <summary>Truy vấn tìm kiếm và phân trang danh sách bài báo.</summary>
public record GetPapersQuery(
    Guid? ConferenceId,
    PaperStatus? Status,
    string? Search,
    int Page = 1,
    int PageSize = 10,
    Guid? AuthorId = null);

/// <summary>
/// [THÀNH VIÊN 3 - PAPER SUBMISSION] Dịch vụ quản lý Hội nghị, Nộp bài báo, Phân trang,
/// Chống lỗi IDOR (OWASP A01) và Hiển thị bài báo ẩn danh cho Phản biện kín (Chương 3 &amp; 4).
/// </summary>
public sealed class PaperService(
    IConferenceRepository conferences,
    IPaperRepository papers,
    IReviewAssignmentRepository assignments,
    IUnitOfWork unitOfWork,
    ILogger<PaperService> logger)
{
    /// <summary>Lấy danh sách tất cả hội nghị.</summary>
    public async Task<IReadOnlyList<ConferenceDto>> GetConferencesAsync(CancellationToken ct = default)
    {
        var list = await conferences.GetAllAsync(ct);
        return list.Select(c => c.ToDto()).ToList();
    }

    /// <summary>Tạo hội nghị mới (Chỉ dành cho Chair).</summary>
    public async Task<ConferenceDto> CreateConferenceAsync(CreateConferenceCommand cmd, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(cmd);

        var conference = Conference.Create(
            cmd.Acronym,
            cmd.Name,
            cmd.Description,
            cmd.SubmissionDeadlineUtc);

        conferences.Add(conference);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Created conference {ConferenceId} ('{Acronym}') with deadline {DeadlineUtc:O}.",
            conference.Id, conference.Acronym, conference.SubmissionDeadlineUtc);

        return conference.ToDto();
    }

    /// <summary>Tìm kiếm và phân trang bài báo bằng IQueryable.</summary>
    public async Task<PagedResult<PaperDetailDto>> SearchPapersAsync(GetPapersQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var pageRequest = PageRequest.Of(query.Page, query.PageSize);
        if (query.AuthorId.HasValue)
        {
            var owned = await papers.GetByAuthorIdAsync(query.AuthorId.Value, ct);
            var filtered = owned.Where(p => !query.ConferenceId.HasValue || p.ConferenceId == query.ConferenceId.Value)
                .Where(p => !query.Status.HasValue || p.Status == query.Status.Value)
                .Where(p => string.IsNullOrWhiteSpace(query.Search) || p.Title.Contains(query.Search, StringComparison.OrdinalIgnoreCase)
                    || p.Abstract.Contains(query.Search, StringComparison.OrdinalIgnoreCase)
                    || p.Keywords.Contains(query.Search, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(p => p.SubmittedAtUtc).ToList();
            return new PagedResult<PaperDetailDto>(filtered.Skip(pageRequest.Skip).Take(pageRequest.PageSize)
                .Select(p => p.ToDetailDto()).ToList(), filtered.Count, pageRequest.Page, pageRequest.PageSize);
        }
        var (items, totalCount) = await papers.SearchAsync(
            query.ConferenceId,
            query.Status,
            query.Search,
            pageRequest.Skip,
            pageRequest.PageSize,
            ct);

        var dtoItems = items.Select(p => p.ToDetailDto()).ToList();
        return new PagedResult<PaperDetailDto>(dtoItems, totalCount, pageRequest.Page, pageRequest.PageSize);
    }

    /// <summary>
    /// Xem chi tiết bài báo dành cho Tác giả hoặc Ban chương trình (Chair).
    /// Bắt buộc kiểm tra chống IDOR (OWASP A01): Tác giả chỉ được xem bài của chính mình!
    /// </summary>
    public async Task<PaperDetailDto> GetPaperByIdForAuthorOrChairAsync(
        Guid paperId,
        Guid requestingUserId,
        bool isChair,
        CancellationToken ct = default)
    {
        var paper = await papers.GetByIdAsync(paperId, ct);
        if (paper is null)
        {
            throw new NotFoundException($"Paper with ID '{paperId}' was not found.");
        }

        if (!isChair && paper.AuthorId != requestingUserId)
        {
            logger.LogWarning("IDOR blocked: User {UserId} attempted to access Paper {PaperId} owned by {AuthorId}.",
                requestingUserId, paperId, paper.AuthorId);
            throw new ForbiddenAccessException("You do not have permission to access another author's paper submission.");
        }

        return paper.ToDetailDto();
    }

    /// <summary>
    /// Xem bài báo ở chế độ Phản biện kín (Blind Review): Ẩn toàn bộ tên, email và đơn vị của tác giả.
    /// </summary>
    public async Task<BlindPaperDto> GetBlindPaperForReviewerAsync(
        Guid paperId,
        Guid reviewerId,
        bool isChair,
        CancellationToken ct = default)
    {
        var paper = await papers.GetByIdAsync(paperId, ct);
        if (paper is null)
        {
            throw new NotFoundException($"Paper with ID '{paperId}' was not found.");
        }

        if (!isChair)
        {
            var paperAssignments = await assignments.GetByPaperIdAsync(paperId, ct);
            var hasAcceptedAssignment = paperAssignments.Any(a =>
                a.ReviewerId == reviewerId && a.Status == InvitationStatus.Accepted);
            if (!hasAcceptedAssignment)
            {
                logger.LogWarning(
                    "Blind review access denied: Reviewer {ReviewerId} has no accepted assignment for Paper {PaperId}.",
                    reviewerId, paperId);
                throw new ForbiddenAccessException("You are not an accepted reviewer for this paper.");
            }
        }

        return paper.ToBlindDto();
    }

    /// <summary>
    /// Alias cho <see cref="GetBlindPaperForReviewerAsync"/>.
    /// </summary>
    public Task<BlindPaperDto> GetBlindPaperViewAsync(
        Guid paperId,
        Guid reviewerId,
        bool isChair = false,
        CancellationToken ct = default) =>
        GetBlindPaperForReviewerAsync(paperId, reviewerId, isChair, ct);

    /// <summary>Tác giả nộp bài báo khoa học mới vào hội nghị.</summary>
    public async Task<PaperDetailDto> SubmitPaperAsync(SubmitPaperCommand cmd, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(cmd);

        var conference = await conferences.GetByIdAsync(cmd.ConferenceId, ct);
        if (conference is null)
        {
            throw new NotFoundException($"Conference with ID '{cmd.ConferenceId}' was not found.");
        }

        if (!conference.IsSubmissionOpen(DateTime.UtcNow))
        {
            throw new BusinessRuleException(
                $"The submission deadline for conference '{conference.Acronym}' ({conference.SubmissionDeadlineUtc:O}) has passed.");
        }

        var paper = Paper.Create(
            cmd.ConferenceId,
            cmd.AuthorId,
            cmd.AuthorName,
            cmd.AuthorEmail,
            cmd.AuthorAffiliation,
            cmd.Title,
            cmd.Abstract,
            cmd.Keywords,
            cmd.ManuscriptUrl);

        papers.Add(paper);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Submitted Paper {PaperId} ('{Title}') to Conference {ConferenceId} by Author {AuthorId} ('{Affiliation}').",
            paper.Id, paper.Title, paper.ConferenceId, paper.AuthorId, paper.AuthorAffiliation);

        return paper.ToDetailDto();
    }

    /// <summary>Cập nhật bài báo khi còn ở trạng thái Submitted.</summary>
    public async Task<PaperDetailDto> UpdatePaperAsync(UpdatePaperCommand cmd, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(cmd);

        var paper = await papers.GetByIdAsync(cmd.PaperId, ct);
        if (paper is null)
        {
            throw new NotFoundException($"Paper with ID '{cmd.PaperId}' was not found.");
        }

        if (!cmd.IsChair && paper.AuthorId != cmd.RequestingUserId)
        {
            logger.LogWarning("IDOR blocked: User {UserId} attempted to update Paper {PaperId} owned by {AuthorId}.",
                cmd.RequestingUserId, cmd.PaperId, paper.AuthorId);
            throw new ForbiddenAccessException("You do not have permission to update another author's paper submission.");
        }

        paper.UpdateManuscript(cmd.Title, cmd.Abstract, cmd.Keywords, cmd.ManuscriptUrl);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Updated Paper {PaperId} manuscript by User {UserId}.", paper.Id, cmd.RequestingUserId);
        return paper.ToDetailDto();
    }

    /// <summary>Xóa bài báo.</summary>
    public async Task DeletePaperAsync(Guid paperId, Guid requestingUserId, bool isChair, CancellationToken ct = default)
    {
        var paper = await papers.GetByIdAsync(paperId, ct);
        if (paper is null)
        {
            throw new NotFoundException($"Paper with ID '{paperId}' was not found.");
        }

        if (!isChair && paper.AuthorId != requestingUserId)
        {
            logger.LogWarning("IDOR blocked: User {UserId} attempted to delete Paper {PaperId} owned by {AuthorId}.",
                requestingUserId, paperId, paper.AuthorId);
            throw new ForbiddenAccessException("You do not have permission to delete another author's paper submission.");
        }

        papers.Remove(paper);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Deleted Paper {PaperId} by User {UserId}.", paperId, requestingUserId);
    }
}
