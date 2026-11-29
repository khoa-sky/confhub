window.registerSrsSection({
  id: "s10",
  code: "10",
  title: "Kiến trúc & Patterns",
  heading: "10. Kiến trúc",
  file: "10-kien-truc.js",
  html: `
<pre class="mermaid">flowchart LR
U["Trình duyệt :8080"] --> N["Nginx (BE)"]
N -->|"/*"| F["Frontend React 19 + Vite 8 (FE)"]
N -->|"/api/* , /swagger"| A["ConfHub.API .NET 10<br/>Domain, Application: OOP<br/>Infrastructure, Security: BE"]
A --> P[("PostgreSQL 16")]
A --> R[("Redis 7")]</pre>

<h3>Design Patterns (IN4211)</h3>
<div class="tw">
  <table>
    <tr><th>Pattern</th><th>Hiện thực</th><th>Phụ trách</th><th>Xong</th></tr>
    <tr><td>Decorator</td><td><code>LoggingPaperRepository</code></td><td>OOP-2</td><td><input type="checkbox" data-k="P1" data-g="OOP"></td></tr>
    <tr><td>Factory</td><td><code>NotificationServiceFactory</code> (Email, Console, Slack)</td><td>OOP-3</td><td><input type="checkbox" data-k="P2" data-g="OOP"></td></tr>
    <tr><td>Observer</td><td><code>AuditLogReviewObserver</code>, <code>AuthorDecisionEmailObserver</code></td><td>OOP-4</td><td><input type="checkbox" data-k="P3" data-g="OOP"></td></tr>
    <tr><td>Strategy</td><td><code>CsvReportExportStrategy</code>, <code>JsonReportExportStrategy</code></td><td>OOP-4</td><td><input type="checkbox" data-k="P4" data-g="OOP"></td></tr>
  </table>
</div>
`
});
