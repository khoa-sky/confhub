window.registerSrsSection({
  id: "s13",
  code: "13",
  title: "Kiểm thử & DoD",
  heading: "13. Kiểm thử & Definition of Done",
  file: "13-kiem-thu-dod.js",
  html: `
<h3>13.1 Chiến lược</h3>
<div class="tw">
  <table>
    <tr><th>Tầng</th><th>Công cụ</th><th>Phạm vi</th></tr>
    <tr><td>Unit (.NET)</td><td>xUnit + Moq</td><td>Domain, services, Argon2id, HMAC (sửa 1 byte ⇒ fail, hết hạn ⇒ fail); coverage 55–65%.</td></tr>
    <tr><td>Tích hợp</td><td><code>WebApplicationFactory</code> + PostgreSQL Docker</td><td><code>/healthz</code>, ProblemDetails, các luồng API chính.</td></tr>
    <tr><td>API</td><td>Postman / Newman + GitHub Actions</td><td>Toàn luồng nghiệp vụ, CI xanh 100%.</td></tr>
    <tr><td>Front End</td><td>Vitest + MSW 3</td><td>4–6 test: Login/401, Submit Paper, COI 400, link dùng lại 409, Blind View.</td></tr>
    <tr><td>E2E</td><td>Playwright</td><td>1 kịch bản trọn luồng chính; đo Lighthouse.</td></tr>
  </table>
</div>

<h3>13.2 Definition of Done chung</h3>
<div class="tw">
  <table>
    <tr><td><input type="checkbox" data-k="D1" data-g="DoD"></td><td><code>grep -r "NotImplementedException" --include=*.cs .</code> ⇒ 0 kết quả.</td></tr>
    <tr><td><input type="checkbox" data-k="D2" data-g="DoD"></td><td><code>dotnet test ConfHub.sln --collect:"XPlat Code Coverage"</code> ⇒ 100% pass, coverage ≥ 55%.</td></tr>
    <tr><td><input type="checkbox" data-k="D3" data-g="DoD"></td><td><code>docker compose up -d --build</code> ⇒ 5 container healthy; <code>localhost:8080</code> (UI) và <code>/swagger</code> truy cập được.</td></tr>
    <tr><td><input type="checkbox" data-k="D4" data-g="DoD"></td><td>Front End: <code>npm run lint</code>, <code>typecheck</code>, <code>test</code> và 1 Playwright E2E đều xanh.</td></tr>
    <tr><td><input type="checkbox" data-k="D5" data-g="DoD"></td><td>Demo 5–10 phút chạy trơn tru theo kịch bản UAT bên dưới.</td></tr>
    <tr><td><input type="checkbox" data-k="D6" data-g="DoD"></td><td>Ba báo cáo Word (IN4211, IN4533, IN4529) hoàn thiện.</td></tr>
  </table>
</div>

<h3>13.3 Kịch bản nghiệm thu (UAT)</h3>
<div class="tw">
  <table>
    <tr><th>Bước</th><th>Hành động</th><th>Kết quả mong đợi</th><th>Xong</th></tr>
    <tr><td>U1</td><td>Author đăng nhập, nộp bài mới.</td><td><code>201 Created</code></td><td><input type="checkbox" data-k="U1" data-g="UAT"></td></tr>
    <tr><td>U2</td><td>Chair phân công <code>reviewer.dthu@dthu.edu.vn</code> (cùng Đại học Đồng Tháp).</td><td>Lỗi <code>400</code> COI</td><td><input type="checkbox" data-k="U2" data-g="UAT"></td></tr>
    <tr><td>U3</td><td>Chair phân công <code>reviewer1@ctu.edu.vn</code> và <code>reviewer2@hcmut.edu.vn</code>; thử người thứ 3.</td><td>2 link mời 1 lần; người thứ 3 ⇒ <code>409</code></td><td><input type="checkbox" data-k="U3" data-g="UAT"></td></tr>
    <tr><td>U4</td><td>Reviewer mở link lần 1, rồi lần 2.</td><td>Lần 1 <code>200</code> (Accepted); lần 2 <code>409</code></td><td><input type="checkbox" data-k="U4" data-g="UAT"></td></tr>
    <tr><td>U5</td><td>Reviewer xem Blind View và nộp điểm 1–5.</td><td>Không lộ tác giả; đủ 2 phản biện ⇒ tự chốt Accepted/Rejected</td><td><input type="checkbox" data-k="U5" data-g="UAT"></td></tr>
    <tr><td>U6</td><td>Chair vào <code>/reports</code>, tải CSV và JSON.</td><td>Dữ liệu Dapper (Redis cache), 2 file tải thành công</td><td><input type="checkbox" data-k="U6" data-g="UAT"></td></tr>
  </table>
</div>
`
});
