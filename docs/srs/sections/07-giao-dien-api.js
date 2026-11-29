window.registerSrsSection({
  id: "s7",
  code: "07",
  title: "Giao diện API",
  heading: "7. Giao diện API",
  file: "07-giao-dien-api.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Endpoint</th><th>Mô tả</th><th>Nguồn</th></tr>
    <tr><td><code>GET /api/users?role=Reviewer</code></td><td>Danh sách Reviewer (Chair).</td><td>Mới — BE-1</td></tr>
    <tr><td><code>GET /api/auth/me</code></td><td>Thông tin người dùng hiện tại.</td><td>Mới — BE-1</td></tr>
    <tr><td><code>POST /api/auth/logout</code></td><td>Đăng xuất, thu hồi refresh token.</td><td>Mới — BE-1</td></tr>
    <tr><td><code>GET /api/papers/conferences</code></td><td>Danh sách hội nghị (cache Redis).</td><td>Gốc</td></tr>
    <tr><td><code>GET /api/reports/papers</code></td><td>Báo cáo Dapper (cache Redis), xuất CSV/JSON.</td><td>Gốc</td></tr>
    <tr><td><code>GET /healthz</code>, <code>/swagger</code></td><td>Health check và tài liệu API.</td><td>Gốc</td></tr>
    <tr><td>Nhóm Auth, Papers, Invitations, Reviews</td><td>Phần còn lại trong <b>21 endpoint gốc</b> của dự án.</td><td>Xem Swagger</td></tr>
  </table>
</div>
<p class="meta">Quy ước lỗi: <code>400</code> dữ liệu/COI/token sai · <code>401</code> chưa xác thực · <code>403</code> sai quyền · <code>409</code> xung đột (max 2, link đã dùng) — tất cả dạng ProblemDetails. Phiên bản tài liệu này không liệt kê đường dẫn của các endpoint gốc còn lại vì file phương án không nêu; hãy đối chiếu với Swagger.</p>
`
});
