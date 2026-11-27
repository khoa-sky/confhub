# 🚀 TÀI LIỆU 02: CÁC GIAI ĐOẠN PHÁT TRIỂN & KỊCH BẢN DEMO BẢO VỆ (`CONFHUB`)

> **Mục đích:** Lộ trình từng bước để nhóm 5 người hoàn thiện các `// TODO` trên 5 nhánh `feature/*`, kiểm thử độ bao phủ (`Coverage >= 50%`), và kịch bản quay video demo 5–10 phút trên **ScreenPal** theo đúng yêu cầu nộp bài của giảng viên.

---

## 1. Lộ trình 6 Giai đoạn Thực hiện của Nhóm 5 Người

| Giai đoạn | Tương ứng Chương học | Người thực hiện | Công việc cần hoàn thành |
| :---: | :---: | :--- | :--- |
| **GĐ 1** | Chương 1 & 2 | **Thành viên 1 (Team Lead)** | Hoàn thiện `// TODO` trong `Paper.cs`, `ReviewAssignment.cs`, `Review.cs` và `DbSeeder.cs` trên nhánh `feature/m1-lead-core-devops`, viết Unit Test cho Domain rồi Merge (`--no-ff`) vào `main`. |
| **GĐ 2** | Chương 5 (Phần 1–3) | **Thành viên 2** | Hoàn thiện `Argon2PasswordHasher.cs`, `JwtTokenService.cs`, `IdentityUserAccountService.cs`, `AuthService.cs` và 4 Unit Test trong `AuthAndArgon2Tests.cs` trên nhánh `feature/m2-auth-security`. |
| **GĐ 3** | Chương 3 & 4 | **Thành viên 3** | Hoàn thiện `PaperService.cs`, kiểm tra `EfPaperRepository` + `LoggingPaperRepository` (Decorator), phân trang `IQueryable`, chống IDOR và 4 Unit Test trong `PaperSubmissionTests.cs` trên nhánh `feature/m3-paper-submission`. |
| **GĐ 4** | Chương 5 (Phần 6 - Đặc thù ĐT19) | **Thành viên 4** | Hoàn thiện `HmacInvitationTokenService.cs`, `ReviewAssignmentService.cs` (luật tối đa 2 phản biện, cấm cùng đơn vị `Affiliation`, link mời dùng 1 lần) và 5 Unit Test trong `ReviewAssignmentAndTokenTests.cs` trên nhánh `feature/m4-blind-assignment-invitation`. |
| **GĐ 5** | Chương 2 & 4 (Mở rộng) | **Thành viên 5** | Hoàn thiện `ReviewService.cs`, `DapperPaperReportQuery.cs` (SQL `LEFT JOIN`, `GROUP BY`), Strategy & Observer Pattern, và 4 Unit Test trong `BlindReviewAndReportTests.cs` trên nhánh `feature/m5-review-report-dapper`. |
| **GĐ 6** | Chương 6 | **Cả nhóm (Lead tổng hợp)** | Merge toàn bộ 5 nhánh vào `main` qua Pull Request, chạy `dotnet test --collect:"XPlat Code Coverage"`, chạy `docker compose up -d --build`, chụp ảnh minh chứng (`MinhChung/`) và quay video ScreenPal. |

---

## 2. Kịch bản Quay Video Demo (5–10 Phút trên ScreenPal)

Theo trang 5 của tệp [IN4211-danh-sach-de-tai-bai-tap-lon-v1.1-2026-11-14.pdf](file:///C:/Workspace/9_PTPMHĐT/IN4211-danh-sach-de-tai-bai-tap-lon-v1.1-2026-11-14.pdf), video demo bắt buộc quay lần lượt các bước sau:

1. **Khởi động hệ thống bằng Docker Compose (1 phút):**
   ```bash
   cp .env.example .env
   docker compose up -d --build
   docker compose ps
   ```
   - Mở trình duyệt tại `http://localhost:8080/swagger` và `http://localhost:8080/healthz`.
2. **Đăng nhập từng vai trò (1.5 phút):**
   - Đăng nhập tài khoản **Tác giả (`author@dthu.edu.vn`)** thuộc đơn vị `"Dong Thap University"` -> Nhận JWT Access Token + Refresh Token.
   - Đăng nhập tài khoản **Ban chương trình (`chair@confhub.local`)**.
   - Đăng nhập tài khoản **Phản biện (`reviewer1@ctu.edu.vn`)** thuộc đơn vị `"Can Tho University"`.
3. **Demo các chức năng chính & Chức năng đặc thù ĐT19 (3 phút):**
   - **Tác giả nộp bài báo mới:** Gọi `POST /api/papers` -> Trả về `201 Created`.
   - **Chair phân công phản biện hợp lệ (khác đơn vị):** Gọi `POST /api/invitations/assign` cho `reviewer1@ctu.edu.vn` -> Nhận về `oneTimeInvitationToken` có chữ ký HMAC-SHA256.
   - **Phản biện bấm dùng liên kết mời lần 1:** Gọi `POST /api/invitations/respond` với `accept: true` -> Trả về `200 OK`, trạng thái `Accepted`, `isInvitationUsed: true`.
   - **Phản biện xem bài ở chế độ Blind Review:** Gọi `GET /api/papers/{id}/blind-view` -> Chỉ thấy tiêu đề và tóm tắt, không thấy tên hay đơn vị của tác giả.
   - **Phản biện chấm điểm & Báo cáo Dapper:** Gọi `POST /api/papers/{id}/reviews` và `GET /api/reports/papers`.
4. **Demo các trường hợp VI PHẠM QUY TẮC NGHIỆP VỤ và lỗi trả về `ProblemDetails` (2 phút):**
   - **Vi phạm 1 (Cùng đơn vị công tác):** Chair phân công `reviewer.dthu@dthu.edu.vn` (cùng thuộc `"Dong Thap University"` với tác giả) -> Hệ thống chặn ngay với **`400 Bad Request` (`application/problem+json`)**.
   - **Vi phạm 2 (Dùng lại liên kết mời lần thứ 2):** Gửi lại cùng `invitationToken` vào `POST /api/invitations/respond` -> Hệ thống chặn với **`409 Conflict`**.
   - **Vi phạm 3 (Phân công quá 2 phản biện):** Khi bài đã có 2 phản biện, phân công thêm người thứ 3 -> Hệ thống chặn với **`409 Conflict`**.
5. **Chạy Kiểm thử & Đo độ bao phủ (1.5 phút):**
   ```bash
   dotnet test ConfHub.sln --collect:"XPlat Code Coverage"
   ```
   - Hiển thị kết quả toàn bộ Unit Test + Integration Test đều **Passed** và báo cáo Coverage > 50%.
