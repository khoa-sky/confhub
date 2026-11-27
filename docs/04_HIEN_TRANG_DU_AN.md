# 📊 TÀI LIỆU 04: HIỆN TRẠNG DỰ ÁN, BẢN ĐỒ API & CHECKLIST `// TODO` TỪNG FILE

> **Cập nhật lần cuối:** Khởi tạo bộ khung sườn (Skeleton) hoàn chỉnh 100% — `dotnet build` và `dotnet test` chạy xanh ngay lập tức.

---

## 1. Những gì Team Lead Đã Dựng Sẵn 100% trong Bộ Khung (Foundation)

1. **Cấu trúc Solution 5 Projects chuẩn Clean Architecture (`.NET 10`):**
   - `ConfHub.Domain`, `ConfHub.Application`, `ConfHub.Infrastructure`, `ConfHub.API`, `ConfHub.Tests`.
   - Đã gắn sẵn Solution Folder **`0-Docs`** lên đầu `ConfHub.sln`.
2. **Cấu hình CSDL & Bảng (`ConfHubDbContext.cs`):**
   - Đã viết sẵn 100% cấu hình **Fluent API** cho các bảng: `conferences`, `papers`, `review_assignments` (có Unique Index tổ hợp `(PaperId, ReviewerId)` và `InvitationTokenHash`), `reviews` (Unique Index `ReviewAssignmentId`), `refresh_tokens`, cùng các bảng `AspNetUsers` / `AspNetRoles`.
3. **Cấu hình Pipeline, Bảo mật & DevOps (`Program.cs`, `DependencyInjection.cs`, Docker, CI):**
   - Đã cấu hình sẵn DI Container, JWT Bearer Authentication, Authorization Policies (`ChairOnly`, `CanAssignReviewer`), Rate Limiting (`auth`, `invitation`), CORS, Serilog, `GlobalExceptionHandler` (RFC 9457 `ProblemDetails`), Swagger UI có nút Authorize.
   - Đã viết sẵn `ConfHub.API/Dockerfile` (multi-stage `< 200MB`), `docker-compose.yml` (`api` + `postgres:16-alpine` có `healthcheck`), và `.github/workflows/ci.yml` (`build-test` + `push-image`).

---

## 2. Bản đồ Toàn bộ REST API Endpoints của `ConfHub`

| Nhóm API | HTTP & Route | Quyền truy cập | Người phụ trách | Mô tả & Mã trạng thái chuẩn |
| :--- | :--- | :--- | :---: | :--- |
| **Health** | `GET /healthz` | Công khai | **M1 (Lead)** | Kiểm tra trạng thái sống của API (`200 OK`). |
| **Auth** | `POST /api/auth/register` | Công khai *(Rate limit 10/p)* | **M2** | Đăng ký tài khoản kèm `Affiliation` (`201`, `400`, `409`). |
| **Auth** | `POST /api/auth/login` | Công khai *(Rate limit 10/p)* | **M2** | Đăng nhập Argon2id, trả cặp JWT + Refresh Token (`200`, `401`). |
| **Auth** | `POST /api/auth/refresh` | Công khai *(Rate limit 10/p)* | **M2** | Xoay vòng Refresh Token; phát hiện dùng lại thu hồi cả phiên (`200`, `401`). |
| **Papers** | `GET /api/papers/conferences` | Công khai | **M3** | Xem danh sách các hội nghị khoa học (`200`). |
| **Papers** | `POST /api/papers/conferences` | Policy `ChairOnly` | **M3** | Tạo hội nghị mới có kiểm tra `[FutureDate]` (`201`, `400`, `403`). |
| **Papers** | `GET /api/papers` | Đã đăng nhập | **M3** | Tìm kiếm, lọc và phân trang bài báo bằng `IQueryable` (`200`). |
| **Papers** | `GET /api/papers/{id}` | Author bài đó / Chair | **M3** | Xem chi tiết bài báo (Chống lỗi IDOR: tác giả khác gọi trả `403`). |
| **Papers** | `GET /api/papers/{id}/blind-view` | Reviewer được gán / Chair | **M3** | Xem bản thảo ẩn danh **Blind Review** (ẩn tên & đơn vị tác giả) (`200`, `403`). |
| **Papers** | `POST /api/papers` | `Author`, `Chair` | **M3** | Nộp bài báo khoa học mới (`201`, `400`, `404`). |
| **Papers** | `PUT /api/papers/{id}` | Author bài đó / Chair | **M3** | Cập nhật bản thảo khi bài còn ở trạng thái `Submitted` (`200`, `400`, `403`). |
| **Papers** | `DELETE /api/papers/{id}` | Author bài đó / Chair | **M3** | Xóa bài báo (`204`, `400`, `403`, `404`). |
| **Invitations** | `POST /api/invitations/assign` | Policy `CanAssignReviewer` | **M4** | Phân công phản biện kín (cấm cùng đơn vị, tối đa 2 người) & phát link mời HMAC dùng 1 lần (`201`, `400`, `409`). |
| **Invitations** | `POST /api/invitations/respond` | Công khai *(Có token 1 lần)* | **M4** | Phản biện bấm Chấp nhận/Từ chối qua link mời HMAC dùng 1 lần (`200`, `400`, `409`). |
| **Invitations** | `GET /api/invitations/paper/{paperId}` | Policy `ChairOnly` | **M4** | Xem danh sách phản biện của 1 bài báo (`200`). |
| **Invitations** | `GET /api/invitations/my-assignments` | `Reviewer`, `Chair` | **M4** | Phản biện xem danh sách bài mình được phân công (`200`). |
| **Reviews** | `POST /api/papers/{paperId}/reviews` | `Reviewer` | **M5** | Nộp điểm chấm phản biện kín (1–5); đủ 2 bài tự chốt kết quả & báo Observer (`201`, `400`, `403`, `409`). |
| **Reviews** | `GET /api/papers/{paperId}/reviews` | Author bài đó / Chair | **M5** | Tác giả xem kết quả phản biện ẩn danh (`Reviewer #1`, `Reviewer #2`) (`200`, `403`). |
| **Reviews** | `GET /api/papers/{paperId}/reviews/chair-view` | Policy `ChairOnly` | **M5** | Chair xem toàn bộ chi tiết phản biện & nhận xét mật (`200`). |
| **Reports** | `GET /api/reports/papers` | Policy `ChairOnly` | **M5** | Báo cáo tổng hợp hội nghị truy vấn bằng **Dapper** SQL thuần (`200`). |
| **Reports** | `GET /api/reports/papers/export` | Policy `ChairOnly` | **M5** | Xuất tệp báo cáo hội nghị theo **Strategy Pattern** (`?format=CSV` hoặc `JSON`) (`200`). |

---

## 3. Checklist `// TODO` Theo Từng Thành Viên

### 👤 Thành viên 1 — Team Lead (`feature/m1-lead-core-devops`)
- [ ] `ConfHub.Domain/Entities/Paper.cs`: Hoàn thiện `Create`, `UpdateManuscript`, `EnsureCanAssignReviewer` (luật ĐT19: cấm cùng đơn vị `Affiliation`, tối đa 2 phản biện), `MarkUnderReview`, `FinalizeDecisionFromReviews`.
- [ ] `ConfHub.Domain/Entities/ReviewAssignment.cs`: Hoàn thiện `Create` và `ConsumeOneTimeInvitation` (chặn dùng lại link mời lần 2).
- [ ] `ConfHub.Domain/Entities/Review.cs`: Hoàn thiện `Create` (kiểm tra điểm `1..5`).
- [ ] `ConfHub.Infrastructure/Data/DbSeeder.cs`: Hoàn thiện `SeedAsync` tạo sẵn 3 Roles, 5 Users mẫu ở các trường ĐH khác nhau và 2 Hội nghị + 2 Bài báo mẫu.
- [ ] `ConfHub.Tests/IntegrationTests/ApiHealthAndArchitectureTests.cs`: Viết thêm Unit Test cho Domain Entities & Integration Test cho `ProblemDetails`.

### 👤 Thành viên 2 — Auth & Security (`feature/m2-auth-security`)
- [ ] `ConfHub.Infrastructure/Security/Argon2PasswordHasher.cs`: Hoàn thiện `Hash` (Salt 16B, Memory 64MB, Iterations 4, Parallelism 2) và `Verify` (`FixedTimeEquals`).
- [ ] `ConfHub.Infrastructure/Security/JwtAndInvitationServices.cs`: Hoàn thiện `JwtTokenService` (`GenerateAccessToken`, `GenerateRefreshToken`, `HashRefreshToken`) và `IdentityUserAccountService`.
- [ ] `ConfHub.Application/Services/AuthService.cs`: Hoàn thiện `RegisterAsync`, `LoginAsync`, `RefreshAsync` (thu hồi cả phiên khi phát hiện dùng lại refresh token cũ).
- [ ] `ConfHub.Tests/UnitTests/AuthAndArgon2Tests.cs`: Viết 4 Unit Test cho Argon2id và Refresh Token Rotation.

### 👤 Thành viên 3 — Paper Submission (`feature/m3-paper-submission`)
- [ ] `ConfHub.Application/Services/PaperService.cs`: Hoàn thiện `GetConferencesAsync`, `CreateConferenceAsync`, `SearchPapersAsync` (phân trang), `GetPaperByIdForAuthorOrChairAsync` (chống IDOR), `GetBlindPaperForReviewerAsync` (ẩn thông tin tác giả), `SubmitPaperAsync`, `UpdatePaperAsync`, `DeletePaperAsync`.
- [ ] `ConfHub.Tests/UnitTests/PaperSubmissionTests.cs`: Viết 4 Unit Test cho nộp bài, quá hạn hội nghị, chống IDOR và Blind View.

### 👤 Thành viên 4 — Blind Assignment & One-time Invitation (`feature/m4-blind-assignment-invitation`)
- [ ] `ConfHub.Infrastructure/Security/JwtAndInvitationServices.cs`: Hoàn thiện `HmacInvitationTokenService.GenerateToken` và `ValidateToken` (kiểm tra chữ ký HMAC-SHA256 trước, hạn dùng sau).
- [ ] `ConfHub.Application/Services/ReviewAssignmentService.cs`: Hoàn thiện `AssignReviewerAsync` (gọi `EnsureCanAssignReviewer`, sinh token HMAC, gửi thông báo qua `NotificationServiceFactory`), `RespondToInvitationAsync` (tiêu thụ link mời 1 lần), `GetAssignmentsByPaperAsync`, `GetAssignmentsForReviewerAsync`.
- [ ] `ConfHub.Tests/UnitTests/ReviewAssignmentAndTokenTests.cs`: Viết 5 Unit Test cho luật cấm cùng đơn vị, tối đa 2 phản biện, và link mời chỉ dùng 1 lần.

### 👤 Thành viên 5 — Blind Review & Dapper Report (`feature/m5-review-report-dapper`)
- [ ] `ConfHub.Application/Services/ReviewService.cs`: Hoàn thiện `SubmitReviewAsync` (chấm điểm, tự động chốt trạng thái bài báo khi đủ 2 phản biện, kích hoạt `IReviewObserver`), `GetAnonymousReviewsForPaperAsync`, `GetFullReviewsForChairAsync`, `GetPaperReviewReportAsync`, `ExportReportAsync` (dùng `IReportExportStrategy`).
- [ ] `ConfHub.Infrastructure/Queries/DapperPaperReportQuery.cs`: Hoàn thiện câu truy vấn SQL thuần bằng Dapper (`LEFT JOIN`, `GROUP BY`, `HAVING COUNT(...) >= @minCompletedReviews`).
- [ ] `ConfHub.Tests/UnitTests/BlindReviewAndReportTests.cs`: Viết 4 Unit Test cho chấm điểm phản biện kín, Observer trigger và xuất báo cáo CSV.
