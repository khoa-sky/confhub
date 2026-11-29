window.registerSrsSection({
  id: "s12",
  code: "12",
  title: "Lộ trình 3 tuần",
  heading: "12. Lộ trình 3 tuần",
  file: "12-lo-trinh.js",
  html: `
<div class="tw">
  <table>
    <tr><th>Mốc</th><th>OOP</th><th>BE</th><th>FE</th><th>Xong</th></tr>
    <tr><td>Tuần 1</td><td>OOP-1: Domain + <code>DbSeeder</code> → merge <code>main</code></td><td>BE-1: Argon2id/JWT/HMAC + 3 endpoint; BE-3: Nginx + Compose</td><td>FE-1: khung Vite, Router, Axios, Zustand, Login/Register</td><td><input type="checkbox" data-k="W1" data-g="Lộ trình"></td></tr>
    <tr><td>Tuần 2</td><td>OOP-2/3/4: Services, 4 patterns, unit test</td><td>BE-2: Dapper + Redis; BE-3: Postman + CI</td><td>FE-2/3/4: 6 màn còn lại (MSW mock nếu BE chưa xong)</td><td><input type="checkbox" data-k="W2" data-g="Lộ trình"></td></tr>
    <tr><td>Tuần 3</td><td>Merge <code>--no-ff</code>, <code>dotnet test</code>, báo cáo IN4211</td><td>Full compose, test cache, Newman, báo cáo IN4533</td><td>Nối API thật, Vitest + Playwright + Lighthouse, báo cáo IN4529</td><td><input type="checkbox" data-k="W3" data-g="Lộ trình"></td></tr>
  </table>
</div>
`
});
