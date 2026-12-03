window.registerSrsSection({
  id: "s6",
  code: "06",
  title: "Đặc tả màn hình (FE)",
  heading: "6. Đặc tả 8 màn hình (Front End — Mỗi thành viên 2 màn)",
  file: "06-man-hinh.js",
  html: `
<div class="tw">
  <table>
    <tr><th>#</th><th>Route</th><th>Vai trò</th><th>Nội dung &amp; trạng thái UI</th><th>FR</th><th>Phụ trách</th><th>Xong</th></tr>
    <tr><td>1</td><td><code>/login</code></td><td>Mọi</td><td>Form đăng nhập; lỗi 401 hiển thị rõ.</td><td>02</td><td>Khoa</td><td><input type="checkbox" data-k="S1" data-g="FE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>2</td><td><code>/register</code></td><td>Mọi</td><td>Form đăng ký kèm Affiliation.</td><td>01</td><td>Khoa</td><td><input type="checkbox" data-k="S2" data-g="FE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>3</td><td><code>/conferences</code></td><td>Mọi; Chair tạo</td><td>Danh sách + modal tạo hội nghị.</td><td>07, 08</td><td>Kiệt</td><td><input type="checkbox" data-k="S3" data-g="FE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>4</td><td><code>/papers</code></td><td>Author, Chair</td><td>Nộp/sửa/xóa, kết quả ẩn danh; Chair lọc + phân trang; <code>StatusBadge</code>.</td><td>09–11</td><td>Kiệt</td><td><input type="checkbox" data-k="S4" data-g="FE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>5</td><td><code>/papers/:id/assign</code></td><td>Chair</td><td>Dropdown Reviewer; link mời + Copy; hiện lỗi 400 COI, 409 tối đa 2.</td><td>06, 12, 13</td><td>Kiên</td><td><input type="checkbox" data-k="S5" data-g="FE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>6</td><td><code>/invitations/respond</code></td><td>Reviewer</td><td>Accept/Decline; lần 2 hiện lỗi 409.</td><td>14</td><td>Kiên</td><td><input type="checkbox" data-k="S6" data-g="FE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>7</td><td><code>/reviewer/assignments</code>, <code>/papers/:id/blind</code></td><td>Reviewer</td><td>Danh sách giao bài; Blind View + chấm 1–5.</td><td>15–17</td><td>Thái</td><td><input type="checkbox" data-k="S7" data-g="FE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>8</td><td><code>/reports</code></td><td>Chair</td><td>Bảng thống kê Dapper + tải CSV/JSON.</td><td>20, 21</td><td>Thái</td><td><input type="checkbox" data-k="S8" data-g="FE" data-revision="2026-12-03-m1" checked></td></tr>
  </table>
</div>
<p><b>Yêu cầu chung UI:</b> mọi màn hình có đủ 4 trạng thái Loading / Empty / Error / Success; Navbar responsive; <code>AuthGuard</code> + <code>RoleGuard</code>; Axios tự refresh khi 401 và chuẩn hóa <code>ApiError</code>.</p>
`
});
