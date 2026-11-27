using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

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

    // TODO [Thành viên 1 - Team Lead (feature/m1-lead-core-devops)]:
    // Viết thêm các Unit Test cho Domain Entities (Paper.Create, Paper.EnsureCanAssignReviewer, ReviewAssignment.ConsumeOneTimeInvitation)
    // và Integration Test cho GlobalExceptionHandler (RFC 9457 ProblemDetails: 400, 404, 409).
}
