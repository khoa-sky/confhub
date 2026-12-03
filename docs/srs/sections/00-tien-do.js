(function () {
  // ============================================================================
  // HƯỚNG DẪN DÀNH CHO 4 THÀNH VIÊN KHI CẬP NHẬT TIẾN ĐỘ:
  // 1. Chỉ sửa bên trong KHỐI TÊN CỦA BẠN (Khoa / Kiệt / Kiên / Thái) để 0% xung đột Git.
  // 2. Đổi "status" ("pending" | "in_progress" | "blocked" | "done"), "label", "evidence".
  // 3. BẮT BUỘC tăng chuỗi "revision" của task vừa sửa (VD "2026-12-03-r1" -> "2026-12-04-r1")
  //    thì trình duyệt mới tự cập nhật lại dấu tick nguồn.
  // 4. Ghi thêm 1 dòng ngắn vào mảng nhật ký cá nhân (<ten>Logs) ngay dưới khối của bạn.
  // ============================================================================

  // ==================== KHỐI 1: ĐINH LÊ ANH KHOA (TEAM LEAD) ====================
  const khoaTasks = [
    {
      "id": "khoa-oop",
      "owner": "Khoa",
      "course": "IN4211",
      "title": "[IN4211] Rà soát Domain, DbSeeder, ProblemDetails, chính sách Chair & thêm Unit Test nâng Coverage ≥ 55%",
      "status": "pending",
      "label": "Đang mở trên main",
      "evidence": "Baseline a0d970e đạt 93/93 test, NotImplementedException = 0, nhưng tổng Coverage mới 40,97% (< 55%) và cần chốt chính sách đăng ký public vai trò Chair.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "khoa-be",
      "owner": "Khoa",
      "course": "IN4533",
      "title": "[IN4533] Hồi quy HTTP bảo mật Argon2id, JWT Rotation/Revoke, /auth/me, /auth/logout, Rate Limit & Proxy",
      "status": "pending",
      "label": "Cần nghiệm thu cuối",
      "evidence": "Baseline a0d970e đã ghép fix ForwardedHeaders tin cậy theo IP và test me/logout; cần chạy hồi quy cuối (401/403/429) trên bản tích hợp 4 người.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "khoa-fe",
      "owner": "Khoa",
      "course": "IN4529",
      "title": "[IN4529] Chốt phiên bản stack FE, rà soát khung app/shared, Guards, màn /login & /register, đo Lighthouse",
      "status": "pending",
      "label": "Cần chốt & đo Lighthouse",
      "evidence": "FE-1 đã pass 19/19 Vitest & Docker build trên baseline; còn cần thống nhất mô tả phiên bản package.json và đo Lighthouse tại localhost:8080.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "khoa-report",
      "owner": "Khoa",
      "course": "3 Môn",
      "title": "[3 Môn] Điều phối merge --no-ff, chụp 3 ảnh (git_fork, swagger, lighthouse), ghép 3 Báo cáo Word & dẫn Demo",
      "status": "pending",
      "label": "Chờ kết quả 4 luồng",
      "evidence": "Chụp IN4211_01_git_fork.png, IN4533_02_swagger.png, IN4529_04_lighthouse.png vào docs/minh-chung/; tổng hợp báo cáo và dẫn dắt Demo 5–10 phút.",
      "revision": "2026-12-03-r1"
    }
  ];

  const khoaLogs = [
    "03/12: Hợp nhất baseline a0d970e vào local main (0% conflict); chuẩn hóa bộ docs và chia 4 luồng dọc 3 môn cho 4 thành viên."
  ];
  // ==================== HẾT KHỐI 1 (KHOA) ====================


  // ==================== KHỐI 2: NGUYỄN HOÀNG THÁI KIỆT ====================
  const kietTasks = [
    {
      "id": "kiet-oop",
      "owner": "Kiệt",
      "course": "IN4211",
      "title": "[IN4211] Kiểm chứng PaperService (CRUD, lọc/phân trang, chống IDOR 403), Decorator & thêm Unit Test nâng Coverage",
      "status": "pending",
      "label": "Sẵn sàng nhận việc",
      "evidence": "Luồng Paper & LoggingPaperRepository đã hợp nhất tại a0d970e; cần bổ sung Unit Test các nhánh biên để kéo Coverage toàn dự án vượt 55%.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "kiet-be",
      "owner": "Kiệt",
      "course": "IN4533",
      "title": "[IN4533] Kiểm chứng ConfHubDbContext, Migrations, Ef*Repository & khởi tạo PostgreSQL 16 trắng mới hoàn toàn",
      "status": "pending",
      "label": "Cần kiểm chứng DB trắng",
      "evidence": "Cần xác nhận quy trình xóa sạch volume khởi tạo lại từ đầu (migrate + idempotent seed) chạy trơn tru 100% trước ngày Demo.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "kiet-fe",
      "owner": "Kiệt",
      "course": "IN4529",
      "title": "[IN4529] Kiểm chứng 2 màn /conferences & /papers với API thật, bổ sung Vitest Paper & kiểm tra Responsive",
      "status": "pending",
      "label": "Sẵn sàng nhận việc",
      "evidence": "Đã đồng bộ sạch trên baseline; cần kiểm chứng đầy đủ thao tác nộp/sửa/xóa/lọc bài trên UI localhost:8080 và kiểm tra Desktop/Mobile.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "kiet-report",
      "owner": "Kiệt",
      "course": "3 Môn",
      "title": "[3 Môn] Chụp 3 ảnh (dotnet_test, docker_ps, responsive) & viết phần Hội nghị/Bài báo/DB cho 3 Báo cáo Word",
      "status": "pending",
      "label": "Chưa thu minh chứng",
      "evidence": "Chụp IN4211_02_dotnet_test.png, IN4533_01_docker_ps.png, IN4529_01_responsive.png vào docs/minh-chung/ và hoàn thiện nội dung báo cáo 3 môn.",
      "revision": "2026-12-03-r1"
    }
  ];

  const kietLogs = [
    "03/12: Đã phân giao Luồng 2 (Hội nghị, Bài báo, Decorator, EF Core PG16 & UI Papers/Responsive) trên nền main a0d970e."
  ];
  // ==================== HẾT KHỐI 2 (KIỆT) ====================


  // ==================== KHỐI 3: NGUYỄN TRUNG KIÊN ====================
  const kienTasks = [
    {
      "id": "kien-oop",
      "owner": "Kiên",
      "course": "IN4211",
      "title": "[IN4211] Kiểm chứng ReviewAssignmentService (COI 400, max 2 PB 409, link 1 lần), Factory & thêm Unit Test nâng Coverage",
      "status": "pending",
      "label": "Sẵn sàng nhận việc",
      "evidence": "Luồng phân công & NotificationServiceFactory đã hợp nhất tại a0d970e; cần bổ sung Unit Test phủ thêm nhánh lỗi/factory để góp phần đạt Coverage ≥ 55%.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "kien-be",
      "owner": "Kiên",
      "course": "IN4533",
      "title": "[IN4533] Kiểm chứng HMAC Token, UsersController, Docker/Nginx, chạy Newman 24/24 & xác nhận GitHub Actions CI xanh",
      "status": "pending",
      "label": "Chờ xác nhận hosted CI xanh",
      "evidence": "Local Docker 5/5 healthy và Newman 24/24 đã đạt ở baseline; cần xác nhận hosted GitHub Actions CI xanh hoàn toàn sau khi đủ Coverage ≥ 55%.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "kien-fe",
      "owner": "Kiên",
      "course": "IN4529",
      "title": "[IN4529] Kiểm chứng 2 màn /papers/:id/assign & /invitations/respond với API thật (400 COI, 409 replay) & Vitest",
      "status": "pending",
      "label": "Cần nghiệm thu API thật",
      "evidence": "Unit test MSW 6/6 đã đạt trên nhánh trước đó; cần kiểm chứng trực tiếp thao tác phân công, copy link và bấm lại lần 2 qua Nginx :8080.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "kien-report",
      "owner": "Kiên",
      "course": "3 Môn",
      "title": "[3 Môn] Chụp 3 ảnh (problem_details_400_409, postman_ci, vitest_playwright) & viết phần Phân công/CI cho 3 Báo cáo Word",
      "status": "pending",
      "label": "Chưa thu minh chứng",
      "evidence": "Chụp IN4211_04_problem_details_400_409.png, IN4533_04_postman_ci.png, IN4529_03_vitest_playwright.png và viết nội dung tương ứng cho 3 báo cáo.",
      "revision": "2026-12-03-r1"
    }
  ];

  const kienLogs = [
    "03/12: Đã phân giao Luồng 3 (Phân công COI, Factory, HMAC, Docker/Nginx/Newman/CI & UI Invitations) trên nền main a0d970e."
  ];
  // ==================== HẾT KHỐI 3 (KIÊN) ====================


  // ==================== KHỐI 4: LĂNG QUANG THÁI ====================
  const thaiTasks = [
    {
      "id": "thai-oop",
      "owner": "Thái",
      "course": "IN4211",
      "title": "[IN4211] Kiểm chứng ReviewService (privacy, tự chốt kết quả), Observer, Strategy CSV/JSON & thêm Unit Test nâng Coverage",
      "status": "pending",
      "label": "Sẵn sàng nhận việc",
      "evidence": "ReviewService + Observer + Strategy đã hợp nhất tại a0d970e; cần kiểm tra kỹ ẩn ConfidentialCommentsForChair với Author và viết thêm Unit Test nâng Coverage ≥ 55%.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "thai-be",
      "owner": "Thái",
      "course": "IN4533",
      "title": "[IN4533] Kiểm chứng DapperPaperReportQuery trên PG16 & xuất bằng chứng Redis 7 Cache-aside (Hit/Miss, TTL, Invalidation)",
      "status": "pending",
      "label": "Cần lưu bằng chứng cache",
      "evidence": "Baseline a0d970e đã chạy đạt live Dapper PG16 1/1 và Redis 4/4 (TTL 1800s); cần tái hiện rõ log/redis-cli để đưa vào minh chứng nghiệm thu IN4533.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "thai-fe",
      "owner": "Thái",
      "course": "IN4529",
      "title": "[IN4529] Kiểm chứng 2 màn /papers/:id/blind & /reports (tải CSV/JSON thật) và giữ xanh Playwright E2E toàn luồng",
      "status": "pending",
      "label": "Cần hồi quy cuối",
      "evidence": "Playwright E2E 1/1 đã đạt trên baseline a0d970e; cần giữ xanh toàn luồng sau khi 4 thành viên bổ sung thay đổi cuối.",
      "revision": "2026-12-03-r1"
    },
    {
      "id": "thai-report",
      "owner": "Thái",
      "course": "3 Môn",
      "title": "[3 Môn] Chụp 3 ảnh (coverage, redis_cache, blind_view) & viết phần Blind Review/Dapper/Redis/E2E cho 3 Báo cáo Word",
      "status": "pending",
      "label": "Chưa thu minh chứng",
      "evidence": "Chụp IN4211_03_coverage.png (khi đạt ≥ 55%), IN4533_03_redis_cache.png, IN4529_02_blind_view.png và viết nội dung tương ứng cho 3 báo cáo.",
      "revision": "2026-12-03-r1"
    }
  ];

  const thaiLogs = [
    "03/12: Đã phân giao Luồng 4 (Blind Review, Observer/Strategy, Dapper/Redis & UI Reports/Playwright E2E) trên nền main a0d970e."
  ];
  // ==================== HẾT KHỐI 4 (THÁI) ====================


  // ==================== MỐC NỀN ĐÃ HỢP NHẤT VÀO MAIN (LỊCH SỬ BẢO LƯU) ====================
  const baselineTasks = [
    {
      "id": "baseline-main-merge",
      "owner": "Lead + Hệ thống",
      "course": "3 Môn",
      "title": "Hợp nhất --no-ff toàn bộ 11 nhánh nền tảng vào local main (commit a0d970e)",
      "status": "done",
      "label": "Đã tích hợp main",
      "evidence": "03/12 11:13 · commit a0d970e hợp nhất baseline 43ffd42/1094c2a vào main (0% conflict): .NET 93/93, FE Vitest 26/26 + lint/typecheck/build, Dapper/Redis live 5/5, Newman 24/24, Playwright E2E 1/1, Docker 5/5 healthy. Chưa phải nghiệm thu cuối (Coverage hiện 40,97% < 55%).",
      "revision": "2026-12-03-m1"
    }
  ];

  const memberGroups = [
    { id: "khoa", name: "1. Đinh Lê Anh Khoa (Team Lead)", branch: "member/khoa-core-auth", slice: "Core Domain, Auth/Security & Điều phối", tasks: khoaTasks, logs: khoaLogs },
    { id: "kiet", name: "2. Nguyễn Hoàng Thái Kiệt", branch: "member/kiet-papers-data", slice: "Hội nghị, Bài báo, Decorator & PostgreSQL", tasks: kietTasks, logs: kietLogs },
    { id: "kien", name: "3. Nguyễn Trung Kiên", branch: "member/kien-assign-devops", slice: "Phân công COI, Factory, HMAC & Docker/CI", tasks: kienTasks, logs: kienLogs },
    { id: "thai", name: "4. Lăng Quang Thái", branch: "member/thai-review-reports", slice: "Blind Review, Observer/Strategy, Dapper/Redis & E2E", tasks: thaiTasks, logs: thaiLogs }
  ];

  const allActiveTasks = [].concat(khoaTasks, kietTasks, kienTasks, thaiTasks);
  const taskMap = new Map([].concat(allActiveTasks, baselineTasks).map(task => [task.id, task]));

  const days = [
    {
      date: "2026-12-03-team",
      title: "Giai đoạn 4 thành viên (từ 03/12/2026 · trên nền main a0d970e)",
      objective: "Cả 4 thành viên cùng tham gia giải quyết trọn vẹn 3 môn (IN4211 + IN4533 + IN4529): đẩy Coverage từ 40,97% lên ≥ 55%, xác nhận GitHub Actions CI xanh, đo Lighthouse, chụp đủ 12 ảnh minh chứng, hoàn thiện 3 Báo cáo Word và tập dượt Demo 5–10 phút.",
      taskIds: allActiveTasks.map(t => t.id)
    }
  ];

  const updatedAt = "03/12/2026 11:20 (UTC+7)";
  const escapeHtml = value => String(value).replace(/[&<>"']/g, character => ({
    "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
  })[character]);

  function renderTasks(items, listId) {
    return '<p class="task-count" data-task-summary="' + listId + '" aria-live="polite"></p>' +
      '<ul class="task-list" id="' + listId + '">' + items.map(task =>
        '<li class="task-item">' +
        '<label class="task-check"><input type="checkbox" data-k="TASK_' + task.id +
        '" data-g="Công việc" data-member="' + escapeHtml(task.owner) +
        '" data-course="' + escapeHtml(task.course || "") +
        '" data-revision="' + escapeHtml(task.revision) + '"' +
        (task.status === "done" ? ' checked' : '') + '><span>' + escapeHtml(task.title) + '</span></label>' +
        '<div class="task-detail"><span class="task-owner">' + escapeHtml(task.owner) + '</span> ' +
        (task.course ? '<span class="task-status">' + escapeHtml(task.course) + '</span> ' : '') +
        '<span class="task-status task-status-' + task.status + '">' + escapeHtml(task.label) + '</span>' +
        '<p>' + escapeHtml(task.evidence) + '</p></div></li>'
      ).join("") + '</ul>';
  }

  window.registerSrsSection({
    id: "s0", code: "00", title: "Tiến độ & Todo",
    heading: "0. Bảng Điều Khiển Tiến Độ 4 Thành Viên (3 Học Phần)", file: "00-tien-do.js",
    html: `
<p class="meta">Cập nhật: ${updatedAt} · Nhánh <code>main</code> đã hợp nhất baseline tại <code>a0d970e</code>. Mỗi thành viên cập nhật tiến độ trực tiếp vào đúng khối tên mình trong <code>docs/srs/sections/00-tien-do.js</code> (xem <code>docs/HUONG_DAN_VA_PHAN_CONG.md</code>).</p>
<div class="note"><b>Cách đọc bảng này:</b> Mỗi thành viên đều có <b>4 đầu việc trải đều cả 3 môn</b> (<code>[IN4211]</code> · <code>[IN4533]</code> · <code>[IN4529]</code> · <code>[3 Môn]</code>). Khi thành viên đổi <code>status: "done"</code> kèm bằng chứng commit/test và tăng <code>revision</code> trong <code>00-tien-do.js</code>, trang này sẽ tự động cập nhật phần trăm.</div>

<nav class="task-jumps" aria-label="Đi đến danh sách công việc">
  <a href="#member-overview" data-task-jump="member-overview">Tổng quan 4 thành viên</a>
  <a href="#member-tasks" data-task-jump="member-tasks">Việc theo từng người</a>
  <a href="#daily-tasks" data-task-jump="daily-tasks">Kế hoạch đợt hiện tại</a>
  <a href="#work-log" data-task-jump="work-log">Nhật ký &amp; lịch sử</a>
</nav>

<section id="member-overview">
  <h3>Tiến độ trực tiếp theo từng thành viên &amp; môn học</h3>
  <div class="cards" id="memberCards"></div>
</section>

<section id="member-tasks">
  <h3>Công việc chi tiết của 4 thành viên (trên codebase đã merge <code>main</code>)</h3>
  ${memberGroups.map(m =>
    '<details class="day-plan" open><summary>' + escapeHtml(m.name) + ' — <code>' + escapeHtml(m.branch) + '</code></summary>' +
    '<p class="meta">Luồng dọc phụ trách: <b>' + escapeHtml(m.slice) + '</b></p>' +
    renderTasks(m.tasks, "member-list-" + m.id) +
    '</details>'
  ).join("")}
</section>

<section id="daily-tasks">
  <h3>Kế hoạch tổng hợp giai đoạn hoàn thiện &amp; nghiệm thu</h3>
  <p class="meta">Dùng chung dấu tick với danh sách từng người ở trên (không đếm lặp trong tổng checklist).</p>
  ${days.map(day =>
    '<details class="day-plan"><summary>' + escapeHtml(day.title) + '</summary><p>' + escapeHtml(day.objective) + '</p>' +
    renderTasks(day.taskIds.map(id => taskMap.get(id)), "day-" + day.date) +
    '</details>'
  ).join("")}
  <details class="day-plan">
    <summary>Mốc nền tảng đã hợp nhất vào main (commit a0d970e)</summary>
    ${renderTasks(baselineTasks, "baseline-merged-list")}
  </details>
</section>

<section id="work-log">
  <h3>Nhật ký cập nhật của 4 thành viên</h3>
  ${memberGroups.map(m =>
    '<h4>' + escapeHtml(m.name) + '</h4><ul>' +
    m.logs.map(line => '<li>' + escapeHtml(line) + '</li>').join("") +
    '</ul>'
  ).join("")}

  <details class="day-plan">
    <summary>Lịch sử tích hợp trước đó (02/12/2026 – 03/12/2026 · Bảo lưu nguyên trạng)</summary>
    <h4>03/12/2026</h4>
    <ul>
      <li>11:13: Hợp nhất <code>--no-ff</code> nhánh <code>khoa-sky/baseline-integration-20261203</code> (<code>43ffd42</code>) vào local <code>main</code> tại commit <code>a0d970e</code> với 0% conflict; working tree sạch.</li>
      <li>11:06: Chốt baseline nội bộ <code>1094c2a</code>: .NET 93/93, frontend Vitest 26/26 + lint/typecheck/build, PostgreSQL 16 + Redis 7 live 5/5, Newman 24/24, Playwright E2E 1/1 và Docker 5/5 healthy. Nguồn ứng dụng không còn <code>NotImplementedException</code>. Coverage đạt <code>40,97%</code> (1364/3329 dòng), giữ nguyên gate CI ≥ 55% cho đợt 4 thành viên.</li>
      <li>10:31: Đã push đầy đủ 11 nhánh feature khởi tạo và nhánh baseline tích hợp lên remote để lưu trữ minh chứng trước khi chuyển sang mô hình 4 thành viên.</li>
    </ul>
    <h4>02/12/2026</h4>
    <ul>
      <li>Kiểm chứng 7/11 nhánh có commit mới; Docker 5/5 healthy; Newman 21/24 (phát hiện lỗi Dapper COUNT Int64/Int32 và thiếu ForwardedHeaders — đã xử lý dứt điểm trong ngày 03/12).</li>
      <li>Triển khai bảng theo dõi tiến độ tại <code>docs/srs/index.html</code> với cơ chế đồng bộ checkbox, lưu localStorage và cập nhật theo <code>revision</code>.</li>
    </ul>
  </details>
</section>

<details><summary>Tổng hợp Checklist yêu cầu SRS hiện có</summary><p class="meta">Các thẻ đếm mục checklist đã tick trong toàn bộ các mục SRS 00–14.</p><div class="cards" id="cards"></div></details>
`
  });
})();
