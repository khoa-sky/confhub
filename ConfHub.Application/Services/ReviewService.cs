using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConfHub.Application.Services;

/// <summary>Lệnh nộp phiếu chấm điểm phản biện kín.</summary>
public record SubmitReviewCommand(
    Guid PaperId,
    Guid ReviewerId,
    int Score,
    string CommentsForAuthor,
    string? ConfidentialCommentsForChair);

/// <summary>
/// [THÀNH VIÊN 5 - BLIND REVIEW &amp; DAPPER REPORT] Dịch vụ chấm điểm phản biện kín,
/// kích hoạt Observer Pattern khi đủ 2 phản biện, xuất báo cáo bằng Strategy Pattern và truy vấn thống kê Dapper.
/// </summary>
public sealed class ReviewService(
    IPaperRepository papers,
    IReviewAssignmentRepository assignments,
    IReviewRepository reviews,
    IEnumerable<IReviewObserver> observers,
    IEnumerable<IReportExportStrategy> exportStrategies,
    IPaperReportQuery reportQuery,
    IUnitOfWork unitOfWork,
    ILogger<ReviewService> logger)
{
    /// <summary>
    /// Phản biện nộp điểm và nhận xét cho bài báo.
    /// Khi bài báo nhận đủ 2 kết quả phản biện, tự động chốt trạng thái Accepted/Rejected và thông báo qua Observer Pattern.
    /// </summary>
    public Task<AnonymousReviewDto> SubmitReviewAsync(SubmitReviewCommand cmd, CancellationToken ct = default)
    {
        // TODO [Thành viên 5 (feature/m5-review-report-dapper)]:
        // 1. Kiểm tra bài báo tồn tại.
        // 2. Kiểm tra ReviewerId có trong danh sách phân công của bài báo không (nếu không ném ForbiddenAccessException 403).
        // 3. Kiểm tra assignment.Status == InvitationStatus.Accepted (chưa chấp nhận link mời thì không được chấm -> 400).
        // 4. Kiểm tra đã nộp phiếu chấm cho phân công này chưa qua reviews.ExistsByAssignmentIdAsync(...) (nếu rồi ném ConflictException 409).
        // 5. Tạo Review.Create(...), gọi reviews.Add(review).
        // 6. Nếu đủ 2 phản biện, gọi paper.FinalizeDecisionFromReviews(allScores) và lưu unitOfWork.SaveChangesAsync(ct).
        // 7. Duyệt qua danh sách observers và gọi observer.OnReviewSubmittedAsync(...) (Observer Pattern).
        _ = (papers, assignments, reviews, observers, exportStrategies, reportQuery, unitOfWork, logger);
        throw new NotImplementedException("TODO [M5 - Blind Review & Report]: Cài đặt ReviewService.SubmitReviewAsync(...)");
    }

    /// <summary>
    /// Xem kết quả phản biện ẩn danh dành cho Tác giả (Chỉ hiện Reviewer #1, Reviewer #2, ẩn danh tính người chấm).
    /// </summary>
    public Task<IReadOnlyList<AnonymousReviewDto>> GetAnonymousReviewsForPaperAsync(
        Guid paperId,
        Guid requestingUserId,
        bool isChair,
        CancellationToken ct = default)
    {
        // TODO [Thành viên 5 (feature/m5-review-report-dapper)]:
        // Kiểm tra bài báo tồn tại, kiểm tra chống IDOR (chỉ tác giả bài đó hoặc Chair mới xem được), trả về danh sách AnonymousReviewDto.
        throw new NotImplementedException("TODO [M5 - Blind Review & Report]: Cài đặt GetAnonymousReviewsForPaperAsync(...)");
    }

    /// <summary>Xem toàn bộ chi tiết phản biện (kèm tên người chấm và nhận xét mật) dành riêng cho Chair.</summary>
    public Task<IReadOnlyList<ChairReviewDto>> GetFullReviewsForChairAsync(Guid paperId, CancellationToken ct = default)
    {
        // TODO [Thành viên 5 (feature/m5-review-report-dapper)]:
        // Trả về danh sách ChairReviewDto cho Ban chương trình.
        throw new NotImplementedException("TODO [M5 - Blind Review & Report]: Cài đặt GetFullReviewsForChairAsync(...)");
    }

    /// <summary>Lấy dữ liệu báo cáo tổng hợp hội nghị bằng Dapper (LEFT JOIN, GROUP BY).</summary>
    public Task<IReadOnlyList<PaperReportRow>> GetPaperReviewReportAsync(
        int minCompletedReviews = 0,
        CancellationToken ct = default)
    {
        // TODO [Thành viên 5 (feature/m5-review-report-dapper)]:
        // Gọi reportQuery.GetPaperReviewSummaryAsync(minCompletedReviews, ct).
        throw new NotImplementedException("TODO [M5 - Blind Review & Report]: Cài đặt GetPaperReviewReportAsync(...)");
    }

    /// <summary>Xuất báo cáo hội nghị ra định dạng CSV hoặc JSON bằng Strategy Pattern.</summary>
    public Task<(string Content, string ContentType, string FileName)> ExportReportAsync(
        string format,
        int minCompletedReviews = 0,
        CancellationToken ct = default)
    {
        // TODO [Thành viên 5 (feature/m5-review-report-dapper)]:
        // Chọn IReportExportStrategy khớp với tham số format ("CSV" hoặc "JSON") và gọi strategy.Render(rows).
        throw new NotImplementedException("TODO [M5 - Blind Review & Report]: Cài đặt ExportReportAsync(...)");
    }
}
