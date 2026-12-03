window.registerSrsSection({
  id: "s7",
  code: "07",
  title: "Giao diện API",
  heading: "7. Tóm tắt Giao diện API (24 Endpoints)",
  file: "07-giao-dien-api.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Nhóm Endpoint</th><th>Mô tả chính</th><th>Phụ trách luồng</th></tr>
    <tr><td><code>GET /healthz</code>, <code>/api/auth/*</code> (5 API)</td><td>Register, Login, Refresh Rotation, <code>/me</code>, <code>/logout</code> (Rate Limit 10/phút).</td><td>Khoa</td></tr>
    <tr><td><code>GET /api/papers/conferences</code>, <code>/api/papers/*</code> (8 API)</td><td>Hội nghị (cache Redis), CRUD bài báo, lọc/phân trang, chống IDOR <code>403</code>, <code>blind-view</code>.</td><td>Kiệt</td></tr>
    <tr><td><code>GET /api/users</code>, <code>/api/invitations/*</code> (5 API)</td><td>Danh sách Reviewer, phân công COI/max-2, phản hồi link HMAC 1 lần (Rate Limit 20/phút).</td><td>Kiên</td></tr>
    <tr><td><code>/api/papers/{id}/reviews*</code>, <code>/api/reports/*</code> (5 API)</td><td>Nộp điểm 1–5, xem kết quả ẩn danh/Chair, báo cáo Dapper (cache Redis), xuất CSV/JSON.</td><td>Thái</td></tr>
  </table>
</div>
<p class="meta">Quy ước lỗi chuẩn RFC 9457 <code>ProblemDetails</code>: <code>400</code> dữ liệu/COI/token sai · <code>401</code> chưa xác thực · <code>403</code> sai quyền/IDOR · <code>404</code> không tìm thấy · <code>409</code> xung đột (max 2, link đã dùng) · <code>429</code> quá giới hạn. Chi tiết đầy đủ Request/Response JSON của cả 24 endpoints xem tại <code>docs/API_CONTRACT.md</code> và Swagger UI (<code>/swagger</code>).</p>
`
});
