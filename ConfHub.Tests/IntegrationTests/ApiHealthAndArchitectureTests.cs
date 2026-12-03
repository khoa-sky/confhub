using System.Net;
using System.Text.Json;
using ConfHub.API.Middleware;
using ConfHub.Domain.Constants;
using ConfHub.Domain.Entities;
using ConfHub.Domain.Enums;
using ConfHub.Domain.Exceptions;
using ConfHub.Infrastructure;
using ConfHub.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ConfHub.Tests.IntegrationTests;

/// <summary>
/// [THÀNH VIÊN 1 - TEAM LEAD] Kiểm thử tích hợp (Integration Test) cho Web API bằng WebApplicationFactory
/// và kiểm thử quy tắc thực thể tầng Domain (Chương 6.2).
/// </summary>
public sealed class ApiHealthAndArchitectureTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    /// <summary>
    /// Kiểm tra endpoint /healthz trả về 200 OK phục vụ Docker Compose healthcheck.
    /// </summary>
    [Fact]
    public async Task Healthz_Always_Returns200Ok()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/healthz");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public void DomainAssembly_CleanArchitectureRule_HasNoExternalDependencies()
    {
        // Arrange
        var domainAssembly = typeof(Paper).Assembly;

        // Act
        var referencedNames = domainAssembly.GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .ToList();

        // Assert
        Assert.DoesNotContain(referencedNames, name => name.StartsWith("ConfHub.", StringComparison.Ordinal));
        Assert.DoesNotContain(referencedNames, name => name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal));
        Assert.DoesNotContain(referencedNames, name => name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
    }

    [Fact]
    public void Conference_IsSubmissionOpen_ReturnsExpectedResult()
    {
        // Arrange
        var deadline = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc);
        var conference = Conference.Create("DTHU-ICCS 2026", "DTHU Conference", "Call for papers", deadline);

        // Act & Assert
        Assert.True(conference.IsSubmissionOpen(deadline.AddDays(-1)));
        Assert.True(conference.IsSubmissionOpen(deadline));
        Assert.False(conference.IsSubmissionOpen(deadline.AddSeconds(1)));
    }

    [Fact]
    public void PaperCreate_WithValidInputs_InitializesSubmittedPaper()
    {
        // Arrange
        var confId = Guid.NewGuid();
        var authorId = Guid.NewGuid();

        // Act
        var paper = Paper.Create(
            confId,
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Blind Peer Review Security",
            "Detailed abstract on double-blind peer review.",
            "security, blind-review",
            "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf");

        // Assert
        Assert.NotEqual(Guid.Empty, paper.Id);
        Assert.Equal(confId, paper.ConferenceId);
        Assert.Equal(authorId, paper.AuthorId);
        Assert.Equal("Dong Thap University", paper.AuthorAffiliation);
        Assert.Equal(PaperStatus.Submitted, paper.Status);
    }

    [Fact]
    public void PaperUpdateManuscript_WhenUnderReview_ThrowsBusinessRuleException()
    {
        // Arrange
        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Initial Title",
            "Initial Abstract",
            "oop",
            "https://confhub.dthu.edu.vn/manuscripts/v1.pdf");
        paper.MarkUnderReview();

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() =>
            paper.UpdateManuscript("Updated Title", "Updated Abstract", "oop, solid", "https://confhub.dthu.edu.vn/manuscripts/v2.pdf"));
    }

    [Fact]
    public void EnsureCanAssignReviewer_WhenSameAffiliation_ThrowsBusinessRuleException()
    {
        // Arrange
        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Paper Title",
            "Paper Abstract",
            "keywords",
            "https://confhub.dthu.edu.vn/manuscripts/p1.pdf");

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() =>
            paper.EnsureCanAssignReviewer(Guid.NewGuid(), "  dong thap university  ", currentActiveReviewerCount: 0));
    }

    [Fact]
    public void EnsureCanAssignReviewer_WhenReviewerIsAuthor_ThrowsBusinessRuleException()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var paper = Paper.Create(
            Guid.NewGuid(),
            authorId,
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Paper Title",
            "Paper Abstract",
            "keywords",
            "https://confhub.dthu.edu.vn/manuscripts/p1.pdf");

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() =>
            paper.EnsureCanAssignReviewer(authorId, "Can Tho University", currentActiveReviewerCount: 0));
    }

    [Fact]
    public void EnsureCanAssignReviewer_WhenAlreadyHasTwoActiveReviewers_ThrowsConflictException()
    {
        // Arrange
        var paper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Paper Title",
            "Paper Abstract",
            "keywords",
            "https://confhub.dthu.edu.vn/manuscripts/p1.pdf");

        // Act & Assert
        Assert.Throws<ConflictException>(() =>
            paper.EnsureCanAssignReviewer(Guid.NewGuid(), "Can Tho University", currentActiveReviewerCount: 2));
    }

    [Fact]
    public void FinalizeDecisionFromReviews_WhenTwoReviewsSubmitted_UpdatesStatusBasedOnThreshold()
    {
        // Arrange
        var acceptedPaper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Accepted Paper",
            "Abstract",
            "keywords",
            "https://confhub.dthu.edu.vn/manuscripts/p1.pdf");

        var rejectedPaper = Paper.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Dinh Le Anh Khoa",
            "author@dthu.edu.vn",
            "Dong Thap University",
            "Rejected Paper",
            "Abstract",
            "keywords",
            "https://confhub.dthu.edu.vn/manuscripts/p2.pdf");

        // Act
        acceptedPaper.FinalizeDecisionFromReviews([3, 4]);
        rejectedPaper.FinalizeDecisionFromReviews([2, 3]);

        // Assert
        Assert.Equal(PaperStatus.Accepted, acceptedPaper.Status);
        Assert.Equal(PaperStatus.Rejected, rejectedPaper.Status);
    }

    [Fact]
    public void ConsumeOneTimeInvitation_FirstTimeAndSecondTime_EnforcesSingleUseAndExpiration()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var assignment = ReviewAssignment.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            "sha256-token-hash",
            now.AddDays(7));

        // Act - first use succeeds
        assignment.ConsumeOneTimeInvitation(accept: true, now);

        // Assert first use
        Assert.True(assignment.IsInvitationUsed);
        Assert.Equal(InvitationStatus.Accepted, assignment.Status);
        Assert.Equal(now, assignment.InvitationUsedAtUtc);

        // Act & Assert - second use throws 409 ConflictException
        Assert.Throws<ConflictException>(() =>
            assignment.ConsumeOneTimeInvitation(accept: true, now.AddMinutes(5)));
    }

    [Fact]
    public void ConsumeOneTimeInvitation_WhenExpired_ThrowsBusinessRuleException()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var assignment = ReviewAssignment.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "TS. Le Hoang Nam",
            "reviewer1@ctu.edu.vn",
            "Can Tho University",
            "sha256-expired-token-hash",
            now.AddMinutes(-1));

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() =>
            assignment.ConsumeOneTimeInvitation(accept: true, now));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void ReviewCreate_WhenScoreOutOfRange_ThrowsBusinessRuleException(int invalidScore)
    {
        // Arrange, Act & Assert
        Assert.Throws<BusinessRuleException>(() =>
            Review.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), invalidScore, "Valid feedback"));
    }

    [Fact]
    public void ReviewCreate_WithValidScore_DerivesRecommendation()
    {
        // Arrange & Act
        var review = Review.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            score: 4,
            commentsForAuthor: "Solid methodology and experiments.",
            confidentialCommentsForChair: "Recommend acceptance.");

        // Assert
        Assert.Equal(4, review.Score);
        Assert.Equal(ReviewRecommendation.WeakAccept, review.Recommendation);
    }

    [Fact]
    public async Task DbSeeder_WhenExecutedMultipleTimes_SeedsIdempotently()
    {
        // Arrange & Act
        await DbSeeder.SeedAsync(factory.Services);
        await DbSeeder.SeedAsync(factory.Services);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ConfHubDbContext>();

        // Assert
        Assert.Equal(3, await db.Roles.CountAsync());
        Assert.True(await db.Users.CountAsync() >= 5);
        Assert.Contains(await db.Users.ToListAsync(), u => u.Email == "chair@confhub.local" && u.Affiliation == "Dong Thap University");
        Assert.Contains(await db.Users.ToListAsync(), u => u.Email == "author@dthu.edu.vn" && u.Affiliation == "Dong Thap University");
        Assert.Contains(await db.Users.ToListAsync(), u => u.Email == "reviewer1@ctu.edu.vn" && u.Affiliation == "Can Tho University");
        Assert.Contains(await db.Users.ToListAsync(), u => u.Email == "reviewer2@hcmut.edu.vn" && u.Affiliation == "HCMUT - VNU");
        Assert.Contains(await db.Users.ToListAsync(), u => u.Email == "reviewer.dthu@dthu.edu.vn" && u.Affiliation == "Dong Thap University");
        Assert.Equal(2, await db.Conferences.CountAsync());
        Assert.True(await db.Papers.CountAsync() >= 2);
    }

    [Theory]
    [InlineData("BusinessRule", StatusCodes.Status400BadRequest, "Bad Request")]
    [InlineData("NotFound", StatusCodes.Status404NotFound, "Not Found")]
    [InlineData("Conflict", StatusCodes.Status409Conflict, "Conflict")]
    [InlineData("Forbidden", StatusCodes.Status403Forbidden, "Forbidden")]
    public async Task GlobalExceptionHandler_WhenDomainExceptionThrown_WritesRfc9457ProblemDetailsWithTraceId(
        string exceptionKind,
        int expectedStatus,
        string expectedTitle)
    {
        // Arrange
        var env = new Mock<IHostEnvironment>();
        env.Setup(e => e.EnvironmentName).Returns(Environments.Development);
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance, env.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "POST";
        httpContext.Request.Path = "/api/invitations/respond";
        httpContext.TraceIdentifier = "trace-dt19-001";
        var responseStream = new MemoryStream();
        httpContext.Response.Body = responseStream;

        Exception exception = exceptionKind switch
        {
            "BusinessRule" => new BusinessRuleException("Conflict of Interest: same affiliation."),
            "NotFound" => new NotFoundException("Paper was not found."),
            "Conflict" => new ConflictException("One-time invitation link has already been used."),
            "Forbidden" => new ForbiddenAccessException("You do not have permission to access this paper."),
            _ => new InvalidOperationException("Unexpected")
        };

        // Act
        var handled = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

        // Assert
        Assert.True(handled);
        Assert.Equal(expectedStatus, httpContext.Response.StatusCode);
        Assert.StartsWith("application/problem+json", httpContext.Response.ContentType);

        responseStream.Position = 0;
        using var doc = await JsonDocument.ParseAsync(responseStream);
        Assert.Equal(expectedStatus, doc.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(expectedTitle, doc.RootElement.GetProperty("title").GetString());
        Assert.Equal(exception.Message, doc.RootElement.GetProperty("detail").GetString());
        Assert.Equal("/api/invitations/respond", doc.RootElement.GetProperty("instance").GetString());
        Assert.Equal("trace-dt19-001", doc.RootElement.GetProperty("traceId").GetString());
    }
}
