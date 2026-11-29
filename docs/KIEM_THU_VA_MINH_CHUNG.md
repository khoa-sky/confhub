# 🧪 CHECKLIST KIỂM THỬ, MINH CHỨNG & VẤN ĐÁP 3 MÔN (`ConfHub`)

> **Thư mục lưu ảnh minh chứng:** `docs/minh-chung/` (đặt tên theo chuẩn `IN4211_01_coverage.png`, `IN4533_01_redis.png`, `IN4529_01_ui_blind.png`...).

---

## 1. Lệnh chạy kiểm thử & lấy minh chứng

```bash
# 1. Kiểm tra không còn NotImplementedException (phải rỗng)
grep -r "NotImplementedException" --include=*.cs .

# 2. Chạy Unit + Integration Test .NET & đo Code Coverage (>= 55%)
dotnet test ConfHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html

# 3. Kiểm tra Frontend (Lint + Typecheck + Vitest/MSW + Playwright E2E)
cd frontend
npm run lint
npm run typecheck
npm run test
npx playwright test

# 4. Chạy full 5 container Docker & kiểm tra Redis Cache
docker compose up -d --build
docker compose ps
docker compose exec redis redis-cli KEYS "*"
```

---

## 2. Checklist Ảnh Minh Chứng Cần Thu Thập Theo 3 Môn

### A. Môn `IN4211` (PTPM Hướng đối tượng — 4 người)
- [ ] `IN4211_01_git_fork.png`: Ảnh đồ thị nhánh dọc trên **Git Fork** (merge `--no-ff`, commit tiếng Anh rõ từng thành viên).
- [ ] `IN4211_02_dotnet_test.png`: Kết quả `dotnet test` 100% Passed (≥ 17 Unit Tests + Integration Tests).
- [ ] `IN4211_03_coverage.png`: Báo cáo HTML Code Coverage ≥ 55%.
- [ ] `IN4211_04_problem_details_400_409.png`: Ảnh lỗi `400 COI` và `409 dùng lại link / quá 2 phản biện` đúng chuẩn RFC 9457 kèm `traceId`.

### B. Môn `IN4533` (Lập trình Back End — 3 người)
- [ ] `IN4533_01_docker_ps.png`: Ảnh `docker compose ps` đủ **5 container healthy** (`nginx`, `frontend`, `api`, `postgres`, `redis`).
- [ ] `IN4533_02_swagger.png`: Swagger UI tại `http://localhost:8080/swagger` đi qua Nginx Reverse Proxy.
- [ ] `IN4533_03_redis_cache.png`: Ảnh `redis-cli KEYS "*"` hoặc log chứng minh Cache Hit/Miss & Invalidation cho 2 API.
- [ ] `IN4533_04_postman_ci.png`: Kết quả chạy Postman/Newman và GitHub Actions CI xanh 100%.

### C. Môn `IN4529` (Lập trình Front End — 4 người)
- [ ] `IN4529_01_responsive.png`: Ảnh giao diện Desktop + Mobile (DevTools responsive) các trang chính.
- [ ] `IN4529_02_blind_view.png`: Màn hình Blind View (khẳng định không hiển thị tên/đơn vị tác giả) + form chấm điểm.
- [ ] `IN4529_03_vitest_playwright.png`: Kết quả `npm run test` (Vitest + MSW 3) và `npx playwright test` (1 E2E) Passed.
- [ ] `IN4529_04_lighthouse.png`: Ảnh điểm **Lighthouse** (Performance, Accessibility, Best Practices).

---

## 3. Kịch Bản Demo 1 Vòng (5–10 Phút — Dùng Chung Cho Cả 3 Môn)

1. **Khởi động (1 phút):** Chạy `docker compose ps` → mở `http://localhost:8080` (UI) và `http://localhost:8080/swagger`.
2. **Author nộp bài (1 phút):** Đăng nhập `author@dthu.edu.vn` (`Password123`, ĐH Đồng Tháp) → vào `/papers` nộp bài mới (`201 Created`).
3. **Chair phân công & Demo 2 lỗi ĐT19 (2 phút):** Đăng nhập `chair@confhub.local` → vào `/papers/:id/assign`:
   - Chọn `reviewer.dthu@dthu.edu.vn` (cùng ĐH Đồng Tháp) → UI hiển thị lỗi **`400` COI**.
   - Chọn `reviewer1@ctu.edu.vn` & `reviewer2@hcmut.edu.vn` → nhận 2 link mời 1 lần; thử gán thêm người thứ 3 → lỗi **`409` tối đa 2 phản biện**.
4. **Reviewer dùng link 1 lần & Blind Review (2 phút):**
   - Mở link mời lần 1 → **`200 OK` (`Accepted`)**; F5 bấm lại lần 2 → lỗi **`409` link đã sử dụng**.
   - Đăng nhập Reviewer → mở `/papers/:id/blind` (không thấy tác giả) → chấm điểm 1–5; khi PB #2 chấm xong, bài tự chốt `Accepted`/`Rejected`.
5. **Báo cáo Dapper + Redis + Xuất CSV/JSON (1 phút):** Chair vào `/reports` → tải CSV & JSON; mở terminal gõ `redis-cli KEYS "*"` chứng minh cache.
6. **Chốt hạ Testing (1 phút):** Hiển thị kết quả `dotnet test` (Coverage ≥ 55%), Vitest & Playwright xanh.

---

## 4. Gợi Ý Câu Hỏi Vấn Đáp Cá Nhân (Ôn Trước Khi Bảo Vệ)

| Vị trí | Câu hỏi giảng viên rất dễ hỏi |
| :--- | :--- |
| **OOP-1** | Dependency Rule của Clean Architecture là gì? Vì sao `Paper.Create` dùng factory method và `private set`? |
| **OOP-2** | Chống IDOR (OWASP A01) được kiểm tra ở đâu? Decorator `LoggingPaperRepository` bọc `EfPaperRepository` như thế nào? |
| **OOP-3** | Luật COI so sánh `Affiliation` ra sao (hoa/thường, khoảng trắng)? Factory Pattern giúp gì khi thêm kênh thông báo mới? |
| **OOP-4** | Khi Reviewer #2 nộp điểm, luồng gọi `FinalizeDecisionFromReviews` và `IReviewObserver` diễn ra thế nào? Strategy xuất CSV/JSON hoạt động ra sao? |
| **BE-1** | Vì sao dùng Argon2id (64MB, 4 vòng, salt 16B) thay vì SHA-256? Vì sao HMAC phải kiểm chữ ký bằng `FixedTimeEquals` trước khi kiểm hạn dùng? |
| **BE-2** | Khi nào dùng EF Core, khi nào dùng Dapper? Câu SQL Dapper chống SQL Injection ra sao? Cache-aside Redis xử lý Invalidation khi nào? |
| **BE-3** | Nginx truyền `X-Forwarded-For` để làm gì với Rate Limiting? Multi-stage Dockerfile giúp giảm dung lượng image ra sao? |
| **FE-1** | Axios Interceptor xử lý khi Access Token hết hạn (`401`) và chuẩn hóa `ProblemDetails` thành `ApiError` như thế nào? |
| **FE-2** | Luồng `DTO → Zod → TanStack Query → UI` mang lại lợi ích gì? `invalidateQueries` chạy khi nào sau khi nộp bài/tạo hội nghị? |
| **FE-3** | MSW 3 khác gì so với mock hàm `axios`? Giao diện xử lý lỗi `400 COI` và `409` dùng lại link như thế nào? |
| **FE-4** | Làm sao kiểm chứng Blind View không lộ thông tin tác giả trong Vitest? Playwright E2E kiểm tra được gì mà Unit Test không thấy? |
