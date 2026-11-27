# 🎓 ConfHub — Hệ thống Nộp bài và Phản biện Kín Hội nghị Khoa học (Đề tài 19)

![CI](https://github.com/OWNER/confhub/actions/workflows/ci.yml/badge.svg)
![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![PostgreSQL 16](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql)
![Clean Architecture](https://img.shields.io/badge/Architecture-Clean%204--Layer-success)

> **Học phần:** Phát triển phần mềm hướng đối tượng (`IN4211`) — Khoa Công nghệ và Kỹ thuật, Trường Đại học Đồng Tháp  
> **Giảng viên hướng dẫn:** ThS. Nguyễn Tuấn Kiệt  
> **Đề tài:** **ĐT19 — `ConfHub` – Nộp bài và phản biện hội nghị**  
> *"Xây dựng hệ thống cho tác giả nộp bài và ban chương trình phân công phản biện kín. Mỗi bài cần 2 phản biện, phản biện không chấm bài cùng đơn vị; liên kết mời phản biện chỉ dùng một lần."*

---

## 📌 1. Kiến trúc & Công nghệ Sử dụng (Tech Stack)

Hệ thống được xây dựng theo **Clean Architecture 4 lớp (5 Projects)** trên nền tảng **.NET 10**:

- **`ConfHub.Domain`**: Thực thể nghiệp vụ (`Conference`, `Paper`, `ReviewAssignment`, `Review`, `RefreshTokenRecord`), Enums, Domain Exceptions và Repository Contracts. Hoàn toàn độc lập, không phụ thuộc thư viện ngoài.
- **`ConfHub.Application`**: Use Cases / Services, DTOs (`record`), Custom Validation (`[FutureDate]`), và **4 Design Patterns** (`Factory`, `Decorator`, `Strategy`, `Observer`).
- **`ConfHub.Infrastructure`**:
  - **EF Core 10 + PostgreSQL 16** (cấu hình 100% bằng **Fluent API**, Migrations & Idempotent Seeding).
  - **Dapper Micro-ORM** cho truy vấn báo cáo thống kê SQL thuần (`LEFT JOIN`, `GROUP BY`, tham số hóa chống SQL Injection).
  - **ASP.NET Core Identity + Argon2id** (Memory 64MB, Iterations 4, Parallelism 2, Salt 16-byte) + **JWT Access Token** & **Refresh Token Rotation**.
  - **HMAC-SHA256 One-time Invitation Token** cho liên kết mời phản biện chỉ dùng một lần.
- **`ConfHub.API`**: Controller-based REST API, xử lý lỗi toàn cục theo chuẩn **RFC 9457 (`ProblemDetails`)**, **Serilog** Structured Logging, Rate Limiting, CORS, Swagger UI.
- **`ConfHub.Tests`**: Kiểm thử đơn vị (**xUnit + Moq**) và kiểm thử tích hợp (**`WebApplicationFactory<Program>`**).

---

## 🐳 2. Hướng dẫn Chạy Hệ thống bằng Docker Compose

```bash
# 1. Tạo file biến môi trường .env từ file mẫu
cp .env.example .env

# 2. Khởi chạy PostgreSQL 16 và ConfHub.API bằng Docker Compose
docker compose up -d --build

# 3. Kiểm tra trạng thái container (cả api và postgres đều healthy)
docker compose ps
```

- **Đường dẫn Swagger UI:** [http://localhost:8080/swagger](http://localhost:8080/swagger)
- **Đường dẫn Healthcheck:** [http://localhost:8080/healthz](http://localhost:8080/healthz)

*(Nếu chạy trực tiếp bằng lệnh `dotnet run --project ConfHub.API` khi chưa bật PostgreSQL, hệ thống tự động dùng InMemory Database để tiện phát triển và kiểm thử nhanh).*

---

## 🔑 3. Tài khoản Mẫu cho Từng Vai trò (Seeded Accounts)

Mật khẩu chung cho tất cả tài khoản mẫu (khi hoàn thiện `DbSeeder.cs`): **`Password123`**

| Vai trò (`Role`) | Email đăng nhập | Họ tên hiển thị | Đơn vị công tác (`Affiliation`) | Ghi chú kịch bản Demo ĐT19 |
| :--- | :--- | :--- | :--- | :--- |
| **Ban chương trình (`Chair`)** | `chair@confhub.local` | PGS.TS. Nguyễn Tuấn Kiệt | `Dong Thap University` | Có claim `permission = review.assign`, toàn quyền phân công phản biện & xem báo cáo. |
| **Tác giả (`Author`)** | `author@dthu.edu.vn` | Đinh Lê Anh Khoa | `Dong Thap University` | Tác giả nộp bài báo thuộc **ĐH Đồng Tháp**. |
| **Phản biện 1 (`Reviewer`)** | `reviewer1@ctu.edu.vn` | TS. Lê Hoàng Nam | `Can Tho University` | Khác đơn vị với tác giả -> **Phân công hợp lệ (Phản biện #1)**. |
| **Phản biện 2 (`Reviewer`)** | `reviewer2@hcmut.edu.vn` | TS. Phạm Quốc Bảo | `HCMUT - VNU` | Khác đơn vị với tác giả -> **Phân công hợp lệ (Phản biện #2)**. |
| **Phản biện 3 (`Reviewer`)** | `reviewer.dthu@dthu.edu.vn` | ThS. Võ Văn Hùng | `Dong Thap University` | **Trùng đơn vị** với tác giả -> Dùng để demo lỗi **`400 Bad Request` (Xung đột lợi ích)**. |

---

## 🧪 4. Cách Chạy Kiểm thử & Đo Độ Bao Phủ (Code Coverage)

```bash
# Chạy toàn bộ Unit Test và Integration Test
dotnet test ConfHub.sln

# Chạy kiểm thử kèm xuất báo cáo độ bao phủ (XPlat Code Coverage)
dotnet test ConfHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

# Xuất báo cáo HTML bằng ReportGenerator
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html
```

---

## 👥 5. Bảng Phân công Nhiệm vụ Thành viên & Tài liệu Quản trị (`docs/`)

Toàn bộ tài liệu thiết kế, sơ đồ lớp Mermaid, quy tắc phân quyền sở hữu file (`0% Conflict`) và quy trình Git Fork nằm trong thư mục **`docs/`** (hiển thị ngay tại thư mục **`0-Docs`** trên đỉnh Visual Studio Solution Explorer):

1. [docs/01_TONG_QUAN_DU_AN.md](docs/01_TONG_QUAN_DU_AN.md) — Yêu cầu nghiệp vụ ĐT19, User Stories, Sơ đồ lớp Domain & Sequence Diagram.
2. [docs/02_CAC_GIAI_DOAN_DU_AN.md](docs/02_CAC_GIAI_DOAN_DU_AN.md) — Lộ trình 6 giai đoạn và kịch bản quay video demo ScreenPal.
3. [docs/03_PHAN_CONG_VA_QUY_TAC_GIT.md](docs/03_PHAN_CONG_VA_QUY_TAC_GIT.md) — Bảng phân công 5 thành viên (chuẩn Bảng 2 của giảng viên) & Quy tắc nhánh dọc Git Fork.
4. [docs/04_HIEN_TRANG_DU_AN.md](docs/04_HIEN_TRANG_DU_AN.md) — Bản đồ 21 API Endpoints và Checklist `// TODO` từng file cho 5 thành viên.
