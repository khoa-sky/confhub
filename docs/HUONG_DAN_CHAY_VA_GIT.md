# 🚀 HƯỚNG DẪN CHẠY DỰ ÁN & QUY TRÌNH GIT CHO 11 THÀNH VIÊN (`ConfHub`)

> **Dành cho:** Nhóm OOP (`IN4211` — 4 người) · Nhóm BE (`IN4533` — 3 người) · Nhóm FE (`IN4529` — 4 người).  
> **Mục tiêu:** Thành viên mới kéo repo về có thể chạy được trong 5 phút và làm việc **0% xung đột Git**.

---

## 1. Chạy dự án trên máy cá nhân (5 phút)

### A. Chạy Backend (`.NET 10`)
```bash
# Kiểm tra build và test
dotnet build ConfHub.sln
dotnet test ConfHub.sln

# Chạy API local (không cần PostgreSQL, tự dùng InMemory DB)
dotnet run --project ConfHub.API
```
- Mở Swagger: xem URL hiển thị trên terminal (thường là `http://localhost:5000/swagger`).

### B. Chạy Frontend (`React 19 + Vite 8`)
```bash
cd frontend
npm install
npm run dev
```
- Mở trình duyệt tại `http://localhost:5173` (Vite tự proxy `/api` sang Backend).

### C. Chạy Full-Stack bằng Docker Compose (5 containers)
```bash
cp .env.example .env
docker compose up -d --build
docker compose ps
```
- Giao diện người dùng: `http://localhost:8080`
- Swagger API: `http://localhost:8080/swagger`
- Healthcheck: `http://localhost:8080/healthz`

---

## 2. Danh sách 11 Nhánh Làm Việc (`git switch`)

Mỗi thành viên **chỉ code trên đúng nhánh của mình** và **chỉ sửa file thuộc quyền sở hữu** (xem chi tiết tại [PHUONG_AN_VUA_PHAI_DAY_DU.md](PHUONG_AN_VUA_PHAI_DAY_DU.md)):

| Nhóm | Vai trò | Lệnh chuyển nhánh |
| :--- | :--- | :--- |
| **OOP (`IN4211`)** | OOP-1 (Lead) | `git switch feature/oop1-domain-core` |
| **OOP (`IN4211`)** | OOP-2 | `git switch feature/oop2-auth-paper` |
| **OOP (`IN4211`)** | OOP-3 | `git switch feature/oop3-blind-assignment` |
| **OOP (`IN4211`)** | OOP-4 | `git switch feature/oop4-review-patterns` |
| **BE (`IN4533`)** | BE-1 | `git switch feature/be1-security-crypto` |
| **BE (`IN4533`)** | BE-2 | `git switch feature/be2-db-dapper-redis` |
| **BE (`IN4533`)** | BE-3 | `git switch feature/be3-infra-nginx-devops` |
| **FE (`IN4529`)** | FE-1 (Lead) | `git switch feature/fe1-core-auth` |
| **FE (`IN4529`)** | FE-2 | `git switch feature/fe2-conferences-papers` |
| **FE (`IN4529`)** | FE-3 | `git switch feature/fe3-chair-assignments` |
| **FE (`IN4529`)** | FE-4 | `git switch feature/fe4-blind-review-reports` |

---

## 3. Quy trình làm việc hằng ngày (5 bước chuẩn)

```bash
# 1. Cập nhật code mới nhất từ nhánh chính trước khi code
git fetch origin
git switch feature/<nhanh-cua-ban>
git merge origin/main

# 2. Code đúng các khối // TODO thuộc quyền sở hữu của mình
# 3. Chạy kiểm tra xanh 100% trước khi commit
dotnet test ConfHub.sln                 # Nếu là OOP / BE
# hoặc: cd frontend && npm run lint && npm run typecheck && npm run test

# 4. Commit theo chuẩn Conventional Commits (tiếng Anh)
git add <chi-cac-file-ban-sua>
git commit -m "feat(assignment): enforce COI and max 2 reviewers rules"

# 5. Đẩy lên GitHub và mở Pull Request về main
git push -u origin feature/<nhanh-cua-ban>
```

### Quy tắc tránh xung đột Git ở 2 file dùng chung
- `ConfHub.Infrastructure/Repositories/EfRepositories.cs` *(OOP-2 sửa `LoggingPaperRepository`, BE-2 sửa các `Ef*Repository`)* → chỉ sửa đúng class của mình, không format lại toàn file.
- `ConfHub.Application/Patterns/DesignPatterns.cs` *(OOP-3 sửa Factory, OOP-4 sửa Observer & Strategy)* → chỉ sửa đúng vùng `// TODO` của mình.
- **Tuyệt đối không commit** file `.env`, mật khẩu thật, JWT/HMAC key thật, `node_modules/`, `bin/`, `obj/`.

---

## 4. Mẫu mô tả Pull Request bắt buộc

```markdown
## What
- Mô tả ngắn gọn những gì đã làm (liên kết mã FR/BR trong SRS).

## Why
- Lý do thay đổi / giải quyết yêu cầu nào.

## How to test
- Lệnh đã chạy (`dotnet test` / `npm test`) và kết quả (Passed).
```
*(Team Lead luôn merge bằng **`--no-ff` / Create a merge commit** để giữ rõ đồ thị nhánh trên Git Fork).*
