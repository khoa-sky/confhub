using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;

namespace ConfHub.Domain.Entities;

/// <summary>
/// [THÀNH VIÊN 1 - TEAM LEAD] Entity Phân công phản biện kín và quản lý trạng thái Liên kết mời dùng 1 lần (ĐT19).
/// </summary>
public class ReviewAssignment
{
    /// <summary>Mã định danh phân công.</summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>Khóa ngoại bài báo được phân công.</summary>
    public Guid PaperId { get; private set; }

    /// <summary>Khóa ngoại người phản biện.</summary>
    public Guid ReviewerId { get; private set; }

    /// <summary>Họ tên người phản biện (Ẩn đối với tác giả).</summary>
    public string ReviewerName { get; private set; } = string.Empty;

    /// <summary>Email người phản biện.</summary>
    public string ReviewerEmail { get; private set; } = string.Empty;

    /// <summary>Đơn vị công tác của người phản biện.</summary>
    public string ReviewerAffiliation { get; private set; } = string.Empty;

    /// <summary>Mã băm SHA-256 của liên kết mời phản biện (One-time Invitation Token Hash).</summary>
    public string InvitationTokenHash { get; private set; } = string.Empty;

    /// <summary>Thời điểm hết hạn của liên kết mời (UTC).</summary>
    public DateTime InvitationExpiresAtUtc { get; private set; }

    /// <summary>Cờ đánh dấu liên kết mời đã được sử dụng hay chưa (chỉ dùng 1 lần).</summary>
    public bool IsInvitationUsed { get; private set; }

    /// <summary>Thời điểm người phản biện bấm dùng liên kết mời (UTC).</summary>
    public DateTime? InvitationUsedAtUtc { get; private set; }

    /// <summary>Trạng thái lời mời (Pending, Accepted, Declined).</summary>
    public InvitationStatus Status { get; private set; } = InvitationStatus.Pending;

    /// <summary>Thời điểm phân công (UTC).</summary>
    public DateTime AssignedAtUtc { get; private set; } = DateTime.UtcNow;

    private ReviewAssignment() { }

    /// <summary>
    /// Factory method tạo phân công phản biện mới kèm mã băm liên kết mời.
    /// </summary>
    public static ReviewAssignment Create(
        Guid paperId,
        Guid reviewerId,
        string reviewerName,
        string reviewerEmail,
        string reviewerAffiliation,
        string invitationTokenHash,
        DateTime invitationExpiresAtUtc)
    {
        // TODO [Thành viên 1 - Team Lead (feature/m1-lead-core-devops)]:
        // Validate dữ liệu đầu vào và khởi tạo ReviewAssignment với IsInvitationUsed = false, Status = Pending.
        throw new NotImplementedException("TODO [M1 - Team Lead]: Cài đặt ReviewAssignment.Create(...)");
    }

    /// <summary>
    /// Quy tắc ĐT19: Liên kết mời phản biện chỉ dùng đúng 1 lần.
    /// </summary>
    public void ConsumeOneTimeInvitation(bool accept, DateTime currentUtc)
    {
        // TODO [Thành viên 1 - Team Lead (feature/m1-lead-core-devops)]:
        // 1. Nếu IsInvitationUsed == true -> Ném ConflictException (409: Liên kết mời đã được sử dụng).
        // 2. Nếu currentUtc > InvitationExpiresAtUtc -> Ném BusinessRuleException (400: Liên kết đã hết hạn).
        // 3. Đặt IsInvitationUsed = true, InvitationUsedAtUtc = currentUtc, và cập nhật Status (Accepted / Declined).
        throw new NotImplementedException("TODO [M1 - Team Lead]: Cài đặt ReviewAssignment.ConsumeOneTimeInvitation(...)");
    }
}
