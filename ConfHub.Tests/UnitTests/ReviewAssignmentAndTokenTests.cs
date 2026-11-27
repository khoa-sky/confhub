using ConfHub.Application.Interfaces;
using ConfHub.Domain.Interfaces;
using Moq;

namespace ConfHub.Tests.UnitTests;

/// <summary>
/// [THÀNH VIÊN 4 - BLIND ASSIGNMENT &amp; INVITATION] Bộ kiểm thử đơn vị (Unit Test) với xUnit + Moq
/// cho Luật Đề tài 19: Tối đa 2 phản biện, Cấm chấm bài cùng đơn vị (Affiliation) và Liên kết mời HMAC chỉ dùng 1 lần.
/// </summary>
public sealed class ReviewAssignmentAndTokenTests
{
    private readonly Mock<IPaperRepository> _papers = new();
    private readonly Mock<IReviewAssignmentRepository> _assignments = new();
    private readonly Mock<IUserAccountService> _userAccounts = new();
    private readonly Mock<IInvitationTokenService> _invitationTokens = new();
    private readonly Mock<INotificationServiceFactory> _notificationFactory = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    // TODO [Thành viên 4 (feature/m4-blind-assignment-invitation)]:
    // Viết tối thiểu 5 Unit Test cho các quy tắc cốt lõi của Đề tài 19:
    // 1. AssignReviewer_WhenReviewerHasSameAffiliationAsAuthor_ThrowsBusinessRuleException() (Cấm chấm bài cùng đơn vị)
    // 2. AssignReviewer_WhenPaperAlreadyHas2Reviewers_ThrowsConflictException() (Tối đa 2 phản biện)
    // 3. AssignReviewer_WithValidDifferentAffiliation_GeneratesOneTimeHmacTokenAndNotifies()
    // 4. RespondToInvitation_FirstTime_MarksInvitationUsedAndUpdatesStatus()
    // 5. RespondToInvitation_SecondTime_ThrowsConflictException_OneTimeUseOnly() (Liên kết mời chỉ dùng 1 lần)
}
