# 🤖 BẢNG PHÂN CÔNG & PROMPT TỰ ĐỘNG CHO 11 OPENCODE AGENTS (`CONFHUB` — ĐỀ TÀI 19)

> **Cách dùng nhanh nhất cho bạn:**  
> Ở mỗi cửa sổ OpenCode, bạn chỉ cần gõ đúng **1 câu ngắn gọn** tương ứng với nhánh muốn làm, ví dụ:  
> 👉 `Đọc file docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn nhiệm vụ của nhánh feature/oop1-domain-core`  
> *(Mỗi nhánh dưới đây đã được đóng khung file sở hữu `0% Conflict`, quy tắc nghiệp vụ, lệnh kiểm thử và lệnh commit).*

---

## 🚦 QUY TẮC CHUNG BẮT BUỘC CHO MỌI OPENCODE AGENT

Trước khi viết bất kỳ dòng code nào, Agent **BẮT BUỘC** tuân thủ 5 nguyên tắc sau:
1. **Đọc tài liệu gốc:** Đọc [AGENTS.md](../AGENTS.md), [.agents/skills/clean-arch-dotnet10-confhub/SKILL.md](../.agents/skills/clean-arch-dotnet10-confhub/SKILL.md) và [docs/API_CONTRACT.md](API_CONTRACT.md).
2. **Đứng đúng nhánh Git:** Chạy `git switch <ten-nhanh-duoc-giao>` và `git merge main` trước khi sửa code.
3. **Kỷ luật `0% Conflict` (Strict File Ownership):**
   - **CHỈ ĐƯỢC SỬA** các file nằm trong mục **"Phạm vi file được phép sửa"** của nhánh đó.
   - **CẤM** sửa `ConfHub.sln`, `.csproj`, `Program.cs`, `DependencyInjection.cs` (trừ khi nhiệm vụ của nhánh ghi rõ).
   - Với 2 file dùng chung (`ConfHub.Infrastructure/Repositories/EfRepositories.cs` và `ConfHub.Application/Patterns/DesignPatterns.cs`), **chỉ sửa đúng class/vùng `// TODO` của vai trò mình**, tuyệt đối không format lại toàn bộ file.
4. **Chuẩn mã nguồn:** 100% tên biến, hàm, class, thông báo lỗi API và tên hàm test viết bằng **tiếng Anh**; mọi lỗi trả về chuẩn **RFC 9457 `ProblemDetails`**.
5. **Tự kiểm thử & Commit:** Phải chạy lệnh test của nhánh cho đến khi **Pass 100%**, chỉ `git add` đúng các file thuộc quyền sở hữu và commit theo chuẩn **Conventional Commits tiếng Anh**.

---

## 🗺️ THỨ TỰ CHẠY 3 ĐỢT (WAVES) ĐỂ KHÔNG AI CHỜ AI

- **Đợt 1 (Nền tảng Core, Crypto & Database — Làm trước tiên):**
  1. `feature/oop1-domain-core` (`OOP-1`)
  2. `feature/be1-security-crypto` (`BE-1`)
  3. `feature/be2-db-dapper-redis` (`BE-2`)
  *(Sau khi xong Đợt 1, merge cả 3 nhánh vào `main` bằng `git switch main && git merge --no-ff <branch>` để Đợt 2 kế thừa toàn bộ Domain, Crypto và EF Repositories).*
- **Đợt 2 (Application Services, 4 Design Patterns & DevOps):**
  4. `feature/oop2-auth-paper` (`OOP-2`)
  5. `feature/oop3-blind-assignment` (`OOP-3`)
  6. `feature/oop4-review-patterns` (`OOP-4`)
  7. `feature/be3-infra-nginx-devops` (`BE-3`)
- **Đợt 3 (Frontend React 19 + Vite 8):**
  8. `feature/fe1-core-auth` (`FE-1` — làm trước để dựng khung `app/` & `shared/`, sau đó merge vào `main`)
  9. `feature/fe2-conferences-papers` (`FE-2`)
  10. `feature/fe3-chair-assignments` (`FE-3`)
  11. `feature/fe4-blind-review-reports` (`FE-4`)

---

## 📋 CHI TIẾT NHIỆM VỤ TỪNG NHÁNH CHO OPENCODE AGENT

---

### 1️⃣ Nhánh `feature/oop1-domain-core` — Vai trò: `OOP-1` (Team Lead)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 1 (nhánh feature/oop1-domain-core).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/oop1-domain-core
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `ConfHub.Domain/**`
  2. `ConfHub.Infrastructure/Data/DbSeeder.cs`
  3. `ConfHub.API/Middleware/GlobalExceptionHandler.cs`
  4. `ConfHub.Tests/UnitTests/ApiHealthAndArchitectureTests.cs`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - Hoàn thiện toàn bộ `// TODO` trong tầng `ConfHub.Domain`:
    - `Conference`: kiểm tra hạn nộp bài `IsSubmissionOpen(currentUtc)`.
    - `Paper`:
      - `UpdateManuscript(...)`: chỉ cho sửa khi bài còn ở trạng thái `Submitted`, nếu đã `UnderReview`/`Accepted`/`Rejected` thì ném `BusinessRuleException` (`400`).
      - `EnsureCanAssignReviewer(reviewerId, reviewerAffiliation, currentActiveCount)`:
        1. Nếu `reviewerId == AuthorId` hoặc `reviewerAffiliation` trùng `AuthorAffiliation` (so sánh `Trim()` + `OrdinalIgnoreCase`) $\rightarrow$ ném `BusinessRuleException` (`400 Bad Request` — Conflict of Interest).
        2. Nếu `currentActiveCount >= 2` $\rightarrow$ ném `ConflictException` (`409 Conflict` — Maximum 2 active reviewers).
      - `FinalizeDecisionFromReviews(scores)`: khi đủ $\ge 2$ điểm chấm, tính điểm trung bình: $\ge 3.0 \rightarrow$ `PaperStatus.Accepted`, $< 3.0 \rightarrow$ `PaperStatus.Rejected`.
    - `ReviewAssignment.ConsumeOneTimeInvitation(accept, currentUtc)`:
      - Nếu `IsInvitationUsed == true` $\rightarrow$ ném `ConflictException` (`409 Conflict`).
      - Nếu `currentUtc > InvitationExpiresAtUtc` $\rightarrow$ ném `BusinessRuleException` (`400 Bad Request`).
      - Đánh dấu `IsInvitationUsed = true`, `InvitationUsedAtUtc = currentUtc`, và chuyển `Status` sang `Accepted` hoặc `Declined`.
    - `Review.Create(...)`: kiểm tra `score` phải từ `1` đến `5` (nếu ngoài khoảng $\rightarrow$ ném `BusinessRuleException` `400`), tự suy ra `Recommendation` từ `score`.
  - Hoàn thiện `DbSeeder.cs` (idempotent): tạo 3 roles (`Chair`, `Author`, `Reviewer`), 5 tài khoản mẫu với mật khẩu `Password123` (đúng email và `Affiliation` trong [README.md](../README.md)), 2 hội nghị và 2 bài báo mẫu.
  - Rà soát `GlobalExceptionHandler.cs` trả đúng `ProblemDetails` (RFC 9457) kèm `traceId`.
  - Hoàn thiện các bài test trong `ApiHealthAndArchitectureTests.cs`.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  dotnet test ConfHub.sln --filter "FullyQualifiedName~ApiHealthAndArchitectureTests"
  git add ConfHub.Domain ConfHub.Infrastructure/Data/DbSeeder.cs ConfHub.API/Middleware/GlobalExceptionHandler.cs ConfHub.Tests/UnitTests/ApiHealthAndArchitectureTests.cs
  git commit -m "feat(domain): implement ĐT19 domain invariants, DbSeeder and architecture tests"
  ```

---

### 2️⃣ Nhánh `feature/be1-security-crypto` — Vai trò: `BE-1` (Security & Crypto)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 2 (nhánh feature/be1-security-crypto).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/be1-security-crypto
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `ConfHub.Infrastructure/Security/Argon2PasswordHasher.cs`
  2. `ConfHub.Infrastructure/Security/JwtAndInvitationServices.cs`
  3. `ConfHub.API/Controllers/UsersController.cs`
  4. `ConfHub.Tests/UnitTests/AuthAndArgon2Tests.cs` *(chỉ phần test Argon2id & HMAC Token)*
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - `Argon2PasswordHasher.cs`: Băm mật khẩu chuẩn **Argon2id** (`MemorySize = 65536` (64MB), `Iterations = 4`, `DegreeOfParallelism = 2`, Salt ngẫu nhiên 16-byte), kiểm tra mật khẩu bằng `CryptographicOperations.FixedTimeEquals`.
  - `JwtAndInvitationServices.cs`:
    - Hoàn thiện `JwtTokenService` (sinh JWT Access Token có `sub`, `email`, `role`, `affiliation`, `permission` claims và Refresh Token ngẫu nhiên + SHA-256 hash).
    - Hoàn thiện `HmacInvitationTokenService`:
      - Token format: `base64url(jsonPayload).base64url(hmacSha256Signature)`.
      - Khi `ValidateToken(rawToken)`: **BẮT BUỘC kiểm tra chữ ký HMAC-SHA256 trước** bằng `CryptographicOperations.FixedTimeEquals`. Nếu sai chữ ký $\rightarrow$ trả về kết quả không hợp lệ / ném `BusinessRuleException` (`400`). Sau khi chữ ký đúng mới kiểm tra hạn dùng `ExpiresAtUnixSeconds`.
    - Hoàn thiện `IdentityUserAccountService`.
  - `UsersController.cs`: Hoàn thiện endpoint `GET /api/users?role=Reviewer` (`[Authorize(Policy = "ChairOnly")]`) trả về danh sách `UserSummaryDto[]` theo đúng [API_CONTRACT.md](API_CONTRACT.md).
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  dotnet test ConfHub.sln --filter "FullyQualifiedName~AuthAndArgon2Tests"
  git add ConfHub.Infrastructure/Security ConfHub.API/Controllers/UsersController.cs ConfHub.Tests/UnitTests/AuthAndArgon2Tests.cs
  git commit -m "feat(security): implement Argon2id hasher, JWT, HMAC one-time token and UsersController"
  ```

---

### 3️⃣ Nhánh `feature/be2-db-dapper-redis` — Vai trò: `BE-2` (EF Core, Dapper & Redis Cache)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 3 (nhánh feature/be2-db-dapper-redis).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/be2-db-dapper-redis
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `ConfHub.Infrastructure/Data/ConfHubDbContext.cs`
  2. `ConfHub.Infrastructure/Repositories/EfRepositories.cs` *(CHỈ SỬA các class `Ef*Repository`, **KHÔNG** đụng vào class `LoggingPaperRepository` của `OOP-2`)*
  3. `ConfHub.Infrastructure/Queries/DapperPaperReportQuery.cs`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - `ConfHubDbContext.cs`: Hoàn thiện cấu hình Fluent API và các Unique Index còn `// TODO`.
  - `EfRepositories.cs`: Hoàn thiện các phương thức CRUD/truy vấn trong `EfConferenceRepository`, `EfPaperRepository`, `EfReviewAssignmentRepository`, `EfReviewRepository`, `EfRefreshTokenRepository` (tuyệt đối giữ nguyên khối `LoggingPaperRepository`).
  - `DapperPaperReportQuery.cs`: Hoàn thiện truy vấn thống kê báo cáo bài báo bằng **Dapper SQL thuần** (`LEFT JOIN`, `GROUP BY`, `HAVING`, tham số hóa `@MinCompletedReviews` chống SQL Injection). Nếu `DbContext` đang chạy InMemory trong lúc test tích hợp không hỗ trợ raw SQL kết nối Npgsql, hỗ trợ fallback LINQ an toàn hoặc kết nối DbConnection chuẩn để cả PostgreSQL thật và Test đều chạy mượt.
  - Hoàn thiện phần `// TODO` Cache-aside (`IDistributedCache`) với TTL và Invalidation nếu có trong phạm vi `BE-2`.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  dotnet build ConfHub.sln
  dotnet test ConfHub.sln
  git add ConfHub.Infrastructure/Data/ConfHubDbContext.cs ConfHub.Infrastructure/Repositories/EfRepositories.cs ConfHub.Infrastructure/Queries/DapperPaperReportQuery.cs
  git commit -m "feat(data): implement EF Core repositories and Dapper paper report query"
  ```

---

### 4️⃣ Nhánh `feature/oop2-auth-paper` — Vai trò: `OOP-2` (Auth, Paper & Decorator Pattern)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 4 (nhánh feature/oop2-auth-paper).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/oop2-auth-paper
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `ConfHub.Application/Services/AuthService.cs`
  2. `ConfHub.Application/Services/PaperService.cs`
  3. `ConfHub.Infrastructure/Repositories/EfRepositories.cs` *(CHỈ SỬA class `LoggingPaperRepository` — Design Pattern #1: Decorator)*
  4. `ConfHub.API/Controllers/AuthController.cs`
  5. `ConfHub.API/Controllers/PapersController.cs`
  6. `ConfHub.Tests/UnitTests/PaperSubmissionTests.cs`
  7. `ConfHub.Tests/UnitTests/AuthAndArgon2Tests.cs` *(phần test `AuthService`)*
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - `AuthService.cs`: Hoàn thiện `RegisterAsync`, `LoginAsync`, `RefreshTokenAsync` (Refresh Token Rotation: nếu phát hiện token đã bị revoke mà đem dùng lại $\rightarrow$ gọi `RevokeAllUserTokensAsync` thu hồi toàn bộ phiên và ném `UnauthorizedAccessException` `401`), `GetCurrentUserAsync`, `LogoutAsync`.
  - `PaperService.cs`:
    - Tạo & lấy danh sách hội nghị (`ConferenceDto`).
    - Nộp bài báo mới (`SubmitPaperAsync`): kiểm tra hội nghị tồn tại (`404`) và còn hạn nộp bài (`IsSubmissionOpen` $\rightarrow$ nếu quá hạn ném `BusinessRuleException` `400`).
    - Xem chi tiết, cập nhật, xóa bài báo: kiểm tra **chống IDOR** (nếu người gọi không phải `Chair` và `paper.AuthorId != requesterId` $\rightarrow$ ném `ForbiddenAccessException` `403`).
    - Xem bài ẩn danh `GetBlindPaperViewAsync`: trả về `BlindPaperDto` **ẩn tuyệt đối** `AuthorId`, `AuthorName`, `AuthorEmail`, `AuthorAffiliation`.
  - `LoggingPaperRepository` (trong `EfRepositories.cs`): Bọc ngoài `IPaperRepository` (`inner`), ghi log Structured Logging (`ILogger`) trước và sau mỗi thao tác dữ liệu rồi ủy quyền cho `inner`.
  - Hoàn thiện `AuthController.cs` (kể cả `GET /api/auth/me` và `POST /api/auth/logout`), `PapersController.cs` và toàn bộ unit tests trong `PaperSubmissionTests.cs` & `AuthAndArgon2Tests.cs`.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  dotnet test ConfHub.sln --filter "FullyQualifiedName~PaperSubmissionTests|FullyQualifiedName~AuthAndArgon2Tests"
  git add ConfHub.Application/Services/AuthService.cs ConfHub.Application/Services/PaperService.cs ConfHub.Infrastructure/Repositories/EfRepositories.cs ConfHub.API/Controllers/AuthController.cs ConfHub.API/Controllers/PapersController.cs ConfHub.Tests/UnitTests/PaperSubmissionTests.cs ConfHub.Tests/UnitTests/AuthAndArgon2Tests.cs
  git commit -m "feat(paper): implement AuthService, PaperService with IDOR protection and Decorator pattern"
  ```

---

### 5️⃣ Nhánh `feature/oop3-blind-assignment` — Vai trò: `OOP-3` (Blind Assignment & Factory Pattern)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 5 (nhánh feature/oop3-blind-assignment).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/oop3-blind-assignment
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `ConfHub.Application/Services/ReviewAssignmentService.cs`
  2. `ConfHub.Application/Patterns/DesignPatterns.cs` *(CHỈ SỬA phần `NotificationServiceFactory` — Design Pattern #2: Factory; **KHÔNG** đụng vào phần Observer & Strategy của `OOP-4`)*
  3. `ConfHub.API/Controllers/InvitationsController.cs`
  4. `ConfHub.Tests/UnitTests/ReviewAssignmentAndTokenTests.cs`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - `NotificationServiceFactory` (trong `DesignPatterns.cs`): Trả về đúng `INotificationService` tương ứng với `NotificationChannel` (`Email`, `Console`, `Slack`).
  - `ReviewAssignmentService.cs`:
    - `AssignReviewerAsync`:
      1. Kiểm tra bài báo (`NotFoundException` `404`) và thông tin Reviewer (`NotFoundException` `404`).
      2. Kiểm tra trùng phân công (`ExistsAsync(paperId, reviewerId)` $\rightarrow$ `ConflictException` `409`).
      3. Đếm số phản biện hoạt động (`CountActiveAssignmentsForPaperAsync`) và gọi `paper.EnsureCanAssignReviewer(reviewer.Id, reviewer.Affiliation, activeCount)` để thực thi luật **COI cùng `Affiliation` (`400`)** và **tối đa 2 phản biện (`409`)**.
      4. Sinh token mời 1 lần qua `IInvitationTokenService.GenerateToken`, lưu `ReviewAssignment`, chuyển bài báo sang `UnderReview`, gửi thông báo qua `INotificationServiceFactory` và trả về `ReviewAssignmentDto` có `OneTimeInvitationToken` & `OneTimeInvitationUrl`.
    - `RespondToInvitationAsync`:
      1. Gọi `IInvitationTokenService.ValidateToken(cmd.InvitationToken)`. Nếu không hợp lệ $\rightarrow$ ném `BusinessRuleException` (`400`).
      2. Tìm `ReviewAssignment` theo `TokenHash` (không thấy $\rightarrow$ `NotFoundException` `404`).
      3. Gọi `assignment.ConsumeOneTimeInvitation(cmd.Accept, DateTime.UtcNow)` (nếu đã dùng lần 2 sẽ ném `ConflictException` `409`), lưu DB và trả về `ReviewAssignmentDto`.
  - Hoàn thiện `InvitationsController.cs` và 5 bài unit test trong `ReviewAssignmentAndTokenTests.cs`.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  dotnet test ConfHub.sln --filter "FullyQualifiedName~ReviewAssignmentAndTokenTests"
  git add ConfHub.Application/Services/ReviewAssignmentService.cs ConfHub.Application/Patterns/DesignPatterns.cs ConfHub.API/Controllers/InvitationsController.cs ConfHub.Tests/UnitTests/ReviewAssignmentAndTokenTests.cs
  git commit -m "feat(invitation): implement blind reviewer assignment, HMAC one-time link and Factory pattern"
  ```

---

### 6️⃣ Nhánh `feature/oop4-review-patterns` — Vai trò: `OOP-4` (Blind Review, Observer & Strategy Patterns)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 6 (nhánh feature/oop4-review-patterns).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/oop4-review-patterns
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `ConfHub.Application/Services/ReviewService.cs`
  2. `ConfHub.Application/Patterns/DesignPatterns.cs` *(CHỈ SỬA phần **Observer** `AuditLogReviewObserver`, `AuthorDecisionEmailObserver` và **Strategy** `CsvReportExportStrategy`, `JsonReportExportStrategy`; **KHÔNG** đụng vào phần Factory của `OOP-3`)*
  3. `ConfHub.API/Controllers/ReviewsAndReportsController.cs`
  4. `ConfHub.Tests/UnitTests/BlindReviewAndReportTests.cs`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - Trong `DesignPatterns.cs`:
    - **Design Pattern #3 — Observer:** Hoàn thiện `AuditLogReviewObserver` và `AuthorDecisionEmailObserver`.
    - **Design Pattern #4 — Strategy:** Hoàn thiện `CsvReportExportStrategy` (`ContentType = "text/csv"`, xuất header + các dòng CSV chuẩn) và `JsonReportExportStrategy` (`ContentType = "application/json"`, xuất JSON camelCase).
  - Trong `ReviewService.cs`:
    - `SubmitReviewAsync`: Kiểm tra Reviewer có được phân công và đã `Accepted` bài báo này chưa (nếu chưa được giao $\rightarrow$ `ForbiddenAccessException` `403`, nếu chưa `Accepted` $\rightarrow$ `BusinessRuleException` `400`). Kiểm tra đã nộp review cho assignment này chưa (`ExistsForAssignmentAsync` $\rightarrow$ `ConflictException` `409`). Tạo `Review` (điểm `1..5`).
    - Sau khi lưu `Review`, lấy danh sách tất cả review của bài báo: nếu đã đủ **2 bài phản biện**, gọi `paper.FinalizeDecisionFromReviews(...)`, lưu trạng thái bài báo (`Accepted`/`Rejected`) và kích hoạt toàn bộ `IEnumerable<IReviewObserver>`.
    - `GetAnonymousReviewsForPaperAsync`: Kiểm tra chống IDOR (chỉ Author của bài hoặc Chair mới được xem), trả về `AnonymousReviewDto[]` ẩn danh (`ReviewerIndex = 1, 2...`, không lộ tên/email Reviewer và không lộ `ConfidentialCommentsForChair`).
    - `ExportPaperReportAsync`: Chọn đúng `IReportExportStrategy` theo `format` (`CSV` hoặc `JSON`, không phân biệt hoa thường; nếu sai định dạng $\rightarrow$ `BusinessRuleException` `400`) và xuất byte array.
  - Hoàn thiện `ReviewsAndReportsController.cs` và 4 bài unit test trong `BlindReviewAndReportTests.cs`.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  dotnet test ConfHub.sln --filter "FullyQualifiedName~BlindReviewAndReportTests"
  git add ConfHub.Application/Services/ReviewService.cs ConfHub.Application/Patterns/DesignPatterns.cs ConfHub.API/Controllers/ReviewsAndReportsController.cs ConfHub.Tests/UnitTests/BlindReviewAndReportTests.cs
  git commit -m "feat(review): implement blind peer review, Observer and Strategy export patterns"
  ```

---

### 7️⃣ Nhánh `feature/be3-infra-nginx-devops` — Vai trò: `BE-3` (Nginx, Docker Compose, Postman & CI)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 7 (nhánh feature/be3-infra-nginx-devops).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/be3-infra-nginx-devops
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `infra/nginx/default.conf`
  2. `infra/postman/confhub.collection.json`
  3. `ConfHub.API/Dockerfile`
  4. `docker-compose.yml`
  5. `.github/workflows/ci.yml`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - `infra/nginx/default.conf`: Reverse proxy lắng nghe cổng `80`, định tuyến `/` sang `http://frontend:80`, định tuyến `/api/`, `/swagger/`, `/healthz` sang `http://api:8080`, truyền đầy đủ header `Host`, `X-Real-IP`, `X-Forwarded-For`, `X-Forwarded-Proto`.
  - `docker-compose.yml`: Đảm bảo cấu hình 5 containers (`nginx`, `frontend`, `api`, `postgres`, `redis`) có `healthcheck` và `depends_on` chuẩn xác, cổng ngoài `8080:80` tại `nginx`.
  - `infra/postman/confhub.collection.json`: Hoàn thiện bộ Postman Collection kiểm thử trọn luồng ĐT19 (Healthcheck, Login, Submit Paper, Assign COI `400`, Assign 2 Reviewers `201`, Assign Reviewer thứ 3 `409`, Respond Invitation lần 1 `200`, Respond lần 2 `409`, Blind View, Submit 2 Reviews, Report & Export).
  - `.github/workflows/ci.yml`: Kiểm tra pipeline build & test Backend + Frontend xanh.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  git add infra/nginx/default.conf infra/postman/confhub.collection.json ConfHub.API/Dockerfile docker-compose.yml .github/workflows/ci.yml
  git commit -m "chore(infra): configure Nginx reverse proxy, 5-container Docker Compose, Postman and CI"
  ```

---

### 8️⃣ Nhánh `feature/fe1-core-auth` — Vai trò: `FE-1` (FE Lead — Core & Auth UI)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 8 (nhánh feature/fe1-core-auth).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/fe1-core-auth
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `frontend/src/app/**`
  2. `frontend/src/shared/**`
  3. `frontend/src/features/auth/**`
  4. `frontend/Dockerfile`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - Hoàn thiện Axios client (`baseURL: '/api'`) trong `frontend/src/shared/api/`: tự động đính kèm `Authorization: Bearer <accessToken>`, tự động gọi `POST /api/auth/refresh` khi gặp `401` và chuẩn hóa lỗi **RFC 9457 `ProblemDetails`** (`title`, `detail`, `status`, `traceId`) thành `ApiError`.
  - Hoàn thiện Zustand Auth Store, `AuthGuard` / `RoleGuard` (`Chair`, `Author`, `Reviewer`) và thanh điều hướng Responsive Navbar.
  - Hoàn thiện 2 màn hình:
    1. `/login` (Đăng nhập + nút chọn nhanh tài khoản demo Chair / Author / Reviewer để tiện demo).
    2. `/register` (Đăng ký tài khoản mới có nhập `Affiliation` và chọn `Role`).
  - Hoàn thiện 2 bài test Vitest + MSW trong `frontend/src/features/auth/` (Login thành công & xử lý lỗi `401 ProblemDetails`).
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  cd frontend
  npm run typecheck
  npm run test
  cd ..
  git add frontend/src/app frontend/src/shared frontend/src/features/auth frontend/Dockerfile
  git commit -m "feat(fe-auth): implement core Axios ProblemDetails client, auth store and login/register pages"
  ```

---

### 9️⃣ Nhánh `feature/fe2-conferences-papers` — Vai trò: `FE-2` (Conferences & Papers UI)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 9 (nhánh feature/fe2-conferences-papers).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/fe2-conferences-papers
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `frontend/src/features/conferences/**`
  2. `frontend/src/features/papers/**`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - Màn hình `/conferences`: Hiển thị danh sách hội nghị (`GET /api/papers/conferences`) + Form/Modal tạo hội nghị mới cho `Chair` (`POST /api/papers/conferences`).
  - Màn hình `/papers`:
    - Với `Author`: Form nộp bài báo mới (`POST /api/papers` dùng React Hook Form + Zod validate), sửa/xóa bản thảo khi bài còn ở trạng thái `Submitted`, và xem kết quả phản biện ẩn danh (`GET /api/papers/{id}/reviews` — chỉ hiện `Reviewer #1`, `Reviewer #2`).
    - Với `Chair`: Xem danh sách toàn bộ bài báo kèm bộ lọc (`status`, `search`, phân trang) và nút chuyển sang trang Phân công phản biện (`/papers/:id/assign`).
  - Hoàn thiện 1 bài test Vitest + MSW cho luồng Submit Paper.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  cd frontend
  npm run typecheck
  npm run test
  cd ..
  git add frontend/src/features/conferences frontend/src/features/papers
  git commit -m "feat(fe-papers): implement conferences list and paper submission pages with Zod validation"
  ```

---

### 🔟 Nhánh `feature/fe3-chair-assignments` — Vai trò: `FE-3` (Chair Assignment & One-time Invitation UI)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 10 (nhánh feature/fe3-chair-assignments).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/fe3-chair-assignments
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `frontend/src/features/invitations/**`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - Màn hình `/papers/:id/assign` (dành cho `Chair`):
    - Tải danh sách Reviewer từ `GET /api/users?role=Reviewer` hiển thị rõ `displayName`, `email` và **`affiliation`** trong dropdown.
    - Gửi phân công `POST /api/invitations/assign`:
      - Nếu thành công (`201`): hiển thị hộp chứa **One-time Invitation URL** kèm nút **Copy Link** và nút mở thử link trực tiếp.
      - Nếu lỗi `400 Bad Request` (trùng `Affiliation` — COI) hoặc `409 Conflict` (đã đủ 2 phản biện): hiển thị nổi bật hộp cảnh báo lỗi `ProblemDetails` (`detail` + `status` + `traceId`).
  - Màn hình `/invitations/respond?token=...` (Public cho Reviewer):
    - Đọc `token` từ URL query params (`useSearchParams`), cho phép bấm **Accept** hoặc **Decline** (`POST /api/invitations/respond`).
    - Nếu bấm lại lần thứ 2 gặp lỗi `409 Conflict`: hiển thị rõ thông báo **"One-time invitation link has already been used (409 Conflict)"**.
  - Hoàn thiện 2 bài test Vitest + MSW kiểm thử hiển thị lỗi `400 COI` và lỗi `409` dùng lại link mời lần 2.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  cd frontend
  npm run typecheck
  npm run test
  cd ..
  git add frontend/src/features/invitations
  git commit -m "feat(fe-invitations): build reviewer assignment UI and one-time HMAC invitation response page"
  ```

---

### 1️⃣1️⃣ Nhánh `feature/fe4-blind-review-reports` — Vai trò: `FE-4` (Blind Review, Reports & E2E)

- **Câu lệnh gọi Agent:**
  > `Đọc docs/OPENCODE_AGENT_TASKS.md và thực hiện trọn vẹn mục 11 (nhánh feature/fe4-blind-review-reports).`
- **Bước 1 (Git):**
  ```bash
  git switch feature/fe4-blind-review-reports
  git merge main
  ```
- **Bước 2 (Phạm vi file CHỈ ĐƯỢC PHÉP SỬA):**
  1. `frontend/src/features/reviews/**`
  2. `frontend/src/features/reports/**`
  3. `frontend/e2e/**`
- **Bước 3 (Yêu cầu kỹ thuật cần hoàn thiện):**
  - Màn hình `/reviewer/assignments` & `/papers/:id/blind` (dành cho `Reviewer`):
    - Liệt kê các bài báo được phân công (`GET /api/invitations/my-assignments`).
    - Xem bản thảo ẩn danh từ `GET /api/papers/{id}/blind-view` (`BlindPaperDto`) — **tuyệt đối không hiển thị bất kỳ thông tin tác giả nào** (có badge *"Double-Blind Peer Review Mode — Author Identity Hidden"*).
    - Form chấm điểm `1..5`, `commentsForAuthor` và `confidentialCommentsForChair` (`POST /api/papers/{paperId}/reviews`).
  - Màn hình `/reports` (dành cho `Chair`):
    - Hiển thị bảng thống kê tổng hợp từ Dapper (`GET /api/reports/papers?minCompletedReviews=...`).
    - Hai nút xuất báo cáo tải trực tiếp file **CSV** và **JSON** từ `GET /api/reports/papers/export?format=CSV|JSON`.
  - Hoàn thiện 1 bài test Vitest + MSW kiểm chứng màn hình Blind View không chứa tên/đơn vị tác giả + 1 kịch bản Playwright E2E trong `frontend/e2e/`.
- **Bước 4 (Kiểm thử & Commit):**
  ```bash
  cd frontend
  npm run typecheck
  npm run test
  cd ..
  git add frontend/src/features/reviews frontend/src/features/reports frontend/e2e
  git commit -m "feat(fe-reviews): build blind review workspace, Dapper reports dashboard and E2E test"
  ```
