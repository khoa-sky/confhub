window.registerSrsSection({
  id: "s8",
  code: "08",
  title: "Mô hình dữ liệu",
  heading: "8. Mô hình dữ liệu (PostgreSQL 16 + EF Core)",
  file: "08-du-lieu.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Thực thể</th><th>Thuộc tính / ràng buộc chính</th></tr>
    <tr><td>User (Identity)</td><td>Email (unique), mật khẩu băm Argon2id, <code>Affiliation</code>, Role (<code>Author</code> / <code>Reviewer</code> / <code>Chair</code>).</td></tr>
    <tr><td>Conference</td><td>Thông tin hội nghị, hạn nộp bài <code>SubmissionDeadlineUtc</code>; do Chair tạo.</td></tr>
    <tr><td>Paper</td><td>Tiêu đề, <code>ManuscriptUrl</code>, Author, Conference, trạng thái; bất biến COI, tối đa 2 PB, tự chốt kết quả.</td></tr>
    <tr><td>ReviewAssignment</td><td>Paper, Reviewer, <code>InvitationTokenHash</code> (dùng 1 lần), trạng thái <code>Pending</code>/<code>Accepted</code>/<code>Declined</code>.</td></tr>
    <tr><td>Review</td><td>Điểm 1–5, nhận xét cho Author &amp; nhận xét mật cho Chair; gắn 1-1 với assignment.</td></tr>
    <tr><td>RefreshTokenRecord</td><td>Token xoay vòng (hash), hạn dùng, trạng thái thu hồi.</td></tr>
  </table>
</div>
<p class="meta">Cấu hình chi tiết 100% bằng EF Core Fluent API và Migrations trong <code>ConfHub.Infrastructure/Data/</code> (Kiệt phụ trách kiểm chứng DB khởi tạo sạch); nhật ký hệ thống ghi qua Serilog (không tạo bảng <code>audit_logs</code> dư thừa).</p>
`
});
