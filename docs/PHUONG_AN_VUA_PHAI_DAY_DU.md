# ⚖️ PHƯƠNG ÁN "VỪA PHẢI NHƯNG ĐẦY ĐỦ" — DỰ ÁN `CONFHUB` CHUNG 3 MÔN (`IN4211` + `IN4533` + `IN4529`)

> **Trạng thái:** ✅ **ĐÃ CHỐT PHẠM VI & NHÂN SỰ (v2.0)**  
> **Ngày cập nhật:** 29/11/2026  
> **Cơ cấu nhân sự 3 nhóm trên cùng 1 dự án `ConfHub` (Đề tài 19):**
> - **Môn 1 — PTPM Hướng đối tượng (`IN4211`):** **4 thành viên** (`OOP-1` → `OOP-4`)
> - **Môn 2 — Lập trình Back End (`IN4533`):** **3 thành viên** (`BE-1` → `BE-3`)
> - **Môn 3 — Lập trình Front End (`IN4529`):** **4 thành viên** (`FE-1` → `FE-4`)
>
> **Triết lý triển khai:** **80/20 — Vừa sức, Gọn gàng, Chạy thật 100%, 0% Conflict Git, Đủ mọi tiêu chí ăn điểm cho cả 3 môn.**

---

## 1. Ranh Giới Phạm Vi: LÀM GÌ & CẮT BỚT GÌ?

| Môn học | ✅ GIỮ LẠI (Vừa đủ & Ăn trọn điểm) | ❌ CẮT BỚT (Không ôm đồm) |
| :--- | :--- | :--- |
| **`IN4211` (OOP — 4 người)** | - Đúng bộ khung **Clean Architecture 4 lớp**, **21 endpoint gốc**, xóa sạch **39 `NotImplementedException`** + `DbSeeder`.<br>- Đủ **4 Design Patterns** (Factory, Decorator, Strategy, Observer) & **3 luật ĐT19** (COI cùng `Affiliation`, tối đa 2 PB, link HMAC dùng 1 lần).<br>- Unit Test xUnit + Moq đạt **Coverage 55–65%** (vượt chuẩn 50%). | - ❌ Không làm 10/13 endpoint mở rộng trong SRS v2.0 (sửa/đóng hội nghị, gửi lại/thu hồi lời mời, báo cáo chi tiết 1 bài...).<br>- ❌ Không tạo thêm bảng `audit_logs` trong DB (dùng sẵn **Serilog**).<br>- ❌ Không gửi Email/Slack thật, không upload PDF thật (dùng `manuscriptUrl`). |
| **`IN4533` (Backend — 3 người)** | - Thêm đúng **3 endpoint** thiết yếu cho UI: `GET /api/users?role=Reviewer`, `GET /api/auth/me`, `POST /api/auth/logout`.<br>- Bảo mật chuẩn OWASP: **Argon2id**, **JWT + Refresh Token Rotation**, **HMAC-SHA256**, Rate Limiting, RFC 9457 `ProblemDetails`.<br>- **PostgreSQL 16 + EF Core + Dapper** + **Redis 7** (cache đúng **2 API**: danh sách hội nghị & báo cáo Dapper).<br>- **Nginx Reverse Proxy** (~30 dòng) + **Docker Compose 5 containers** + **1 Postman Collection**. | - ❌ Không làm Kafka / RabbitMQ.<br>- ❌ Không làm Testcontainers phức tạp (dùng `WebApplicationFactory` + PostgreSQL Docker).<br>- ❌ Không làm Concurrency stress test hay API Versioning. |
| **`IN4529` (Frontend — 4 người)** | - **Phương án A:** **React 19 + TypeScript + Vite 8 + Tailwind CSS v4 + React Router 8**.<br>- **Axios** (interceptor JWT + refresh khi `401` + chuẩn hóa `ProblemDetails`), **TanStack Query v5**, **Zod 4**, **React Hook Form**, **Zustand**.<br>- Đúng **8 màn hình cốt lõi** (mỗi bạn FE làm đúng **2 màn hình**).<br>- **4–6 test Vitest + MSW 3** + **1 kịch bản Playwright E2E** + đo Lighthouse. | - ❌ Không dùng Next.js / SSR / BFF.<br>- ❌ Không làm Dark Mode, đa ngôn ngữ (i18n), biểu đồ cầu kỳ hay 12–15 trang quản trị.<br>- ❌ Không ép coverage FE quá cao — test đúng các luồng chính. |

---

## 2. Kiến Trúc Tổng Thể (5 Containers — 1 Lệnh Chạy Toàn Hệ Thống)

```mermaid
flowchart LR
    User["Trình duyệt<br/>http://localhost:8080"] --> Nginx["Nginx Proxy (:8080)<br/>(Nhóm BE - IN4533)"]
    Nginx -->|"/*"| FE["Frontend React 19 + Vite 8<br/>(Nhóm FE - 4 người - IN4529)"]
    Nginx -->|"/api/* & /swagger"| API["ConfHub.API (.NET 10)<br/>Domain & App: Nhóm OOP (4 người - IN4211)<br/>Infra, Security, Dapper, Cache: Nhóm BE (3 người - IN4533)"]
    API --> PG[("PostgreSQL 16")]
    API --> Redis[("Redis 7<br/>Cache 2 API")]
```

---

## 3. Bảng Phân Công Nhóm 1: PTPM Hướng Đối Tượng (`IN4211` — 4 Người)

> **Ranh giới sở hữu:** Tập trung vào **Domain Entities, Application Services, 4 Design Patterns, Controllers & Unit Tests** (`ConfHub.Domain`, `ConfHub.Application`, `ConfHub.API/Controllers`, `ConfHub.Tests/UnitTests`).

| Thành viên | Nhánh Git | File / Lớp sở hữu chính | Nhiệm vụ cụ thể | Kiểm thử phụ trách |
| :--- | :--- | :--- | :--- | :--- |
| **OOP-1**<br>*(Team Lead)* | `feature/oop1-domain-core` | `ConfHub.Domain/**`<br>`ConfHub.Infrastructure/Data/DbSeeder.cs`<br>`ConfHub.API/Middleware/GlobalExceptionHandler.cs` | - Hoàn thiện 8 TODO tầng Domain: `Paper` (luật COI, tối đa 2 PB, chốt kết quả), `ReviewAssignment` (link 1 lần), `Review` (điểm 1–5).<br>- Hoàn thiện `DbSeeder.cs` (3 roles, 5 users mẫu, 2 hội nghị, 2 bài báo).<br>- Rà soát Clean Architecture & `ProblemDetails` RFC 9457. | `ApiHealthAndArchitectureTests.cs` (Unit Test Domain + Integration Test `/healthz` & `ProblemDetails`). |
| **OOP-2**<br>*(Auth & Paper)* | `feature/oop2-auth-paper` | `ConfHub.Application/Services/AuthService.cs`<br>`ConfHub.Application/Services/PaperService.cs`<br>`ConfHub.Infrastructure/Repositories/EfRepositories.cs` *(phần `LoggingPaperRepository`)*<br>`AuthController.cs`, `PapersController.cs` | - Hoàn thiện `AuthService` (Register, Login, Refresh Token Rotation + thu hồi toàn phiên khi tái sử dụng).<br>- Hoàn thiện `PaperService` (CRUD, lọc/phân trang `IQueryable`, chống IDOR `403`, `BlindPaperDto`).<br>- **Design Pattern #1 — Decorator:** `LoggingPaperRepository`. | `PaperSubmissionTests.cs` (4 tests) + test luồng `AuthService` trong `AuthAndArgon2Tests.cs`. |
| **OOP-3**<br>*(Blind Assignment)* | `feature/oop3-blind-assignment` | `ConfHub.Application/Services/ReviewAssignmentService.cs`<br>`ConfHub.Application/Patterns/DesignPatterns.cs` *(phần `NotificationServiceFactory`)*<br>`InvitationsController.cs` | - **Chức năng đặc thù ĐT19:** Hoàn thiện `ReviewAssignmentService` (kiểm tra trùng, gọi `EnsureCanAssignReviewer`, tạo & tiêu thụ link mời 1 lần).<br>- **Design Pattern #2 — Factory:** `NotificationServiceFactory` (`Email`, `Console`, `Slack`). | `ReviewAssignmentAndTokenTests.cs` (5 tests: COI `400`, quá 2 PB `409`, link hợp lệ `200`, dùng lại lần 2 `409`, token sai `400`). |
| **OOP-4**<br>*(Review & Patterns)* | `feature/oop4-review-patterns` | `ConfHub.Application/Services/ReviewService.cs`<br>`ConfHub.Application/Patterns/DesignPatterns.cs` *(Observer & Strategy)*<br>`ReviewsAndReportsController.cs` | - Hoàn thiện `ReviewService` (chấm điểm 1–5, ẩn danh `AnonymousReviewDto`, tự động chốt `Accepted`/`Rejected` khi đủ 2 phản biện).<br>- **Design Pattern #3 — Observer:** `AuditLogReviewObserver`, `AuthorDecisionEmailObserver`.<br>- **Design Pattern #4 — Strategy:** `CsvReportExportStrategy`, `JsonReportExportStrategy`. | `BlindReviewAndReportTests.cs` (4 tests: chấm điểm, tự chốt kết quả + Observer, xuất CSV/JSON). |

---

## 4. Bảng Phân Công Nhóm 2: Lập Trình Back End (`IN4533` — 3 Người)

> **Ranh giới sở hữu:** Tập trung vào **Infrastructure, Bảo mật tầng Crypto/Auth, PostgreSQL/Dapper, Redis 7 Cache, Nginx Reverse Proxy, Docker & API Testing** — tách bạch khỏi tầng Domain/Application của nhóm OOP để tránh xung đột Git.

| Thành viên | Nhánh Git | File / Thành phần sở hữu chính | Nhiệm vụ cụ thể | Minh chứng / Kiểm thử |
| :--- | :--- | :--- | :--- | :--- |
| **BE-1**<br>*(Security & Auth API)* | `feature/be1-security-crypto` | `ConfHub.Infrastructure/Security/Argon2PasswordHasher.cs`<br>`ConfHub.Infrastructure/Security/JwtAndInvitationServices.cs`<br>`ConfHub.API/Controllers/UsersController.cs` *(mới)* | - Hoàn thiện **Argon2id** (Memory 64MB, Iterations 4, Parallelism 2, Salt 16B, `FixedTimeEquals`).<br>- Hoàn thiện `JwtTokenService`, `IdentityUserAccountService` và **`HmacInvitationTokenService`** (kiểm tra chữ ký HMAC-SHA256 trước, hạn dùng sau).<br>- Bổ sung **3 endpoint cho UI**: `GET /api/users?role=Reviewer`, `GET /api/auth/me`, `POST /api/auth/logout`.<br>- Rà soát Rate Limiting (`auth` 10/p, `invitation` 20/p) & CORS. | Unit Tests Argon2id + HMAC Token (sửa 1 byte → fail, hết hạn → fail). |
| **BE-2**<br>*(Database, Dapper & Redis)* | `feature/be2-db-dapper-redis` | `ConfHub.Infrastructure/Data/ConfHubDbContext.cs`<br>`ConfHub.Infrastructure/Repositories/EfRepositories.cs` *(EF repos)*<br>`ConfHub.Infrastructure/Queries/DapperPaperReportQuery.cs`<br>Cấu hình Redis Cache trong `DependencyInjection.cs` | - Kiểm tra EF Core Fluent API, Unique Indexes & Migrations trên **PostgreSQL 16**.<br>- Hoàn thiện **`DapperPaperReportQuery`** (SQL thuần `LEFT JOIN`, `GROUP BY`, `HAVING`, tham số hóa chống SQL Injection).<br>- Tích hợp **Redis 7 (`HybridCache`/`IDistributedCache`)** theo mẫu **Cache-aside + TTL + Invalidation** cho 2 API: `GET /api/papers/conferences` & `GET /api/reports/papers`. | Chứng minh Cache Hit/Miss & Invalidation qua `redis-cli` / log + test Dapper SQL. |
| **BE-3**<br>*(Nginx, Docker & CI/Postman)* | `feature/be3-infra-nginx-devops` | `infra/nginx/default.conf`<br>`infra/postman/confhub.collection.json`<br>`ConfHub.API/Dockerfile`<br>`docker-compose.yml`<br>`.github/workflows/ci.yml` | - Viết **`infra/nginx/default.conf`** (~30 dòng): proxy `/` → `frontend`, `/api/*` & `/swagger/*` → `api`, truyền `X-Forwarded-For`/`X-Forwarded-Proto` + bật `UseForwardedHeaders()`.<br>- Hoàn thiện **`docker-compose.yml` 5 containers** (`nginx`, `frontend`, `api`, `postgres`, `redis`) có `healthcheck`.<br>- Tạo **Postman Collection** test toàn luồng + tích hợp vào GitHub Actions CI. | `docker compose up -d --build` 5 container healthy + Postman/Newman & CI xanh 100%. |

---

## 5. Bảng Phân Công Nhóm 3: Lập Trình Front End (`IN4529` — 4 Người)

> **Stack chốt:** **React 19 + TypeScript + Vite 8 + Tailwind CSS v4 + React Router 8 + Axios + TanStack Query v5 + Zod 4 + React Hook Form + Zustand + Vitest/MSW 3 + Playwright E2E**.  
> **Ranh giới sở hữu:** Toàn bộ nằm trong `frontend/` → **0% Conflict** với cả nhóm OOP và nhóm BE. Mỗi bạn phụ trách đúng **2 màn hình**.

| Thành viên | Nhánh Git | Thư mục sở hữu | 2 Màn hình phụ trách | Trọng tâm kỹ thuật & Test (`IN4529`) |
| :--- | :--- | :--- | :--- | :--- |
| **FE-1**<br>*(FE Lead)* | `feature/fe1-core-auth` | `frontend/src/app/**`<br>`frontend/src/shared/**`<br>`frontend/src/features/auth/**`<br>`frontend/Dockerfile` | 1. `/login` (Đăng nhập)<br>2. `/register` (Đăng ký kèm `Affiliation`) | - Khởi tạo Vite 8 + React 19 + Tailwind v4 (`@theme` tokens) + React Router 8.<br>- `axios` instance (`baseURL: '/api'`) + Refresh Interceptor + chuẩn hóa `ApiError` (`ProblemDetails`).<br>- Zustand Auth Store, `AuthGuard`/`RoleGuard`, Navbar Responsive.<br>- **Test:** 2 Vitest + MSW test Login & lỗi `401`. |
| **FE-2**<br>*(Author & Conf)* | `feature/fe2-conferences-papers` | `frontend/src/features/conferences/**`<br>`frontend/src/features/papers/**` | 3. `/conferences` (DS hội nghị + modal tạo hội nghị cho Chair)<br>4. `/papers` (Author nộp/sửa/xóa/xem bài mình & kết quả ẩn danh; Chair xem tất cả + lọc/phân trang) | - React Hook Form + Zod 4 validate nộp bài.<br>- TanStack Query v5 (`useQuery`, `useMutation`, `invalidateQueries`).<br>- `StatusBadge` + 4 trạng thái Loading/Empty/Error/Success.<br>- **Test:** 1 Vitest + MSW test Submit Paper. |
| **FE-3**<br>*(Chair & Invite)* | `feature/fe3-chair-assignments` | `frontend/src/features/invitations/**` | 5. `/papers/:id/assign` (Chair chọn Reviewer từ dropdown, nhận link mời 1 lần + nút Copy, hiển thị lỗi `400 COI` & `409 max 2`)<br>6. `/invitations/respond?token=...` (Reviewer Accept/Decline; bấm lần 2 hiện lỗi `409`) | - Xử lý trực quan lỗi `ProblemDetails` (`400` cùng đơn vị, `409` link đã dùng / quá 2 PB).<br>- Đọc query param bằng `useSearchParams`.<br>- **Test:** 2 Vitest + MSW test lỗi COI (`400`) & dùng lại link (`409`). |
| **FE-4**<br>*(Reviewer & Report)* | `feature/fe4-blind-review-reports` | `frontend/src/features/reviews/**`<br>`frontend/src/features/reports/**`<br>`frontend/e2e/**` | 7. `/reviewer/assignments` & `/papers/:id/blind` (Xem **Blind View** ẩn tác giả + chấm điểm 1–5)<br>8. `/reports` (Bảng thống kê Dapper + nút tải **CSV / JSON**) | - Đảm bảo Blind View không lộ thông tin tác giả.<br>- Tải file CSV/JSON trực tiếp từ API.<br>- **Test:** 1 Vitest test Blind View + **1 Playwright E2E** chạy trọn luồng chính + đo Lighthouse. |

---

## 6. Lộ Trình Phối Hợp 3 Nhóm (3 Tuần — Không Ai Chờ Ai)

| Tuần | Nhóm OOP (`IN4211` — 4 người) | Nhóm BE (`IN4533` — 3 người) | Nhóm FE (`IN4529` — 4 người) |
| :--- | :--- | :--- | :--- |
| **Tuần 1**<br>*(Khởi động nền)* | **OOP-1** xong Domain (8 TODO) + `DbSeeder` → Merge `main`. | **BE-1** xong Argon2id, JWT, HMAC + 3 endpoint UI; **BE-3** dựng Nginx + Docker Compose 5 containers → Merge `main`. | **FE-1** dựng khung Vite 8 + Router + Axios + Zustand + Login/Register → Merge `main`. |
| **Tuần 2**<br>*(Code song song)* | **OOP-2, OOP-3, OOP-4** hoàn thiện toàn bộ Services, 4 Design Patterns & Unit Tests. | **BE-2** hoàn thiện Dapper SQL + Redis 7 Cache-aside; **BE-3** viết Postman Collection + CI. | **FE-2, FE-3, FE-4** code 6 màn hình còn lại (dùng MSW 3 mock API nếu BE chưa merge xong). |
| **Tuần 3**<br>*(Tích hợp & Báo cáo)* | Merge tất cả vào `main` (`--no-ff`), chạy `dotnet test` (Coverage ≥ 55%), hoàn thiện báo cáo Word **`IN4211`**. | Chạy full `docker compose up -d --build`, test Redis cache + Postman/Newman, hoàn thiện báo cáo Word **`IN4533`**. | Nối API thật qua `http://localhost:8080`, chạy Vitest + 1 Playwright E2E + Lighthouse, hoàn thiện báo cáo Word **`IN4529`**. |

---

## 7. Tiêu Chí Chốt Hạ (Definition of Done Chung Cho Cả 3 Môn)

- [ ] `grep -r "NotImplementedException" --include=*.cs .` → **0 kết quả**.
- [ ] `dotnet test ConfHub.sln --collect:"XPlat Code Coverage"` → 100% Passed, Coverage **≥ 55%**.
- [ ] `docker compose up -d --build` → 5 containers (`nginx`, `frontend`, `api`, `postgres`, `redis`) đều **healthy**, truy cập được `http://localhost:8080` (UI) và `http://localhost:8080/swagger` (API).
- [ ] Frontend: `npm run lint`, `npm run typecheck`, `npm run test` (Vitest/MSW) và **1 Playwright E2E** đều xanh.
- [ ] Demo 1 vòng trơn tru (5–10 phút) trên UI `http://localhost:8080`:
  1. Author (`author@dthu.edu.vn`) đăng nhập → nộp bài mới (`201`).
  2. Chair (`chair@confhub.local`) thử phân công `reviewer.dthu@dthu.edu.vn` (cùng ĐH Đồng Tháp) → hiện lỗi **`400` COI**.
  3. Chair phân công `reviewer1@ctu.edu.vn` & `reviewer2@hcmut.edu.vn` → nhận link mời 1 lần; thử gán người thứ 3 → hiện lỗi **`409` tối đa 2 phản biện**.
  4. Reviewer mở link mời lần 1 → **`200 OK` (`Accepted`)**; bấm lại lần 2 → hiện lỗi **`409` link đã sử dụng**.
  5. Reviewer xem **Blind View** (không thấy tên/đơn vị tác giả) → nộp điểm 1–5; đủ 2 phản biện hệ thống tự chốt `Accepted`/`Rejected`.
  6. Chair vào `/reports` (Dapper + Redis cache) → tải file **CSV / JSON**.
