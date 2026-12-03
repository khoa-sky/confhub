using ConfHub.Application.DTOs;
using ConfHub.Application.Services;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;
using ConfHub.Domain.Interfaces;
using ConfHub.Infrastructure.Data;
using ConfHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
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

    private PaperService CreateService() =>
        new(_conferences.Object, _papers.Object, _assignments.Object, _unitOfWork.Object, NullLogger<PaperService>.Instance);

    [Fact]
    public async Task SubmitPaper_WhenConferenceOpen_SavesPaperAndCallsUnitOfWorkOnce()
    {
        // Arrange
        var conference = Conference.Create(
            "DTHU-ICCS 2026",
            "Dong Thap International Conference on Computer Science",
            "Call for papers",
            DateTime.UtcNow.AddDays(15));
        var authorId = Guid.NewGuid();

        _conferences.Setup(c => c.GetByIdAsync(conference.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(conference);
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var service = CreateService();
        var cmd = new SubmitPaperCommand(
            conference.Id,
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Clean Architecture for Double-Blind Peer Review",
            "Abstract describing strict double-blind peer review invariants.",
            "clean-architecture, blind-review",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

        // Act
        var dto = await service.SubmitPaperAsync(cmd);

        // Assert
        Assert.NotEqual(Guid.Empty, dto.Id);
        Assert.Equal(conference.Id, dto.ConferenceId);
        Assert.Equal(authorId, dto.AuthorId);
        Assert.Equal("Dong Thap University", dto.AuthorAffiliation);
        Assert.Equal(PaperStatus.Submitted.ToString(), dto.Status);
        _papers.Verify(p => p.Add(It.Is<Paper>(entity =>
            entity.ConferenceId == conference.Id &&
            entity.AuthorId == authorId &&
            entity.AuthorAffiliation == "Dong Thap University")), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitPaper_WhenConferenceDeadlinePassed_ThrowsBusinessRuleException()
    {
        // Arrange
        var expiredConference = Conference.Create(
            "DTHU-PAST 2025",
            "Past Conference",
            "Closed call for papers",
            DateTime.UtcNow.AddDays(-1));

        _conferences.Setup(c => c.GetByIdAsync(expiredConference.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredConference);

        var service = CreateService();
        var cmd = new SubmitPaperCommand(
            expiredConference.Id,
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Late Paper Title",
            "Late paper abstract.",
            "late",
            "https://confhub.dthu.edu.vn/manuscripts/late.pdf");

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.SubmitPaperAsync(cmd));
        _papers.Verify(p => p.Add(It.IsAny<Paper>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetPaperById_WhenRequestedByDifferentAuthor_ThrowsForbiddenAccessException_IDOR()
    {
        // Arrange
        var ownerAuthorId = Guid.NewGuid();
        var attackerAuthorId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            ownerAuthorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Owner Paper",
            "Owner Abstract",
            "security, idor",
            "https://confhub.dthu.edu.vn/manuscripts/owner.pdf");

        _papers.Setup(p => p.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            service.GetPaperByIdForAuthorOrChairAsync(paper.Id, attackerAuthorId, isChair: false));
    }

    [Fact]
    public async Task GetBlindPaperForReviewer_WhenAssigned_ReturnsDtoWithoutAuthorIdentity()
    {
        // Arrange
        var reviewerId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Double-Blind Security Analysis",
            "An anonymized scientific manuscript abstract.",
            "double-blind, security",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

        var assignment = CreateAssignment(paper.Id, reviewerId, InvitationStatus.Accepted);
        _papers.Setup(p => p.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(a => a.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { assignment });

        var service = CreateService();

        // Act
        var blindDto = await service.GetBlindPaperForReviewerAsync(paper.Id, reviewerId, isChair: false);

        // Assert
        Assert.Equal(paper.Id, blindDto.Id);
        Assert.Equal(paper.Title, blindDto.Title);
        Assert.Equal(paper.Abstract, blindDto.Abstract);

        var properties = typeof(BlindPaperDto).GetProperties().Select(p => p.Name).ToList();
        Assert.DoesNotContain("AuthorId", properties, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("AuthorName", properties, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("AuthorEmail", properties, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("AuthorAffiliation", properties, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetBlindPaperForReviewer_WhenReviewerNotAssigned_ThrowsForbiddenAccessException()
    {
        // Arrange
        var unassignedReviewerId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Confidential Paper",
            "Abstract content",
            "security",
            "https://confhub.dthu.edu.vn/manuscripts/p1.pdf");

        _papers.Setup(p => p.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(a => a.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<ReviewAssignment>());

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            service.GetBlindPaperForReviewerAsync(paper.Id, unassignedReviewerId, isChair: false));
    }

    [Theory]
    [InlineData(InvitationStatus.Pending)]
    [InlineData(InvitationStatus.Declined)]
    public async Task GetBlindPaperForReviewer_WhenAssignmentNotAccepted_ThrowsForbiddenAccessException(InvitationStatus status)
    {
        // Arrange
        var reviewerId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Pending Invitation Paper",
            "Abstract content",
            "security",
            "https://confhub.dthu.edu.vn/manuscripts/p2.pdf");

        var assignment = CreateAssignment(paper.Id, reviewerId, status);
        _papers.Setup(p => p.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);
        _assignments.Setup(a => a.GetByPaperIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { assignment });

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            service.GetBlindPaperForReviewerAsync(paper.Id, reviewerId, isChair: false));
    }

    private static ReviewAssignment CreateAssignment(Guid paperId, Guid reviewerId, InvitationStatus status)
    {
        var assignment = ReviewAssignment.Create(
            paperId,
            reviewerId,
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            $"token-hash-{Guid.NewGuid()}",
            DateTime.UtcNow.AddDays(7));

        if (status != InvitationStatus.Pending)
        {
            assignment.ConsumeOneTimeInvitation(accept: status == InvitationStatus.Accepted, DateTime.UtcNow);
        }

        return assignment;
    }

    [Fact]
    public async Task UpdateAndDeletePaper_EnforcesIdorAndSavesWhenAuthorized()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Initial Title",
            "Initial Abstract",
            "initial",
            "https://confhub.dthu.edu.vn/manuscripts/v1.pdf");

        _papers.Setup(p => p.GetByIdAsync(paper.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paper);

        var service = CreateService();

        // Act & Assert - IDOR blocked for different user
        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            service.UpdatePaperAsync(new UpdatePaperCommand(
                paper.Id, Guid.NewGuid(), IsChair: false, "Hacked", "Hacked", "hacked", "https://confhub.dthu.edu.vn/h.pdf")));

        // Act - owner updates successfully
        var updated = await service.UpdatePaperAsync(new UpdatePaperCommand(
            paper.Id, authorId, IsChair: false, "Updated Title", "Updated Abstract", "updated", "https://confhub.dthu.edu.vn/v2.pdf"));

        Assert.Equal("Updated Title", updated.Title);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        // Act - owner deletes successfully
        await service.DeletePaperAsync(paper.Id, authorId, isChair: false);
        _papers.Verify(p => p.Remove(paper), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task LoggingPaperRepository_Decorator_DelegatesToInnerEfPaperRepository()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ConfHubDbContext>()
            .UseInMemoryDatabase($"DecoratorTestDb_{Guid.NewGuid()}")
            .Options;
        await using var db = new ConfHubDbContext(options);
        var inner = new EfPaperRepository(db);
        var decorator = new LoggingPaperRepository(inner, NullLogger<LoggingPaperRepository>.Instance);
        var uow = new EfUnitOfWork(db);

        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Decorator Pattern Paper",
            "Testing structural decorator logging.",
            "decorator, oop",
            "https://confhub.dthu.edu.vn/manuscripts/decorator.pdf");

        // Act
        decorator.Add(paper);
        await uow.SaveChangesAsync();

        var loaded = await decorator.GetByIdAsync(paper.Id);
        var byAuthor = await decorator.GetByAuthorIdAsync(paper.AuthorId);
        var (items, totalCount) = await decorator.SearchAsync(paper.ConferenceId, PaperStatus.Submitted, "Decorator", 0, 10);

        // Assert
        Assert.NotNull(loaded);
        Assert.Single(byAuthor);
        Assert.Equal(1, totalCount);
        Assert.Single(items);

        decorator.Remove(loaded!);
        await uow.SaveChangesAsync();
        Assert.Null(await decorator.GetByIdAsync(paper.Id));
    }
    [Fact]
    public async Task SearchPapers_WhenAuthorRequestsList_ReturnsOnlyOwnedPapers()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var paper = Paper.Create(Guid.NewGuid(), authorId, "Owner", "owner@example.test", "University",
            "Private submission", "Abstract", "privacy", "https://example.test/paper.pdf");
        _papers.Setup(x => x.GetByAuthorIdAsync(authorId, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { paper });
        // Act
        var result = await CreateService().SearchPapersAsync(new GetPapersQuery(null, null, null, AuthorId: authorId));
        // Assert
        Assert.Single(result.Items);
        Assert.All(result.Items, item => Assert.Equal(authorId, item.AuthorId));
        _papers.Verify(x => x.SearchAsync(It.IsAny<Guid?>(), It.IsAny<PaperStatus?>(), It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SearchPapers_WhenChairFiltersAndPaginates_DelegatesNormalizedQueryToRepository()
    {
        // Arrange
        var conferenceId = Guid.NewGuid();
        var paper = Paper.Create(conferenceId, Guid.NewGuid(), "Owner", "owner@example.test", "University",
            "Paged submission", "Abstract", "paging", "https://example.test/paper.pdf");
        _papers.Setup(x => x.SearchAsync(
                conferenceId, PaperStatus.Submitted, "paging", 10, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new[] { paper }, 12));

        // Act
        var result = await CreateService().SearchPapersAsync(
            new GetPapersQuery(conferenceId, PaperStatus.Submitted, "paging", Page: 3, PageSize: 5));

        // Assert
        Assert.Single(result.Items);
        Assert.Equal(12, result.TotalCount);
        Assert.Equal(3, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(3, result.TotalPages);
        _papers.Verify(x => x.SearchAsync(
            conferenceId, PaperStatus.Submitted, "paging", 10, 5, It.IsAny<CancellationToken>()), Times.Once);
    }
}
