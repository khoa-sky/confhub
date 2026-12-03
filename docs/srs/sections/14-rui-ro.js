window.registerSrsSection({
  id: "s14",
  code: "14",
  title: "Rủi ro & chính sách",
  heading: "14. Quản trị rủi ro & các điểm cần chốt khi nghiệm thu",
  file: "14-rui-ro.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Loại</th><th>Nội dung</th><th>Cách kiểm soát cho nhóm 4 người</th></tr>
    <tr><td>Rủi ro Git</td><td>Xung đột khi 4 người cùng sửa <code>EfRepositories.cs</code>, <code>DesignPatterns.cs</code> hoặc <code>00-tien-do.js</code>.</td><td>Chia luồng dọc rõ ràng; trong <code>00-tien-do.js</code> tách riêng 4 khối (<code>Khoa</code>, <code>Kiệt</code>, <code>Kiên</code>, <code>Thái</code>), ai chỉ sửa khối người đó.</td></tr>
    <tr><td>Rủi ro CI / Coverage</td><td>Code Coverage hiện tại trên baseline <code>a0d970e</code> là <code>40,97%</code> (dưới ngưỡng gate CI <code>≥ 55%</code>).</td><td>Cả 4 thành viên cùng viết thêm Unit Test cho Service/Domain thuộc luồng mình trước khi bật xác nhận hosted CI xanh.</td></tr>
    <tr><td>Chính sách cần chốt</td><td>Chính sách đăng ký public với vai trò <code>Chair</code> &amp; đồng bộ phiên bản thư viện Frontend với tài liệu mô tả.</td><td>Team Lead (<code>Khoa</code>) chốt rõ hành vi, ghi vào tài liệu/test mà không phá vỡ hợp đồng API 24 endpoints.</td></tr>
  </table>
</div>
<p class="meta">Tham chiếu điều phối nhóm: <code>docs/HUONG_DAN_VA_PHAN_CONG.md</code> và <code>docs/KIEM_THU_VA_MINH_CHUNG.md</code>.</p>
`
});
