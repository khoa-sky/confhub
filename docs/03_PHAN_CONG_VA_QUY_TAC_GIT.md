# 🤝 TÀI LIỆU 03: BẢNG PHÂN CÔNG 5 THÀNH VIÊN, QUYỀN SỞ HỮU FILE & QUY TẮC GIT FORK

> **Cực kỳ quan trọng:**  
> 1. Bảng phân công dưới đây được thiết kế chuẩn theo **Mẫu Bảng 2 (trang 4 đề bài BTL)** của thầy ThS. Nguyễn Tuấn Kiệt: ghi rõ cụ thể từng **chức năng, lớp (class), tệp mã nguồn và tệp kiểm thử** để thầy đối chiếu với lịch sử commit và hỏi vấn đáp cá nhân.  
> 2. Mỗi thành viên chỉ được sửa các file thuộc quyền sở hữu của mình trên nhánh `feature/mX-...` tương ứng để đảm bảo **0% xung đột Git (Merge Conflict)**.

---

## 1. Bảng Phân công Nhiệm vụ Chi tiết (Chuẩn Bảng 2 Báo cáo Word)

| STT | MSSV | Họ và tên | Nhánh Git (`feature/*`) | Nhiệm vụ phụ trách (Chức năng, Lớp, Tệp mã nguồn & Kiểm thử) | Ký tên |
| :---: | :---: | :--- | :--- | :--- | :---: |
| **1** | *(Điền MSSV)* | **Đinh Lê Anh Khoa**<br>*(Nhóm trưởng / Team Lead)* | `feature/m1-lead-core-devops` | - Thiết kế kiến trúc Clean Architecture 4 lớp & thực thể Domain (`Conference.cs`, `Paper.cs`, `ReviewAssignment.cs`, `Review.cs`, `RefreshTokenRecord.cs`)<br>- Cấu hình EF Core Fluent API, PostgreSQL & Data Seeding (`ConfHubDbContext.cs`, `DbSeeder.cs`, `EfUnitOfWork.cs`, `DependencyInjection.cs`)<br>- **Chức năng mở rộng:** Xử lý lỗi toàn cục RFC 9457 `ProblemDetails` & Serilog (`GlobalExceptionHandler.cs`, `Program.cs`)<br>- Đóng gói Docker & CI/CD (`Dockerfile`, `docker-compose.yml`, `.github/workflows/ci.yml`)<br>- Kiểm thử tích hợp API (`ApiHealthAndArchitectureTests.cs`) | |
| **2** | *(Điền MSSV)* | **Thành viên 2** | `feature/m2-auth-security` | - **Chức năng mở rộng:** Băm và kiểm tra mật khẩu bằng thuật toán **Argon2id** chống GPU & Timing Attack (`Argon2PasswordHasher.cs`, `IdentityArgon2PasswordHasher`)<br>- Tích hợp ASP.NET Core Identity, phát hành JWT Access Token & Xoay vòng Refresh Token có phát hiện dùng lại (`JwtTokenService.cs`, `IdentityUserAccountService.cs`, `EfRefreshTokenRepository`)<br>- Nghiệp vụ & API Xác thực + Rate Limiting (`AuthService.cs`, `AuthController.cs`)<br>- Kiểm thử đơn vị xác thực & Argon2id (`AuthAndArgon2Tests.cs`) | |
| **3** | *(Điền MSSV)* | **Thành viên 3** | `feature/m3-paper-submission` | - Quản lý Hội nghị & Nộp bài báo khoa học cho Tác giả (`PaperService.cs`, `PapersController.cs`, `FutureDateAttribute.cs`)<br>- Truy vấn lọc, tìm kiếm, phân trang trên `IQueryable` (`EfConferenceRepository`, `EfPaperRepository`)<br>- **Design Pattern:** Cài đặt **Decorator Pattern** ghi log kho dữ liệu (`LoggingPaperRepository`)<br>- Bảo mật chống lỗi **IDOR (OWASP A01)** & API xem bài ẩn danh (`BlindPaperDto`)<br>- Kiểm thử đơn vị nộp bài & chống IDOR (`PaperSubmissionTests.cs`) | |
| **4** | *(Điền MSSV)* | **Thành viên 4** | `feature/m4-blind-assignment-invitation` | - **Chức năng đặc thù ĐT19:** Tạo và xác thực **Liên kết mời phản biện có chữ ký số HMAC-SHA256 chỉ dùng 1 lần** (`HmacInvitationTokenService.cs`)<br>- Nghiệp vụ phân công phản biện kín: kiểm tra **tối đa 2 phản biện/bài** và **cấm phản biện cùng đơn vị công tác (`Affiliation`) với tác giả** (`ReviewAssignmentService.cs`, `EfReviewAssignmentRepository`, `InvitationsController.cs`)<br>- **Design Pattern:** Cài đặt **Factory Pattern** chọn kênh gửi thông báo mời phản biện (`NotificationServiceFactory`, `EmailNotificationService`, `ConsoleNotificationService`, `SlackNotificationService`)<br>- Kiểm thử đơn vị phân công & token 1 lần (`ReviewAssignmentAndTokenTests.cs`) | |
| **5** | *(Điền MSSV)* | **Thành viên 5** | `feature/m5-review-report-dapper` | - Nghiệp vụ chấm điểm phản biện kín (1–5 điểm), ẩn danh người chấm và tự động xét duyệt `Accepted`/`Rejected` khi đủ 2 phản biện (`ReviewService.cs`, `EfReviewRepository`, `ReviewsController.cs`)<br>- **Chức năng mở rộng:** Truy vấn báo cáo thống kê hội nghị bằng **Dapper** SQL thuần (`LEFT JOIN`, `GROUP BY`, tham số hóa) (`DapperPaperReportQuery.cs`, `ReportsController.cs`)<br>- **Design Pattern:** Cài đặt **Observer Pattern** (`AuditLogReviewObserver`, `AuthorDecisionEmailObserver`) và **Strategy Pattern** xuất báo cáo CSV/JSON (`CsvReportExportStrategy`, `JsonReportExportStrategy`)<br>- Kiểm thử đơn vị chấm phản biện & báo cáo (`BlindReviewAndReportTests.cs`) | |

---

## 2. Quy tắc Sở hữu File Tuyệt đối (`0% Conflict Rule`)

1. **Không ai được thêm/xóa file hoặc sửa file `.csproj` / `ConfHub.sln`:** Toàn bộ file đã được Team Lead tạo sẵn khung sườn và đăng ký trong Solution.
2. **Mỗi thành viên chỉ code trong đúng các file của mình:**
   - Mở Visual Studio / VS Code -> Tìm từ khóa `TODO [Thành viên X` hoặc `TODO [MX` để điền code vào đúng vị trí.

---

## 3. Quy trình Làm việc với Git & Phần mềm Git Fork

### A. Cấu trúc Nhánh Dọc trên Git Fork
- Nhánh trục chính: **`main`** (Nằm thẳng đứng ở cột ngoài cùng bên trái trên Git Fork).
- 5 nhánh làm việc chạy dọc song song cho 5 thành viên:
  1. `feature/m1-lead-core-devops` (Team Lead)
  2. `feature/m2-auth-security` (Thành viên 2)
  3. `feature/m3-paper-submission` (Thành viên 3)
  4. `feature/m4-blind-assignment-invitation` (Thành viên 4)
  5. `feature/m5-review-report-dapper` (Thành viên 5)

### B. Quy chuẩn Viết Commit Message (Conventional Commits bằng Tiếng Anh)
Theo quy định của giảng viên, mỗi thành viên phải có các commit thực chất xuyên suốt học kỳ, viết bằng **tiếng Anh** theo cấu trúc `type(scope): subject`:
- **Thành viên 1 (Lead):**
  - `feat(domain): implement Paper conflict-of-interest and 2-reviewer rules`
  - `feat(infra): configure EF Core Fluent API and seed demo accounts`
  - `test(api): add ProblemDetails and healthcheck integration tests`
- **Thành viên 2 (Auth):**
  - `feat(security): implement Argon2id password hasher with 16-byte salt`
  - `feat(auth): add JWT access token and refresh token rotation`
  - `test(auth): add unit tests for Argon2id and refresh token replay detection`
- **Thành viên 3 (Paper):**
  - `feat(papers): implement paper submission and IQueryable pagination`
  - `feat(papers): enforce IDOR protection and blind review DTO projection`
  - `test(papers): add unit tests for paper submission and IDOR guard`
- **Thành viên 4 (Assignment & Invitation):**
  - `feat(invitation): implement HMAC-SHA256 one-time invitation token service`
  - `feat(assignment): enforce different affiliation and max 2 reviewers rules`
  - `test(assignment): add unit tests for conflict of interest and one-time link`
- **Thành viên 5 (Review & Dapper Report):**
  - `feat(review): implement blind review scoring and Observer decision trigger`
  - `feat(report): add Dapper SQL aggregation query and CSV/JSON export strategies`
  - `test(review): add unit tests for blind review completion and CSV export`

### C. Quy tắc Mở Pull Request & Merge (`--no-ff`)
- Khi hoàn thành phần việc trên nhánh `feature/mX-...`, thành viên chạy `dotnet build` và `dotnet test` xanh 100%, sau đó push nhánh lên GitHub và mở **Pull Request** về `main`.
- Mô tả Pull Request bắt buộc có đủ 3 mục: **`## What`**, **`## Why`**, **`## How to test`**.
- Khi Merge trên Git Fork hoặc GitHub, Team Lead luôn dùng chế độ **Create a merge commit (`--no-ff`)** để giữ đồ thị nhánh dọc 5 làn rõ ràng.
