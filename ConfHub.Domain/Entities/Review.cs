using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;

namespace ConfHub.Domain.Entities;

/// <summary>
/// [THÀNH VIÊN 1 - TEAM LEAD] Entity Phiếu chấm điểm phản biện kín (Blind Review).
/// </summary>
public class Review
{
    /// <summary>Điểm tối thiểu.</summary>
    public const int MinScore = 1;

    /// <summary>Điểm tối đa.</summary>
    public const int MaxScore = 5;

    /// <summary>Mã định danh phiếu chấm.</summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>Khóa ngoại tham chiếu tới phân công phản biện (Quan hệ 1-1).</summary>
    public Guid ReviewAssignmentId { get; private set; }

    /// <summary>Khóa ngoại tham chiếu tới bài báo.</summary>
    public Guid PaperId { get; private set; }

    /// <summary>Khóa ngoại tham chiếu tới người phản biện.</summary>
    public Guid ReviewerId { get; private set; }

    /// <summary>Điểm số (1 đến 5).</summary>
    public int Score { get; private set; }

    /// <summary>Khuyến nghị quyết định tương ứng với điểm số.</summary>
    public ReviewRecommendation Recommendation { get; private set; }

    /// <summary>Nhận xét chuyên môn gửi ẩn danh cho tác giả.</summary>
    public string CommentsForAuthor { get; private set; } = string.Empty;

    /// <summary>Nhận xét mật chỉ dành riêng cho Ban chương trình (Chair).</summary>
    public string ConfidentialCommentsForChair { get; private set; } = string.Empty;

    /// <summary>Thời điểm nộp kết quả phản biện (UTC).</summary>
    public DateTime ReviewedAtUtc { get; private set; } = DateTime.UtcNow;

    private Review() { }

    /// <summary>
    /// Factory method tạo phiếu chấm điểm phản biện kín.
    /// </summary>
    public static Review Create(
        Guid reviewAssignmentId,
        Guid paperId,
        Guid reviewerId,
        int score,
        string commentsForAuthor,
        string? confidentialCommentsForChair = null)
    {
        if (reviewAssignmentId == Guid.Empty)
            throw new ArgumentException("ReviewAssignmentId is required.", nameof(reviewAssignmentId));
        if (paperId == Guid.Empty)
            throw new ArgumentException("PaperId is required.", nameof(paperId));
        if (reviewerId == Guid.Empty)
            throw new ArgumentException("ReviewerId is required.", nameof(reviewerId));
        if (score < MinScore || score > MaxScore)
            throw new BusinessRuleException($"Review score must be between {MinScore} and {MaxScore}.");
        if (string.IsNullOrWhiteSpace(commentsForAuthor))
            throw new ArgumentException("CommentsForAuthor cannot be empty.", nameof(commentsForAuthor));

        return new Review
        {
            Id = Guid.NewGuid(),
            ReviewAssignmentId = reviewAssignmentId,
            PaperId = paperId,
            ReviewerId = reviewerId,
            Score = score,
            Recommendation = (ReviewRecommendation)score,
            CommentsForAuthor = commentsForAuthor.Trim(),
            ConfidentialCommentsForChair = confidentialCommentsForChair?.Trim() ?? string.Empty,
            ReviewedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>Trả về chuỗi tóm tắt ẩn danh cho tác giả.</summary>
    public string AnonymousSummary(int reviewerIndex) =>
        $"[Reviewer #{reviewerIndex}] Score: {Score}/5 ({Recommendation}) - {CommentsForAuthor}";
}
