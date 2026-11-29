window.registerSrsSection({
  id: "s4",
  code: "04",
  title: "Quy tắc nghiệp vụ",
  heading: "4. Quy tắc nghiệp vụ (Business Rules)",
  file: "04-quy-tac-nghiep-vu.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Mã</th><th>Quy tắc</th><th>Lỗi trả về</th></tr>
    <tr><td>BR-01</td><td>Không phân công Reviewer cùng <code>Affiliation</code> với tác giả (COI).</td><td><code>400</code></td></tr>
    <tr><td>BR-02</td><td>Mỗi bài tối đa <b>2</b> phản biện viên.</td><td><code>409</code></td></tr>
    <tr><td>BR-03</td><td>Link mời ký HMAC-SHA256, chỉ dùng <b>1 lần</b>; kiểm tra chữ ký trước, hạn dùng sau.</td><td>Sai/hết hạn <code>400</code>; dùng lại <code>409</code></td></tr>
    <tr><td>BR-04</td><td>Điểm phản biện là số nguyên từ 1 đến 5.</td><td><code>400</code></td></tr>
    <tr><td>BR-05</td><td>Reviewer và kết quả trả Author không lộ danh tính phía còn lại (<code>BlindPaperDto</code>, <code>AnonymousReviewDto</code>).</td><td>—</td></tr>
    <tr><td>BR-06</td><td>Khi đủ 2 phản biện, hệ thống tự chốt <code>Accepted</code> / <code>Rejected</code>.</td><td>—</td></tr>
    <tr><td>BR-07</td><td>Author chỉ thao tác trên bài của mình (chống IDOR).</td><td><code>403</code></td></tr>
    <tr><td>BR-08</td><td>Refresh token dùng một lần; tái sử dụng token cũ ⇒ thu hồi toàn bộ phiên.</td><td><code>401</code></td></tr>
  </table>
</div>
`
});
