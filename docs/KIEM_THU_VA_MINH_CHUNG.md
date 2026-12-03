# 🧪 CHECKLIST KIỂM THỬ, MINH CHỨNG & VẤN ĐÁP 3 MÔN (`ConfHub`)

> **Thư mục lưu ảnh minh chứng:** `docs/minh-chung/` (đặt đúng tên file bên dưới; mỗi thành viên phụ trách chụp đúng **3 ảnh = 1 ảnh `IN4211` + 1 ảnh `IN4533` + 1 ảnh `IN4529`**).

---

## 1. Bộ Lệnh Kiểm Thử Chốt Nghiệm Thu (Definition of Done)

```bash
# 1. Kiểm tra mã nguồn ứng dụng không còn NotImplementedException (phải rỗng)
grep -r "NotImplementedException" --include=*.cs ConfHub.Domain ConfHub.Application ConfHub.Infrastructure ConfHub.API

# 2. Chạy Unit + Integration Test .NET & đo Code Coverage (mục tiêu >= 55%)
dotnet test ConfHub.sln -c Release --collect:"XPlat Code Coverage" --results-directory ./coverage
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html

# 3. Kiểm tra Frontend (Lint + Typecheck + Vitest/MSW + Playwright E2E)
cd frontend
npm run lint
npm run typecheck
npm run test
npx playwright test
cd ..

# 4. Chạy full 5 container Docker & kiểm tra Redis Cache + Newman
docker compose up -d --build
docker compose ps
docker compose exec redis redis-cli KEYS "*"
```

---

## 2. Checklist 12 Ảnh Minh Chứng Cho 3 Môn (Mỗi Thành Viên 3 Ảnh)

### A. Môn `IN4211` — PTPM Hướng đối tượng
- [ ] `IN4211_01_git_fork.png` *(Khoa)*: Ảnh đồ thị nhánh dọc trên **Git Fork** (merge `--no-ff`, commit tiếng Anh rõ cả 4 thành viên).
- [ ] `IN4211_02_dotnet_test.png` *(Kiệt)*: Kết quả `dotnet test ConfHub.sln` 100% Passed (≥ 93 Unit + Integration Tests).
- [ ] `IN4211_03_coverage.png` *(Thái)*: Báo cáo HTML Code Coverage đạt **≥ 55%**.
- [ ] `IN4211_04_problem_details_400_409.png` *(Kiên)*: Ảnh lỗi `400 COI` và `409 dùng lại link / quá 2 phản biện` chuẩn RFC 9457 kèm `traceId`.

### B. Môn `IN4533` — Lập trình Back End
- [ ] `IN4533_01_docker_ps.png` *(Kiệt)*: Ảnh `docker compose ps` đủ **5 container healthy** (`nginx`, `frontend`, `api`, `postgres`, `redis`) sau khởi tạo DB mới.
- [ ] `IN4533_02_swagger.png` *(Khoa)*: Swagger UI tại `http://localhost:8080/swagger` & xác thực `/api/auth/me` đi qua Nginx Reverse Proxy.
- [ ] `IN4533_03_redis_cache.png` *(Thái)*: Ảnh `redis-cli` / log chứng minh Cache Hit/Miss, TTL 1800s & Invalidation cho đúng 2 API (`conferences` & `reports`).
- [ ] `IN4533_04_postman_ci.png` *(Kiên)*: Kết quả chạy Postman/Newman **24/24 assertions** và **GitHub Actions CI xanh 100%**.

### C. Môn `IN4529` — Lập trình Front End
- [ ] `IN4529_01_responsive.png` *(Kiệt)*: Ảnh giao diện Desktop + Mobile (DevTools responsive) các trang chính.
- [ ] `IN4529_02_blind_view.png` *(Thái)*: Màn hình Blind View (khẳng định không lộ tên/email/đơn vị tác giả) + form chấm điểm.
- [ ] `IN4529_03_vitest_playwright.png` *(Kiên)*: Kết quả `npm run test` (Vitest + MSW) và `npx playwright test` (Playwright E2E) Passed.
- [ ] `IN4529_04_lighthouse.png` *(Khoa)*: Ảnh điểm **Lighthouse** (Performance, Accessibility, Best Practices) trên `http://localhost:8080`.

---

## 3. Kịch Bản Demo 1 Vòng (5–10 Phút — Dùng Chung Cả 3 Môn)

1. **Khởi động (1 phút — Khoa):** Chạy `docker compose ps` (5 healthy) → mở `http://localhost:8080` và `http://localhost:8080/swagger`.
2. **Author nộp bài (1 phút — Kiệt):** Đăng nhập `author@dthu.edu.vn` (`Password123`, ĐH Đồng Tháp) → vào `/papers` nộp bài mới (`201 Created`).
3. **Chair phân công & Demo 2 lỗi ĐT19 (2 phút — Kiên):** Đăng nhập `chair@confhub.local` → vào `/papers/:id/assign`:
   - Chọn `reviewer.dthu@dthu.edu.vn` (cùng ĐH Đồng Tháp) → UI hiển thị lỗi **`400` COI**.
   - Chọn `reviewer1@ctu.edu.vn` & `reviewer2@hcmut.edu.vn` → nhận 2 link mời 1 lần; thử gán thêm người thứ 3 → lỗi **`409` tối đa 2 phản biện**.
4. **Reviewer dùng link 1 lần & Blind Review (2 phút — Kiên & Thái):**
   - Mở link mời lần 1 → **`200 OK` (`Accepted`)**; bấm lại lần 2 → lỗi **`409` link đã sử dụng**.
   - Đăng nhập Reviewer → mở `/papers/:id/blind` (không thấy tác giả) → chấm điểm 1–5; khi PB #2 chấm xong, bài tự chốt `Accepted`/`Rejected`.
5. **Báo cáo Dapper + Redis + Xuất CSV/JSON (1 phút — Thái):** Chair vào `/reports` → tải CSV & JSON; mở terminal gõ `redis-cli` chứng minh cache.
6. **Chốt hạ Testing (1 phút — Khoa):** Hiển thị kết quả `dotnet test` (Coverage ≥ 55%), Newman 24/24, Vitest & Playwright xanh.

---

## 4. Câu Hỏi Ôn Vấn Đáp Theo 4 Thành Viên (Đủ Cả 3 Môn Mỗi Người)

| Thành viên | Câu hỏi `IN4211` (OOP) | Câu hỏi `IN4533` (Back End) | Câu hỏi `IN4529` (Front End) |
| :--- | :--- | :--- | :--- |
| **1. Đinh Lê Anh Khoa** | Dependency Rule của Clean Architecture là gì? Vì sao `Paper.Create` dùng static factory method và `private set`? | Vì sao dùng Argon2id (64MB, 4 vòng, salt 16B) thay vì SHA-256? Refresh Token Rotation chống chiếm phiên và `ForwardedHeaders` chống giả mạo IP thế nào? | Axios Interceptor xử lý khi Access Token hết hạn (`401`), chống đua lệnh refresh và chuẩn hóa `ProblemDetails` thành `ApiError` ra sao? |
| **2. Nguyễn Hoàng Thái Kiệt** | Chống IDOR (OWASP A01) trong `PaperService` kiểm tra ở đâu? Decorator `LoggingPaperRepository` bọc `EfPaperRepository` mang lại lợi ích SOLID nào? | EF Core Fluent API cấu hình khoá ngoại và Unique Index ra sao? Quy trình Migration + Idempotent Seeding trên PostgreSQL 16 đảm bảo chạy lại không trùng dữ liệu thế nào? | Luồng `Form → Zod → TanStack Query → UI` hoạt động thế nào? `invalidateQueries` chạy khi nào sau khi nộp/sửa bài hoặc tạo hội nghị? |
| **3. Nguyễn Trung Kiên** | Luật COI so sánh `Affiliation` ra sao (hoa/thường, khoảng trắng)? `NotificationServiceFactory` (Factory Pattern) giúp mở rộng kênh thông báo thế nào? | Vì sao `HmacInvitationTokenService` bắt buộc kiểm chữ ký bằng `FixedTimeEquals` trước khi kiểm hạn dùng? Nginx proxy `/api` và multi-stage Dockerfile hoạt động ra sao? | MSW khác gì so với mock hàm `axios`? Giao diện `/assign` và `/invitations/respond` bóc tách lỗi `400 COI` và `409 replay` từ `ProblemDetails` thế nào? |
| **4. Lăng Quang Thái** | Khi Reviewer #2 nộp điểm, luồng gọi `FinalizeDecisionFromReviews` và `IReviewObserver` diễn ra thế nào? Strategy Pattern xuất CSV/JSON tách biệt thuật toán ra sao? | Khi nào dùng Dapper thay vì EF Core? Câu SQL trong `DapperPaperReportQuery` chống SQL Injection thế nào? Cache-aside Redis xử lý TTL và Invalidation khi nào? | Làm sao kiểm chứng Blind View tuyệt đối không lộ thông tin tác giả trong Vitest & Playwright E2E? Tải file blob CSV/JSON từ API trên trình duyệt xử lý thế nào? |
