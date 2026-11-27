# 📘 TÀI LIỆU 01: TỔNG QUAN DỰ ÁN, KIẾN TRÚC & SƠ ĐỒ LỚP (`CONFHUB` — ĐỀ TÀI 19)

> **Học phần:** Phát triển phần mềm hướng đối tượng (`IN4211`)  
> **Giảng viên hướng dẫn:** ThS. Nguyễn Tuấn Kiệt  
> **Mã & Tên đề tài:** **ĐT19 — `ConfHub` – Hệ thống nộp bài và phản biện hội nghị**  
> **Tác dụng của tài liệu này:** Dùng để cả nhóm 5 thành viên nắm vững quy tắc nghiệp vụ của ĐT19 và **copy trực tiếp các phần User Stories, Sơ đồ lớp (Class Diagram), Sơ đồ tuần tự (Sequence Diagram) vào mục (1), (2), (3), (4) của Báo cáo Word**.

---

## 1. Mô tả Bài toán & Quy tắc Nghiệp vụ Cốt lõi (Đề tài 19)

**Nội dung đề bài ĐT19:**
> *"Xây dựng hệ thống cho tác giả nộp bài và ban chương trình phân công phản biện kín. Mỗi bài cần 2 phản biện, phản biện không chấm bài cùng đơn vị; liên kết mời phản biện chỉ dùng một lần."*

### Các Vai trò (Actors) trong hệ thống
1. **Tác giả (`Author`):** Đăng ký tài khoản kèm **Đơn vị công tác (`Affiliation`)**, nộp bài báo khoa học (`Paper`) vào hội nghị đang mở, cập nhật bản thảo khi bài chưa bước vào giai đoạn phản biện, và xem kết quả phản biện ẩn danh (`AnonymousReviewDto` — chỉ thấy `Reviewer #1`, `Reviewer #2`).
2. **Ban chương trình (`Chair` / `Admin`):** Tạo hội nghị (`Conference`), phân công phản biện kín cho từng bài báo, phát hành **liên kết mời phản biện có chữ ký số HMAC-SHA256 chỉ dùng 1 lần**, theo dõi toàn bộ kết quả chấm (kèm nhận xét mật `ConfidentialCommentsForChair`), và xem/xuất báo cáo tổng hợp bằng **Dapper** + **Strategy Pattern** (`CSV`/`JSON`).
3. **Người phản biện (`Reviewer`):** Nhận liên kết mời phản biện dùng 1 lần để xác nhận **Chấp nhận (`Accept`)** hoặc **Từ chối (`Decline`)**, xem bản thảo bài báo ở chế độ **Phản biện kín (`BlindPaperDto` — ẩn hoàn toàn tên, email và đơn vị của tác giả)**, và nộp phiếu chấm điểm (`Score 1..5` + nhận xét).

### Ba Quy tắc Nghiệp vụ & Bảo mật Đặc thù (Invariants)
| STT | Quy tắc nghiệp vụ | Lớp kiểm tra | Mã lỗi HTTP trả về (`ProblemDetails`) |
| :---: | :--- | :--- | :--- |
| **1** | **Mỗi bài báo cần tối đa 2 phản biện hoạt động** (`Pending` hoặc `Accepted`). Nếu đã đủ 2 phản biện mà phân công thêm người thứ 3 thì từ chối. | `Paper.EnsureCanAssignReviewer` & `ReviewAssignmentService` | `409 Conflict` (`ConflictException`) |
| **2** | **Chống xung đột lợi ích (Conflict of Interest):** Phản biện **không được chấm bài cùng đơn vị công tác (`Affiliation`)** với tác giả (so sánh chuỗi chuẩn hóa không phân biệt hoa thường), và tác giả không được tự chấm bài mình. | `Paper.EnsureCanAssignReviewer` | `400 Bad Request` (`BusinessRuleException`) |
| **3** | **Liên kết mời phản biện chỉ dùng 1 lần (One-time HMAC Invitation Link):** Token có dạng `base64url(payload).base64url(HMAC-SHA256)`, kiểm tra chữ ký trước rồi mới xét hạn dùng. Khi đã bấm xác nhận 1 lần (`IsInvitationUsed = true`), mọi lần gọi lại thứ 2 đều bị chặn. | `HmacInvitationTokenService` & `ReviewAssignment.ConsumeOneTimeInvitation` | Sai chữ ký / Hết hạn: `400 Bad Request`<br>Dùng lại lần 2: `409 Conflict` |

---

## 2. Danh sách User Stories & Tiêu chí Nghiệm thu (Acceptance Criteria)

* **US01 (Tác giả nộp bài):** *"As an Author, I want to submit a scientific paper with my institutional affiliation to an open conference, so that my paper can be peer-reviewed."*
  * **AC1:** Given hội nghị còn hạn nộp bài (`SubmissionDeadlineUtc > UtcNow`), When tác giả gửi `POST /api/papers` với tiêu đề và tóm tắt hợp lệ, Then hệ thống lưu bài với trạng thái `Submitted` và trả về `201 Created`.
  * **AC2:** Given hội nghị đã quá hạn nộp bài, When tác giả gửi `POST /api/papers`, Then hệ thống từ chối với `400 Bad Request` (`ProblemDetails`).
* **US02 (Ban chương trình phân công phản biện khác đơn vị):** *"As a Program Chair, I want to assign up to 2 blind reviewers from different affiliations to a paper, so that the review process is fair and free of conflict of interest."*
  * **AC1:** Given bài báo của tác giả thuộc `"Dong Thap University"` và mới có `< 2` phản biện, When Chair phân công phản biện thuộc `"Can Tho University"`, Then hệ thống tạo `ReviewAssignment`, sinh liên kết mời HMAC dùng 1 lần và trả về `201 Created`.
  * **AC2:** Given bài báo của tác giả thuộc `"Dong Thap University"`, When Chair phân công phản biện cũng thuộc `"Dong Thap University"`, Then hệ thống chặn ngay với lỗi `400 Bad Request` (*"Vi phạm quy tắc xung đột lợi ích"*).
  * **AC3:** Given bài báo đã có đủ 2 phản biện, When Chair phân công người thứ 3, Then hệ thống chặn với lỗi `409 Conflict`.
* **US03 (Phản biện xác nhận qua liên kết mời dùng 1 lần):** *"As a Reviewer, I want to accept or decline a review assignment via a one-time signed invitation link, so that my confirmation cannot be forged or replayed."*
  * **AC1:** Given liên kết mời có chữ ký HMAC-SHA256 hợp lệ, còn hạn và chưa dùng, When phản biện gọi `POST /api/invitations/respond`, Then trạng thái chuyển sang `Accepted`/`Declined`, cờ `IsInvitationUsed = true`, trả về `200 OK`.
  * **AC2:** Given liên kết mời đã được dùng 1 lần, When ai đó bấm dùng lại lần thứ 2, Then hệ thống trả về `409 Conflict`.
* **US04 (Phản biện xem bài ẩn danh & chấm điểm):** *"As a Reviewer, I want to view the assigned paper without seeing the author's identity and submit my score (1–5), so that double-blind peer review is preserved."*
  * **AC1:** When phản biện gọi `GET /api/papers/{id}/blind-view`, Then JSON trả về (`BlindPaperDto`) ẩn hoàn toàn `AuthorId`, `AuthorName`, `AuthorEmail`, `AuthorAffiliation`.
  * **AC2:** When phản biện thứ 2 nộp điểm qua `POST /api/papers/{id}/reviews`, Then bài báo tự động chuyển trạng thái sang `Accepted` (nếu ĐTB >= 3.0) hoặc `Rejected` (nếu ĐTB < 3.0) và kích hoạt **Observer Pattern** gửi thông báo cho tác giả.

---

## 3. Sơ đồ Lớp Tầng Domain (Domain Class Diagram — Mermaid)

> Copy khối Mermaid dưới đây vào báo cáo hoặc trình xem Markdown để hiển thị Sơ đồ lớp tầng `ConfHub.Domain`:

```mermaid
classDiagram
    direction TB

    class Conference {
        +Guid Id
        +string Acronym
        +string Name
        +string Description
        +DateTime SubmissionDeadlineUtc
        +DateTime CreatedAtUtc
        +Create(acronym, name, description, deadline)$ Conference
        +IsSubmissionOpen(currentUtc) bool
    }

    class Paper {
        +Guid Id
        +Guid ConferenceId
        +Guid AuthorId
        +string AuthorName
        +string AuthorEmail
        +string AuthorAffiliation
        +string Title
        +string Abstract
        +string Keywords
        +string ManuscriptUrl
        +PaperStatus Status
        +DateTime SubmittedAtUtc
        +Create(confId, authorId, name, email, affiliation, title, abstract, keywords, url)$ Paper
        +UpdateManuscript(title, abstract, keywords, url) void
        +EnsureCanAssignReviewer(reviewerId, reviewerAffiliation, currentActiveCount) void
        +MarkUnderReview() void
        +FinalizeDecisionFromReviews(scores) void
    }

    class ReviewAssignment {
        +Guid Id
        +Guid PaperId
        +Guid ReviewerId
        +string ReviewerName
        +string ReviewerEmail
        +string ReviewerAffiliation
        +string InvitationTokenHash
        +DateTime InvitationExpiresAtUtc
        +bool IsInvitationUsed
        +DateTime? InvitationUsedAtUtc
        +InvitationStatus Status
        +DateTime AssignedAtUtc
        +Create(paperId, reviewerId, name, email, affiliation, tokenHash, expiresAt)$ ReviewAssignment
        +ConsumeOneTimeInvitation(accept, currentUtc) void
    }

    class Review {
        +Guid Id
        +Guid ReviewAssignmentId
        +Guid PaperId
        +Guid ReviewerId
        +int Score
        +ReviewRecommendation Recommendation
        +string CommentsForAuthor
        +string ConfidentialCommentsForChair
        +DateTime ReviewedAtUtc
        +Create(assignmentId, paperId, reviewerId, score, comments, confidential)$ Review
        +AnonymousSummary(reviewerIndex) string
    }

    class RefreshTokenRecord {
        +Guid Id
        +Guid UserId
        +string TokenHash
        +DateTime ExpiresAtUtc
        +bool IsRevoked
        +DateTime? RevokedAtUtc
        +DateTime CreatedAtUtc
        +Create(userId, tokenHash, expiresAt)$ RefreshTokenRecord
        +IsExpired(currentUtc) bool
        +Revoke(currentUtc) void
    }

    Conference "1" --> "*" Paper : receives (ConferenceId)
    Paper "1" --> "0..2" ReviewAssignment : assigned to (PaperId)
    ReviewAssignment "1" --> "0..1" Review : produces (ReviewAssignmentId)
    Paper "1" --> "0..2" Review : evaluated by (PaperId)
```

---

## 4. Sơ đồ Tuần tự Chức năng Đặc thù ĐT19: Liên kết Mời Phản biện Kín Dùng 1 Lần

```mermaid
sequenceDiagram
    autonumber
    actor Chair as Ban Chương Trình (Chair)
    actor Reviewer as Người Phản Biện (Reviewer)
    participant API as InvitationsController
    participant Service as ReviewAssignmentService
    participant TokenSvc as HmacInvitationTokenService
    participant Domain as Paper / ReviewAssignment
    participant DB as PostgreSQL (EF Core)

    Chair->>API: POST /api/invitations/assign {paperId, reviewerId}
    API->>Service: AssignReviewerAsync(cmd)
    Service->>DB: Kiểm tra trùng & Đếm số phản biện hiện tại (< 2)
    Service->>Domain: paper.EnsureCanAssignReviewer(reviewerId, reviewerAffiliation, count)
    Note over Domain: Kiểm tra ReviewerAffiliation != AuthorAffiliation<br/>và ActiveReviewers < 2
    Service->>TokenSvc: GenerateToken(paperId, reviewerId)
    TokenSvc-->>Service: rawSignedToken (body.hmacSig) + tokenHash (SHA-256)
    Service->>Domain: ReviewAssignment.Create(..., tokenHash, expiresAt)
    Service->>DB: SaveChangesAsync() (Unit of Work)
    API-->>Chair: 201 Created { oneTimeInvitationToken, oneTimeInvitationUrl }

    Reviewer->>API: POST /api/invitations/respond { invitationToken, accept: true }
    API->>Service: RespondToInvitationAsync(cmd)
    Service->>TokenSvc: ValidateToken(invitationToken)
    Note over TokenSvc: 1. Kiểm tra chữ ký HMAC-SHA256 trước (FixedTimeEquals)<br/>2. Kiểm tra hạn dùng (ExpiresAtUnixSeconds)
    Service->>DB: GetByTokenHashAsync(tokenHash)
    Service->>Domain: assignment.ConsumeOneTimeInvitation(accept, UtcNow)
    Note over Domain: Nếu IsInvitationUsed == true -> Ném ConflictException (409)<br/>Ngược lại: Đặt IsInvitationUsed = true, Status = Accepted
    Service->>DB: SaveChangesAsync()
    API-->>Reviewer: 200 OK (Đã chấp nhận phản biện)
```

---

## 5. Tổng hợp các Quyết định Thiết kế & Chức năng Mở rộng Đã Chọn

1. **Clean Architecture 4 lớp (5 Projects):** Đảm bảo `ConfHub.Domain` hoàn toàn thuần túy, không phụ thuộc EF Core hay ASP.NET Core.
2. **4 Design Patterns (Chương 2):**
   - **Factory Pattern:** `NotificationServiceFactory` tạo kênh thông báo (`Email`, `Console`, `Slack`) khi gửi link mời phản biện.
   - **Decorator Pattern:** `LoggingPaperRepository` bọc ngoài `EfPaperRepository` để ghi log truy xuất dữ liệu mà không sửa class gốc.
   - **Strategy Pattern:** `IReportExportStrategy` (`CsvReportExportStrategy`, `JsonReportExportStrategy`) xuất báo cáo thống kê hội nghị theo nhiều định dạng.
   - **Observer Pattern:** `IReviewObserver` (`AuditLogReviewObserver`, `AuthorDecisionEmailObserver`) tự động ghi nhận và báo tin cho tác giả ngay khi bài báo hoàn tất đủ 2 lượt chấm phản biện kín.
3. **Các Chức năng Mở rộng (Điểm cộng Chương 4 & 5):**
   - **Dapper Micro-ORM:** Truy vấn báo cáo tổng hợp `DapperPaperReportQuery` dùng `LEFT JOIN`, `GROUP BY`, `HAVING` với tham số hóa chống SQL Injection.
   - **Serilog Structured Logging & RFC 9457 `ProblemDetails`:** Chuẩn hóa toàn bộ phản hồi lỗi qua `GlobalExceptionHandler` kèm `traceId`.
   - **Argon2id + Refresh Token Rotation:** Băm mật khẩu chống GPU (64MB RAM, 4 vòng, 2 luồng) và tự động thu hồi toàn bộ phiên đăng nhập khi phát hiện dùng lại Refresh Token cũ.
