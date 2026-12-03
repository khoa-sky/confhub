window.registerSrsSection({
  id: "s10",
  code: "10",
  title: "Kiến trúc & Sơ đồ",
  heading: "10. Kiến trúc, Design Patterns & Sơ đồ UML",
  file: "10-kien-truc.js",
  html: `
<h3>10.1 Kiến trúc triển khai 5 Containers</h3>
<pre class="mermaid">flowchart LR
U["Trình duyệt :8080"] --> N["Nginx Reverse Proxy"]
N -->|"/*"| F["Frontend React 19 + Vite (IN4529)"]
N -->|"/api/* , /swagger"| A["ConfHub.API .NET 10<br/>Clean Architecture 4 lớp (IN4211 + IN4533)"]
A --> P[("PostgreSQL 16<br/>EF Core + Dapper")]
A --> R[("Redis 7<br/>Cache-aside 2 API")]</pre>

<h3>10.2 Bốn Design Patterns (IN4211)</h3>
<div class="tw">
  <table>
    <tr><th>Pattern</th><th>Hiện thực trong mã nguồn</th><th>Thành viên phụ trách</th><th>Xong</th></tr>
    <tr><td>Decorator</td><td><code>LoggingPaperRepository</code> bọc <code>EfPaperRepository</code></td><td>Nguyễn Hoàng Thái Kiệt</td><td><input type="checkbox" data-k="P1" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Factory</td><td><code>NotificationServiceFactory</code> (Email, Console, Slack)</td><td>Nguyễn Trung Kiên</td><td><input type="checkbox" data-k="P2" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Observer</td><td><code>AuditLogReviewObserver</code>, <code>AuthorDecisionEmailObserver</code></td><td>Lăng Quang Thái</td><td><input type="checkbox" data-k="P3" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Strategy</td><td><code>CsvReportExportStrategy</code>, <code>JsonReportExportStrategy</code></td><td>Lăng Quang Thái</td><td><input type="checkbox" data-k="P4" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
  </table>
</div>

<h3>10.3 Sơ đồ lớp tầng Domain (Class Diagram — Tư liệu Báo cáo IN4211)</h3>
<pre class="mermaid">classDiagram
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
    Conference "1" --> "*" Paper : receives
    Paper "1" --> "0..2" ReviewAssignment : assigned to
    ReviewAssignment "1" --> "0..1" Review : produces
    Paper "1" --> "0..2" Review : evaluated by</pre>

<h3>10.4 Sơ đồ tuần tự Liên kết mời phản biện HMAC dùng 1 lần (Sequence Diagram)</h3>
<pre class="mermaid">sequenceDiagram
    autonumber
    actor Chair as Ban Chương Trình (Chair)
    actor Reviewer as Người Phản Biện (Reviewer)
    participant API as InvitationsController
    participant Service as ReviewAssignmentService
    participant TokenSvc as HmacInvitationTokenService
    participant Domain as Paper & ReviewAssignment
    participant DB as PostgreSQL (EF Core)

    Chair->>API: POST /api/invitations/assign (paperId, reviewerId)
    API->>Service: AssignReviewerAsync(cmd)
    Service->>DB: Kiểm tra trùng & đếm số phản biện hoạt động (< 2)
    Service->>Domain: paper.EnsureCanAssignReviewer(reviewerId, affiliation, count)
    Note over Domain: Chặn COI trùng Affiliation (400)<br/>và quá 2 phản biện (409)
    Service->>TokenSvc: GenerateToken(paperId, reviewerId)
    TokenSvc-->>Service: signedToken (payload.hmacSig) + tokenHash (SHA-256)
    Service->>Domain: ReviewAssignment.Create(..., tokenHash, expiresAt)
    Service->>DB: SaveChangesAsync()
    API-->>Chair: 201 Created (oneTimeInvitationToken, oneTimeInvitationUrl)

    Reviewer->>API: POST /api/invitations/respond (invitationToken, accept)
    API->>Service: RespondToInvitationAsync(cmd)
    Service->>TokenSvc: ValidateToken(invitationToken)
    Note over TokenSvc: 1. FixedTimeEquals HMAC-SHA256 trước<br/>2. Kiểm tra hạn dùng sau
    Service->>DB: GetByTokenHashAsync(tokenHash)
    Service->>Domain: assignment.ConsumeOneTimeInvitation(accept, UtcNow)
    alt Lần mở đầu tiên & còn hạn
        Domain-->>Service: Đặt IsInvitationUsed = true, Status = Accepted / Declined
        Service->>DB: SaveChangesAsync()
        API-->>Reviewer: 200 OK (Accepted / Declined)
    else Bấm dùng lại lần 2 (IsInvitationUsed == true)
        Domain-->>Service: Ném ConflictException
        API-->>Reviewer: 409 Conflict (ProblemDetails)
    end</pre>
`
});
