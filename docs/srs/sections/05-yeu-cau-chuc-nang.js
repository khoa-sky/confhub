window.registerSrsSection({
  id: "s5",
  code: "05",
  title: "Yêu cầu chức năng",
  heading: "5. Yêu cầu chức năng (Functional Requirements)",
  file: "05-yeu-cau-chuc-nang.js",
  html: `
<p class="meta">Ưu tiên: <span class="tag must">Must</span> bắt buộc · <span class="tag should">Should</span> nên có. Toàn bộ 23 FR đã hiện thực &amp; hợp nhất vào <code>main</code> (<code>a0d970e</code>); cột “Phụ trách” chỉ rõ thành viên nắm luồng khi kiểm thử nâng cao &amp; vấn đáp.</p>
<div class="tw">
  <table id="frt">
    <tr><th>Mã</th><th>Yêu cầu &amp; tiêu chí chấp nhận</th><th>Vai trò</th><th>Ưu tiên</th><th>Phụ trách</th><th>Xong</th></tr>
    <tr><td>FR-01</td><td><b>Đăng ký</b> kèm <code>Affiliation</code>. AC: email duy nhất; mật khẩu băm Argon2id; trả lỗi ProblemDetails khi sai dữ liệu.</td><td>Mọi</td><td><span class="tag must">Must</span></td><td>Khoa</td><td><input type="checkbox" data-k="FR-01" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-02</td><td><b>Đăng nhập</b> → Access JWT + Refresh Token. AC: sai thông tin ⇒ 401; giới hạn 10 lần/phút.</td><td>Mọi</td><td><span class="tag must">Must</span></td><td>Khoa</td><td><input type="checkbox" data-k="FR-02" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-03</td><td><b>Làm mới token</b> (Rotation). AC: tái sử dụng token cũ ⇒ thu hồi toàn phiên (BR-08).</td><td>Mọi</td><td><span class="tag must">Must</span></td><td>Khoa</td><td><input type="checkbox" data-k="FR-03" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-04</td><td><b>Thông tin phiên</b> <code>GET /api/auth/me</code>.</td><td>Mọi</td><td><span class="tag must">Must</span></td><td>Khoa</td><td><input type="checkbox" data-k="FR-04" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-05</td><td><b>Đăng xuất</b> <code>POST /api/auth/logout</code>; vô hiệu refresh token.</td><td>Mọi</td><td><span class="tag must">Must</span></td><td>Khoa</td><td><input type="checkbox" data-k="FR-05" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-06</td><td><b>Danh sách Reviewer</b> <code>GET /api/users?role=Reviewer</code> cho dropdown phân công.</td><td>Chair</td><td><span class="tag must">Must</span></td><td>Kiên</td><td><input type="checkbox" data-k="FR-06" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-07</td><td><b>Xem danh sách hội nghị</b> <code>GET /api/papers/conferences</code>; cache Redis (cache-aside, TTL).</td><td>Mọi</td><td><span class="tag must">Must</span></td><td>Kiệt, Thái</td><td><input type="checkbox" data-k="FR-07" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-08</td><td><b>Tạo hội nghị</b> (modal). AC: chỉ Chair; tạo xong làm mất hiệu lực cache FR-07.</td><td>Chair</td><td><span class="tag must">Must</span></td><td>Kiệt, Thái</td><td><input type="checkbox" data-k="FR-08" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-09</td><td><b>Nộp bài</b> với <code>manuscriptUrl</code>. AC: thành công ⇒ <code>201</code>; validate Zod ở FE và rule ở BE.</td><td>Author</td><td><span class="tag must">Must</span></td><td>Kiệt</td><td><input type="checkbox" data-k="FR-09" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-10</td><td><b>Sửa/xóa bài của mình</b>. AC: bài của người khác ⇒ <code>403</code> (BR-07).</td><td>Author</td><td><span class="tag must">Must</span></td><td>Kiệt</td><td><input type="checkbox" data-k="FR-10" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-11</td><td><b>Xem danh sách bài</b>: Author chỉ bài mình + kết quả ẩn danh; Chair xem tất cả, lọc &amp; phân trang (<code>IQueryable</code>).</td><td>Author, Chair</td><td><span class="tag must">Must</span></td><td>Kiệt</td><td><input type="checkbox" data-k="FR-11" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-12</td><td><b>Phân công Reviewer</b>. AC: cùng đơn vị ⇒ 400 COI; người thứ 3 ⇒ 409; trùng phân công bị chặn.</td><td>Chair</td><td><span class="tag must">Must</span></td><td>Kiên, Khoa</td><td><input type="checkbox" data-k="FR-12" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-13</td><td><b>Sinh link mời</b> HMAC dùng 1 lần, hiển thị kèm nút Copy.</td><td>Chair</td><td><span class="tag must">Must</span></td><td>Kiên</td><td><input type="checkbox" data-k="FR-13" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-14</td><td><b>Phản hồi lời mời</b> (Accept/Decline) qua <code>/invitations/respond?token=…</code>. AC: lần 1 ⇒ 200; lần 2 ⇒ 409; token sai ⇒ 400.</td><td>Reviewer</td><td><span class="tag must">Must</span></td><td>Kiên</td><td><input type="checkbox" data-k="FR-14" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-15</td><td><b>Danh sách bài được giao</b> của Reviewer.</td><td>Reviewer</td><td><span class="tag must">Must</span></td><td>Kiên, Thái</td><td><input type="checkbox" data-k="FR-15" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-16</td><td><b>Blind View</b>: chỉ Reviewer đã <code>Accepted</code> (hoặc Chair) xem được, không hiển thị tên/đơn vị tác giả.</td><td>Reviewer</td><td><span class="tag must">Must</span></td><td>Kiệt, Thái</td><td><input type="checkbox" data-k="FR-16" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-17</td><td><b>Chấm điểm</b> 1–5 kèm nhận xét (ẩn danh với Author).</td><td>Reviewer</td><td><span class="tag must">Must</span></td><td>Thái</td><td><input type="checkbox" data-k="FR-17" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-18</td><td><b>Tự chốt kết quả</b> <code>Accepted</code>/<code>Rejected</code> khi đủ 2 phản biện (BR-06).</td><td>Hệ thống</td><td><span class="tag must">Must</span></td><td>Thái, Khoa</td><td><input type="checkbox" data-k="FR-18" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-19</td><td><b>Observer</b>: ghi audit log (Serilog) và thông báo quyết định cho Author (Console/Email giả lập).</td><td>Hệ thống</td><td><span class="tag should">Should</span></td><td>Thái</td><td><input type="checkbox" data-k="FR-19" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-20</td><td><b>Báo cáo thống kê</b> <code>GET /api/reports/papers</code> bằng Dapper (<code>LEFT JOIN</code>, <code>GROUP BY</code>, <code>HAVING</code>, tham số hóa); cache Redis.</td><td>Chair</td><td><span class="tag must">Must</span></td><td>Thái</td><td><input type="checkbox" data-k="FR-20" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-21</td><td><b>Xuất báo cáo</b> CSV / JSON (Strategy).</td><td>Chair</td><td><span class="tag must">Must</span></td><td>Thái</td><td><input type="checkbox" data-k="FR-21" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-22</td><td><b>Sức khỏe &amp; lỗi chuẩn</b>: <code>/healthz</code>; mọi lỗi theo ProblemDetails RFC 9457 qua <code>GlobalExceptionHandler</code>.</td><td>Hệ thống</td><td><span class="tag must">Must</span></td><td>Khoa</td><td><input type="checkbox" data-k="FR-22" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>FR-23</td><td><b>Dữ liệu mẫu</b> (<code>DbSeeder</code>): 3 roles, 5 users, 2 hội nghị, 2 bài.</td><td>Hệ thống</td><td><span class="tag must">Must</span></td><td>Khoa</td><td><input type="checkbox" data-k="FR-23" data-g="OOP" data-revision="2026-12-03-m1" checked></td></tr>
  </table>
</div>
`
});
