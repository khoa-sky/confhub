window.registerSrsSection({
  id: "s8",
  code: "08",
  title: "Mô hình dữ liệu",
  heading: "8. Mô hình dữ liệu (tham chiếu)",
  file: "08-du-lieu.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Thực thể</th><th>Thuộc tính / ràng buộc chính</th></tr>
    <tr><td>User</td><td>Email (unique), mật khẩu băm Argon2id, <code>Affiliation</code>, Role.</td></tr>
    <tr><td>Conference</td><td>Thông tin hội nghị; do Chair tạo.</td></tr>
    <tr><td>Paper</td><td>Tiêu đề, <code>manuscriptUrl</code>, Author, Conference, trạng thái; hành vi COI, tối đa 2 PB, chốt kết quả.</td></tr>
    <tr><td>ReviewAssignment</td><td>Paper, Reviewer, token mời (dùng 1 lần), trạng thái Accepted/Declined.</td></tr>
    <tr><td>Review</td><td>Điểm 1–5, nhận xét; gắn với assignment.</td></tr>
    <tr><td>RefreshToken</td><td>Token xoay vòng, trạng thái thu hồi.</td></tr>
  </table>
</div>
<p class="meta">Tên bảng/cột chính xác nằm trong EF Core Fluent API và migrations (BE-2); không lập thêm bảng <code>audit_logs</code>.</p>
`
});
