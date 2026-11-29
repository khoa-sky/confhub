window.registerSrsSection({
  id: "s14",
  code: "14",
  title: "Rủi ro & câu hỏi mở",
  heading: "14. Rủi ro, giả định & câu hỏi mở",
  file: "14-rui-ro.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Loại</th><th>Nội dung</th><th>Đề xuất xử lý</th></tr>
    <tr><td>Rủi ro</td><td>Xung đột Git ở file dùng chung (<code>EfRepositories.cs</code>, <code>DesignPatterns.cs</code>, <code>DependencyInjection.cs</code>).</td><td>Chia vùng theo lớp/regions, merge <code>main</code> hằng ngày.</td></tr>
    <tr><td>Rủi ro</td><td>FE chờ BE trong tuần 2.</td><td>Dùng MSW 3 mock theo contract Swagger.</td></tr>
    <tr><td>Rủi ro</td><td>Tích hợp muộn dồn vào tuần 3 sát hạn cuối tháng 12.</td><td>Merge sớm; chạy full compose từ cuối tuần 2.</td></tr>
    <tr><td>Câu hỏi mở</td><td>Quy tắc chốt <code>Accepted</code>/<code>Rejected</code> (ngưỡng điểm, xử lý khi hai điểm lệch nhau) chưa được nêu.</td><td>Nhóm thống nhất và ghi vào BR-06 trước khi viết test.</td></tr>
    <tr><td>Câu hỏi mở</td><td>Reviewer Decline có giải phóng suất trong giới hạn 2 phản biện không? Thời hạn hiệu lực của link mời?</td><td>Đề xuất: Decline giải phóng suất; hạn link cấu hình được.</td></tr>
    <tr><td>Câu hỏi mở</td><td>Người dùng tự đăng ký có được chọn vai trò Reviewer/Chair không?</td><td>Đề xuất: đăng ký mặc định Author; Reviewer/Chair do seed hoặc Chair cấp.</td></tr>
  </table>
</div>
<p class="meta">Nguồn: <i>PHUONG_AN_VUA_PHAI_DAY_DU.md</i> (v2.0). Các mục “đề xuất” và “tham chiếu” là bổ sung của BA, cần nhóm xác nhận.</p>
`
});
