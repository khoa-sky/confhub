# 🎓 ConfHub — Hệ thống Nộp bài và Phản biện Kín Hội nghị Khoa học (Đề tài 19)

![CI](https://github.com/khoa-sky/confhub/actions/workflows/ci.yml/badge.svg)
![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![React 19](https://img.shields.io/badge/React-19-61DAFB?logo=react)
![PostgreSQL 16](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql)
![Redis 7](https://img.shields.io/badge/Redis-7-DC382D?logo=redis)

> **Đồ án tích hợp 3 học phần — Khoa Công nghệ và Kỹ thuật, Trường Đại học Đồng Tháp:**
> - **`IN4211`** — Phát triển phần mềm hướng đối tượng
> - **`IN4533`** — Lập trình Back End
> - **`IN4529`** — Lập trình Front End
>
> **Đề tài 19 (`ConfHub`):** *"Xây dựng hệ thống cho tác giả nộp bài và ban chương trình phân công phản biện kín. Mỗi bài cần 2 phản biện, phản biện không chấm bài cùng đơn vị; liên kết mời phản biện chỉ dùng một lần."*  
> **Nhóm thực hiện (4 thành viên cùng tham gia cả 3 học phần):** **Đinh Lê Anh Khoa** *(Team Lead)* · **Nguyễn Hoàng Thái Kiệt** · **Nguyễn Trung Kiên** · **Lăng Quang Thái**

---

## 📌 1. Kiến trúc Tổng thể & Công nghệ (5 Containers)

- **Backend (`.NET 10` — Clean Architecture 4 lớp, 5 Projects):**
  - `ConfHub.Domain`: Thực thể nghiệp vụ (`Conference`, `Paper`, `ReviewAssignment`, `Review`, `RefreshTokenRecord`), Enums, Domain Exceptions & Repository Interfaces (thuần C#, không phụ thuộc thư viện ngoài).
  - `ConfHub.Application`: Services, DTOs, Validation & **4 Design Patterns** (`Factory`, `Decorator`, `Strategy`, `Observer`).
  - `ConfHub.Infrastructure`: **EF Core 10 + PostgreSQL 16** (Fluent API, Migrations, Idempotent Seeding), **Dapper** (báo cáo thống kê SQL thuần), **Redis 7** (Cache-aside + TTL + Invalidation cho 2 API), **Argon2id**, **JWT + Refresh Token Rotation**, **HMAC-SHA256 One-time Invitation Token**.
  - `ConfHub.API`: RESTful Controllers (24 endpoints), chuẩn lỗi **RFC 9457 `ProblemDetails`**, Serilog, Rate Limiting, Forwarded Headers, CORS & Swagger UI.
  - `ConfHub.Tests`: Unit Tests (**xUnit + Moq**) & Integration Tests (**`WebApplicationFactory<Program>`**).
- **Frontend (`frontend/`):** **React 19 + TypeScript + Vite + Tailwind CSS v4 + React Router + Axios + TanStack Query v5 + React Hook Form + Zod + Zustand**, kiểm thử bằng **Vitest + MSW** và **Playwright E2E**.
- **Hạ tầng (`infra/` & `docker-compose.yml`):** **Nginx Reverse Proxy** đứng trước `frontend` và `api`, kết nối `postgres` và `redis` (5 containers có `healthcheck`), kèm bộ kiểm thử tự động **Postman/Newman** & **GitHub Actions CI**.

---

## 🐳 2. Khởi chạy Nhanh Toàn Hệ thống

```bash
# 1. Tạo file cấu hình môi trường từ mẫu
cp .env.example .env

# 2. Khởi chạy đủ 5 containers (nginx, frontend, api, postgres, redis)
docker compose up -d --build

# 3. Kiểm tra trạng thái healthy
docker compose ps
```

- **Giao diện Web (UI):** [http://localhost:8080](http://localhost:8080)
- **Swagger UI (API):** [http://localhost:8080/swagger](http://localhost:8080/swagger)
- **Healthcheck:** [http://localhost:8080/healthz](http://localhost:8080/healthz)

---

## 🔑 3. Tài khoản Mẫu (Seeded Accounts)

Mật khẩu chung cho tất cả tài khoản mẫu: **`Password123`**

| Vai trò (`Role`) | Email đăng nhập | Họ tên hiển thị | Đơn vị công tác (`Affiliation`) | Ghi chú kịch bản Demo ĐT19 |
| :--- | :--- | :--- | :--- | :--- |
| **Ban chương trình (`Chair`)** | `chair@confhub.local` | PGS.TS. Nguyễn Tuấn Kiệt | `Dong Thap University` | Toàn quyền tạo hội nghị, phân công phản biện & xuất báo cáo. |
| **Tác giả (`Author`)** | `author@dthu.edu.vn` | Đinh Lê Anh Khoa | `Dong Thap University` | Tác giả nộp bài báo thuộc **ĐH Đồng Tháp**. |
| **Phản biện 1 (`Reviewer`)** | `reviewer1@ctu.edu.vn` | TS. Lê Hoàng Nam | `Can Tho University` | Khác đơn vị với tác giả → **Phân công hợp lệ (#1)**. |
| **Phản biện 2 (`Reviewer`)** | `reviewer2@hcmut.edu.vn` | TS. Phạm Quốc Bảo | `HCMUT - VNU` | Khác đơn vị với tác giả → **Phân công hợp lệ (#2)**. |
| **Phản biện 3 (`Reviewer`)** | `reviewer.dthu@dthu.edu.vn` | ThS. Võ Văn Hùng | `Dong Thap University` | **Trùng đơn vị** với tác giả → Demo lỗi **`400 Bad Request` (COI)**. |

---

## 🧪 4. Kiểm thử & Đo Độ Bao Phủ (Code Coverage)

```bash
# Backend: Unit + Integration Tests & Code Coverage (mục tiêu >= 55%)
dotnet test ConfHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

# Frontend: Lint + Typecheck + Vitest + Playwright E2E
cd frontend
npm run lint && npm run typecheck && npm run test
npx playwright test
```

---

## 📚 5. Bộ Tài liệu Dự án & Bảng Theo dõi Tiến độ (`docs/`)

Bộ tài liệu đã được chuẩn hóa gọn gàng tại thư mục **`docs/`**:

1. 🌟 **[docs/srs/index.html](docs/srs/index.html)** — **Trang Web Đặc tả SRS v2.0 & Bảng Điều khiển Tiến độ Trực tiếp** *(mở trực tiếp bằng trình duyệt; dữ liệu tiến độ nằm tại `docs/srs/sections/00-tien-do.js`)*.
2. 📋 **[docs/HUONG_DAN_VA_PHAN_CONG.md](docs/HUONG_DAN_VA_PHAN_CONG.md)** — Ma trận phân công **4 thành viên xuyên suốt 3 môn**, quy trình Git `0% Conflict` và hướng dẫn cập nhật tiến độ lên `index.html`.
3. 📡 **[docs/API_CONTRACT.md](docs/API_CONTRACT.md)** — Hợp đồng 24 REST API Endpoints & chuẩn phản hồi lỗi RFC 9457 `ProblemDetails`.
4. 🧪 **[docs/KIEM_THU_VA_MINH_CHUNG.md](docs/KIEM_THU_VA_MINH_CHUNG.md)** — Checklist kiểm thử chốt DoD, danh mục 12 ảnh minh chứng (`docs/minh-chung/`), kịch bản Demo 5–10 phút & câu hỏi ôn vấn đáp 3 môn.
