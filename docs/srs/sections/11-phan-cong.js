window.registerSrsSection({
  id: "s11",
  code: "11",
  title: "Phân công 4 người",
  heading: "11. Phân công 4 thành viên theo 4 luồng dọc (3 môn)",
  file: "11-phan-cong.js",
  html: `
<div class="note"><b>Nguyên tắc phân công sau khi hợp nhất <code>main</code> (<code>a0d970e</code>):</b> Cả 4 thành viên cùng tham gia giải quyết trọn vẹn cả 3 học phần (<code>IN4211</code> · <code>IN4533</code> · <code>IN4529</code>) theo <b>4 luồng nghiệp vụ dọc</b> để đảm bảo mỗi người đều có commit thực tế ở cả Backend lẫn Frontend, nắm vững code khi vấn đáp và không đụng file nhau.</div>
<div class="tw">
  <table>
    <tr><th>Thành viên &amp; Nhánh</th><th>Môn IN4211 (OOP)</th><th>Môn IN4533 (Back End)</th><th>Môn IN4529 (Front End)</th></tr>
    <tr>
      <td><b>1. Đinh Lê Anh Khoa</b><br><i>Team Lead</i><br><code>member/khoa-core-auth</code></td>
      <td><code>ConfHub.Domain/**</code>, <code>DbSeeder</code>, <code>GlobalExceptionHandler</code>, <code>AuthService</code>, Unit Test Domain/Arch/Auth.</td>
      <td><code>Argon2PasswordHasher</code>, <code>JwtTokenService</code>, <code>/auth/me</code>, <code>/auth/logout</code>, Rate Limit &amp; ForwardedHeaders.</td>
      <td><code>app/</code>, <code>shared/</code>, Axios Refresh Interceptor, Guards, màn <code>/login</code> &amp; <code>/register</code>, Vitest Auth, Lighthouse.</td>
    </tr>
    <tr>
      <td><b>2. Nguyễn Hoàng Thái Kiệt</b><br><code>member/kiet-papers-data</code></td>
      <td><code>PaperService</code> (CRUD, lọc/phân trang, chống IDOR <code>403</code>), Decorator <code>LoggingPaperRepository</code>, Unit Test Papers.</td>
      <td><code>ConfHubDbContext</code> (Fluent API, Indexes), PostgreSQL 16 Migrations, <code>Ef*Repository</code>, khởi tạo DB sạch.</td>
      <td><code>features/conferences/</code>, <code>features/papers/</code> (màn <code>/conferences</code> &amp; <code>/papers</code>), Vitest Paper, Responsive.</td>
    </tr>
    <tr>
      <td><b>3. Nguyễn Trung Kiên</b><br><code>member/kien-assign-devops</code></td>
      <td><code>ReviewAssignmentService</code> (COI <code>400</code>, tối đa 2 PB <code>409</code>, link 1 lần), Factory <code>NotificationServiceFactory</code>, Unit Test Assign.</td>
      <td><code>HmacInvitationTokenService</code>, <code>UsersController</code>, Nginx, Docker Compose 5 containers, Newman 24/24 &amp; GitHub Actions CI.</td>
      <td><code>features/invitations/</code> (màn <code>/papers/:id/assign</code> &amp; <code>/invitations/respond</code>), Vitest Invitations.</td>
    </tr>
    <tr>
      <td><b>4. Lăng Quang Thái</b><br><code>member/thai-review-reports</code></td>
      <td><code>ReviewService</code> (ẩn danh tác giả, tự chốt kết quả), Observer &amp; Strategy (CSV/JSON), Unit Test Review/Export.</td>
      <td><code>DapperPaperReportQuery</code> (PostgreSQL 16 SQL thuần) &amp; Redis 7 Cache-aside (Hit/Miss, TTL, Invalidation 2 API).</td>
      <td><code>features/reviews/</code>, <code>features/reports/</code>, <code>e2e/</code> (màn <code>/papers/:id/blind</code> &amp; <code>/reports</code>, Playwright E2E).</td>
    </tr>
  </table>
</div>
<p class="meta">Chi tiết quy trình Git và hướng dẫn cập nhật tiến độ xem tại <code>docs/HUONG_DAN_VA_PHAN_CONG.md</code>.</p>
`
});
