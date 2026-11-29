# 🏆 GIẢI PHÁP TỔNG THỂ & KẾ HOẠCH DỰ ÁN KẾT THÚC 3 MÔN: `CONFHUB` (`IN4211` + `IN4533` + `IN4529`)

> **Trạng thái:** ✅ **ĐÃ CHỐT PHƯƠNG ÁN (Final Baseline v2.0)**  
> **Ngày cập nhật:** 29/11/2026  
> **Tên dự án chung:** **`ConfHub`** — Hệ thống Nộp bài và Phản biện Kín Hội nghị Khoa học (Đề tài 19)  
> **3 Học phần báo cáo chung:**
> 1. **Phát triển phần mềm hướng đối tượng (`IN4211`)** — Nhóm 5 người (Backend Core + Clean Architecture + 4 Design Patterns + Domain Rules ĐT19).
> 2. **Lập trình Back End (`IN4533`)** — Mở rộng trên chính Backend `.NET 10`: PostgreSQL + EF Core + Dapper + **Redis 7 Cache-aside** + **Nginx Reverse Proxy** + Bảo mật OWASP + Testcontainers/Newman + Docker Compose.
> 3. **Lập trình Front End (`IN4529`)** — **Nhóm 4 người**: **React 19 + TypeScript + Vite 8 + Tailwind CSS v4 + React Router 8 + Axios + TanStack Query v5 + Zod 4 + React Hook Form + Zustand + Vitest/MSW 3 + Playwright E2E**.

---

## 1. Các Quyết Định Kỹ Thuật Đã Chốt

| Hạng mục | Quyết định đã chốt | Lý do & Giá trị mang lại |
| :--- | :--- | :--- |
| **Stack Frontend (`IN4529`)** | **Phương án A: React 19 + TS + Vite 8 + Tailwind v4 + React Router 8** | Phủ trọn Ch02→Ch05 (`IN4529`), kiến trúc feature-first sạch, build tĩnh nhẹ, chạy trực tiếp sau Nginx trong Docker Compose. |
| **Nâng cấp Backend (`IN4533`)** | **Bổ sung Redis 7 (`HybridCache`/Cache-aside) + Nginx Reverse Proxy + 5 endpoint `[NEW]`** | Ăn trọn điểm môn Back End (Caching, Reverse Proxy, ForwardedHeaders, Single Origin tránh lỗi CORS, Health/Readiness). |
| **Tổ chức nhân sự** | **5 thành viên Backend (`m1..m5`) + 4 thành viên Frontend (`fe1..fe4`)** | Tách 2 vùng thư mục hoàn toàn độc lập (`ConfHub.*` vs `frontend/`), áp dụng luật **`0% Conflict`** cho cả hai nhóm. |

---

## 2. Kiến Trúc Tổng Thể Hệ Thống (Full-Stack 5 Containers)

```mermaid
flowchart TB
    Browser["Trình duyệt (Author · Chair · Reviewer)"] --> NGINX

    subgraph DOCKER["Docker Compose (1 lệnh: docker compose up -d --build)"]
        NGINX["1. Nginx Reverse Proxy (:8080)<br/>/ → Frontend · /api & /swagger → API<br/>X-Forwarded-For / X-Forwarded-Proto"]

        FE["2. Frontend (React 19 + Vite 8 Static)<br/>React Router 8 · Tailwind v4 · Axios · Zod 4<br/>TanStack Query v5 · React Hook Form · Zustand"]

        subgraph BE["3. ConfHub.API (.NET 10 — Clean Architecture 4 lớp)"]
            API["ConfHub.API<br/>Controllers · JWT · Rate Limit · RFC 9457 · Serilog"]
            APP["ConfHub.Application<br/>Use Cases · SOLID · Factory · Decorator · Strategy · Observer"]
            DOM["ConfHub.Domain (Pure OOP)<br/>Entities · Invariants ĐT19 (COI · Max-2 · One-time)"]
            INFRA["ConfHub.Infrastructure<br/>EF Core · Dapper · Argon2id · HMAC-SHA256 · Redis Cache"]
            API --> APP --> DOM
            INFRA --> APP
            INFRA --> DOM
        end

        PG[("4. PostgreSQL 16/17<br/>(EF Core + Dapper)")]
        REDIS[("5. Redis 7<br/>(Cache-aside + TTL + Invalidation)")]
    end

    NGINX -->|/*| FE
    NGINX -->|/api/*, /swagger/*| API
    INFRA --> PG
    INFRA --> REDIS
```

---

## 3. Dự Án Này ĐÃ CÓ GÌ? (`As-Built` — Kiểm kê thực tế)

| Hạng mục | Đã có sẵn trong repo | Còn thiếu / Chưa chạy được |
| :--- | :--- | :--- |
| **Solution `.NET 10` (`IN4211`)** | - Đủ 5 project chuẩn Clean Architecture (`Domain`, `Application`, `Infrastructure`, `API`, `Tests`).<br>- `ConfHubDbContext.cs` đã viết 100% Fluent API & Unique Indexes.<br>- `Program.cs`, `DependencyInjection.cs`, `GlobalExceptionHandler` (RFC 9457), Serilog, Rate Limiting, JWT Bearer, Swagger UI.<br>- Khung 4 Design Patterns (Factory, Decorator, Strategy, Observer).<br>- 21 REST API route đã khai báo trên Controllers. | - **0/21 endpoint hoạt động thực tế** (còn **39 `NotImplementedException`**: Domain 8, Application 20, Infrastructure 11).<br>- `DbSeeder.cs` chưa seed dữ liệu mẫu.<br>- Thiếu 5 endpoint `[NEW]` cần cho Frontend (`GET /api/users?role=Reviewer`, `/auth/me`, `/auth/logout`, `/papers/mine`, `/readyz`).<br>- Mới chỉ có 1 test `/healthz` chạy xanh. |
| **Hạ tầng Backend (`IN4533`)** | - `ConfHub.API/Dockerfile` (multi-stage).<br>- `docker-compose.yml` cơ bản (`api` + `postgres`).<br>- `.github/workflows/ci.yml` (`build-test` + `push-image`). | - Chưa có **Redis 7** + `HybridCache` / Cache-aside.<br>- Chưa có **Nginx Reverse Proxy** + `UseForwardedHeaders()`.<br>- Chưa có **Postman Collection + Newman** trong CI. |
| **Frontend (`IN4529`)** | - Đã có đặc tả màn hình & luồng API (`SRS v2.0` + `CONG-NGHE-TONG-HOP.md`). | - **Chưa khởi tạo thư mục `frontend/`** (chưa có code React 19, UI, API client, Vitest/MSW, Playwright). |
| **Tài liệu** | - `docs/01..04`, `AGENTS.md`, `SKILL.md`, `cong-nghe.md`, `CONG-NGHE-TONG-HOP.md`, `06_DAC_TA_YEU_CAU_PHAN_MEM_SRS_V2.md` (trên nhánh `feature/Specification`). | - Cần chốt & merge đồng bộ tài liệu vào `main` và hoàn thiện 3 bản báo cáo Word cuối kỳ. |

---

## 4. Dự Án Này CẦN GÌ Để Hoàn Thành Cả 3 Môn? (`To-Build Checklist`)

### 4.1. Phần Backend — Cần hoàn thiện cho `IN4211` + `IN4533`

#### A. Xóa sạch 39 `NotImplementedException` + Seed dữ liệu (`IN4211` Core)
- [ ] **Domain (8 TODO):** `Paper` (`Create`, `UpdateManuscript`, `EnsureCanAssignReviewer` chống COI & tối đa 2 phản biện, `MarkUnderReview`, `FinalizeDecisionFromReviews`), `ReviewAssignment` (`Create`, `ConsumeOneTimeInvitation` dùng 1 lần), `Review` (`Create` điểm `1..5`).
- [ ] **Auth & Security (13 TODO):** `Argon2PasswordHasher` (Memory 64MB, Iterations 4, Parallelism 2, Salt 16B, `FixedTimeEquals`), `JwtTokenService`, `IdentityUserAccountService`, `AuthService` (Refresh Token Rotation + Replay Detection thu hồi toàn phiên).
- [ ] **Paper & Blind View (8 TODO):** `PaperService` (CRUD, phân trang `IQueryable`, chống IDOR `403`, `BlindPaperDto` ẩn tác giả) + `LoggingPaperRepository` (Decorator).
- [ ] **Invitation & Assignment (4 TODO + HMAC):** `HmacInvitationTokenService` (kiểm chữ ký HMAC-SHA256 trước, hạn dùng sau), `ReviewAssignmentService` + `NotificationServiceFactory` (Factory Pattern).
- [ ] **Review, Observer & Dapper Report (6 TODO):** `ReviewService` (chấm 1–5, đủ 2 bài tự chốt `Accepted`/`Rejected`, gọi `IReviewObserver`), `DapperPaperReportQuery` (SQL thuần `LEFT JOIN`, `GROUP BY`, `HAVING`, tham số hóa), `CsvReportExportStrategy` / `JsonReportExportStrategy` (Strategy Pattern).
- [ ] **Data Seeding:** `DbSeeder.cs` idempotent tạo sẵn 3 Roles, 5 Users mẫu (mật khẩu `Password123`), 2 Hội nghị, 2 Bài báo.

#### B. Nâng cấp cho `IN4533` & Phục vụ Frontend
- [ ] **5 Endpoint `[NEW]` tối thiểu:**
  1. `GET /api/users?role=Reviewer` *(ChairOnly)* — lấy danh sách Reviewer cho dropdown phân công trên UI.
  2. `GET /api/auth/me` *(Authenticated)* — khôi phục phiên đăng nhập khi reload trang.
  3. `POST /api/auth/logout` *(Authenticated)* — thu hồi Refresh Token.
  4. `GET /api/papers/mine` *(Author/Chair)* — danh sách bài của tác giả đang đăng nhập.
  5. `GET /readyz` *(Public)* — kiểm tra kết nối PostgreSQL + Redis (`200` / `503`).
- [ ] **Redis 7 + Cache-aside (`HybridCache` / `IDistributedCache`):**
  - Cache `GET /api/papers/conferences` (TTL 5 phút) và `GET /api/reports/papers` (TTL 1 phút).
  - Xóa cache (Invalidation) khi Chair tạo hội nghị hoặc Reviewer nộp điểm.
- [ ] **Nginx Reverse Proxy (`infra/nginx/default.conf`):**
  - Đứng ở cổng `8080`: `/` → container `frontend`, `/api/*` & `/swagger/*` → container `api`.
  - Truyền `X-Forwarded-For`, `X-Forwarded-Proto` + bật `UseForwardedHeaders()` trong `Program.cs`.
- [ ] **Kiểm thử Backend:**
  - xUnit + Moq (≥ 20 Unit Tests phủ toàn bộ luật ĐT19) + `WebApplicationFactory` Integration Tests.
  - **Code Coverage ≥ 70%** (vượt chuẩn 50% của môn học).
  - **Postman Collection + Newman** chạy tự động trong GitHub Actions CI.

---

### 4.2. Phần Frontend — Cần xây dựng cho `IN4529` (Nhóm 4 người — Phương án A)

#### A. Nền tảng kỹ thuật bắt buộc (`React 19 + Vite 8`)
- [ ] Khởi tạo `frontend/` bằng Vite 8 (`react-ts`), **TypeScript strict**, **ESLint 9**, **Tailwind CSS v4** (`@theme` Design Tokens, mobile-first responsive).
- [ ] **Clean API Layer (`src/shared/api/`):**
  - 1 `axios` instance (`baseURL: '/api'`, `timeout`), request interceptor tự gắn `Authorization: Bearer <token>`, response interceptor tự gọi `POST /api/auth/refresh` khi gặp `401` và chuẩn hóa lỗi **`ApiError` từ RFC 9457 `ProblemDetails`** (hiển thị `detail` + `traceId`).
  - Mỗi feature đi đúng luồng: **`DTO → Zod 4 validate → Mapper → Model → TanStack Query v5 Hook → UI`**.
- [ ] **Auth & Route Guard:** Zustand lưu `user`, `accessToken` (memory), `AuthGuard` + `RoleGuard` (`Author`, `Reviewer`, `Chair`).
- [ ] **4 trạng thái UI chuẩn** trên mọi màn hình: `Loading` (skeleton/spinner), `Empty`, `Error` (`ProblemDetails`), `Success`.
- [ ] **Kiểm thử Frontend:**
  - **Vitest + React Testing Library + MSW 3** (mock API ở tầng network để test component & form).
  - **Playwright E2E** (chạy ít nhất 1 kịch bản full: Author nộp bài → Chair phân công & test lỗi COI → Reviewer mở link 1 lần & chấm điểm).
  - Kiểm tra **Lighthouse** (Performance, Accessibility, Best Practices).

#### B. Bảng Phân Công Nhóm 4 Người Frontend (`0% Conflict` — Feature-First)

| Thành viên FE | Nhánh Git | Thư mục / File sở hữu | Màn hình & Tính năng phụ trách | Kiểm thử phụ trách |
| :--- | :--- | :--- | :--- | :--- |
| **FE-1 (FE Lead)** | `feature/fe1-core-auth` | `frontend/src/app/**`<br>`frontend/src/shared/**`<br>`frontend/src/features/auth/**`<br>`frontend/Dockerfile`<br>`infra/nginx/default.conf` | - Dựng khung Vite 8 + React 19 + Tailwind v4 + React Router 8 + Design Tokens.<br>- Xây dựng `axios` instance + Refresh Token Interceptor + `ApiError` (`ProblemDetails`).<br>- Zustand Auth Store, `AuthGuard`, `RoleGuard`, Layout/Navbar Responsive.<br>- Màn hình `/login`, `/register` (kèm `Affiliation`), hồ sơ `/me`, đăng xuất. | Vitest + MSW test `LoginForm`, `RegisterForm` và Auth Interceptor. |
| **FE-2 (Author & Conf)** | `feature/fe2-conferences-papers` | `frontend/src/features/conferences/**`<br>`frontend/src/features/papers/**` | - Màn hình `/conferences` (xem DS hội nghị công khai + modal tạo hội nghị cho Chair).<br>- Màn hình `/papers/mine` (bài báo của tôi + `StatusBadge`).<br>- Màn hình `/papers/submit` (nộp bài, React Hook Form + Zod, bắt lỗi `400` quá hạn).<br>- Màn hình `/papers/:id` (chi tiết bài, sửa/xóa khi `Submitted`, xem nhận xét ẩn danh `Reviewer #1/#2`). | Vitest + MSW test Submit Paper & validation lỗi quá hạn. |
| **FE-3 (Chair & Invitation)** | `feature/fe3-chair-assignments` | `frontend/src/features/invitations/**` | - Màn hình `/chair/papers` (tìm kiếm, lọc theo hội nghị/trạng thái, phân trang đồng bộ `useSearchParams`).<br>- Màn hình `/chair/papers/:id/assign` (chọn Reviewer từ `GET /api/users?role=Reviewer`, chọn kênh `Email`/`Console`/`Slack`, hiện link mời 1 lần + nút Copy, hiển thị rõ lỗi **`400` COI** và **`409` quá 2 phản biện**).<br>- Màn hình công khai `/invitations/respond?token=...` (Chấp nhận / Từ chối; bấm lại lần 2 hiện lỗi **`409 Conflict`**). | Vitest + MSW test Assign COI (`400`) & One-time Respond (`200` / `409`). |
| **FE-4 (Reviewer & Reports)** | `feature/fe4-blind-review-reports` | `frontend/src/features/reviews/**`<br>`frontend/src/features/reports/**`<br>`frontend/e2e/**` | - Màn hình `/reviewer/assignments` (danh sách bài được giao).<br>- Màn hình `/papers/:id/blind` (**Blind View** ẩn hoàn toàn tên/email/đơn vị tác giả + Form chấm điểm 1–5 & nhận xét).<br>- Màn hình `/chair/reports` (bảng báo cáo Dapper, lọc `minCompletedReviews`, nút xuất file **CSV / JSON**).<br>- Xem nhận xét mật của Chair (`/chair/papers/:id/reviews`). | Vitest test Blind View (assert không lộ thông tin tác giả) + **Playwright E2E** luồng tổng thể. |

> [!TIP]
> **Quy tắc `0% Conflict` cho nhóm FE:** `FE-1` dựng xong khung `src/app/router.tsx` (khai báo sẵn route placeholder cho cả 4 nhóm) + `src/shared/` trước và merge vào `main` → sau đó `FE-2`, `FE-3`, `FE-4` chỉ code bên trong đúng thư mục `src/features/<tên-feature>/` của mình và dùng **MSW 3** để mock API chạy song song ngay cả khi Backend chưa xong 100%!

---

## 5. Cấu Trúc Thư Mục Chung Toàn Dự Án

```text
confhub/
├── ConfHub.sln                      # Backend 5 projects (giữ nguyên 100% cho IN4211)
├── ConfHub.Domain/                  # BE-M1 (Lead)
├── ConfHub.Application/             # BE-M2..M5
├── ConfHub.Infrastructure/          # BE-M1..M5 + Redis HybridCache
├── ConfHub.API/                     # BE-M1..M5 + Dockerfile
├── ConfHub.Tests/                   # xUnit + Moq + WebApplicationFactory
├── frontend/                        # [MỚI - IN4529] Nhóm 4 người (React 19 + Vite 8)
│   ├── src/
│   │   ├── app/                     # Router, QueryClientProvider, App.tsx (FE-1)
│   │   ├── shared/                  # api/axios, components/, types/, utils/ (FE-1)
│   │   └── features/
│   │       ├── auth/                # FE-1
│   │       ├── conferences/         # FE-2
│   │       ├── papers/              # FE-2
│   │       ├── invitations/         # FE-3
│   │       ├── reviews/             # FE-4
│   │       └── reports/             # FE-4
│   ├── e2e/                         # Playwright E2E (FE-4)
│   ├── Dockerfile                   # Multi-stage: node:22-alpine → nginx:alpine
│   └── package.json
├── infra/
│   ├── nginx/default.conf           # Reverse proxy (:8080 → FE + API + Swagger)
│   └── postman/confhub.collection.json  # Smoke test cho Newman CI
├── docker-compose.yml               # 5 services: nginx, frontend, api, postgres, redis
├── .github/workflows/ci.yml         # Job 1: BE build+test+coverage | Job 2: FE lint+typecheck+vitest+build | Job 3: Docker/Newman
└── docs/                            # Tài liệu đặc tả, phân công & báo cáo
```

---

## 6. Lộ Trình Thực Hiện Theo 4 Sprint

| Sprint | Backend (5 người — `IN4211` + `IN4533`) | Frontend (4 người — `IN4529`) | Mốc nghiệm thu (Milestone) |
| :--- | :--- | :--- | :--- |
| **Sprint 1**<br>*(Nền móng)* | **M1 (Lead):** Xong 8 TODO Domain + `DbSeeder` + 5 endpoint `[NEW]` + cấu hình Redis/Nginx cơ bản → Merge `main`. | **FE-1:** Dựng khung Vite 8 + React 19 + Tailwind v4 + Router + Axios/Interceptor + Zustand + Auth UI → Merge `main`. | `docker compose up` lên đủ 5 container; Login/Register chạy thật được với API. |
| **Sprint 2**<br>*(Code song song)* | **M2, M3, M4, M5** xóa sạch 31 TODO còn lại + viết ≥ 17 Unit Tests trên 4 nhánh `feature/m2..m5`. | **FE-2, FE-3, FE-4** code song song toàn bộ màn hình trong `src/features/*`, dùng **MSW 3** để mock & chạy thử trước. | `grep NotImplementedException` = 0; tất cả màn hình UI hoàn chỉnh trên MSW. |
| **Sprint 3**<br>*(Tích hợp & Test)* | Merge `m2..m5` vào `main`; hoàn thiện **Redis Cache-aside + Invalidation**, **Postman/Newman CI**, đo **Coverage ≥ 70%**. | Gỡ MSW, nối 100% API thật qua Nginx (`http://localhost:8080`); chạy **Vitest/RTL** + **Playwright E2E** + **Lighthouse**. | Chạy thông suốt 100% luồng thực tế từ UI → Nginx → API → PostgreSQL/Redis. |
| **Sprint 4**<br>*(Báo cáo & Demo)* | Quay video demo ScreenPal (5–10 phút) dùng chung 1 kịch bản cho cả 3 môn; xuất 3 bộ báo cáo Word theo trọng tâm từng môn. | Chụp ảnh minh chứng UI Responsive, Network tab, Vitest/Playwright report, Lighthouse score. | Nộp đủ 3 bộ báo cáo + Repo GitHub sạch đẹp + Video Demo. |

---

## 7. Sản Phẩm Đầu Ra (Deliverables) Cho Từng Môn Khi Bảo Vệ

| Môn học | Sản phẩm & Minh chứng bắt buộc phải có trong Báo cáo / Demo |
| :--- | :--- |
| **1. PTPM Hướng đối tượng (`IN4211`)** | - Tài liệu phân tích ĐT19: User Stories, **Domain Class Diagram**, **Sequence Diagram** (One-time HMAC link & Blind Review).<br>- Giải thích **Clean Architecture 4 lớp**, **SOLID**, và code thật của **4 Design Patterns** (`Factory`, `Decorator`, `Strategy`, `Observer`).<br>- Bảng phân công 5 người (`m1..m5`) + ảnh đồ thị nhánh dọc Git Fork (`--no-ff`) + Conventional Commits.<br>- Kết quả `dotnet test --collect:"XPlat Code Coverage"` (≥ 50%, mục tiêu ≥ 70%) + Video ScreenPal demo 3 lỗi `400 COI`, `409 dùng lại link`, `409 quá 2 phản biện`. |
| **2. Lập trình Back End (`IN4533`)** | - Thiết kế CSDL PostgreSQL (ERD, Index, Unique Constraints, Transaction chống race condition) + so sánh **EF Core vs Dapper**.<br>- Minh chứng **Redis 7 Cache-aside** (cache hit/miss + invalidation bằng `redis-cli` / log).<br>- Minh chứng **Bảo mật OWASP**: Argon2id, JWT + Refresh Token Rotation (reuse → revoke all), HMAC-SHA256 constant-time, chống IDOR, Rate Limiting (`429`), RFC 9457 `ProblemDetails`.<br>- Cấu hình **Nginx Reverse Proxy** + **Docker Compose 5 containers** + **Postman/Newman** chạy xanh trên GitHub Actions. |
| **3. Lập trình Front End (`IN4529`)** | - Giao diện Responsive (Desktop + Mobile) viết bằng **React 19 + TypeScript + Tailwind CSS v4** (Design Tokens, Flexbox/Grid, semantic HTML5).<br>- Kiến trúc **Feature-first** + lớp gọi API chuẩn clean (**Axios Interceptor + Zod 4 + Mapper + TanStack Query v5 + React Hook Form + Zustand**).<br>- Demo trực quan luồng **Author → Chair (COI/Max-2/Copy link) → Reviewer (Link 1 lần → Blind View → Chấm điểm) → Reports (CSV/JSON)**.<br>- Kết quả test **Vitest + RTL + MSW 3**, **Playwright E2E**, **ESLint 9 / `tsc`**, và điểm **Lighthouse**. |

---

## 8. Việc Cần Làm Ngay Tiếp Theo (Next Action)

1. **Bước 1 (Đồng bộ docs):** Merge bộ SRS chuẩn từ `feature/Specification` và file phương án này vào `main`.
2. **Bước 2 (Khởi động song song 2 đầu tàu):**
   - **Đầu tàu BE (`M1` trên `feature/m1-lead-core-devops`):** Implement 8 TODO Domain + `DbSeeder` + 5 endpoint `[NEW]` + Redis/Nginx setup.
   - **Đầu tàu FE (`FE-1` trên `feature/fe1-core-auth`):** Khởi tạo `frontend/` (Vite 8 + React 19 + Tailwind v4 + Router + Axios/Zustand/Auth UI).
3. **Bước 3:** Sau khi M1 và FE-1 merge vào `main`, toàn bộ **4 bạn BE (`m2..m5`) + 3 bạn FE (`fe2..fe4`)** chạy song song với **0% xung đột Git**.
