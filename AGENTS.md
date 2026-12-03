# 🛡️ LUẬT BẮT BUỘC CHO AI AGENT & THÀNH VIÊN (ALWAYS-ON WORKSPACE RULES — CONFHUB)

> **Dự án:** `ConfHub` — Đề tài 19 (ĐT19): Hệ thống Nộp bài và Phản biện Kín Hội nghị Khoa học  
> **Tích hợp 3 môn trên cùng 1 codebase đã hợp nhất (`main`):**
> - **PTPM Hướng đối tượng (`IN4211`)**
> - **Lập trình Back End (`IN4533`)**
> - **Lập trình Front End (`IN4529`)**
>
> **Nhóm 4 thành viên (cả 4 người cùng tham gia cả 3 môn theo 4 luồng dọc):**
> 1. **Đinh Lê Anh Khoa** *(Team Lead — `khoa-sky`)*
> 2. **Nguyễn Hoàng Thái Kiệt**
> 3. **Nguyễn Trung Kiên**
> 4. **Lăng Quang Thái**

Bất kỳ AI Agent hoặc thành viên nào làm việc trong repository này **BẮT BUỘC** tuân thủ nghiêm ngặt các quy tắc dưới đây:

---

## 1. Đọc Tài liệu & AI Skill trước khi Sửa Code
Trước khi thực hiện bất kỳ thay đổi mã nguồn nào, AI Agent **PHẢI** đọc:
1. `.agents/skills/clean-arch-dotnet10-confhub/SKILL.md` (Quy chuẩn Clean Architecture 4 lớp, SOLID, 4 Design Patterns, ProblemDetails, Argon2id, HMAC Token, xUnit + Moq).
2. `docs/HUONG_DAN_VA_PHAN_CONG.md` (Kiểm tra thành viên đang phụ trách luồng dọc nào và chỉ sửa đúng file thuộc quyền sở hữu).
3. `docs/API_CONTRACT.md` (Hợp đồng Request/Response JSON & `ProblemDetails` giữa BE ↔ FE).

---

## 2. Quy tắc `0% Conflict` theo 4 Luồng Dọc (Strict File Ownership)
- Chỉ sửa mã nguồn và file test bên trong luồng dọc thuộc quyền sở hữu của thành viên tương ứng.
- **CẤM** tự ý sửa `ConfHub.sln`, `.csproj`, `Program.cs`, `DependencyInjection.cs` ngoài phạm vi phân công hoặc chưa có sự đồng ý của Team Lead (`Khoa`).
- Với 2 file C# dùng chung (`EfRepositories.cs`, `DesignPatterns.cs`), chỉ sửa đúng class/vùng của mình, không format lại toàn file.

| Thành viên | Nhánh làm việc (`git switch`) | Sở hữu `IN4211` (OOP) | Sở hữu `IN4533` (Back End) | Sở hữu `IN4529` (Front End) |
| :--- | :--- | :--- | :--- | :--- |
| **1. Đinh Lê Anh Khoa (Lead)** | `member/khoa-core-auth` | `ConfHub.Domain/**`, `DbSeeder.cs`, `GlobalExceptionHandler.cs`, `AuthService.cs`, `AuthController.cs`, `ApiHealthAndArchitectureTests.cs`, `AuthAndArgon2Tests.cs` | `Argon2PasswordHasher.cs`, `JwtTokenService`, `IdentityUserAccountService`, `/auth/me`, `/auth/logout`, Rate Limiting, ForwardedHeaders, CORS | `frontend/src/app/**`, `frontend/src/shared/**`, `frontend/src/features/auth/**`, `frontend/Dockerfile` |
| **2. Nguyễn Hoàng Thái Kiệt** | `member/kiet-papers-data` | `PaperService.cs`, `LoggingPaperRepository` (Decorator trong `EfRepositories.cs`), `PapersController.cs`, `PaperSubmissionTests.cs` | `ConfHubDbContext.cs`, Migrations, các `Ef*Repository` trong `EfRepositories.cs` | `frontend/src/features/conferences/**`, `frontend/src/features/papers/**` |
| **3. Nguyễn Trung Kiên** | `member/kien-assign-devops` | `ReviewAssignmentService.cs`, `NotificationServiceFactory` (Factory trong `DesignPatterns.cs`), `InvitationsController.cs`, `ReviewAssignmentAndTokenTests.cs` | `HmacInvitationTokenService`, `UsersController.cs`, `infra/nginx/`, `infra/postman/`, `ConfHub.API/Dockerfile`, `docker-compose.yml`, `.github/workflows/ci.yml` | `frontend/src/features/invitations/**` |
| **4. Lăng Quang Thái** | `member/thai-review-reports` | `ReviewService.cs`, Observer & Strategy trong `DesignPatterns.cs`, `ReviewsAndReportsController.cs`, `BlindReviewAndReportTests.cs` | `DapperPaperReportQuery.cs`, cấu hình & kiểm chứng Redis 7 Cache-aside (2 API `conferences` & `reports`) | `frontend/src/features/reviews/**`, `frontend/src/features/reports/**`, `frontend/e2e/**` |

---

## 3. Quy chuẩn Kỹ thuật & Git Bắt buộc
1. **100% Tên tiếng Anh:** Tên lớp, phương thức, biến, bảng, cột CSDL và ca kiểm thử viết bằng tiếng Anh (`PascalCase` / `camelCase`).
2. **Giữ đúng Dependency Rule:** `ConfHub.Domain` không tham chiếu thư viện ngoài; Controller mỏng, lỗi chuẩn **RFC 9457 `ProblemDetails`**.
3. **Commit theo Conventional Commits (tiếng Anh):** VD `test(papers): add IDOR and filter unit tests`, `test(e2e): verify report export flow`.
4. **Không commit bí mật / rác build:** Không bao giờ commit `.env`, JWT/HMAC secret thật, `node_modules/`, `bin/`, `obj/`, `tsconfig.tsbuildinfo`, `coverage/`.

---

## 4. Cập nhật tiến độ tại Index sau mỗi công việc
- Sau mỗi việc hoàn tất hoặc thay đổi trạng thái, **BẮT BUỘC** cập nhật mục **00 — Tiến độ & Todo** tại `docs/srs/index.html`; dữ liệu nguồn nằm trong `docs/srs/sections/00-tien-do.js`.
- Trong `00-tien-do.js` đã tách sẵn **4 khối riêng biệt (`khoaTasks`/`khoaLogs`, `kietTasks`/`kietLogs`, `kienTasks`/`kienLogs`, `thaiTasks`/`thaiLogs`)**: thành viên hoặc AI Agent của thành viên nào **chỉ sửa đúng bên trong khối của người đó** để tránh 100% xung đột Git khi merge về `main`.
- Chỉ đổi `status: "done"` khi có bằng chứng kiểm thử chạy đạt thực tế; ghi rõ mã commit + số test pass vào `evidence`, và **tăng chuỗi `revision`** của task đó (VD `2026-12-04-r1` → `2026-12-04-r2`) để trình duyệt nhận trạng thái tick mới.
- Giữ nguyên lịch sử nhật ký các ngày trước; chạy `node --check docs/srs/sections/00-tien-do.js` trước khi commit.
