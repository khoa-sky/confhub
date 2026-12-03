window.registerSrsSection({
  id: "s12",
  code: "12",
  title: "Lộ trình 3 giai đoạn",
  heading: "12. Lộ trình triển khai & nghiệm thu",
  file: "12-lo-trinh.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Giai đoạn</th><th>IN4211 (OOP)</th><th>IN4533 (Back End)</th><th>IN4529 (Front End)</th><th>Xong</th></tr>
    <tr><td>Giai đoạn 1<br><i>Khởi tạo nền</i></td><td>Domain invariants, <code>DbSeeder</code>, <code>GlobalExceptionHandler</code></td><td>Argon2id/JWT/HMAC + 3 endpoint UI; Nginx + Docker Compose 5 containers</td><td>Khung Vite + React 19, Router, Axios Interceptor, Zustand, Login/Register</td><td><input type="checkbox" data-k="W1" data-g="Lộ trình" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Giai đoạn 2<br><i>Hợp nhất Baseline</i></td><td>Hoàn thiện Services, 4 Design Patterns, hợp nhất vào <code>main</code> (<code>a0d970e</code>, 93/93 test đạt)</td><td>Dapper PG16 + Redis Cache-aside + Newman 24/24 + Docker 5/5 healthy</td><td>Hoàn thiện đủ 8 màn hình, Vitest 26/26 + Playwright E2E 1/1 đạt</td><td><input type="checkbox" data-k="W2" data-g="Lộ trình" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>Giai đoạn 3<br><i>Nghiệm thu 4 người</i></td><td>4 thành viên bổ sung Unit Test nâng Coverage ≥ 55%, chốt báo cáo Word <code>IN4211</code></td><td>Hồi quy bảo mật HTTP, xác nhận GitHub Actions CI xanh, chốt báo cáo Word <code>IN4533</code></td><td>Kiểm tra Responsive, đo Lighthouse, thu đủ 12 minh chứng, chốt báo cáo Word <code>IN4529</code> &amp; Demo</td><td><input type="checkbox" data-k="W3" data-g="Lộ trình"></td></tr>
  </table>
</div>
`
});
