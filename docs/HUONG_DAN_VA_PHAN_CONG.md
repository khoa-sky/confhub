# 🚀 HƯỚNG DẪN CHẠY DỰ ÁN, PHÂN CÔNG 4 THÀNH VIÊN & CẬP NHẬT TIẾN ĐỘ (`ConfHub`)

> **Dự án:** `ConfHub` — Đề tài 19: Hệ thống Nộp bài và Phản biện Kín Hội nghị Khoa học  
> **Phạm vi tích hợp 3 học phần trên cùng 1 codebase đã hợp nhất (`main`):**
> - **`IN4211`** — Phát triển phần mềm hướng đối tượng *(Clean Architecture 4 lớp, 4 Design Patterns, xUnit + Moq Coverage ≥ 55%)*
> - **`IN4533`** — Lập trình Back End *(Argon2id, JWT + Refresh Rotation, HMAC 1 lần, PostgreSQL 16 + EF Core + Dapper, Redis 7 Cache-aside, Nginx, Docker 5 containers, Newman + CI)*
> - **`IN4529`** — Lập trình Front End *(React 19, TypeScript, Tailwind CSS v4, TanStack Query v5, React Hook Form + Zod, Zustand, 8 màn hình, Vitest + MSW, Playwright E2E, Lighthouse)*
>
> **Danh sách 4 thành viên (cả 4 người cùng tham gia đầy đủ cả 3 môn theo 4 luồng dọc):**
> 1. **Đinh Lê Anh Khoa** *(Team Lead)* — `member/khoa-core-auth`
> 2. **Nguyễn Hoàng Thái Kiệt** — `member/kiet-papers-data`
> 3. **Nguyễn Trung Kiên** — `member/kien-assign-devops`
> 4. **Lăng Quang Thái** — `member/thai-review-reports`

---

## 1. Chạy dự án trên máy cá nhân (Codebase đã merge `main`)

### A. Chạy Full-Stack 5 Containers bằng Docker Compose (Khuyên dùng khi kiểm thử tích hợp / E2E)
```bash
cp .env.example .env
docker compose up -d --build
docker compose ps
```
- **Giao diện người dùng (qua Nginx):** `http://localhost:8080`
- **Swagger API:** `http://localhost:8080/swagger`
- **Healthcheck:** `http://localhost:8080/healthz`
- **Tài khoản mẫu (`Password123`):**
  - Chair: `chair@confhub.local` *(ĐH Đồng Tháp)*
  - Author: `author@dthu.edu.vn` *(ĐH Đồng Tháp)*
  - Reviewer hợp lệ: `reviewer1@ctu.edu.vn` *(ĐH Cần Thơ)*, `reviewer2@hcmut.edu.vn` *(ĐH Bách Khoa)*
  - Reviewer trùng đơn vị (test lỗi `400 COI`): `reviewer.dthu@dthu.edu.vn` *(ĐH Đồng Tháp)*

### B. Chạy lẻ khi phát triển & viết Unit Test nhanh
```bash
# Backend (.NET 10 — tự dùng InMemory DB nếu chưa bật PostgreSQL)
dotnet build ConfHub.sln
dotnet test ConfHub.sln
dotnet run --project ConfHub.API

# Frontend (React 19 + Vite — mở http://localhost:5173)
cd frontend
npm install
npm run dev
npm run lint && npm run typecheck && npm run test
```

---

## 2. Ma trận Phân công 4 Thành viên (4 Luồng Dọc — Cả 4 Người Cùng Giải Quyết 3 Môn)

> **Nguyên tắc cốt lõi:** Không chia ngang theo kiểu *"ai chỉ làm FE / ai chỉ làm BE"*. Mỗi thành viên phụ trách **1 luồng nghiệp vụ xuyên suốt cả 3 môn (`IN4211` + `IN4533` + `IN4529`)** để ai cũng có **commit thật ở cả `.cs` lẫn `.tsx`**, nắm vững code khi vấn đáp từng môn, có đủ ảnh minh chứng và viết phần tương ứng trong cả 3 cuốn Báo cáo Word.

| Thành viên & Nhánh Git | Phần môn `IN4211` (OOP) | Phần môn `IN4533` (Back End) | Phần môn `IN4529` (Front End) | Minh chứng & Báo cáo 3 môn |
| :--- | :--- | :--- | :--- | :--- |
| **1. Đinh Lê Anh Khoa**<br>*(Team Lead)*<br>`member/khoa-core-auth` | - Rà soát `ConfHub.Domain/**`, `DbSeeder.cs`, `GlobalExceptionHandler.cs` (`NotImplementedException = 0`).<br>- Chốt chính sách đăng ký `Chair`.<br>- Bổ sung Unit Test Domain/Arch/Auth trong `ApiHealthAndArchitectureTests.cs` & `AuthAndArgon2Tests.cs` để kéo Coverage chung **≥ 55%**. | - Hồi quy HTTP bảo mật `Argon2PasswordHasher.cs`, `JwtTokenService`, `AuthService` (`/auth/me`, `/auth/logout`, Refresh Rotation/Revoke).<br>- Kiểm chứng Rate Limit `429` & `ForwardedHeaders` chống giả mạo IP qua proxy. | - Chốt phiên bản `frontend/package.json` khớp tài liệu.<br>- Rà soát khung `frontend/src/app/**`, `shared/**`, Axios Refresh Interceptor, Guards.<br>- Kiểm chứng 2 màn `/login`, `/register` & bổ sung Vitest trong `features/auth/**`. | - Chụp: `IN4211_01_git_fork.png`, `IN4533_02_swagger.png`, `IN4529_04_lighthouse.png`.<br>- Ghép nhánh `--no-ff`, rà soát tổng thể 3 cuốn Báo cáo Word & dẫn dắt Demo. |
| **2. Nguyễn Hoàng Thái Kiệt**<br>`member/kiet-papers-data` | - Kiểm chứng `PaperService.cs` (CRUD, lọc/phân trang, chống IDOR `403`, quyền xem `BlindPaperDto`).<br>- **Decorator Pattern:** `LoggingPaperRepository`.<br>- Bổ sung Unit Test trong `PaperSubmissionTests.cs` nâng Coverage chung **≥ 55%**. | - Kiểm chứng `ConfHubDbContext.cs` (Fluent API, Unique Indexes), PostgreSQL 16 Migrations & các `Ef*Repository` trong `EfRepositories.cs`.<br>- Xác minh khởi tạo DB trắng mới (`down -v` → `up -d`) migrate & seed sạch 100%. | - Kiểm chứng 2 màn `/conferences` & `/papers` nối API thật (`features/conferences/**`, `features/papers/**`).<br>- Bổ sung Vitest Submit/Filter Paper & kiểm tra giao diện Responsive Desktop/Mobile. | - Chụp: `IN4211_02_dotnet_test.png`, `IN4533_01_docker_ps.png`, `IN4529_01_responsive.png`.<br>- Viết chương Hội nghị/Bài báo, Decorator, EF Core PG16 & UI Papers cho 3 báo cáo. |
| **3. Nguyễn Trung Kiên**<br>`member/kien-assign-devops` | - Kiểm chứng `ReviewAssignmentService.cs` (chặn COI cùng `Affiliation` `400`, tối đa 2 PB `409`, tiêu thụ link 1 lần).<br>- **Factory Pattern:** `NotificationServiceFactory` (`DesignPatterns.cs`).<br>- Bổ sung Unit Test trong `ReviewAssignmentAndTokenTests.cs` nâng Coverage chung **≥ 55%**. | - Kiểm chứng `HmacInvitationTokenService`, `UsersController.cs` (`?role=Reviewer`), `InvitationsController.cs`.<br>- Phụ trách `infra/nginx/`, `infra/postman/`, `docker-compose.yml`, `.github/workflows/ci.yml`; chạy xanh **Newman 24/24** & **GitHub Actions CI xanh** trên `main`. | - Kiểm chứng 2 màn `/papers/:id/assign` & `/invitations/respond` với API thật (`features/invitations/**`).<br>- Đảm bảo hiển thị rõ `ProblemDetails` `400 COI` / `409 replay`, nút Copy link & bổ sung Vitest Invitations. | - Chụp: `IN4211_04_problem_details_400_409.png`, `IN4533_04_postman_ci.png`, `IN4529_03_vitest_playwright.png`.<br>- Viết chương Phân công COI/Factory, HMAC/Docker/Nginx/CI & UI Invitations cho 3 báo cáo. |
| **4. Lăng Quang Thái**<br>`member/thai-review-reports` | - Kiểm chứng `ReviewService.cs` (ẩn danh `AnonymousReviewDto`, giấu nhận xét mật với Author, tự chốt `Accepted`/`Rejected` khi đủ 2 PB).<br>- **Observer & Strategy Pattern** (CSV/JSON trong `DesignPatterns.cs`).<br>- Bổ sung Unit Test trong `BlindReviewAndReportTests.cs` nâng Coverage chung **≥ 55%**. | - Kiểm chứng `DapperPaperReportQuery.cs` trên PostgreSQL 16 thật (không lỗi `COUNT`, chống SQL Injection).<br>- Kiểm chứng **Redis 7 Cache-aside** cho đúng 2 API (`conferences` & `reports`): xuất bằng chứng Hit/Miss, TTL 1800s & Invalidation. | - Kiểm chứng 2 màn `/papers/:id/blind` & `/reports` nối API thật (`features/reviews/**`, `features/reports/**`).<br>- Duy trì xanh **Playwright E2E** (`frontend/e2e/**`) toàn luồng từ đăng nhập tới tải CSV/JSON. | - Chụp: `IN4211_03_coverage.png`, `IN4533_03_redis_cache.png`, `IN4529_02_blind_view.png`.<br>- Viết chương Blind Review/Observer/Strategy, Dapper/Redis & UI Review/Reports/E2E cho 3 báo cáo. |

---

## 3. Quy trình Git hằng ngày cho 4 Thành viên (`0% Conflict`)

```bash
# Bước 1: Lấy nhánh main mới nhất và chuyển sang nhánh cá nhân của bạn (lần đầu thêm -c để tạo nhánh)
git fetch origin
git switch member/<nhanh-cua-ban>    # Nếu lần đầu tạo nhánh từ main: git switch -c member/<nhanh-cua-ban> main
git merge main

# Bước 2: Làm việc đúng trong các file/thư mục thuộc luồng của mình (xem Bảng mục 2)
# Lưu ý 2 file C# dùng chung:
# - EfRepositories.cs: Kiệt chỉ sửa Ef*Repository, không đụng LoggingPaperRepository (hoặc ngược lại)
# - DesignPatterns.cs: Kiên chỉ sửa vùng Factory, Thái chỉ sửa vùng Observer & Strategy

# Bước 3: Chạy test xanh trước khi commit
dotnet test ConfHub.sln
cd frontend && npm run lint && npm run typecheck && npm run test && cd ..

# Bước 4: Cập nhật tiến độ của bạn vào docs/srs/sections/00-tien-do.js (xem hướng dẫn Mục 4 bên dưới!)

# Bước 5: Commit bằng tiếng Anh (Conventional Commits) và đẩy nhánh lên để Lead review & merge --no-ff
git add <cac-file-ban-sua> docs/srs/sections/00-tien-do.js
git commit -m "test(papers): add IDOR and pagination unit tests for PaperService"
git push -u origin member/<nhanh-cua-ban>
```
> **Lưu ý:** Tuyệt đối không commit `.env`, khoá bí mật thật, `node_modules/`, `bin/`, `obj/`, `tsconfig.tsbuildinfo`, `coverage/`.

---

## 4. Hướng dẫn Cập nhật Tiến độ vào `docs/srs/index.html` (BẮT BUỘC sau mỗi đầu việc)

Lead (**Khoa**) theo dõi toàn bộ tiến độ nhóm qua trang web trực quan **`docs/srs/index.html`** (mở trực tiếp bằng Chrome/Edge không cần cài server). Bạn **không cần sửa file `index.html`** — toàn bộ dữ liệu tiến độ nằm trong file duy nhất:

👉 **`docs/srs/sections/00-tien-do.js`**

### Quy trình 3 bước cập nhật không bao giờ bị xung đột Git (mất 1 phút):

1. **Mở file `docs/srs/sections/00-tien-do.js` và cuộn tới đúng KHỐI RIÊNG tên bạn:**  
   Trong file đã được chia sẵn **4 vùng tách biệt rõ ràng** để 4 người sửa cùng lúc vẫn merge tự động 100%:
   - `// ==================== KHỐI 1: ĐINH LÊ ANH KHOA ====================` (`khoaTasks` & `khoaLogs`)
   - `// ==================== KHỐI 2: NGUYỄN HOÀNG THÁI KIỆT ====================` (`kietTasks` & `kietLogs`)
   - `// ==================== KHỐI 3: NGUYỄN TRUNG KIÊN ====================` (`kienTasks` & `kienLogs`)
   - `// ==================== KHỐI 4: LĂNG QUANG THÁI ====================` (`thaiTasks` & `thaiLogs`)
   *(Chỉ sửa bên trong khối tên mình — tuyệt đối không sửa khối của bạn khác hay format lại toàn file!)*

2. **Cập nhật đúng object công việc (`task`) và thêm 1 dòng nhật ký (`...Logs`):**
   ```js
   {
     "id": "kiet-oop",
     "owner": "Kiệt",
     "course": "IN4211",
     "title": "[IN4211] Kiểm chứng PaperService (CRUD/IDOR/Blind), Decorator và thêm Unit Test nâng Coverage",
     "status": "done",                     // Đổi: "pending" -> "in_progress" | "blocked" | "done"
     "label": "Đã xong trên nhánh Kiệt",   // Nhãn ngắn hiển thị cạnh tên bạn
     "evidence": "Commit a1b2c3d · thêm 8 test PaperService, dotnet test 101/101 pass.", // Bằng chứng thật!
     "revision": "2026-12-04-r1"           // BẮT BUỘC tăng chuỗi revision (VD r1 -> r2) để trình duyệt tự cập nhật dấu tick!
   }
   ```
   Và thêm 1 dòng ngắn vào mảng nhật ký cá nhân ngay bên dưới khối của bạn (ví dụ `kietLogs`):
   ```js
   const kietLogs = [
     "04/12: Hoàn thành thêm 8 Unit Test cho PaperService & Decorator (commit a1b2c3d, 101/101 pass)."
   ];
   ```
   > **Quy tắc trung thực:** Chỉ đổi `"status": "done"` khi đã chạy lệnh test thực tế đạt yêu cầu và ghi rõ mã commit / số test pass vào `"evidence"`. Nếu gặp lỗi chặn, đổi `"status": "blocked"` và ghi rõ lỗi để Lead hỗ trợ ngay.

3. **Kiểm tra trước khi commit:**
   - Chạy kiểm tra cú pháp JS nhanh: `node --check docs/srs/sections/00-tien-do.js` (không báo lỗi là chuẩn).
   - Mở `docs/srs/index.html` trên trình duyệt và bấm **F5** (hoặc bấm nút `↺ Đặt lại tick` ở góc dưới bên trái thanh menu) để thấy thanh phần trăm của bạn và của môn học tự động tăng lên!

### Dành riêng cho Team Lead (Khoa) — Giao thêm việc phát sinh hằng ngày:
Ngay bên dưới 4 khối chính trong `docs/srs/sections/00-tien-do.js` có khối **`const leadExtraTasks = [...]`** (hiển thị tại mục **2. Bảng giao việc phát sinh / nhắc việc riêng của Team Lead** trên `index.html`). Khi cần nhắc việc nhỏ cho bất kỳ thành viên nào, Khoa chỉ cần thêm/sửa 1 phần tử trong `leadExtraTasks` — các mục này vẫn cho tick hoàn thành bình thường nhưng **tách biệt 100%, không làm ảnh hưởng đến `%` tiến độ chính của 3 môn**.

---

*Cập nhật tài liệu kiến trúc/SRS chi tiết khác (nếu cần): chỉ sửa đúng file phụ `docs/srs/sections/01-tong-quan.js` → `14-rui-ro.js` tương ứng tên hiển thị ở góc phải trang `index.html`.*
