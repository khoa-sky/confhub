# 🛡️ LUẬT BẮT BUỘC CHO AI AGENT (ALWAYS-ON WORKSPACE RULES — CONFHUB)

> **Dự án:** `ConfHub` — Đề tài 19 (ĐT19): Hệ thống Nộp bài và Phản biện Kín Hội nghị Khoa học  
> **Học phần:** Phát triển phần mềm hướng đối tượng (`IN4211`) — Giảng viên: ThS. Nguyễn Tuấn Kiệt  
> **Team Lead:** Đinh Lê Anh Khoa (`khoa-sky`)  

Bất kỳ AI Agent nào (Antigravity, Cursor, GitHub Copilot, Claude Code) làm việc trong repository này **BẮT BUỘC** tuân thủ nghiêm ngặt các quy tắc dưới đây:

---

## 1. Đọc Tài liệu & AI Skill trước khi Sửa Code
Trước khi thực hiện bất kỳ thay đổi mã nguồn nào, AI Agent **PHẢI** đọc:
1. `.agents/skills/clean-arch-dotnet10-confhub/SKILL.md` (Quy chuẩn Clean Architecture 4 lớp, SOLID, Design Patterns, ProblemDetails, Argon2id, HMAC Token, xUnit + Moq).
2. `docs/03_PHAN_CONG_VA_QUY_TAC_GIT.md` (Kiểm tra thành viên hiện tại đang đứng ở nhánh `feature/*` nào và chỉ được phép sửa đúng danh sách file thuộc quyền sở hữu của thành viên đó).
3. `docs/04_HIEN_TRANG_DU_AN.md` (Kiểm tra danh sách `// TODO` trong từng file khung).

---

## 2. Cấm Tuyệt Đối Thêm/Xóa File hoặc Sửa `.csproj` / `.sln` (Chiến lược `0% Conflict`)
- Team Lead đã tạo sẵn **100% các file khung (Skeleton `.cs`)** cho cả 5 thành viên trong 5 project (`ConfHub.Domain`, `ConfHub.Application`, `ConfHub.Infrastructure`, `ConfHub.API`, `ConfHub.Tests`).
- **CẤM** thành viên 2, 3, 4, 5 tự ý tạo file mới, xóa file, đổi tên file hoặc chỉnh sửa bất kỳ file `.csproj`, `ConfHub.sln`, `Program.cs`, `DependencyInjection.cs`, `ConfHubDbContext.cs` nào.
- Mọi logic của thành viên chỉ được viết bên trong các khối `// TODO [Thành viên X ...]` tại các file đã được phân quyền trong Bảng File Ownership.

---

## 3. Ranh giới Sở hữu File của 5 Thành viên (`Strict File Ownership`)

| Thành viên | Nhánh làm việc (`git switch`) | Các file ĐƯỢC PHÉP sửa |
| :--- | :--- | :--- |
| **1. Team Lead (Anh Khoa)** | `feature/m1-lead-core-devops` | Toàn bộ `ConfHub.Domain/**`, `ConfHubDbContext.cs`, `DbSeeder.cs`, `DependencyInjection.cs`, `GlobalExceptionHandler.cs`, `Program.cs`, `Dockerfile`, `docker-compose.yml`, `.github/workflows/ci.yml`, `ApiHealthAndArchitectureTests.cs` |
| **2. Thành viên 2** | `feature/m2-auth-security` | `ConfHub.Application/Services/AuthService.cs`<br>`ConfHub.Infrastructure/Security/Argon2PasswordHasher.cs`<br>`ConfHub.Infrastructure/Security/JwtAndInvitationServices.cs` *(phần `JwtTokenService` & `IdentityUserAccountService`)*<br>`ConfHub.API/Controllers/AuthController.cs`<br>`ConfHub.Tests/UnitTests/AuthAndArgon2Tests.cs` |
| **3. Thành viên 3** | `feature/m3-paper-submission` | `ConfHub.Application/Services/PaperService.cs`<br>`ConfHub.Infrastructure/Repositories/EfRepositories.cs` *(phần `EfConferenceRepository`, `EfPaperRepository`, `LoggingPaperRepository`)*<br>`ConfHub.API/Controllers/PapersController.cs`<br>`ConfHub.Tests/UnitTests/PaperSubmissionTests.cs` |
| **4. Thành viên 4** | `feature/m4-blind-assignment-invitation` | `ConfHub.Application/Services/ReviewAssignmentService.cs`<br>`ConfHub.Application/Patterns/DesignPatterns.cs` *(phần `NotificationServiceFactory`)*<br>`ConfHub.Infrastructure/Security/JwtAndInvitationServices.cs` *(phần `HmacInvitationTokenService`)*<br>`ConfHub.API/Controllers/InvitationsController.cs`<br>`ConfHub.Tests/UnitTests/ReviewAssignmentAndTokenTests.cs` |
| **5. Thành viên 5** | `feature/m5-review-report-dapper` | `ConfHub.Application/Services/ReviewService.cs`<br>`ConfHub.Application/Patterns/DesignPatterns.cs` *(phần `CsvReportExportStrategy`, `JsonReportExportStrategy`, `AuditLogReviewObserver`, `AuthorDecisionEmailObserver`)*<br>`ConfHub.Infrastructure/Queries/DapperPaperReportQuery.cs`<br>`ConfHub.API/Controllers/ReviewsAndReportsController.cs`<br>`ConfHub.Tests/UnitTests/BlindReviewAndReportTests.cs` |

---

## 4. Quy chuẩn Đặt tên & Kỹ thuật Bắt buộc của Môn `IN4211`
1. **100% Tên tiếng Anh:** Tên lớp, phương thức, biến, bảng, cột CSDL và ca kiểm thử phải viết bằng tiếng Anh (`PascalCase` cho class/method/property, `camelCase` cho biến cục bộ). Không dùng tiếng Việt không dấu (như `NopBai()`).
2. **Giữ đúng Dependency Rule của Clean Architecture:**
   - `ConfHub.Domain` không tham chiếu bất kỳ project hay gói NuGet ngoài nào.
   - Controller mỏng: không `try/catch` nuốt lỗi trong Controller, để `GlobalExceptionHandler` trả về chuẩn **RFC 9457 `ProblemDetails` (`application/problem+json`)**.
3. **Commit theo Conventional Commits bằng tiếng Anh:**
   - Ví dụ: `feat(auth): implement Argon2id password hasher`, `feat(invitation): add one-time HMAC token verification`, `test(assignment): add conflict-of-interest unit tests`.
