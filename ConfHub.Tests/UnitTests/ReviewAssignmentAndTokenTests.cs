using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Application.Patterns;
using ConfHub.Application.Services;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;
using ConfHub.Domain.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ConfHub.Tests.UnitTests;

/// <summary>
/// [OOP-3 - BLIND ASSIGNMENT &amp; INVITATION] Unit tests with xUnit + Moq
/// for Topic 19 business rules: Max 2 reviewers, Conflict of Interest (same Affiliation),
/// and One-time HMAC-SHA256 Invitation Link consumption.
/// </summary>
public sealed class ReviewAssignmentAndTokenTests
{
    private readonly Mock<IPaperRepository> _papers = new();
    private readonly Mock<IReviewAssignmentRepository> _assignments = new();
    private readonly Mock<IUserAccountService> _userAccounts = new();
    private readonly Mock<IInvitationTokenService> _invitationTokens = new();
    private readonly Mock<INotificationServiceFactory> _notificationFactory = new();
    private readonly Mock<INotificationService> _notificationService = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private ReviewAssignmentService CreateService() =>
        new(
            _papers.Object,
            _assignments.Object,
            _userAccounts.Object,
            _invitationTokens.Object,
            _notificationFactory.Object,
            _unitOfWork.Object,
            NullLogger<ReviewAssignmentService>.Instance);

    [Fact]
    public async Task AssignReviewer_WhenReviewerHasSameAffiliationAsAuthor_ThrowsBusinessRuleException()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Blind Peer Review Security",
            "Detailed abstract on double-blind peer review...",
            "security, blind-review",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

        var reviewer = new UserAccountDto(
            reviewerId,
            "reviewer.dthu@dthu.edu.vn",
            "TS. Tran Van B",
            "  dong thap university  ",
            ["Reviewer"],
            []);

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _userAccounts.Setup(u => u.FindByIdAsync(reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reviewer);
        _assignments.Setup(a => a.ExistsAsync(paper.Id, reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _assignments.Setup(a => a.CountActiveByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        var service = CreateService();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.AssignReviewerAsync(new AssignReviewerCommand(paper.Id, reviewerId)));

        Assert.Contains("Conflict of Interest", ex.Message, StringComparison.OrdinalIgnoreCase);
        _assignments.Verify(a => a.Add(It.IsAny<ReviewAssignment>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AssignReviewer_WhenPaperAlreadyHas2Reviewers_ThrowsConflictException()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Blind Peer Review Security",
            "Detailed abstract on double-blind peer review...",
            "security, blind-review",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

        var thirdReviewer = new UserAccountDto(
            reviewerId,
            "reviewer3@hcmus.edu.vn",
            "PGS.TS. Nguyen Van C",
            "VNU-HCM University of Science",
            ["Reviewer"],
            []);

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _userAccounts.Setup(u => u.FindByIdAsync(reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(thirdReviewer);
        _assignments.Setup(a => a.ExistsAsync(paper.Id, reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _assignments.Setup(a => a.CountActiveByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        var service = CreateService();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ConflictException>(() =>
            service.AssignReviewerAsync(new AssignReviewerCommand(paper.Id, reviewerId)));

        Assert.Contains("maximum of 2", ex.Message, StringComparison.OrdinalIgnoreCase);
        _assignments.Verify(a => a.Add(It.IsAny<ReviewAssignment>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AssignReviewer_WhenReviewerAlreadyAssigned_ThrowsConflictException()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Blind Peer Review Security",
            "Detailed abstract on double-blind peer review...",
            "security, blind-review",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

        var reviewer = new UserAccountDto(
            reviewerId,
            "reviewer1@ctu.edu.vn",
            "TS. Le Hoang Nam",
            "Can Tho University",
            ["Reviewer"],
            []);

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _userAccounts.Setup(u => u.FindByIdAsync(reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reviewer);
        _assignments.Setup(a => a.ExistsAsync(paper.Id, reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = CreateService();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ConflictException>(() =>
            service.AssignReviewerAsync(new AssignReviewerCommand(paper.Id, reviewerId)));

        Assert.Contains("already assigned", ex.Message, StringComparison.OrdinalIgnoreCase);
        _assignments.Verify(
            a => a.CountActiveByPaperIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _assignments.Verify(a => a.Add(It.IsAny<ReviewAssignment>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RespondToInvitation_FirstTimeWithValidToken_MarksInvitationUsedAndUpdatesStatus()
    {
        // Arrange
        var paperId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        const string rawToken = "validPayload.validSignature";
        const string tokenHash = "sha256_valid_token_hash";

        var assignment = ReviewAssignment.Create(
            paperId,
            reviewerId,
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            tokenHash,
            DateTime.UtcNow.AddDays(7));

        var payload = new InvitationTokenPayload(
            paperId,
            reviewerId,
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds());

        _invitationTokens.Setup(t => t.ValidateToken(rawToken))
            .Returns((InvitationTokenValidationResult.Valid, payload, tokenHash));
        _assignments.Setup(a => a.GetByTokenHashAsync(tokenHash, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assignment);

        var service = CreateService();

        // Act
        var dto = await service.RespondToInvitationAsync(new RespondToInvitationCommand(rawToken, Accept: true));

        // Assert
        Assert.True(dto.IsInvitationUsed);
        Assert.Equal(InvitationStatus.Accepted.ToString(), dto.Status);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RespondToInvitation_SecondTime_ThrowsConflictException_OneTimeUseOnly()
    {
        // Arrange
        var paperId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        const string rawToken = "validPayload.validSignature";
        const string tokenHash = "sha256_used_token_hash";

        var assignment = ReviewAssignment.Create(
            paperId,
            reviewerId,
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            tokenHash,
            DateTime.UtcNow.AddDays(7));

        // First use consumes the invitation
        assignment.ConsumeOneTimeInvitation(accept: true, DateTime.UtcNow);

        var payload = new InvitationTokenPayload(
            paperId,
            reviewerId,
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds());

        _invitationTokens.Setup(t => t.ValidateToken(rawToken))
            .Returns((InvitationTokenValidationResult.Valid, payload, tokenHash));
        _assignments.Setup(a => a.GetByTokenHashAsync(tokenHash, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assignment);

        var service = CreateService();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ConflictException>(() =>
            service.RespondToInvitationAsync(new RespondToInvitationCommand(rawToken, Accept: true)));

        Assert.Contains("already been used", ex.Message, StringComparison.OrdinalIgnoreCase);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RespondToInvitation_WhenDeclinedWithValidToken_MarksInvitationUsedAndSetsDeclinedStatus()
    {
        // Arrange
        var paperId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        const string rawToken = "validPayload.validSignature";
        const string tokenHash = "sha256_valid_decline_token_hash";

        var assignment = ReviewAssignment.Create(
            paperId,
            reviewerId,
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            tokenHash,
            DateTime.UtcNow.AddDays(7));

        var payload = new InvitationTokenPayload(
            paperId,
            reviewerId,
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds());

        _invitationTokens.Setup(t => t.ValidateToken(rawToken))
            .Returns((InvitationTokenValidationResult.Valid, payload, tokenHash));
        _assignments.Setup(a => a.GetByTokenHashAsync(tokenHash, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assignment);

        var service = CreateService();

        // Act
        var dto = await service.RespondToInvitationAsync(new RespondToInvitationCommand(rawToken, Accept: false));

        // Assert
        Assert.True(dto.IsInvitationUsed);
        Assert.Equal(InvitationStatus.Declined.ToString(), dto.Status);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RespondToInvitation_WhenDeclinedSecondTime_ThrowsConflictException_OneTimeUseOnly()
    {
        // Arrange
        var paperId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        const string rawToken = "validPayload.validSignature";
        const string tokenHash = "sha256_used_decline_token_hash";

        var assignment = ReviewAssignment.Create(
            paperId,
            reviewerId,
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            tokenHash,
            DateTime.UtcNow.AddDays(7));

        assignment.ConsumeOneTimeInvitation(accept: false, DateTime.UtcNow);

        var payload = new InvitationTokenPayload(
            paperId,
            reviewerId,
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds());

        _invitationTokens.Setup(t => t.ValidateToken(rawToken))
            .Returns((InvitationTokenValidationResult.Valid, payload, tokenHash));
        _assignments.Setup(a => a.GetByTokenHashAsync(tokenHash, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assignment);

        var service = CreateService();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ConflictException>(() =>
            service.RespondToInvitationAsync(new RespondToInvitationCommand(rawToken, Accept: false)));

        Assert.Contains("already been used", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(InvitationStatus.Declined, assignment.Status);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RespondToInvitation_WhenTokenSignatureTampered_ThrowsBusinessRuleException()
    {
        // Arrange
        const string tamperedToken = "tamperedPayload.invalidHmacSignature";

        _invitationTokens.Setup(t => t.ValidateToken(tamperedToken))
            .Returns((InvitationTokenValidationResult.InvalidSignature, null, "tampered_hash"));

        var service = CreateService();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.RespondToInvitationAsync(new RespondToInvitationCommand(tamperedToken, Accept: true)));

        Assert.Contains("Invalid or tampered", ex.Message, StringComparison.OrdinalIgnoreCase);
        _assignments.Verify(a => a.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RespondToInvitation_WhenTokenExpired_ThrowsBusinessRuleException()
    {
        // Arrange
        const string expiredToken = "expiredPayload.validSignature";
        const string tokenHash = "sha256_expired_token_hash";

        var payload = new InvitationTokenPayload(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTimeOffset.UtcNow.AddDays(-14).ToUnixTimeSeconds(),
            DateTimeOffset.UtcNow.AddDays(-7).ToUnixTimeSeconds());

        _invitationTokens.Setup(t => t.ValidateToken(expiredToken))
            .Returns((InvitationTokenValidationResult.Expired, payload, tokenHash));

        var service = CreateService();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.RespondToInvitationAsync(new RespondToInvitationCommand(expiredToken, Accept: true)));

        Assert.Contains("expired", ex.Message, StringComparison.OrdinalIgnoreCase);
        _assignments.Verify(
            a => a.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AssignReviewer_WithValidDifferentAffiliation_GeneratesOneTimeHmacTokenAndNotifiesViaFactory()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Blind Peer Review Security",
            "Detailed abstract on double-blind peer review...",
            "security, blind-review",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

        var reviewer = new UserAccountDto(
            reviewerId,
            "reviewer1@ctu.edu.vn",
            "TS. Le Hoang Nam",
            "Can Tho University",
            ["Reviewer"],
            []);

        var expiresAt = DateTime.UtcNow.AddDays(7);
        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _userAccounts.Setup(u => u.FindByIdAsync(reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reviewer);
        _assignments.Setup(a => a.ExistsAsync(paper.Id, reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _assignments.Setup(a => a.CountActiveByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _invitationTokens.Setup(t => t.GenerateToken(paper.Id, reviewerId))
            .Returns(("signedPayload.hmacSig", "sha256_hash_123", expiresAt));
        _notificationFactory.Setup(f => f.Create(NotificationChannel.Slack))
            .Returns(_notificationService.Object);

        var service = CreateService();

        // Act
        var result = await service.AssignReviewerAsync(
            new AssignReviewerCommand(paper.Id, reviewerId, NotificationChannel.Slack));

        // Assert
        Assert.Equal("signedPayload.hmacSig", result.OneTimeInvitationToken);
        Assert.Contains("signedPayload.hmacSig", result.OneTimeInvitationUrl);
        Assert.Equal(PaperStatus.UnderReview, paper.Status);
        _assignments.Verify(a => a.Add(It.IsAny<ReviewAssignment>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _notificationFactory.Verify(f => f.Create(NotificationChannel.Slack), Times.Once);
        _notificationService.Verify(
            n => n.SendAsync(reviewer.Email, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public void NotificationServiceFactory_Create_ReturnsMatchingChannelService()
    {
        // Arrange
        var email = new EmailNotificationService(NullLogger<EmailNotificationService>.Instance);
        var console = new ConsoleNotificationService(NullLogger<ConsoleNotificationService>.Instance);
        var slack = new SlackNotificationService(NullLogger<SlackNotificationService>.Instance);
        var factory = new NotificationServiceFactory(email, console, slack);

        // Act & Assert
        Assert.Same(email, factory.Create(NotificationChannel.Email));
        Assert.Same(console, factory.Create(NotificationChannel.Console));
        Assert.Same(slack, factory.Create(NotificationChannel.Slack));
    }
}
