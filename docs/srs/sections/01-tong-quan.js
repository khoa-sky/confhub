window.registerSrsSection({
  id: "s1",
  code: "01",
  title: "Tổng quan",
  heading: "1. Tổng quan",
  file: "01-tong-quan.js",
  html: `
<h3>1.1 Mục đích</h3>
<p>ConfHub cho phép <b>Author</b> nộp bài cho hội nghị, <b>Chair</b> phân công phản biện viên (Reviewer) theo cơ chế <b>phản biện kín</b>, <b>Reviewer</b> chấm điểm ẩn danh, hệ thống tự chốt kết quả và xuất báo cáo. Một dự án duy nhất phục vụ chấm điểm ba môn học.</p>

<h3>1.2 Triết lý triển khai</h3>
<p>80/20 — vừa sức, gọn gàng, chạy thật 100%, 0% xung đột Git, đủ tiêu chí ăn điểm của cả ba môn.</p>

<h3>1.3 Thuật ngữ</h3>
<div class="tw">
  <table>
    <tr><th>Thuật ngữ</th><th>Ý nghĩa</th></tr>
    <tr><td>COI</td><td>Conflict of Interest — Reviewer cùng <code>Affiliation</code> (đơn vị) với tác giả.</td></tr>
    <tr><td>Blind View</td><td>Giao diện xem bài ẩn tên và đơn vị tác giả.</td></tr>
    <tr><td>HMAC link</td><td>Link mời phản biện ký HMAC-SHA256, dùng một lần.</td></tr>
    <tr><td>IDOR</td><td>Truy cập trái phép tài nguyên của người khác bằng cách đổi ID.</td></tr>
    <tr><td>ProblemDetails</td><td>Định dạng lỗi chuẩn RFC 9457.</td></tr>
    <tr><td>Cache-aside</td><td>Đọc cache trước, miss thì đọc DB rồi ghi cache (TTL + invalidation).</td></tr>
  </table>
</div>
`
});
