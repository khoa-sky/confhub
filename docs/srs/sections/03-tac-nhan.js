window.registerSrsSection({
  id: "s3",
  code: "03",
  title: "Tác nhân & quyền hạn",
  heading: "3. Tác nhân & quyền hạn",
  file: "03-tac-nhan.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Vai trò</th><th>Tài khoản mẫu (seed)</th><th>Quyền chính</th></tr>
    <tr><td>Author</td><td><code>author@dthu.edu.vn</code></td><td>Đăng ký/đăng nhập; nộp, sửa, xóa bài của mình; xem kết quả ẩn danh.</td></tr>
    <tr><td>Chair</td><td><code>chair@confhub.local</code></td><td>Tạo hội nghị; xem mọi bài; phân công Reviewer; xem/xuất báo cáo.</td></tr>
    <tr><td>Reviewer</td><td><code>reviewer.dthu@dthu.edu.vn</code> (Đồng Tháp), <code>reviewer1@ctu.edu.vn</code>, <code>reviewer2@hcmut.edu.vn</code></td><td>Phản hồi lời mời; xem Blind View (khi đã <code>Accepted</code>); chấm điểm 1–5.</td></tr>
  </table>
</div>
<p class="meta">Dữ liệu khởi tạo tự động (<code>DbSeeder</code> — Khoa phụ trách): 3 roles, 5 users mẫu (mật khẩu <code>Password123</code>), 2 hội nghị, 2 bài báo.</p>
`
});
