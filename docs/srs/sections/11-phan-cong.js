window.registerSrsSection({
  id: "s11",
  code: "11",
  title: "Phân công & ranh giới",
  heading: "11. Phân công & ranh giới sở hữu",
  file: "11-phan-cong.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Người</th><th>Nhánh Git</th><th>Sở hữu chính</th></tr>
    <tr><td>OOP-1 (Lead)</td><td><code>feature/oop1-domain-core</code></td><td>Domain, <code>DbSeeder</code>, <code>GlobalExceptionHandler</code>, test kiến trúc.</td></tr>
    <tr><td>OOP-2</td><td><code>feature/oop2-auth-paper</code></td><td><code>AuthService</code>, <code>PaperService</code>, Decorator, Auth/Papers controllers.</td></tr>
    <tr><td>OOP-3</td><td><code>feature/oop3-blind-assignment</code></td><td><code>ReviewAssignmentService</code>, Factory, Invitations controller.</td></tr>
    <tr><td>OOP-4</td><td><code>feature/oop4-review-patterns</code></td><td><code>ReviewService</code>, Observer, Strategy, Reviews/Reports controller.</td></tr>
    <tr><td>BE-1</td><td><code>feature/be1-security-crypto</code></td><td>Argon2id, JWT, HMAC, <code>UsersController</code>, Rate Limiting/CORS.</td></tr>
    <tr><td>BE-2</td><td><code>feature/be2-db-dapper-redis</code></td><td>DbContext, EF repos, <code>DapperPaperReportQuery</code>, Redis.</td></tr>
    <tr><td>BE-3</td><td><code>feature/be3-infra-nginx-devops</code></td><td>Nginx, Docker Compose, Dockerfile, Postman, CI.</td></tr>
    <tr><td>FE-1 (Lead)</td><td><code>feature/fe1-core-auth</code></td><td><code>app/</code>, <code>shared/</code>, <code>features/auth/</code>, màn 1–2.</td></tr>
    <tr><td>FE-2</td><td><code>feature/fe2-conferences-papers</code></td><td><code>features/conferences/</code>, <code>papers/</code>, màn 3–4.</td></tr>
    <tr><td>FE-3</td><td><code>feature/fe3-chair-assignments</code></td><td><code>features/invitations/</code>, màn 5–6.</td></tr>
    <tr><td>FE-4</td><td><code>feature/fe4-blind-review-reports</code></td><td><code>features/reviews/</code>, <code>reports/</code>, <code>e2e/</code>, màn 7–8.</td></tr>
  </table>
</div>
<p class="meta">Mỗi nhóm sở hữu thư mục riêng; <code>EfRepositories.cs</code> và <code>DesignPatterns.cs</code> là hai file dùng chung giữa nhiều người — cần chia vùng rõ và merge thường xuyên.</p>
`
});
