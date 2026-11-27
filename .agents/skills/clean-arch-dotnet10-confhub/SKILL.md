---
name: clean-arch-dotnet10-confhub
description: Quy chuẩn kiến trúc Clean Architecture 4 tầng (.NET 10), SOLID, 4 Design Patterns, EF Core + PostgreSQL, Dapper, Argon2id, JWT, HMAC One-time Invitation Token và xUnit + Moq cho dự án ConfHub (Đề tài 19 - IN4211).
---

# Quy chuẩn Kỹ thuật Dự án `ConfHub` (Đề tài 19 — IN4211)

## 1. Kiến trúc 4 Tầng (Clean Architecture)
- **`ConfHub.Domain`**: Chứa Entities (`Conference`, `Paper`, `ReviewAssignment`, `Review`, `RefreshTokenRecord`), Enums, Domain Exceptions (`NotFoundException`, `ConflictException`, `BusinessRuleException`, `ForbiddenAccessException`), và Repository Interfaces.
  - Mọi thuộc tính của Entity phải dùng `private set`.
  - Constructor là `private`. Khởi tạo qua static factory method `Create(...)`.
- **`ConfHub.Application`**: Chứa Use Cases / Services, DTOs (`record`), Custom Validation (`[FutureDate]`), và 4 Design Patterns (`Factory`, `Decorator`, `Strategy`, `Observer`).
- **`ConfHub.Infrastructure`**: Chứa `ConfHubDbContext` (cấu hình 100% bằng **Fluent API**), Repositories, `DapperPaperReportQuery`, `Argon2PasswordHasher`, `JwtTokenService`, `HmacInvitationTokenService`.
- **`ConfHub.API`**: Controller-based REST API, `GlobalExceptionHandler` (trả `ProblemDetails` theo RFC 9457), Serilog Structured Logging, Rate Limiting, CORS, Swagger UI.

## 2. Ba Quy tắc Nghiệp vụ Cốt lõi của Đề tài 19 (`ConfHub`)
1. **Tối đa 2 phản biện / bài báo:** Mỗi bài báo chỉ nhận tối đa 2 phản biện hoạt động (`Pending` hoặc `Accepted`). Nếu phân công người thứ 3 -> ném `ConflictException` (`409 Conflict`).
2. **Xung đột lợi ích (Conflict of Interest):** Phản biện **không được chấm bài cùng đơn vị công tác (`Affiliation`)** với tác giả (so sánh không phân biệt hoa thường). Nếu trùng đơn vị -> ném `BusinessRuleException` (`400 Bad Request`).
3. **Liên kết mời phản biện chỉ dùng 1 lần (One-time HMAC Invitation Link):**
   - Token có cấu trúc `base64url(jsonPayload).base64url(hmacSha256Signature)`.
   - Khi kiểm tra (`ValidateToken`), **bắt buộc kiểm tra chữ ký HMAC-SHA256 trước** bằng `CryptographicOperations.FixedTimeEquals`, sau đó mới kiểm tra hạn dùng (`ExpiresAtUnixSeconds`), rồi kiểm tra cờ `IsInvitationUsed` trong DB.
   - Nếu bấm dùng lại lần thứ 2 -> ném `ConflictException` (`409 Conflict`).

## 3. Quy chuẩn Kiểm thử (xUnit + Moq)
- Đặt tên hàm test theo 3 phần: `Method_Scenario_ExpectedResult` (VD: `AssignReviewer_WhenSameAffiliation_ThrowsBusinessRuleException`).
- Chia 3 khối rõ ràng trong thân hàm test: `// Arrange`, `// Act`, `// Assert`.
- Kiểm thử cả đường thành công (`Verify(..., Times.Once)`) và đường lỗi (`Assert.ThrowsAsync<...>()` + `Verify(..., Times.Never)`).
