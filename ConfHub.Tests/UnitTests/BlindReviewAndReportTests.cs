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
/// [OOP-4 - BLIND REVIEW &amp; DAPPER REPORT] Unit tests with xUnit + Moq
/// for blind peer review submission, automatic decision finalization when 2 reviews are completed (Observer Pattern),
/// and conference report export (Strategy Pattern).
/// </summary>
public sealed class BlindReviewAndReportTests
{
    private readonly Mock<IPaperRepository> _papers = new();
    private readonly Mock<IReviewAssignmentRepository> _assignments = new();
    private readonly Mock<IReviewRepository> _reviews = new();
    private readonly Mock<IPaperReportQuery> _reportQuery = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IReviewObserver> _observer = new();

    private ReviewService CreateService(
        IEnumerable<IReviewObserver>? observers = null,
        IEnumerable<IReportExportStrategy>? strategies = null) =>
        new(
            _papers.Object,
            _assignments.Object,
            _reviews.Object,
            observers ?? [_observer.Object],
            strategies ?? [new CsvReportExportStrategy(), new JsonReportExportStrategy()],
            _reportQuery.Object,
            _unitOfWork.Object,
            NullLogger<ReviewService>.Instance);

    [Fact]
    public async Task SubmitReview_WhenInvitationNotAccepted_ThrowsBusinessRuleException()
    {
        // Arrange
        var paper = CreateSamplePaper();
        var reviewerId = Guid.NewGuid();
        var pendingAssignment = ReviewAssignment.Create(
            paper.Id,
            reviewerId,
            "Dr. Pending Reviewer",
            "pending@ctu.edu.vn",
            "Can Tho University",
            "hash-pending-token",
            DateTime.UtcNow.AddDays(7));

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([pendingAssignment]);

        var service = CreateService();
        var command = new SubmitReviewCommand(paper.Id, reviewerId, 4, "Good paper.", null);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.SubmitReviewAsync(command));
        _reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SubmitReview_WhenSecondReviewCompletedWithHighAverage_MarksPaperAcceptedAndNotifiesObservers()
    {
        // Arrange
        var paper = CreateSamplePaper();
        paper.MarkUnderReview();

        var reviewer1Id = Guid.NewGuid();
        var reviewer2Id = Guid.NewGuid();

        var assignment1 = CreateAcceptedAssignment(paper.Id, reviewer1Id, "hash-1");
        var assignment2 = CreateAcceptedAssignment(paper.Id, reviewer2Id, "hash-2");

        var firstReview = Review.Create(assignment1.Id, paper.Id, reviewer1Id, 4, "Solid contribution.", "Accept");

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([assignment1, assignment2]);
        _reviews.Setup(r => r.ExistsByAssignmentIdAsync(assignment2.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _reviews.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([firstReview]);

        var mockEmailNotifier = new Mock<INotificationService>();
        var mockNotificationFactory = new Mock<INotificationServiceFactory>();
        mockNotificationFactory.Setup(f => f.Create(NotificationChannel.Email))
            .Returns(mockEmailNotifier.Object);

        var auditObserver = new AuditLogReviewObserver(NullLogger<AuditLogReviewObserver>.Instance);
        var emailObserver = new AuthorDecisionEmailObserver(mockNotificationFactory.Object);

        var service = CreateService(observers: [_observer.Object, auditObserver, emailObserver]);
        var command = new SubmitReviewCommand(paper.Id, reviewer2Id, 5, "Excellent methodology and evaluation.", "Strong accept");

        // Act
        var dto = await service.SubmitReviewAsync(command);

        // Assert
        Assert.Equal(PaperStatus.Accepted, paper.Status);
        Assert.Equal(5, dto.Score);
        Assert.Equal(2, dto.ReviewerIndex);
        _reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _observer.Verify(o => o.OnReviewSubmittedAsync(
            paper,
            It.Is<Review>(rev => rev.Score == 5 && rev.ReviewerId == reviewer2Id),
            2,
            It.IsAny<CancellationToken>()), Times.Once);
        mockEmailNotifier.Verify(n => n.SendAsync(
            paper.AuthorEmail,
            It.IsAny<string>(),
            It.Is<string>(msg => msg.Contains("Accepted")),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitReview_WhenDuplicateReviewForSameAssignment_ThrowsConflictException()
    {
        // Arrange
        var paper = CreateSamplePaper();
        var reviewerId = Guid.NewGuid();
        var acceptedAssignment = CreateAcceptedAssignment(paper.Id, reviewerId, "hash-dup");

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([acceptedAssignment]);
        _reviews.Setup(r => r.ExistsByAssignmentIdAsync(acceptedAssignment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = CreateService();
        var command = new SubmitReviewCommand(paper.Id, reviewerId, 4, "Duplicate review attempt.", null);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(() => service.SubmitReviewAsync(command));
        _reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExportReport_WithCsvStrategy_RendersValidCsvHeaderAndRows()
    {
        // Arrange
        var sampleRow = new PaperReportRow(
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            "Blind Peer Review Security",
            "DTHU-ICCS 2026",
            "Dong Thap University",
            "Accepted",
            2,
            2,
            4.5);

        _reportQuery.Setup(q => q.GetPaperReviewSummaryAsync(0, It.IsAny<CancellationToken>()))
            .ReturnsAsync([sampleRow]);

        var service = CreateService();

        // Act
        var (csvContent, csvContentType, csvFileName) = await service.ExportReportAsync("csv", 0);
        var (jsonContent, jsonContentType, jsonFileName) = await service.ExportReportAsync("json", 0);

        // Assert
        Assert.Equal("text/csv", csvContentType);
        Assert.Equal("confhub-papers-report.csv", csvFileName);
        Assert.Contains("PaperId,Title,ConferenceAcronym,AuthorAffiliation,Status,AssignedReviewers,CompletedReviews,AverageScore", csvContent);
        Assert.Contains("\"Blind Peer Review Security\",DTHU-ICCS 2026,\"Dong Thap University\",Accepted,2,2,4.50", csvContent);

        Assert.Equal("application/json", jsonContentType);
        Assert.Equal("confhub-papers-report.json", jsonFileName);
        Assert.Contains("\"title\": \"Blind Peer Review Security\"", jsonContent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task SubmitReview_WhenScoreIsOutOfRange_ThrowsBusinessRuleException(int score)
    {
        // Arrange
        var paper = CreateSamplePaper();
        var reviewerId = Guid.NewGuid();
        var acceptedAssignment = CreateAcceptedAssignment(paper.Id, reviewerId, "hash-range");

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([acceptedAssignment]);
        _reviews.Setup(r => r.ExistsByAssignmentIdAsync(acceptedAssignment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = CreateService();
        var command = new SubmitReviewCommand(paper.Id, reviewerId, score, "Feedback text.", null);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.SubmitReviewAsync(command));
        _reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _observer.Verify(o => o.OnReviewSubmittedAsync(
            It.IsAny<Paper>(), It.IsAny<Review>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SubmitReview_WhenReviewerIsNotAssigned_ThrowsForbiddenAccessException()
    {
        // Arrange
        var paper = CreateSamplePaper();
        var assignedReviewerId = Guid.NewGuid();
        var strangerId = Guid.NewGuid();
        var assignment = CreateAcceptedAssignment(paper.Id, assignedReviewerId, "hash-unassigned");

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([assignment]);

        var service = CreateService();
        var command = new SubmitReviewCommand(paper.Id, strangerId, 4, "Unauthorized review attempt.", null);

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => service.SubmitReviewAsync(command));
        _reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAnonymousReviews_WhenRequesterIsNeitherAuthorNorChair_ThrowsForbiddenAccessException()
    {
        // Arrange
        var paper = CreateSamplePaper();
        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            service.GetAnonymousReviewsForPaperAsync(paper.Id, Guid.NewGuid(), isChair: false));
        _reviews.Verify(r => r.GetByPaperIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAnonymousReviews_ForAuthor_ReturnsDtosWithoutReviewerIdentityOrConfidentialComments()
    {
        // Arrange
        var paper = CreateSamplePaper();
        var reviewerId = Guid.NewGuid();
        var assignment = CreateAcceptedAssignment(paper.Id, reviewerId, "hash-privacy");
        var review = Review.Create(assignment.Id, paper.Id, reviewerId, 4, "Constructive feedback.", "Secret note for chair only.");

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _reviews.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([review]);

        var service = CreateService();

        // Act
        var dtos = await service.GetAnonymousReviewsForPaperAsync(paper.Id, paper.AuthorId, isChair: false);

        // Assert
        var dto = Assert.Single(dtos);
        Assert.Equal("Constructive feedback.", dto.CommentsForAuthor);
        Assert.Equal(1, dto.ReviewerIndex);
        Assert.DoesNotContain(typeof(AnonymousReviewDto).GetProperties(), p => p.Name.Contains("ReviewerId", StringComparison.Ordinal));
        Assert.DoesNotContain(typeof(AnonymousReviewDto).GetProperties(), p => p.Name.Contains("Confidential", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetFullReviewsForChair_ReturnsReviewerIdentityAndConfidentialComments()
    {
        // Arrange
        var paper = CreateSamplePaper();
        var reviewerId = Guid.NewGuid();
        var assignment = CreateAcceptedAssignment(paper.Id, reviewerId, "hash-chair");
        var review = Review.Create(assignment.Id, paper.Id, reviewerId, 2, "Needs more evidence.", "Author conflict suspected.");

        _papers.Setup(r => r.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _reviews.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([review]);
        _assignments.Setup(r => r.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([assignment]);

        var service = CreateService();

        // Act
        var dtos = await service.GetFullReviewsForChairAsync(paper.Id);

        // Assert
        var dto = Assert.Single(dtos);
        Assert.Equal(reviewerId, dto.ReviewerId);
        Assert.Equal("TS. Le Hoang Nam", dto.ReviewerName);
        Assert.Equal("Author conflict suspected.", dto.ConfidentialCommentsForChair);
    }

    [Fact]
    public async Task ExportReport_WhenFormatIsUnsupported_ThrowsBusinessRuleException()
    {
        // Arrange
        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.ExportReportAsync("PDF"));
        _reportQuery.Verify(q => q.GetPaperReviewSummaryAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Paper CreateSamplePaper() =>
        Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Blind Peer Review Security",
            "Detailed abstract on double-blind peer review architecture.",
            "security, blind-review",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

    private static ReviewAssignment CreateAcceptedAssignment(Guid paperId, Guid reviewerId, string tokenHash)
    {
        var assignment = ReviewAssignment.Create(
            paperId,
            reviewerId,
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            tokenHash,
            DateTime.UtcNow.AddDays(7));
        assignment.ConsumeOneTimeInvitation(accept: true, DateTime.UtcNow);
        return assignment;
    }
}
