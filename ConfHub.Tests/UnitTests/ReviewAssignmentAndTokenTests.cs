using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Application.Patterns;
using ConfHub.Application.Services;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;
using ConfHub.Domain.Interfaces;
using ConfHub.Infrastructure.Data;
using ConfHub.Infrastructure.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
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

    [Fact]
    public void NotificationServiceFactory_Create_WhenUnsupportedChannel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var factory = new NotificationServiceFactory(
            new EmailNotificationService(NullLogger<EmailNotificationService>.Instance),
            new ConsoleNotificationService(NullLogger<ConsoleNotificationService>.Instance),
            new SlackNotificationService(NullLogger<SlackNotificationService>.Instance));

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => factory.Create((NotificationChannel)999));
    }

    [Fact]
    public async Task NotificationServices_ChannelAndSendAsync_MatchExpectedChannelAndComplete()
    {
        // Arrange
        var email = new EmailNotificationService(NullLogger<EmailNotificationService>.Instance);
        var console = new ConsoleNotificationService(NullLogger<ConsoleNotificationService>.Instance);
        var slack = new SlackNotificationService(NullLogger<SlackNotificationService>.Instance);

        // Act
        await email.SendAsync("reviewer1@ctu.edu.vn", "Invitation", "Please review.");
        await console.SendAsync("reviewer1@ctu.edu.vn", "Invitation", "Please review.");
        await slack.SendAsync("#blind-reviews", "Invitation", "Please review.");

        // Assert
        Assert.Equal(NotificationChannel.Email, email.Channel);
        Assert.Equal(NotificationChannel.Console, console.Channel);
        Assert.Equal(NotificationChannel.Slack, slack.Channel);
    }

    [Fact]
    public async Task AssignReviewer_WhenPaperNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var paperId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        _papers.Setup(r => r.GetByIdAsync(paperId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Paper?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.AssignReviewerAsync(new AssignReviewerCommand(paperId, reviewerId)));
        _assignments.Verify(a => a.Add(It.IsAny<ReviewAssignment>()), Times.Never);
    }

    [Fact]
    public async Task AssignReviewer_WhenReviewerNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Blind Peer Review Security",
            "Detailed abstract on double-blind peer review...",
            "security",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");
        var reviewerId = Guid.NewGuid();

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _userAccounts.Setup(u => u.FindByIdAsync(reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserAccountDto?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.AssignReviewerAsync(new AssignReviewerCommand(paper.Id, reviewerId)));
        _assignments.Verify(a => a.Add(It.IsAny<ReviewAssignment>()), Times.Never);
    }

    [Fact]
    public async Task AssignReviewer_WhenReviewerIsAuthor_ThrowsBusinessRuleException()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Blind Peer Review Security",
            "Detailed abstract on double-blind peer review...",
            "security",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

        var selfReviewer = new UserAccountDto(
            authorId,
            "author@dthu.edu.vn",
            "Dinh Le Anh Khoa",
            "Can Tho University",
            ["Reviewer"],
            []);

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _userAccounts.Setup(u => u.FindByIdAsync(authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(selfReviewer);
        _assignments.Setup(a => a.ExistsAsync(paper.Id, authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _assignments.Setup(a => a.CountActiveByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        var service = CreateService();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.AssignReviewerAsync(new AssignReviewerCommand(paper.Id, authorId)));
        Assert.Contains("own paper", ex.Message, StringComparison.OrdinalIgnoreCase);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RespondToInvitation_WhenAssignmentNotFound_ThrowsNotFoundException()
    {
        // Arrange
        const string rawToken = "validPayload.validSignature";
        const string tokenHash = "sha256_missing_assignment_hash";
        var payload = new InvitationTokenPayload(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds());

        _invitationTokens.Setup(t => t.ValidateToken(rawToken))
            .Returns((InvitationTokenValidationResult.Valid, payload, tokenHash));
        _assignments.Setup(a => a.GetByTokenHashAsync(tokenHash, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ReviewAssignment?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.RespondToInvitationAsync(new RespondToInvitationCommand(rawToken, Accept: true)));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAssignmentsForPaper_WhenPaperExists_ReturnsMappedDtos()
    {
        // Arrange
        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Zero-Trust Blind Review",
            "Detailed abstract...",
            "security",
            "https://confhub.dthu.edu.vn/manuscripts/zt.pdf");
        var assignment = ReviewAssignment.Create(
            paper.Id,
            Guid.NewGuid(),
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            "hash_1",
            DateTime.UtcNow.AddDays(7));

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(a => a.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([assignment]);

        var service = CreateService();

        // Act
        var results = await service.GetAssignmentsForPaperAsync(paper.Id);

        // Assert
        Assert.Single(results);
        Assert.Equal("Zero-Trust Blind Review", results[0].PaperTitle);
        Assert.Equal("reviewer1@ctu.edu.vn", results[0].ReviewerEmail);
    }

    [Fact]
    public async Task GetAssignmentsByPaper_WhenPaperNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var paperId = Guid.NewGuid();
        _papers.Setup(r => r.GetByIdAsync(paperId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Paper?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetAssignmentsByPaperAsync(paperId));
    }

    [Fact]
    public async Task GetMyAssignments_WhenReviewerHasAssignments_ReturnsPaperTitlesAndFallback()
    {
        // Arrange
        var reviewerId = Guid.NewGuid();
        var existingPaper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Paper One",
            "Detailed abstract...",
            "security",
            "https://confhub.dthu.edu.vn/manuscripts/p1.pdf");
        var missingPaperId = Guid.NewGuid();

        var assignment1 = ReviewAssignment.Create(
            existingPaper.Id, reviewerId, "TS. Le Hoang Nam", "reviewer1@ctu.edu.vn", "Can Tho University", "h1", DateTime.UtcNow.AddDays(7));
        var assignment2 = ReviewAssignment.Create(
            missingPaperId, reviewerId, "TS. Le Hoang Nam", "reviewer1@ctu.edu.vn", "Can Tho University", "h2", DateTime.UtcNow.AddDays(7));

        _assignments.Setup(a => a.GetByReviewerIdAsync(reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([assignment1, assignment2]);
        _papers.Setup(p => p.GetByIdAsync(existingPaper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPaper);
        _papers.Setup(p => p.GetByIdAsync(missingPaperId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Paper?)null);

        var service = CreateService();

        // Act
        var results = await service.GetMyAssignmentsAsync(reviewerId);

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Equal("Paper One", results[0].PaperTitle);
        Assert.Equal(string.Empty, results[1].PaperTitle);
    }

    private static HmacInvitationTokenService CreateHmacService(string secret = "ConfHub_Test_Invitation_Hmac_Secret_Key_32_Bytes_2026!")
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["InvitationSettings:Secret"] = secret
            })
            .Build();
        return new HmacInvitationTokenService(config);
    }

    private static string SignCustomPayload(string rawBodyJson, string secret)
    {
        var body = Base64UrlEncode(Encoding.UTF8.GetBytes(rawBodyJson));
        var sig = Base64UrlEncode(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body)));
        return $"{body}.{sig}";
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    [Fact]
    public void HmacInvitationTokenService_GenerateAndValidate_ReturnsValidPayloadAndMatchingHash()
    {
        // Arrange
        var tokenService = CreateHmacService();
        var paperId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();

        // Act
        var (rawToken, tokenHash, expiresAtUtc) = tokenService.GenerateToken(paperId, reviewerId);
        var (result, payload, validatedHash) = tokenService.ValidateToken(rawToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.Valid, result);
        Assert.NotNull(payload);
        Assert.Equal(paperId, payload!.PaperId);
        Assert.Equal(reviewerId, payload.ReviewerId);
        Assert.Equal(tokenHash, validatedHash);
        Assert.True(expiresAtUtc > DateTime.UtcNow.AddDays(6));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-two-part-token")]
    [InlineData("part1.part2.part3")]
    [InlineData(".signatureOnly")]
    [InlineData("bodyOnly.")]
    [InlineData("validBody.invalid*base64*chars")]
    public void HmacInvitationTokenService_ValidateToken_WhenEmptyOrMalformed_ReturnsInvalidSignature(string malformedToken)
    {
        // Arrange
        var tokenService = CreateHmacService();

        // Act
        var (result, payload, _) = tokenService.ValidateToken(malformedToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.InvalidSignature, result);
        Assert.Null(payload);
    }

    [Fact]
    public void HmacInvitationTokenService_ValidateToken_WhenPayloadOrSignatureTampered_ReturnsInvalidSignature()
    {
        // Arrange
        var tokenService = CreateHmacService();
        var (rawToken, _, _) = tokenService.GenerateToken(Guid.NewGuid(), Guid.NewGuid());
        var parts = rawToken.Split('.');

        var tamperedPayloadToken = $"{parts[0]}A.{parts[1]}";
        var tamperedSigChar = parts[1][^1] == 'A' ? 'B' : 'A';
        var tamperedSignatureToken = $"{parts[0]}.{parts[1][..^1]}{tamperedSigChar}";

        // Act
        var payloadResult = tokenService.ValidateToken(tamperedPayloadToken);
        var signatureResult = tokenService.ValidateToken(tamperedSignatureToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.InvalidSignature, payloadResult.Result);
        Assert.Null(payloadResult.Payload);
        Assert.Equal(InvitationTokenValidationResult.InvalidSignature, signatureResult.Result);
        Assert.Null(signatureResult.Payload);
    }

    [Fact]
    public void HmacInvitationTokenService_ValidateToken_WhenSignedWithDifferentSecret_ReturnsInvalidSignature()
    {
        // Arrange
        var issuer = CreateHmacService("Secret_One_At_Least_32_Bytes_Long_2026!!");
        var verifier = CreateHmacService("Secret_Two_At_Least_32_Bytes_Long_2026!!");
        var (rawToken, _, _) = issuer.GenerateToken(Guid.NewGuid(), Guid.NewGuid());

        // Act
        var (result, payload, _) = verifier.ValidateToken(rawToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.InvalidSignature, result);
        Assert.Null(payload);
    }

    [Theory]
    [InlineData("not-json-payload")]
    [InlineData("null")]
    public void HmacInvitationTokenService_ValidateToken_WhenSignedPayloadNotDeserializable_ReturnsInvalidSignature(string rawPayload)
    {
        // Arrange
        const string secret = "ConfHub_Test_Invitation_Hmac_Secret_Key_32_Bytes_2026!";
        var tokenService = CreateHmacService(secret);
        var signedToken = SignCustomPayload(rawPayload, secret);

        // Act
        var (result, payload, _) = tokenService.ValidateToken(signedToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.InvalidSignature, result);
        Assert.Null(payload);
    }

    [Fact]
    public void HmacInvitationTokenService_ValidateToken_WhenTokenExpired_ReturnsExpiredWithPayload()
    {
        // Arrange
        const string secret = "ConfHub_Test_Invitation_Hmac_Secret_Key_32_Bytes_2026!";
        var tokenService = CreateHmacService(secret);
        var expiredPayload = new InvitationTokenPayload(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTimeOffset.UtcNow.AddDays(-10).ToUnixTimeSeconds(),
            DateTimeOffset.UtcNow.AddMinutes(-5).ToUnixTimeSeconds());
        var signedToken = SignCustomPayload(JsonSerializer.Serialize(expiredPayload), secret);

        // Act
        var (result, payload, tokenHash) = tokenService.ValidateToken(signedToken);

        // Assert
        Assert.Equal(InvitationTokenValidationResult.Expired, result);
        Assert.NotNull(payload);
        Assert.Equal(expiredPayload.PaperId, payload!.PaperId);
        Assert.False(string.IsNullOrWhiteSpace(tokenHash));
    }
}

public sealed class IsolatedInvitationsWebAppFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"ConfHubInvitationsTestDb_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ConfHubDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.AddDbContext<ConfHubDbContext>(options => options.UseInMemoryDatabase(_dbName));
        });
    }
}

/// <summary>
/// [IN4533 - INVITATIONS &amp; USERS HTTP INTEGRATION TESTS] Verifies InvitationsController,
/// UsersController, ProblemDetails (400 COI / 409 max 2 / 409 replay), and one-time HMAC flow via WebApplicationFactory.
/// </summary>
public sealed class InvitationAndUserEndpointsIntegrationTests(IsolatedInvitationsWebAppFactory factory)
    : IClassFixture<IsolatedInvitationsWebAppFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private sealed record LoginBody(string Email, string Password);
    private sealed record UserSummaryResponse(Guid Id, string Email, string DisplayName, string Affiliation, List<string> Roles);

    private async Task<AuthTokensDto> LoginAsync(string email, string password = "Password123")
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login", new LoginBody(email, password));
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<AuthTokensDto>())!;
    }

    [Fact]
    public async Task UsersAndInvitationsEndpoints_FullWorkflow_EnforcesRolesCoiMax2AndOneTimeToken()
    {
        // Arrange: authenticate as seeded Chair
        var chairAuth = await LoginAsync("chair@confhub.local");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", chairAuth.AccessToken);

        // 1. Verify UsersController: ?role=Reviewer and unfiltered list
        var reviewersResp = await _client.GetAsync("/api/users?role=Reviewer");
        Assert.Equal(HttpStatusCode.OK, reviewersResp.StatusCode);
        var reviewers = (await reviewersResp.Content.ReadFromJsonAsync<List<UserSummaryResponse>>())!;
        Assert.Contains(reviewers, r => r.Email == "reviewer1@ctu.edu.vn");
        Assert.Contains(reviewers, r => r.Email == "reviewer2@hcmut.edu.vn");
        Assert.Contains(reviewers, r => r.Email == "reviewer.dthu@dthu.edu.vn");

        var allUsersResp = await _client.GetAsync("/api/users");
        Assert.Equal(HttpStatusCode.OK, allUsersResp.StatusCode);
        var allUsers = (await allUsersResp.Content.ReadFromJsonAsync<List<UserSummaryResponse>>())!;
        Assert.True(allUsers.Count >= reviewers.Count);

        var reviewer1 = reviewers.Single(r => r.Email == "reviewer1@ctu.edu.vn");
        var reviewer2 = reviewers.Single(r => r.Email == "reviewer2@hcmut.edu.vn");
        var coiReviewer = reviewers.Single(r => r.Email == "reviewer.dthu@dthu.edu.vn");

        // Register a 3rd reviewer from a distinct university to test the max-2 rule
        var extraEmail = $"reviewer3.{Guid.NewGuid():N}@hcmus.edu.vn";
        var regResp = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            email = extraEmail,
            password = "Password123",
            displayName = "PGS.TS. Nguyen Van C",
            affiliation = "VNU-HCM University of Science",
            role = "Reviewer"
        });
        Assert.Equal(HttpStatusCode.Created, regResp.StatusCode);
        var reviewer3Auth = (await regResp.Content.ReadFromJsonAsync<AuthTokensDto>())!;

        // Fetch seeded conference and submit a dedicated paper as Chair (Dong Thap University)
        var confs = (await _client.GetFromJsonAsync<List<ConferenceDto>>("/api/papers/conferences"))!;
        Assert.NotEmpty(confs);
        var paperResp = await _client.PostAsJsonAsync("/api/papers", new
        {
            conferenceId = confs[0].Id,
            title = $"Invitation Flow Paper {Guid.NewGuid():N}",
            @abstract = "Testing COI, max 2 reviewers, and one-time HMAC invitation link.",
            keywords = "hmac, coi, blind-review",
            manuscriptUrl = "https://confhub.dthu.edu.vn/manuscripts/invitation-flow.pdf"
        });
        Assert.Equal(HttpStatusCode.Created, paperResp.StatusCode);
        var paper = (await paperResp.Content.ReadFromJsonAsync<PaperDetailDto>())!;

        // 2. Same affiliation COI -> 400 Bad Request ProblemDetails
        var coiResp = await _client.PostAsJsonAsync("/api/invitations/assign", new
        {
            paperId = paper.Id,
            reviewerId = coiReviewer.Id,
            notificationChannel = NotificationChannel.Email
        });
        Assert.Equal(HttpStatusCode.BadRequest, coiResp.StatusCode);
        var coiProblem = await coiResp.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(coiProblem);
        Assert.Equal(400, coiProblem!.Status);

        // 3. Assign Reviewer 1 -> 201 Created with one-time HMAC token
        var assign1Resp = await _client.PostAsJsonAsync("/api/invitations/assign", new
        {
            paperId = paper.Id,
            reviewerId = reviewer1.Id,
            notificationChannel = NotificationChannel.Console
        });
        Assert.Equal(HttpStatusCode.Created, assign1Resp.StatusCode);
        var assign1 = (await assign1Resp.Content.ReadFromJsonAsync<ReviewAssignmentDto>())!;
        Assert.False(string.IsNullOrWhiteSpace(assign1.OneTimeInvitationToken));
        Assert.Contains("/invitations/respond?token=", assign1.OneTimeInvitationUrl);

        // 4. Duplicate assignment for same reviewer -> 409 Conflict
        var dupResp = await _client.PostAsJsonAsync("/api/invitations/assign", new
        {
            paperId = paper.Id,
            reviewerId = reviewer1.Id,
            notificationChannel = NotificationChannel.Email
        });
        Assert.Equal(HttpStatusCode.Conflict, dupResp.StatusCode);

        // 5. Assign Reviewer 2 -> 201 Created
        var assign2Resp = await _client.PostAsJsonAsync("/api/invitations/assign", new
        {
            paperId = paper.Id,
            reviewerId = reviewer2.Id,
            notificationChannel = NotificationChannel.Slack
        });
        Assert.Equal(HttpStatusCode.Created, assign2Resp.StatusCode);

        // 6. Assign Reviewer 3 -> 409 Conflict (max 2 active reviewers)
        var assign3Resp = await _client.PostAsJsonAsync("/api/invitations/assign", new
        {
            paperId = paper.Id,
            reviewerId = reviewer3Auth.User.Id,
            notificationChannel = NotificationChannel.Email
        });
        Assert.Equal(HttpStatusCode.Conflict, assign3Resp.StatusCode);

        // 7. GET /api/invitations/paper/{paperId} as Chair
        var byPaperResp = await _client.GetAsync($"/api/invitations/paper/{paper.Id}");
        Assert.Equal(HttpStatusCode.OK, byPaperResp.StatusCode);
        var paperAssignments = (await byPaperResp.Content.ReadFromJsonAsync<List<ReviewAssignmentDto>>())!;
        Assert.Equal(2, paperAssignments.Count);

        // 8. Respond with tampered token (public endpoint, no auth header) -> 400 Bad Request
        _client.DefaultRequestHeaders.Authorization = null;
        var tamperedResp = await _client.PostAsJsonAsync("/api/invitations/respond", new
        {
            invitationToken = assign1.OneTimeInvitationToken + "tampered",
            accept = true
        });
        Assert.Equal(HttpStatusCode.BadRequest, tamperedResp.StatusCode);

        // 9. Respond first time -> 200 OK Accepted & IsInvitationUsed = true
        var acceptResp = await _client.PostAsJsonAsync("/api/invitations/respond", new
        {
            invitationToken = assign1.OneTimeInvitationToken,
            accept = true
        });
        Assert.Equal(HttpStatusCode.OK, acceptResp.StatusCode);
        var accepted = (await acceptResp.Content.ReadFromJsonAsync<ReviewAssignmentDto>())!;
        Assert.Equal(InvitationStatus.Accepted.ToString(), accepted.Status);
        Assert.True(accepted.IsInvitationUsed);

        // 10. Respond second time (replay) -> 409 Conflict ProblemDetails
        var replayResp = await _client.PostAsJsonAsync("/api/invitations/respond", new
        {
            invitationToken = assign1.OneTimeInvitationToken,
            accept = true
        });
        Assert.Equal(HttpStatusCode.Conflict, replayResp.StatusCode);
        var replayProblem = await replayResp.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(replayProblem);
        Assert.Equal(409, replayProblem!.Status);

        // 11. GET /api/invitations/my-assignments as Reviewer 1 -> 200 OK; GET /api/users -> 403 Forbidden
        var reviewer1Auth = await LoginAsync("reviewer1@ctu.edu.vn");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", reviewer1Auth.AccessToken);

        var myResp = await _client.GetAsync("/api/invitations/my-assignments");
        Assert.Equal(HttpStatusCode.OK, myResp.StatusCode);
        var myAssignments = (await myResp.Content.ReadFromJsonAsync<List<ReviewAssignmentDto>>())!;
        Assert.Contains(myAssignments, a => a.PaperId == paper.Id && a.Status == InvitationStatus.Accepted.ToString());

        var forbiddenUsersResp = await _client.GetAsync("/api/users?role=Reviewer");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenUsersResp.StatusCode);
    }
}
