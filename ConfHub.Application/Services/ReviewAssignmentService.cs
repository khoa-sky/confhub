using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConfHub.Application.Services;

/// <summary>Lệnh phân công phản biện kín cho một bài báo (Chair).</summary>
public record AssignReviewerCommand(
    Guid PaperId,
    Guid ReviewerId,
    NotificationChannel NotificationChannel = NotificationChannel.Email);

/// <summary>Lệnh xác nhận (Chấp nhận / Từ chối) lời mời phản biện qua liên kết dùng 1 lần.</summary>
public record RespondToInvitationCommand(
    string InvitationToken,
    bool Accept);

/// <summary>
/// [THÀNH VIÊN 4 - BLIND ASSIGNMENT &amp; ONE-TIME INVITATION] Dịch vụ phân công phản biện kín
/// và xử lý Liên kết mời phản biện có chữ ký HMAC-SHA256 chỉ dùng 1 lần (Chức năng đặc thù ĐT19).
/// </summary>
public sealed class ReviewAssignmentService(
    IPaperRepository papers,
    IReviewAssignmentRepository assignments,
    IUserAccountService userAccounts,
    IInvitationTokenService invitationTokens,
    INotificationServiceFactory notificationFactory,
    IUnitOfWork unitOfWork,
    ILogger<ReviewAssignmentService> logger)
{
    /// <summary>
    /// Phân công người phản biện cho bài báo và sinh liên kết mời dùng 1 lần.
    /// Bắt buộc tuân thủ luật ĐT19:
    /// - Không phân công trùng người cho cùng 1 bài (409 Conflict).
    /// - Mỗi bài tối đa 2 phản biện (409 Conflict).
    /// - Phản biện KHÔNG được cùng đơn vị công tác (Affiliation) với tác giả (400 Bad Request).
    /// </summary>
    public Task<ReviewAssignmentDto> AssignReviewerAsync(AssignReviewerCommand cmd, CancellationToken ct = default)
    {
        // TODO [Thành viên 4 (feature/m4-blind-assignment-invitation)]:
        // 1. Lấy bài báo từ papers.GetByIdAsync(...) và thông tin phản biện từ userAccounts.FindByIdAsync(...).
        // 2. Kiểm tra trùng phân công qua assignments.ExistsAsync(...) -> nếu trùng ném ConflictException.
        // 3. Đếm số phản biện hiện tại qua assignments.CountActiveByPaperIdAsync(...).
        // 4. Gọi paper.EnsureCanAssignReviewer(reviewer.Id, reviewer.Affiliation, currentActiveCount).
        // 5. Sinh token mời có chữ ký HMAC-SHA256 qua invitationTokens.GenerateToken(paper.Id, reviewer.Id).
        // 6. Tạo ReviewAssignment.Create(...), lưu qua unitOfWork.SaveChangesAsync(ct).
        // 7. Dùng Factory Pattern: notificationFactory.Create(cmd.NotificationChannel).SendAsync(...) để gửi link mời.
        _ = (papers, assignments, userAccounts, invitationTokens, notificationFactory, unitOfWork, logger);
        throw new NotImplementedException("TODO [M4 - Blind Assignment & Invitation]: Cài đặt ReviewAssignmentService.AssignReviewerAsync(...)");
    }

    /// <summary>
    /// Xác thực và tiêu thụ Liên kết mời phản biện chỉ dùng 1 lần (One-time Invitation Link).
    /// Kiểm tra chữ ký HMAC-SHA256 TRƯỚC, sau đó kiểm tra hạn dùng, cuối cùng kiểm tra cờ IsInvitationUsed trong DB.
    /// </summary>
    public Task<ReviewAssignmentDto> RespondToInvitationAsync(RespondToInvitationCommand cmd, CancellationToken ct = default)
    {
        // TODO [Thành viên 4 (feature/m4-blind-assignment-invitation)]:
        // 1. Gọi invitationTokens.ValidateToken(cmd.InvitationToken).
        //    - Nếu InvalidSignature -> Ném BusinessRuleException (400).
        //    - Nếu Expired -> Ném BusinessRuleException (400).
        // 2. Tìm phân công theo tokenHash qua assignments.GetByTokenHashAsync(tokenHash, ct) (không thấy ném NotFoundException 404).
        // 3. Gọi assignment.ConsumeOneTimeInvitation(cmd.Accept, DateTime.UtcNow) (nếu đã dùng rồi sẽ ném ConflictException 409).
        // 4. Gọi unitOfWork.SaveChangesAsync(ct) và trả về DTO.
        throw new NotImplementedException("TODO [M4 - Blind Assignment & Invitation]: Cài đặt ReviewAssignmentService.RespondToInvitationAsync(...)");
    }

    /// <summary>Lấy danh sách phân công phản biện của một bài báo (Chair).</summary>
    public Task<IReadOnlyList<ReviewAssignmentDto>> GetAssignmentsByPaperAsync(Guid paperId, CancellationToken ct = default)
    {
        // TODO [Thành viên 4 (feature/m4-blind-assignment-invitation)]:
        // Lấy danh sách phân công theo paperId.
        throw new NotImplementedException("TODO [M4 - Blind Assignment & Invitation]: Cài đặt GetAssignmentsByPaperAsync(...)");
    }

    /// <summary>Lấy danh sách bài báo được phân công cho người phản biện đang đăng nhập.</summary>
    public Task<IReadOnlyList<ReviewAssignmentDto>> GetAssignmentsForReviewerAsync(Guid reviewerId, CancellationToken ct = default)
    {
        // TODO [Thành viên 4 (feature/m4-blind-assignment-invitation)]:
        // Lấy danh sách phân công theo reviewerId.
        throw new NotImplementedException("TODO [M4 - Blind Assignment & Invitation]: Cài đặt GetAssignmentsForReviewerAsync(...)");
    }
}
