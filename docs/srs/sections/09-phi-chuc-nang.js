window.registerSrsSection({
  id: "s9",
  code: "09",
  title: "Yêu cầu phi chức năng",
  heading: "9. Yêu cầu phi chức năng",
  file: "09-phi-chuc-nang.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Nhóm</th><th>Yêu cầu</th><th>Phụ trách chốt</th><th>Xong</th></tr>
    <tr><td>Bảo mật</td><td>Argon2id (64 MB, 4 vòng, song song 2, salt 16 B, <code>FixedTimeEquals</code>); JWT + Refresh Rotation; HMAC-SHA256; CORS chuẩn OWASP.</td><td>Khoa, Kiên</td><td><input type="checkbox" data-k="N1" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Chống lạm dụng</td><td>Rate Limiting: <code>auth</code> 10/phút, <code>invitation</code> 20/phút qua <code>ForwardedHeaders</code> tin cậy.</td><td>Khoa</td><td><input type="checkbox" data-k="N2" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Hiệu năng</td><td>Redis cache-aside + TTL 1800s + invalidation cho đúng 2 API; lưu ảnh minh chứng Hit/Miss qua <code>redis-cli</code>/log.</td><td>Thái</td><td><input type="checkbox" data-k="N3" data-g="BE"></td></tr>
    <tr><td>Toàn vẹn dữ liệu</td><td>SQL Dapper tham số hóa; Unique Index; PostgreSQL 16 khởi tạo mới không lỗi.</td><td>Kiệt, Thái</td><td><input type="checkbox" data-k="N4" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Vận hành</td><td>1 lệnh <code>docker compose up -d --build</code>; 5 container có healthcheck; Nginx truyền <code>X-Forwarded-*</code>.</td><td>Kiên</td><td><input type="checkbox" data-k="N5" data-g="BE" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Chất lượng mã</td><td>Clean Architecture; 0 <code>NotImplementedException</code>; ESLint + typecheck sạch; nâng coverage từ 40,97% lên ≥ 55%.</td><td>Cả 4 người</td><td><input type="checkbox" data-k="N6" data-g="OOP"></td></tr>
    <tr><td>Giao diện</td><td>Responsive Desktop/Mobile; đo Lighthouse (lưu điểm làm minh chứng báo cáo).</td><td>Kiệt, Khoa</td><td><input type="checkbox" data-k="N7" data-g="FE"></td></tr>
  </table>
</div>
`
});
