window.registerSrsSection({
  id: "s2",
  code: "02",
  title: "Phạm vi",
  heading: "2. Phạm vi",
  file: "02-pham-vi.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Môn</th><th>Trong phạm vi</th><th>Ngoài phạm vi</th></tr>
    <tr>
      <td>IN4211 · OOP</td>
      <td>Clean Architecture 4 lớp; 21 endpoint gốc; xóa 39 <code>NotImplementedException</code> + <code>DbSeeder</code>; 4 Design Patterns; 3 luật ĐT19; xUnit + Moq, coverage 55–65%.</td>
      <td>10/13 endpoint mở rộng SRS v2.0 (sửa/đóng hội nghị, gửi lại/thu hồi lời mời, báo cáo chi tiết 1 bài…); bảng <code>audit_logs</code> (dùng Serilog); gửi Email/Slack thật; upload PDF thật (dùng <code>manuscriptUrl</code>).</td>
    </tr>
    <tr>
      <td>IN4533 · Back End</td>
      <td>3 endpoint UI bổ sung; Argon2id, JWT + Refresh Rotation, HMAC-SHA256, Rate Limiting, ProblemDetails; PostgreSQL 16 + EF Core + Dapper; Redis 7 (cache 2 API); Nginx; Docker Compose 5 container; 1 Postman Collection.</td>
      <td>Kafka/RabbitMQ; Testcontainers; concurrency stress test; API Versioning.</td>
    </tr>
    <tr>
      <td>IN4529 · Front End</td>
      <td>React 19 + TypeScript + Vite 8 + Tailwind v4 + React Router 8; Axios, TanStack Query v5, Zod 4, React Hook Form, Zustand; 8 màn hình; 4–6 test Vitest + MSW 3; 1 Playwright E2E; đo Lighthouse.</td>
      <td>Next.js/SSR/BFF; Dark Mode; i18n; biểu đồ cầu kỳ; 12–15 trang quản trị; ép coverage FE cao.</td>
    </tr>
  </table>
</div>
`
});
