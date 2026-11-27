using ConfHub.Domain.Interfaces;
using Moq;

namespace ConfHub.Tests.UnitTests;

/// <summary>
/// [THÀNH VIÊN 3 - PAPER SUBMISSION] Bộ kiểm thử đơn vị (Unit Test) với xUnit + Moq
/// cho Nộp bài báo, Decorator LoggingPaperRepository, Phân trang và Chống lỗi IDOR (Chương 3 &amp; 4).
/// </summary>
public sealed class PaperSubmissionTests
{
    private readonly Mock<IConferenceRepository> _conferences = new();
    private readonly Mock<IPaperRepository> _papers = new();
    private readonly Mock<IReviewAssignmentRepository> _assignments = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    // TODO [Thành viên 3 (feature/m3-paper-submission)]:
    // Viết tối thiểu 4 Unit Test theo mẫu Arrange - Act - Assert:
    // 1. SubmitPaper_WhenConferenceOpen_SavesPaperAndCallsUnitOfWorkOnce()
    // 2. SubmitPaper_WhenConferenceDeadlinePassed_ThrowsBusinessRuleException()
    // 3. GetPaperById_WhenRequestedByDifferentAuthor_ThrowsForbiddenAccessException_IDOR()
    // 4. GetBlindPaperForReviewer_WhenAssigned_ReturnsDtoWithoutAuthorIdentity()
}
