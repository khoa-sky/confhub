window.registerSrsSection({
  id: "s13",
  code: "13",
  title: "Kiểm thử & DoD",
  heading: "13. Kiểm thử & Definition of Done",
  file: "13-kiem-thu-dod.js",
  html: `
<h3>13.1 Chiến lược kiểm thử 5 tầng</h3>
<div class="tw">
  <table>
    <tr><th>Tầng</th><th>Công cụ</th><th>Phạm vi &amp; mục tiêu</th></tr>
    <tr><td>Unit (.NET)</td><td>xUnit + Moq</td><td>Domain, Services, 4 Patterns, Argon2id, HMAC (sửa 1 byte ⇒ fail, hết hạn ⇒ fail); nâng coverage từ 40,97% lên ≥ 55%.</td></tr>
    <tr><td>Tích hợp</td><td><code>WebApplicationFactory</code> + PostgreSQL/Redis Docker</td><td><code>/healthz</code>, ProblemDetails, Dapper PG16, Redis cache-aside Hit/Miss/Invalidation.</td></tr>
    <tr><td>API</td><td>Postman / Newman + GitHub Actions</td><td>Toàn luồng nghiệp vụ 24/24 assertions, hosted CI xanh 100%.</td></tr>
    <tr><td>Front End</td><td>Vitest + MSW</td><td>26 test: Auth/Guards, Submit Paper, COI 400, link dùng lại 409, Blind View, Reports.</td></tr>
    <tr><td>E2E &amp; UI</td><td>Playwright + Lighthouse</td><td>1 kịch bản trọn luồng chính trên API thật; đo Lighthouse &amp; kiểm tra Responsive.</td></tr>
  </table>
</div>

<h3>13.2 Definition of Done chung (Chốt trước khi nộp 3 môn)</h3>
<div class="tw">
  <table>
    <tr><td><input type="checkbox" data-k="D1" data-g="DoD" data-revision="2026-12-03-m1" checked></td><td>Mã nguồn ứng dụng không còn <code>NotImplementedException</code> (0 kết quả).</td></tr>
    <tr><td><input type="checkbox" data-k="D2" data-g="DoD"></td><td><code>dotnet test ConfHub.sln --collect:"XPlat Code Coverage"</code> ⇒ 100% pass, Coverage ≥ 55%.</td></tr>
    <tr><td><input type="checkbox" data-k="D3" data-g="DoD" data-revision="2026-12-03-m1" checked></td><td><code>docker compose up -d --build</code> ⇒ 5 container healthy; <code>localhost:8080</code> (UI) và <code>/swagger</code> truy cập được.</td></tr>
    <tr><td><input type="checkbox" data-k="D4" data-g="DoD"></td><td>Front End trên bản tích hợp cuối: <code>npm run lint</code>, <code>typecheck</code>, <code>test</code>, Playwright E2E và GitHub Actions CI đều xanh.</td></tr>
    <tr><td><input type="checkbox" data-k="D5" data-g="DoD"></td><td>Demo 5–10 phút chạy trơn tru theo kịch bản UAT trên DB khởi tạo mới.</td></tr>
    <tr><td><input type="checkbox" data-k="D6" data-g="DoD"></td><td>Đủ 12 ảnh minh chứng (<code>docs/minh-chung/</code>) và 3 cuốn Báo cáo Word (<code>IN4211</code>, <code>IN4533</code>, <code>IN4529</code>) hoàn thiện.</td></tr>
  </table>
</div>

<h3>13.3 Kịch bản nghiệm thu toàn luồng (UAT — Đã đạt tự động qua Newman 24/24 &amp; Playwright 1/1 trên baseline)</h3>
<div class="tw">
  <table>
    <tr><th>Bước</th><th>Hành động</th><th>Kết quả mong đợi</th><th>Người trình diễn</th><th>Xong</th></tr>
    <tr><td>U1</td><td>Author đăng nhập, nộp bài mới.</td><td><code>201 Created</code></td><td>Kiệt</td><td><input type="checkbox" data-k="U1" data-g="UAT" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>U2</td><td>Chair phân công <code>reviewer.dthu@dthu.edu.vn</code> (cùng Đại học Đồng Tháp).</td><td>Lỗi <code>400</code> COI</td><td>Kiên</td><td><input type="checkbox" data-k="U2" data-g="UAT" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>U3</td><td>Chair phân công <code>reviewer1@ctu.edu.vn</code> và <code>reviewer2@hcmut.edu.vn</code>; thử người thứ 3.</td><td>2 link mời 1 lần; người thứ 3 ⇒ <code>409</code></td><td>Kiên</td><td><input type="checkbox" data-k="U3" data-g="UAT" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>U4</td><td>Reviewer mở link lần 1, rồi bấm lại lần 2.</td><td>Lần 1 <code>200</code> (Accepted); lần 2 <code>409</code></td><td>Kiên</td><td><input type="checkbox" data-k="U4" data-g="UAT" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>U5</td><td>Reviewer xem Blind View và nộp điểm 1–5.</td><td>Không lộ tác giả; đủ 2 phản biện ⇒ tự chốt Accepted/Rejected</td><td>Thái</td><td><input type="checkbox" data-k="U5" data-g="UAT" data-revision="2026-12-03-m1" checked></td></tr>
    <tr><td>U6</td><td>Chair vào <code>/reports</code>, tải CSV và JSON.</td><td>Dữ liệu Dapper (Redis cache), 2 file tải thành công</td><td>Thái</td><td><input type="checkbox" data-k="U6" data-g="UAT" data-revision="2026-12-03-m1" checked></td></tr>
  </table>
</div>
`
});
