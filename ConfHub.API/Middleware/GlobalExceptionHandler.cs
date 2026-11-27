using ConfHub.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ConfHub.API.Middleware;

/// <summary>
/// Centralized exception handler converting Domain and Application exceptions into RFC 9457 ProblemDetails
/// with structured logging and traceId (Chapter 4.5).
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment env) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Không tìm thấy tài nguyên"),
            ConflictException => (StatusCodes.Status409Conflict, "Xung đột dữ liệu hoặc trạng thái"),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "Vi phạm quy tắc nghiệp vụ"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Dữ liệu đầu vào không hợp lệ"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Xác thực không thành công"),
            ForbiddenAccessException => (StatusCodes.Status403Forbidden, "Không có quyền truy cập tài nguyên"),
            _ => (StatusCodes.Status500InternalServerError, "Lỗi hệ thống")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Lỗi chưa xử lý tại {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning("{Title} ({StatusCode}) tại {Method} {Path}: {Detail}",
                title, statusCode, httpContext.Request.Method, httpContext.Request.Path, exception.Message);
        }

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode == StatusCodes.Status500InternalServerError && !env.IsDevelopment()
                ? "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau."
                : exception.Message,
            Instance = httpContext.Request.Path
        };

        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}
