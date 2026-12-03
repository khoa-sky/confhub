# 🛡️ LUẬT BẮT BUỘC CHO AI AGENT (ALWAYS-ON WORKSPACE RULES — CONFHUB)

> **Dự án:** `ConfHub` — Đề tài 19 (ĐT19): Hệ thống Nộp bài và Phản biện Kín Hội nghị Khoa học  
> **Tích hợp 3 môn (Phương án Vừa phải nhưng Đầy đủ):**  
> - **PTPM Hướng đối tượng (`IN4211`)** — 4 thành viên (`OOP-1` → `OOP-4`)  
> - **Lập trình Back End (`IN4533`)** — 3 thành viên (`BE-1` → `BE-3`)  
> - **Lập trình Front End (`IN4529`)** — 4 thành viên (`FE-1` → `FE-4`)  
> **Team Lead:** Đinh Lê Anh Khoa (`khoa-sky`)  

Bất kỳ AI Agent nào làm việc trong repository này **BẮT BUỘC** tuân thủ nghiêm ngặt các quy tắc dưới đây:

---

## 1. Đọc Tài liệu & AI Skill trước khi Sửa Code
Trước khi thực hiện bất kỳ thay đổi mã nguồn nào, AI Agent **PHẢI** đọc:
1. `.agents/skills/clean-arch-dotnet10-confhub/SKILL.md` (Quy chuẩn Clean Architecture 4 lớp, SOLID, 4 Design Patterns, ProblemDetails, Argon2id, HMAC Token, xUnit + Moq).
2. `docs/PHUONG_AN_VUA_PHAI_DAY_DU.md` (Kiểm tra thành viên đang đứng ở nhánh `feature/*` nào và chỉ sửa đúng file thuộc quyền sở hữu).
3. `docs/API_CONTRACT.md` (Hợp đồng Request/Response JSON & `ProblemDetails` giữa BE ↔ FE).

---

## 2. Quy tắc `0% Conflict` (Strict File Ownership)
- Chỉ sửa mã nguồn bên trong các file / khối `// TODO` thuộc quyền sở hữu của vai trò tương ứng.
- **CẤM** tự ý sửa `ConfHub.sln`, `.csproj`, `Program.cs`, `DependencyInjection.cs` ngoài phạm vi phân công.
- Với 2 file dùng chung (`EfRepositories.cs`, `DesignPatterns.cs`), chỉ sửa đúng class/vùng `// TODO` của mình, không format lại toàn file.

| Nhóm | Vai trò | Nhánh làm việc (`git switch`) | Phạm vi sở hữu chính |
| :--- | :--- | :--- | :--- |
| **OOP (`IN4211`)** | **OOP-1 (Lead)** | `feature/oop1-domain-core` | `ConfHub.Domain/**`, `DbSeeder.cs`, `GlobalExceptionHandler.cs`, `ApiHealthAndArchitectureTests.cs` |
| **OOP (`IN4211`)** | **OOP-2** | `feature/oop2-auth-paper` | `AuthService.cs`, `PaperService.cs`, `LoggingPaperRepository` (Decorator), `AuthController.cs`, `PapersController.cs`, `PaperSubmissionTests.cs` |
| **OOP (`IN4211`)** | **OOP-3** | `feature/oop3-blind-assignment` | `ReviewAssignmentService.cs`, `NotificationServiceFactory` (Factory), `InvitationsController.cs`, `ReviewAssignmentAndTokenTests.cs` |
| **OOP (`IN4211`)** | **OOP-4** | `feature/oop4-review-patterns` | `ReviewService.cs`, Observer & Strategy trong `DesignPatterns.cs`, `ReviewsAndReportsController.cs`, `BlindReviewAndReportTests.cs` |
| **BE (`IN4533`)** | **BE-1** | `feature/be1-security-crypto` | `Argon2PasswordHasher.cs`, `JwtAndInvitationServices.cs` (JWT + HMAC), `UsersController.cs`, `/auth/me`, `/auth/logout`, Rate Limiting/CORS |
| **BE (`IN4533`)** | **BE-2** | `feature/be2-db-dapper-redis` | `ConfHubDbContext.cs`, `Ef*Repository`, `DapperPaperReportQuery.cs`, Redis 7 Cache-aside (2 API) |
| **BE (`IN4533`)** | **BE-3** | `feature/be3-infra-nginx-devops` | `infra/nginx/default.conf`, `infra/postman/`, `Dockerfile`, `docker-compose.yml`, `.github/workflows/ci.yml` |
| **FE (`IN4529`)** | **FE-1 (Lead)** | `feature/fe1-core-auth` | `frontend/src/app/**`, `frontend/src/shared/**`, `frontend/src/features/auth/**`, `frontend/Dockerfile` |
| **FE (`IN4529`)** | **FE-2** | `feature/fe2-conferences-papers` | `frontend/src/features/conferences/**`, `frontend/src/features/papers/**` |
| **FE (`IN4529`)** | **FE-3** | `feature/fe3-chair-assignments` | `frontend/src/features/invitations/**` |
| **FE (`IN4529`)** | **FE-4** | `feature/fe4-blind-review-reports` | `frontend/src/features/reviews/**`, `frontend/src/features/reports/**`, `frontend/e2e/**` |

---

## 3. Quy chuẩn Kỹ thuật & Git Bắt buộc
1. **100% Tên tiếng Anh:** Tên lớp, phương thức, biến, bảng, cột CSDL và ca kiểm thử viết bằng tiếng Anh (`PascalCase` / `camelCase`).
2. **Giữ đúng Dependency Rule:** `ConfHub.Domain` không tham chiếu thư viện ngoài; Controller mỏng, lỗi chuẩn **RFC 9457 `ProblemDetails`**.
3. **Commit theo Conventional Commits (tiếng Anh):** VD `feat(auth): implement Argon2id hasher`, `feat(ui): build blind review page`, `test(assignment): add COI unit tests`.
4. **Không commit bí mật:** Không bao giờ commit `.env`, JWT/HMAC secret thật, `node_modules/`, `bin/`, `obj/`.

## 4. Cập nhật tiến độ tại Index sau mỗi công việc
- Theo yêu cầu của người dùng: sau mỗi việc hoàn tất hoặc thay đổi trạng thái, cập nhật mục **00 — Tiến độ & Todo** tại `docs/srs/index.html`; dữ liệu nguồn nằm trong `docs/srs/sections/00-tien-do.js`.
- Duy trì cả **todo toàn dự án** và **todo theo ngày**. Ghi vai trò phụ trách, trạng thái, commit hoặc minh chứng kiểm thử, blocker và ngày cập nhật; chỉ tick việc có bằng chứng đạt đúng phạm vi.
- Phân biệt **xong trên nhánh**, **đã tích hợp main** và **đã nghiệm thu**. Không tick Redis/E2E/coverage/CI khi chưa chạy đạt; không cộng số test trên các nhánh thành kết quả chung.
- Cập nhật `revision` của task khi trạng thái/minh chứng đổi để trình duyệt nhận tiến độ mới; giữ nhật ký ngày cũ và thêm ngày làm việc mới, không ghi đè lịch sử.
- Agent trong worktree chỉ cập nhật dữ liệu theo dõi ở worktree của mình hoặc báo kết quả cho agent điều phối tổng hợp; không sửa checkout khác. Agent điều phối cập nhật bảng chung khi nhận kết quả. Không sửa source nghiệp vụ để làm nhiệm vụ cập nhật tài liệu.
