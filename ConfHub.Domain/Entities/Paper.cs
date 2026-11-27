using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;

namespace ConfHub.Domain.Entities;

/// <summary>
/// [THÀNH VIÊN 1 - TEAM LEAD] Entity Bài báo khoa học nộp vào hội nghị (Đề tài 19: ConfHub).
/// </summary>
public class Paper
{
    /// <summary>Số lượng phản biện bắt buộc cho mỗi bài báo theo đề tài ĐT19.</summary>
    public const int RequiredReviewersCount = 2;

    /// <summary>Ngưỡng điểm trung bình tối thiểu để bài báo được Accepted.</summary>
    public const double AcceptanceScoreThreshold = 3.0;

    /// <summary>Mã định danh bài báo.</summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>Khóa ngoại tham chiếu tới Hội nghị (<see cref="Conference"/>).</summary>
    public Guid ConferenceId { get; private set; }

    /// <summary>Khóa ngoại tham chiếu tới tài khoản Tác giả nộp bài.</summary>
    public Guid AuthorId { get; private set; }

    /// <summary>Họ tên tác giả (Ẩn khi phản biện xem bài - Blind Review).</summary>
    public string AuthorName { get; private set; } = string.Empty;

    /// <summary>Email tác giả (Ẩn khi phản biện xem bài - Blind Review).</summary>
    public string AuthorEmail { get; private set; } = string.Empty;

    /// <summary>
    /// Đơn vị công tác của tác giả (Affiliation - VD: "Dong Thap University").
    /// Dùng để kiểm tra quy tắc ĐT19: Phản biện không được chấm bài cùng đơn vị với tác giả.
    /// </summary>
    public string AuthorAffiliation { get; private set; } = string.Empty;

    /// <summary>Tiêu đề bài báo.</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>Tóm tắt nội dung bài báo (Abstract).</summary>
    public string Abstract { get; private set; } = string.Empty;

    /// <summary>Từ khóa nghiên cứu.</summary>
    public string Keywords { get; private set; } = string.Empty;

    /// <summary>Đường dẫn tệp PDF bản thảo ẩn danh.</summary>
    public string ManuscriptUrl { get; private set; } = string.Empty;

    /// <summary>Trạng thái bài báo (Submitted, UnderReview, Accepted, Rejected).</summary>
    public PaperStatus Status { get; private set; } = PaperStatus.Submitted;

    /// <summary>Thời điểm nộp bài (UTC).</summary>
    public DateTime SubmittedAtUtc { get; private set; } = DateTime.UtcNow;

    private Paper() { }

    /// <summary>
    /// Factory method khởi tạo thực thể <see cref="Paper"/> (Chương 1 &amp; Chương 3).
    /// </summary>
    public static Paper Create(
        Guid conferenceId,
        Guid authorId,
        string authorName,
        string authorEmail,
        string authorAffiliation,
        string title,
        string @abstract,
        string keywords,
        string manuscriptUrl)
    {
        // TODO [Thành viên 1 - Team Lead (feature/m1-lead-core-devops)]:
        // 1. Kiểm tra dữ liệu đầu vào (conferenceId, authorId != Guid.Empty; authorName, authorAffiliation, title, abstract không rỗng; authorEmail có '@').
        // 2. Nếu sai ném ArgumentException.
        // 3. Khởi tạo và trả về đối tượng Paper với Status = PaperStatus.Submitted.
        throw new NotImplementedException("TODO [M1 - Team Lead]: Cài đặt Paper.Create(...)");
    }

    /// <summary>
    /// Cập nhật thông tin bản thảo khi bài báo còn ở trạng thái Submitted.
    /// </summary>
    public void UpdateManuscript(string title, string @abstract, string keywords, string manuscriptUrl)
    {
        // TODO [Thành viên 1 - Team Lead (feature/m1-lead-core-devops)]:
        // 1. Kiểm tra nếu Status != PaperStatus.Submitted thì ném BusinessRuleException.
        // 2. Kiểm tra title, abstract không rỗng.
        // 3. Cập nhật các thuộc tính.
        throw new NotImplementedException("TODO [M1 - Team Lead]: Cài đặt Paper.UpdateManuscript(...)");
    }

    /// <summary>
    /// Kiểm tra quy tắc nghiệp vụ cốt lõi của Đề tài 19 trước khi phân công phản biện:
    /// 1. Tác giả không được tự chấm bài mình.
    /// 2. Phản biện KHÔNG được cùng đơn vị công tác (AuthorAffiliation == reviewerAffiliation) -> Ném BusinessRuleException.
    /// 3. Mỗi bài chỉ tối đa 2 phản biện (currentActiveReviewerCount >= 2) -> Ném ConflictException.
    /// </summary>
    public void EnsureCanAssignReviewer(Guid reviewerId, string reviewerAffiliation, int currentActiveReviewerCount)
    {
        // TODO [Thành viên 1 - Team Lead (feature/m1-lead-core-devops)]:
        // Cài đặt 3 kiểm tra quy tắc nghiệp vụ ĐT19 tại đây.
        throw new NotImplementedException("TODO [M1 - Team Lead]: Cài đặt quy tắc ĐT19 trong Paper.EnsureCanAssignReviewer(...)");
    }

    /// <summary>Chuyển trạng thái bài báo sang UnderReview.</summary>
    public void MarkUnderReview()
    {
        // TODO [Thành viên 1 - Team Lead]: Chuyển Status sang PaperStatus.UnderReview nếu đang là Submitted.
        throw new NotImplementedException("TODO [M1 - Team Lead]: Cài đặt Paper.MarkUnderReview()");
    }

    /// <summary>Chốt kết quả Accepted/Rejected khi đã nhận đủ 2 bài chấm phản biện.</summary>
    public void FinalizeDecisionFromReviews(IReadOnlyCollection<int> scores)
    {
        // TODO [Thành viên 1 - Team Lead]:
        // Nếu scores.Count >= RequiredReviewersCount (2), tính điểm trung bình:
        // >= AcceptanceScoreThreshold (3.0) -> PaperStatus.Accepted, ngược lại -> PaperStatus.Rejected.
        throw new NotImplementedException("TODO [M1 - Team Lead]: Cài đặt Paper.FinalizeDecisionFromReviews(...)");
    }
}
