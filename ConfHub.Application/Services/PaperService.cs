using ConfHub.Application.DTOs;
using ConfHub.Domain.Enums;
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
    int PageSize = 10);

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
    public Task<IReadOnlyList<ConferenceDto>> GetConferencesAsync(CancellationToken ct = default)
    {
        // TODO [Thành viên 3 (feature/m3-paper-submission)]:
        // Gọi conferences.GetAllAsync(ct) và ánh xạ sang danh sách ConferenceDto.
        _ = (conferences, papers, assignments, unitOfWork, logger);
        throw new NotImplementedException("TODO [M3 - Paper Submission]: Cài đặt PaperService.GetConferencesAsync(...)");
    }

    /// <summary>Tạo hội nghị mới (Chỉ dành cho Chair).</summary>
    public Task<ConferenceDto> CreateConferenceAsync(CreateConferenceCommand cmd, CancellationToken ct = default)
    {
        // TODO [Thành viên 3 (feature/m3-paper-submission)]:
        // Tạo entity Conference.Create(...), gọi conferences.Add(...), lưu qua unitOfWork.SaveChangesAsync(ct) và trả về DTO.
        throw new NotImplementedException("TODO [M3 - Paper Submission]: Cài đặt PaperService.CreateConferenceAsync(...)");
    }

    /// <summary>Tìm kiếm và phân trang bài báo bằng IQueryable.</summary>
    public Task<PagedResult<PaperDetailDto>> SearchPapersAsync(GetPapersQuery query, CancellationToken ct = default)
    {
        // TODO [Thành viên 3 (feature/m3-paper-submission)]:
        // 1. Chuẩn hóa phân trang bằng PageRequest.Of(query.Page, query.PageSize).
        // 2. Gọi papers.SearchAsync(...) và đóng gói kết quả vào PagedResult<PaperDetailDto>.
        throw new NotImplementedException("TODO [M3 - Paper Submission]: Cài đặt PaperService.SearchPapersAsync(...)");
    }

    /// <summary>
    /// Xem chi tiết bài báo dành cho Tác giả hoặc Ban chương trình (Chair).
    /// Bắt buộc kiểm tra chống IDOR (OWASP A01): Tác giả chỉ được xem bài của chính mình!
    /// </summary>
    public Task<PaperDetailDto> GetPaperByIdForAuthorOrChairAsync(
        Guid paperId,
        Guid requestingUserId,
        bool isChair,
        CancellationToken ct = default)
    {
        // TODO [Thành viên 3 (feature/m3-paper-submission)]:
        // 1. Tìm bài báo qua papers.GetByIdAsync(paperId, ct), không có thì ném NotFoundException (404).
        // 2. Nếu (!isChair && paper.AuthorId != requestingUserId) -> Ném ForbiddenAccessException (403 - Chống IDOR).
        // 3. Trả về paper.ToDetailDto().
        throw new NotImplementedException("TODO [M3 - Paper Submission]: Cài đặt PaperService.GetPaperByIdForAuthorOrChairAsync(...)");
    }

    /// <summary>
    /// Xem bài báo ở chế độ Phản biện kín (Blind Review): Ẩn toàn bộ tên, email và đơn vị của tác giả.
    /// </summary>
    public Task<BlindPaperDto> GetBlindPaperForReviewerAsync(
        Guid paperId,
        Guid reviewerId,
        bool isChair,
        CancellationToken ct = default)
    {
        // TODO [Thành viên 3 (feature/m3-paper-submission)]:
        // 1. Kiểm tra bài báo tồn tại.
        // 2. Kiểm tra reviewerId đã được phân công chấm bài này chưa qua assignments.ExistsAsync(paperId, reviewerId, ct).
        // 3. Trả về paper.ToBlindDto() (không chứa thông tin tác giả).
        throw new NotImplementedException("TODO [M3 - Paper Submission]: Cài đặt PaperService.GetBlindPaperForReviewerAsync(...)");
    }

    /// <summary>Tác giả nộp bài báo khoa học mới vào hội nghị.</summary>
    public Task<PaperDetailDto> SubmitPaperAsync(SubmitPaperCommand cmd, CancellationToken ct = default)
    {
        // TODO [Thành viên 3 (feature/m3-paper-submission)]:
        // 1. Kiểm tra hội nghị tồn tại và còn hạn nộp bài (conf.IsSubmissionOpen(DateTime.UtcNow)).
        // 2. Tạo thực thể Paper.Create(...) kèm AuthorAffiliation.
        // 3. Gọi papers.Add(paper) và unitOfWork.SaveChangesAsync(ct) đúng 1 lần.
        throw new NotImplementedException("TODO [M3 - Paper Submission]: Cài đặt PaperService.SubmitPaperAsync(...)");
    }

    /// <summary>Cập nhật bài báo khi còn ở trạng thái Submitted.</summary>
    public Task<PaperDetailDto> UpdatePaperAsync(UpdatePaperCommand cmd, CancellationToken ct = default)
    {
        // TODO [Thành viên 3 (feature/m3-paper-submission)]:
        // Kiểm tra tồn tại, kiểm tra quyền sở hữu (chống IDOR), gọi paper.UpdateManuscript(...) và lưu UnitOfWork.
        throw new NotImplementedException("TODO [M3 - Paper Submission]: Cài đặt PaperService.UpdatePaperAsync(...)");
    }

    /// <summary>Xóa bài báo.</summary>
    public Task DeletePaperAsync(Guid paperId, Guid requestingUserId, bool isChair, CancellationToken ct = default)
    {
        // TODO [Thành viên 3 (feature/m3-paper-submission)]:
        // Kiểm tra tồn tại, kiểm tra quyền sở hữu, gọi papers.Remove(paper) và lưu UnitOfWork.
        throw new NotImplementedException("TODO [M3 - Paper Submission]: Cài đặt PaperService.DeletePaperAsync(...)");
    }
}
