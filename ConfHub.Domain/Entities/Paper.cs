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
        if (conferenceId == Guid.Empty)
            throw new ArgumentException("ConferenceId is required.", nameof(conferenceId));
        if (authorId == Guid.Empty)
            throw new ArgumentException("AuthorId is required.", nameof(authorId));
        if (string.IsNullOrWhiteSpace(authorName))
            throw new ArgumentException("AuthorName cannot be empty.", nameof(authorName));
        if (string.IsNullOrWhiteSpace(authorEmail) || !authorEmail.Contains('@', StringComparison.Ordinal))
            throw new ArgumentException("AuthorEmail must be a valid email address.", nameof(authorEmail));
        if (string.IsNullOrWhiteSpace(authorAffiliation))
            throw new ArgumentException("AuthorAffiliation cannot be empty.", nameof(authorAffiliation));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Paper title cannot be empty.", nameof(title));
        if (string.IsNullOrWhiteSpace(@abstract))
            throw new ArgumentException("Paper abstract cannot be empty.", nameof(@abstract));

        return new Paper
        {
            Id = Guid.NewGuid(),
            ConferenceId = conferenceId,
            AuthorId = authorId,
            AuthorName = authorName.Trim(),
            AuthorEmail = authorEmail.Trim(),
            AuthorAffiliation = authorAffiliation.Trim(),
            Title = title.Trim(),
            Abstract = @abstract.Trim(),
            Keywords = keywords?.Trim() ?? string.Empty,
            ManuscriptUrl = string.IsNullOrWhiteSpace(manuscriptUrl)
                ? "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf"
                : manuscriptUrl.Trim(),
            Status = PaperStatus.Submitted,
            SubmittedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Cập nhật thông tin bản thảo khi bài báo còn ở trạng thái Submitted.
    /// </summary>
    public void UpdateManuscript(string title, string @abstract, string keywords, string manuscriptUrl)
    {
        if (Status != PaperStatus.Submitted)
            throw new BusinessRuleException("Paper manuscript can only be updated while in Submitted status.");
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Paper title cannot be empty.", nameof(title));
        if (string.IsNullOrWhiteSpace(@abstract))
            throw new ArgumentException("Paper abstract cannot be empty.", nameof(@abstract));

        Title = title.Trim();
        Abstract = @abstract.Trim();
        Keywords = keywords?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(manuscriptUrl))
        {
            ManuscriptUrl = manuscriptUrl.Trim();
        }
    }

    /// <summary>
    /// Kiểm tra quy tắc nghiệp vụ cốt lõi của Đề tài 19 trước khi phân công phản biện:
    /// 1. Tác giả không được tự chấm bài mình.
    /// 2. Phản biện KHÔNG được cùng đơn vị công tác (AuthorAffiliation == reviewerAffiliation) -> Ném BusinessRuleException.
    /// 3. Mỗi bài chỉ tối đa 2 phản biện (currentActiveReviewerCount >= 2) -> Ném ConflictException.
    /// </summary>
    public void EnsureCanAssignReviewer(Guid reviewerId, string reviewerAffiliation, int currentActiveReviewerCount)
    {
        if (reviewerId == AuthorId)
            throw new BusinessRuleException("Conflict of Interest: An author cannot review their own paper.");

        if (!string.IsNullOrWhiteSpace(reviewerAffiliation) &&
            string.Equals(AuthorAffiliation.Trim(), reviewerAffiliation.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException(
                $"Conflict of Interest: Reviewer affiliation '{reviewerAffiliation.Trim()}' cannot be the same as the author's affiliation '{AuthorAffiliation}'.");
        }

        if (currentActiveReviewerCount >= RequiredReviewersCount)
        {
            throw new ConflictException(
                $"Paper has already reached the maximum of {RequiredReviewersCount} active reviewers.");
        }
    }

    /// <summary>Chuyển trạng thái bài báo sang UnderReview.</summary>
    public void MarkUnderReview()
    {
        if (Status == PaperStatus.Submitted)
        {
            Status = PaperStatus.UnderReview;
        }
    }

    /// <summary>Chốt kết quả Accepted/Rejected khi đã nhận đủ 2 bài chấm phản biện.</summary>
    public void FinalizeDecisionFromReviews(IReadOnlyCollection<int> scores)
    {
        if (scores is null || scores.Count < RequiredReviewersCount)
            return;

        var averageScore = scores.Average();
        Status = averageScore >= AcceptanceScoreThreshold
            ? PaperStatus.Accepted
            : PaperStatus.Rejected;
    }
}
