# 📡 HỢP ĐỒNG API (`API_CONTRACT.md`) — `ConfHub` (BE ↔ FE)

> **Mục đích:** Là **nguồn sự thật chung** về đường dẫn, tên field JSON (`camelCase`), kiểu dữ liệu và mã lỗi `ProblemDetails` giữa **Nhóm OOP/BE** và **Nhóm FE** (để nhóm FE viết Zod schema & MSW 3 mock trong Tuần 2 khớp 100% khi ráp API thật).  
> **Base URL (qua Nginx):** `/api` (trên `http://localhost:8080/api`) · **Swagger UI:** `http://localhost:8080/swagger`  
> **Xác thực:** Header `Authorization: Bearer <accessToken>` · **Thời gian:** ISO 8601 UTC (`2026-12-31T23:59:59Z`).

---

## 1. Chuẩn Phản Hồi Lỗi (RFC 9457 `application/problem+json`)

Mọi lỗi `4xx`/`5xx` đều trả JSON thống nhất (FE dùng 1 hàm `normalizeApiError` đọc `detail`, `status`, `traceId`):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "One-time invitation link has already been used.",
  "instance": "/api/invitations/respond",
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01"
}
```

| Mã HTTP | Khi nào xảy ra |
| :---: | :--- |
| `400` | Dữ liệu đầu vào sai, hội nghị quá hạn, **COI cùng `Affiliation`**, token mời sai chữ ký/hết hạn, điểm không thuộc `1..5`. |
| `401` | Sai email/mật khẩu, thiếu/hết hạn JWT, tái sử dụng Refresh Token cũ (thu hồi toàn phiên). |
| `403` | Sai vai trò hoặc vi phạm **IDOR** (Author truy cập bài người khác; Reviewer xem bài không được giao). |
| `404` | Không tìm thấy tài nguyên (`paperId`, `conferenceId`, `tokenHash`). |
| `409` | Trùng email, trùng phân công, **đã đủ 2 phản biện**, **dùng lại link mời lần 2**, đã nộp review cho assignment này. |
| `429` | Vượt Rate Limit (`auth`: 10 req/phút/IP; `invitation`: 20 req/phút/IP). |

---

## 2. Danh Mục 24 Endpoints (21 Gốc + 3 Mới Cho UI)

### 2.1. Health & Auth (`/healthz`, `/api/auth/*`)

| Method & Route | Quyền | Request JSON | Response (`Status`) |
| :--- | :--- | :--- | :--- |
| `GET /healthz` | Public | — | `200` `{ status, service, timestampUtc }` |
| `POST /api/auth/register` | Public *(RL 10/p)* | `{ email, password, displayName, affiliation, role }` | `201` `AuthTokensDto` |
| `POST /api/auth/login` | Public *(RL 10/p)* | `{ email, password }` | `200` `AuthTokensDto` |
| `POST /api/auth/refresh` | Public *(RL 10/p)* | `{ refreshToken }` | `200` `AuthTokensDto` |
| `GET /api/auth/me` *(Mới — BE-1)* | Authenticated | — | `200` `UserAccountDto` |
| `POST /api/auth/logout` *(Mới — BE-1)* | Authenticated | `{ refreshToken }` | `204 No Content` |

**Mẫu `AuthTokensDto`:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "base64-random-token...",
  "expiresIn": 3600,
  "tokenType": "Bearer",
  "user": {
    "id": "11111111-1111-1111-1111-111111111111",
    "email": "author@dthu.edu.vn",
    "displayName": "Dinh Le Anh Khoa",
    "affiliation": "Dong Thap University",
    "roles": ["Author"],
    "claims": []
  }
}
```

---

### 2.2. Users (`/api/users` — Mới cho Dropdown Phân Công)

| Method & Route | Quyền | Query | Response (`Status`) |
| :--- | :--- | :--- | :--- |
| `GET /api/users` *(Mới — BE-1)* | `ChairOnly` | `?role=Reviewer` | `200` `UserSummaryDto[]` |

**Mẫu `UserSummaryDto`:**
```json
[
  {
    "id": "33333333-3333-3333-3333-333333333333",
    "email": "reviewer1@ctu.edu.vn",
    "displayName": "TS. Le Hoang Nam",
    "affiliation": "Can Tho University",
    "roles": ["Reviewer"]
  }
]
```

---

### 2.3. Conferences & Papers (`/api/papers/*`)

| Method & Route | Quyền | Request / Query | Response (`Status`) |
| :--- | :--- | :--- | :--- |
| `GET /api/papers/conferences` | Public *(Redis Cache)* | — | `200` `ConferenceDto[]` |
| `POST /api/papers/conferences` | `ChairOnly` | `{ acronym, name, description, submissionDeadlineUtc }` | `201` `ConferenceDto` |
| `GET /api/papers` | Authenticated | `?conferenceId=&status=&search=&page=1&pageSize=10` | `200` `PagedResult<PaperDetailDto>` |
| `GET /api/papers/{id}` | Owner / Chair | — | `200` `PaperDetailDto` (`403` IDOR) |
| `GET /api/papers/{id}/blind-view` | Reviewer / Chair | — | `200` `BlindPaperDto` *(ẩn tác giả)* |
| `POST /api/papers` | `Author`, `Chair` | `{ conferenceId, title, abstract, keywords, manuscriptUrl }` | `201` `PaperDetailDto` |
| `PUT /api/papers/{id}` | Owner / Chair | `{ title, abstract, keywords, manuscriptUrl }` | `200` `PaperDetailDto` |
| `DELETE /api/papers/{id}` | Owner / Chair | — | `204 No Content` |

**Mẫu `PaperDetailDto` vs `BlindPaperDto`:**
```json
// PaperDetailDto (Author xem bài mình / Chair xem tất cả)
{
  "id": "22222222-2222-2222-2222-222222222222",
  "conferenceId": "11111111-1111-1111-1111-111111111111",
  "authorId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "authorName": "Dinh Le Anh Khoa",
  "authorEmail": "author@dthu.edu.vn",
  "authorAffiliation": "Dong Thap University",
  "title": "Blind Peer Review Security",
  "abstract": "Detailed abstract...",
  "keywords": "security, blind-review",
  "manuscriptUrl": "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf",
  "status": "Submitted",
  "submittedAtUtc": "2026-11-29T08:00:00Z"
}

// BlindPaperDto (Reviewer xem ẩn danh — TUYỆT ĐỐI KHÔNG CÓ authorId/Name/Email/Affiliation)
{
  "id": "22222222-2222-2222-2222-222222222222",
  "conferenceId": "11111111-1111-1111-1111-111111111111",
  "title": "Blind Peer Review Security",
  "abstract": "Detailed abstract...",
  "keywords": "security, blind-review",
  "manuscriptUrl": "https://confhub.dthu.edu.vn/manuscripts/anonymous.pdf",
  "status": "UnderReview",
  "submittedAtUtc": "2026-11-29T08:00:00Z"
}
```

**Mẫu `PagedResult<T>`:**
```json
{ "items": [], "totalCount": 0, "page": 1, "pageSize": 10, "totalPages": 0 }
```

---

### 2.4. Invitations (`/api/invitations/*` — Đặc thù ĐT19)

| Method & Route | Quyền | Request JSON | Response (`Status`) |
| :--- | :--- | :--- | :--- |
| `POST /api/invitations/assign` | `CanAssignReviewer` | `{ paperId, reviewerId, notificationChannel }` *(0=Email, 1=Console, 2=Slack)* | `201` `ReviewAssignmentDto` (`400` COI, `409` max 2) |
| `POST /api/invitations/respond` | Public *(RL 20/p)* | `{ invitationToken, accept }` | `200` `ReviewAssignmentDto` (`400` sai/hết hạn, `409` dùng lại) |
| `GET /api/invitations/paper/{paperId}` | `ChairOnly` | — | `200` `ReviewAssignmentDto[]` |
| `GET /api/invitations/my-assignments` | `Reviewer`, `Chair` | — | `200` `ReviewAssignmentDto[]` |

**Mẫu `ReviewAssignmentDto`:**
```json
{
  "id": "44444444-4444-4444-4444-444444444444",
  "paperId": "22222222-2222-2222-2222-222222222222",
  "paperTitle": "Blind Peer Review Security",
  "reviewerId": "33333333-3333-3333-3333-333333333333",
  "reviewerName": "TS. Le Hoang Nam",
  "reviewerEmail": "reviewer1@ctu.edu.vn",
  "reviewerAffiliation": "Can Tho University",
  "status": "Pending",
  "isInvitationUsed": false,
  "invitationExpiresAtUtc": "2026-12-06T08:00:00Z",
  "assignedAtUtc": "2026-11-29T08:00:00Z",
  "oneTimeInvitationToken": "base64urlPayload.base64urlHmac",
  "oneTimeInvitationUrl": "http://localhost:8080/invitations/respond?token=base64urlPayload.base64urlHmac"
}
```

---

### 2.5. Reviews & Reports (`/api/papers/{paperId}/reviews`, `/api/reports/*`)

| Method & Route | Quyền | Request / Query | Response (`Status`) |
| :--- | :--- | :--- | :--- |
| `POST /api/papers/{paperId}/reviews` | `Reviewer` | `{ score, commentsForAuthor, confidentialCommentsForChair? }` | `201` `AnonymousReviewDto` |
| `GET /api/papers/{paperId}/reviews` | Owner / Chair | — | `200` `AnonymousReviewDto[]` |
| `GET /api/papers/{paperId}/reviews/chair-view` | `ChairOnly` | — | `200` `ChairReviewDto[]` |
| `GET /api/reports/papers` | `ChairOnly` *(Redis Cache)* | `?minCompletedReviews=0` | `200` `PaperReportRow[]` |
| `GET /api/reports/papers/export` | `ChairOnly` | `?format=CSV\|JSON&minCompletedReviews=0` | `200` File (`text/csv` hoặc `application/json`) |

**Mẫu `AnonymousReviewDto`:**
```json
{
  "id": "55555555-5555-5555-5555-555555555555",
  "paperId": "22222222-2222-2222-2222-222222222222",
  "reviewerIndex": 1,
  "score": 4,
  "recommendation": "WeakAccept",
  "commentsForAuthor": "Clear methodology and solid evaluation.",
  "reviewedAtUtc": "2026-11-29T09:00:00Z"
}
```

**Mẫu `PaperReportRow`:**
```json
{
  "paperId": "22222222-2222-2222-2222-222222222222",
  "title": "Blind Peer Review Security",
  "conferenceAcronym": "DTHU-ICCS 2026",
  "authorAffiliation": "Dong Thap University",
  "status": "Accepted",
  "assignedReviewers": 2,
  "completedReviews": 2,
  "averageScore": 4.5
}
```
