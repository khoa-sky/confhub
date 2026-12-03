(function () {
  // Cập nhật status/label/evidence và revision riêng task khi có kết quả mới.
  // done là hoàn thành mốc trong title; xong trên nhánh không đồng nghĩa đã nghiệm thu.
  const tasks = [
  {
    "id": "domain-audit",
    "owner": "OOP-1",
    "title": "Rà soát Domain, seeder, kiến trúc và ProblemDetails",
    "status": "done",
    "label": "Đã kiểm tra trên nhánh",
    "evidence": "Agent báo 24/24 test; coverage riêng nhánh 46,09% chưa đạt 55%. Không sửa code mới.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "auth-paper",
    "owner": "OOP-2",
    "title": "Hoàn thiện auth/paper và quyền Blind View trên nhánh",
    "status": "done",
    "label": "Xong trên nhánh",
    "evidence": "973a395 · 52/52 test trên nhánh; chỉ assignment Accepted được xem Blind View.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "assign-tests",
    "owner": "OOP-3",
    "title": "Kiểm chứng COI, tối đa 2 reviewer và lời mời một lần",
    "status": "done",
    "label": "Xong trên nhánh",
    "evidence": "667f4a5 · 11 test riêng; 35/35 test toàn nhánh.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "review-tests",
    "owner": "OOP-4",
    "title": "Kiểm chứng điểm, chốt kết quả, privacy, Observer và Strategy",
    "status": "done",
    "label": "Xong trên nhánh",
    "evidence": "f472a6a · thêm 7 test; bộ test trên nhánh 35/35 đạt.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "security",
    "owner": "BE-1",
    "title": "Hoàn thiện crypto, me/logout, rate limit và proxy tin cậy",
    "status": "done",
    "label": "Đã kiểm chứng trên baseline riêng",
    "evidence": "3d2b76f · sửa trust-all, chỉ thêm proxy cấu hình hợp lệ, chống spoofing; 6 test proxy đạt. Bản ghép 1094c2a: .NET 93/93. HTTP thật: login/me 200 đúng user, logout 204, refresh đã revoke trả 401. Nginx IP được chỉ định qua Compose. Chưa merge main.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "data",
    "owner": "BE-2",
    "title": "Kiểm chứng PostgreSQL migration, repository và seed trên bản tích hợp",
    "status": "done",
    "label": "Đạt mức bản nền nội bộ",
    "evidence": "df2eda9 đã ghép vào 1094c2a. PostgreSQL16 + migration/seed khởi động API healthy; Newman/E2E đọc/ghi bài, assignment, reviews và reports thành công. Live Dapper PG16 1/1 đạt; không xóa DB demo.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "dapper",
    "owner": "BE-2",
    "title": "Sửa Dapper COUNT Int64/Int32 và kiểm thử PostgreSQL thật",
    "status": "done",
    "label": "Đã kiểm chứng trên baseline cuối",
    "evidence": "df2eda9 + baseline 1094c2a: Dapper PG16 live 1/1 đạt, Newman 24/24 và E2E 1/1 đạt. Report/CSV/JSON đều 200, không còn lỗi COUNT bigint/int.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "redis",
    "owner": "BE-2",
    "title": "Hoàn thiện cache-aside cho đúng 2 API hội nghị và báo cáo",
    "status": "done",
    "label": "Đã kiểm chứng trên baseline cuối",
    "evidence": "df2eda9 + 1094c2a: live Redis 4/4 đạt; cache-aside đúng hai API, TTL 1800 giây, invalidation sau DB commit; API hội nghị miss rồi hit (keyspace_hits 51→52), report generation 15→23 sau thay đổi. Cache vắng không làm fail health.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "docker",
    "owner": "BE-3",
    "title": "Chạy đủ 5 container healthy và UI/Swagger/Health qua Nginx",
    "status": "done",
    "label": "5/5 healthy trên bản nền",
    "evidence": "03/12: baseline 1094c2a chạy bằng project confhub-be3 tại localhost:8080, đủ API/frontend/Nginx/PostgreSQL/Redis healthy. Proxy API tin đúng IP Nginx qua TRUSTED_PROXY_IP; giữ nguyên volumes. Đây là kết quả kiểm tra, không giám sát liên tục.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "ci-config",
    "owner": "BE-3",
    "title": "Hoàn thiện cấu hình CI, Postman và hướng dẫn tái hiện",
    "status": "done",
    "label": "Xong trên nhánh",
    "evidence": "4fbe4ce · actionlint đạt; gate coverage/E2E giữ lỗi thực. Chưa xác nhận hosted CI xanh.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "newman",
    "owner": "BE-3",
    "title": "Chạy Newman toàn luồng đạt đủ assertion",
    "status": "done",
    "label": "24/24 đạt trên baseline cuối",
    "evidence": "1094c2a: Newman 23 requests, 24 assertions, 0 lỗi, exit 0; COI/max2, link replay, privacy, tự chốt Accepted, report và CSV/JSON đều đạt. Sau đó smoke me/logout/revoked refresh đạt.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "fe-core",
    "owner": "FE-1",
    "title": "Hoàn thiện auth/core, guards, proxy và frontend Docker build",
    "status": "done",
    "label": "Xong trên nhánh",
    "evidence": "03/12: 0b96744 hòa giải main và conflict .dockerignore bằng hợp các ignore. Lint/typecheck, 19/19 Vitest, production/Docker build đạt trên FE-1. Đã ghép vào baseline-integration-20261203, chưa merge main.",
    "revision": "2026-12-03-r1"
  },
  {
    "id": "fe-stack",
    "owner": "FE-1",
    "title": "Thống nhất phiên bản frontend với tài liệu phạm vi",
    "status": "pending",
    "label": "Chưa chốt",
    "evidence": "Vite/Router/Zod/MSW lệch stack đã chốt; cần quyết định trước khi nâng major.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "fe-papers",
    "owner": "FE-2",
    "title": "Tích hợp FE-1 và kiểm chứng conferences/papers CRUD, lọc/phân trang",
    "status": "done",
    "label": "Đã đồng bộ và kiểm tra trên nhánh",
    "evidence": "03/12: fast-forward local main fe1da12 vào FE-2 không conflict; working tree sạch. Typecheck, lint riêng/toàn FE, papers 2/2, Vitest toàn nhánh 9/9 và production build đạt. Không cần sửa code hoặc tạo commit mới; E2E bản ghép vẫn chờ kiểm chứng.",
    "revision": "2026-12-03-r1"
  },
  {
    "id": "fe-invite",
    "owner": "FE-3",
    "title": "Kiểm chứng UI phân công, copy link, accept/decline và lỗi 400/409",
    "status": "done",
    "label": "Xong trên nhánh",
    "evidence": "191c65d · 6/6 test riêng, 13/13 toàn nhánh; typecheck/ESLint đạt. Chưa nghiệm thu riêng FE-3 với API thật.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "fe-review",
    "owner": "FE-4",
    "title": "Kiểm chứng Blind View, gửi điểm, reports và tải file bằng test",
    "status": "done",
    "label": "Xong trên nhánh",
    "evidence": "705717e · 4/4 test riêng, 12/12 toàn nhánh; typecheck/ESLint đạt. Chưa chứng minh export API thật đạt.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "e2e",
    "owner": "FE-4 + BE-3",
    "title": "Chạy trọn kịch bản Playwright với API thật",
    "status": "done",
    "label": "1/1 đạt trên baseline cuối",
    "evidence": "1094c2a: Playwright live localhost:8080 đạt 1/1 trong 11 giây sau proxy BE-1; COI/max2, invitation replay, Blind View, 2 review, Accepted và tải CSV/JSON đều đạt.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "coverage",
    "owner": "OOP + BE",
    "title": "Đạt coverage ít nhất 55% trên baseline tích hợp",
    "status": "blocked",
    "label": "40,97% — đợt tiếp theo",
    "evidence": "1094c2a Release: .NET 93/93 đạt; Cobertura root 1364/3329 dòng = 40,97%. Chưa đạt 55%. Người dùng duyệt bản nền nội bộ trước, để nâng coverage ở đợt 4 người tiếp theo; giữ nguyên gate CI.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "integration",
    "owner": "Lead",
    "title": "Review và tích hợp các commit đã xác minh vào main",
    "status": "pending",
    "label": "Baseline sẵn sàng, chưa merge main",
    "evidence": "khoa-sky/baseline-integration-20261203 tại 1094c2a đã ghép feature và hòa giải conflict test auth giữ đủ 15 test, tổng 93 test backend đạt. Chưa merge hoặc push main; chờ Lead duyệt mốc nền và giao đợt tiếp.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "regression",
    "owner": "Cả nhóm",
    "title": "Chạy toàn bộ kiểm tra cuối trên cùng baseline",
    "status": "pending",
    "label": "Baseline đạt; chưa đủ DoD cuối",
    "evidence": "1094c2a: Release .NET 93/93, live Dapper/Redis 5/5, frontend lint/typecheck/Vitest 26/26/build, Newman 24/24, E2E 1/1 đều đạt. Chưa đủ nghiệm thu cuối vì coverage 40,97% <55%, Lighthouse/hồ sơ/hosted CI còn lại.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "ci-green",
    "owner": "BE-3",
    "title": "Xác nhận GitHub Actions xanh trên bản tích hợp",
    "status": "pending",
    "label": "Chưa xác nhận",
    "evidence": "Có workflow; chưa có minh chứng hosted CI xanh, không bỏ qua gate lỗi.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "privacy",
    "owner": "OOP + BE + FE",
    "title": "Nghiệm thu phân quyền, token, blind privacy và ProblemDetails qua HTTP",
    "status": "pending",
    "label": "Cần hồi quy",
    "evidence": "Kiểm tra JWT/refresh/replay, Author/Reviewer/Chair, IDOR, confidential comments, 400/401/403/404/409/429.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "chair-policy",
    "owner": "Lead + BE-1 + OOP-2",
    "title": "Chốt chính sách đăng ký public với vai trò Chair",
    "status": "pending",
    "label": "Cần quyết định",
    "evidence": "Ghi rõ chính sách và kiểm thử; không tự đổi hợp đồng API.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "responsive",
    "owner": "FE-4 + FE-1",
    "title": "Kiểm tra desktop/mobile, accessibility và Lighthouse",
    "status": "pending",
    "label": "Chưa có minh chứng",
    "evidence": "Chưa đo Lighthouse; cần ảnh và kết quả trên bản tích hợp.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "docs",
    "owner": "Lead + cả nhóm",
    "title": "Đồng bộ README, API contract, SRS và hướng dẫn chạy",
    "status": "pending",
    "label": "Chưa hoàn tất",
    "evidence": "Sửa thông tin/link lỗi thời theo hành vi cuối cùng.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "evidence",
    "owner": "Cả nhóm",
    "title": "Thu thập minh chứng cho 3 môn",
    "status": "pending",
    "label": "Chưa đủ",
    "evidence": "Git, tests/coverage, Docker/Swagger/Redis, Newman/CI, responsive/Blind View/E2E/Lighthouse.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "reports",
    "owner": "Cả nhóm",
    "title": "Hoàn thiện báo cáo IN4211/IN4533/IN4529 và đóng góp cá nhân",
    "status": "pending",
    "label": "Chưa hoàn tất",
    "evidence": "Nội dung, kết quả kiểm thử và minh chứng tương ứng từng môn.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "demo",
    "owner": "Cả nhóm",
    "title": "Demo toàn luồng 5–10 phút trên môi trường khởi tạo mới",
    "status": "pending",
    "label": "Chưa nghiệm thu",
    "evidence": "Nộp bài → COI/max2 → lời mời một lần → 2 review → tự chốt → reports/CSV/JSON.",
    "revision": "2026-12-02-r1"
  },
  {
    "id": "tracking",
    "owner": "Lead",
    "title": "Duy trì todo dự án, theo ngày và nhật ký tại index",
    "status": "done",
    "label": "Đã cập nhật bản bàn giao",
    "evidence": "Index có 30 việc dự án, ngày 02/12 và 12 việc ngày 03/12. Lưu commit/test/blocker, phân biệt bản nền nội bộ và DoD cuối; đã kiểm tra checkbox đồng bộ/persistence/reset/không đếm lặp. Quy tắc cập nhật nằm trong AGENTS.md.",
    "revision": "2026-12-03-final"
  },
  {
    "id": "baseline-ready",
    "owner": "Lead + các vai trò",
    "title": "Chốt bản nền tối thiểu đã kiểm thử để Lead chuẩn bị merge main",
    "status": "done",
    "label": "Sẵn sàng bàn giao",
    "evidence": "Baseline 1094c2a: .NET 93/93, FE 26/26 + lint/typecheck/build, live DB/cache 5/5, Newman 24/24, E2E 1/1 và 5 container healthy. Toàn bộ sửa dùng model free (đổi Nemotron sang Hy4 khi review chưa đạt); không cần Codex/Anti worker. Coverage 40,97%, Lighthouse/báo cáo/hosted CI dành đợt sau. Không merge main.",
    "revision": "2026-12-03-final"
  }
];
  const days = [{
    date: "2026-12-03",
    title: "Hôm nay · 03/12/2026",
    objective: "Chốt bản nền chạy được: BE-1 sửa auth/proxy; BE-2 xác minh Dapper/Redis; FE-1 xử lý conflict; FE-2 đồng bộ nền; kiểm thử bản tích hợp riêng, chưa merge main. Coverage/Lighthouse/hồ sơ hoàn thiện ở đợt sau.",
    taskIds: ["security","data","dapper","redis","fe-core","fe-papers","docker","newman","e2e","regression","tracking","baseline-ready"]
  }, {
    date: "2026-12-02",
    title: "Kế hoạch · 02/12/2026",
    objective: "Kiểm chứng baseline, sửa lỗi chặn demo, hoàn thiện Redis/Dapper và chuẩn bị tích hợp.",
    taskIds: ["domain-audit","auth-paper","assign-tests","review-tests","security","data","dapper","redis","docker","ci-config","newman","fe-core","fe-stack","fe-papers","fe-invite","fe-review","e2e","coverage","integration","tracking"]
  }];
  const updatedAt = "03/12/2026 11:06 (UTC+7)";
  const escapeHtml = value => String(value).replace(/[&<>"']/g, character => ({
    "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
  })[character]);
  const taskMap = new Map(tasks.map(task => [task.id, task]));

  function renderTasks(items, listId) {
    return '<p class="task-count" data-task-summary="' + listId + '" aria-live="polite"></p>' +
      '<ul class="task-list" id="' + listId + '">' + items.map(task =>
        '<li class="task-item">' +
        '<label class="task-check"><input type="checkbox" data-k="TASK_' + task.id +
        '" data-g="Công việc" data-revision="' + escapeHtml(task.revision) + '"' +
        (task.status === "done" ? ' checked' : '') + '><span>' + escapeHtml(task.title) + '</span></label>' +
        '<div class="task-detail"><span class="task-owner">' + escapeHtml(task.owner) + '</span> ' +
        '<span class="task-status task-status-' + task.status + '">' + escapeHtml(task.label) + '</span>' +
        '<p>' + escapeHtml(task.evidence) + '</p></div></li>'
      ).join("") + '</ul>';
  }

  window.registerSrsSection({
    id: "s0", code: "00", title: "Tiến độ & Todo",
    heading: "0. Tiến độ & Todo toàn dự án", file: "00-tien-do.js",
    html: `
<p class="meta">Cập nhật: ${updatedAt}. Nguồn: commit, báo cáo kiểm thử từng worktree và kết quả BE-3. Bảng không tự giám sát agent/container.</p>
<div class="note"><b>Cách đọc:</b> Tick sẵn là mốc có bằng chứng trong repository. “Xong trên nhánh” vẫn chờ review/tích hợp; chỉ tick nghiệm thu khi chạy đạt trên cùng baseline. Tick thủ công chỉ lưu trên trình duyệt này. Khi agent cập nhật revision của việc, trạng thái mới từ repository được áp dụng lại.</div>
<nav class="task-jumps" aria-label="Đi đến danh sách công việc"><a href="#project-tasks" data-task-jump="project-tasks">Todo toàn dự án</a><a href="#daily-tasks" data-task-jump="daily-tasks">Todo theo ngày</a><a href="#work-log" data-task-jump="work-log">Nhật ký & blocker</a></nav>
<section id="project-tasks"><h3>Todo toàn dự án</h3>
<p class="meta">Một việc xuất hiện ở cả ngày và dự án dùng chung dấu tick, không đếm lặp trong tổng checklist.</p>
${renderTasks(tasks, "project-task-list")}</section>
<section id="daily-tasks"><h3>Todo theo ngày</h3>
<p class="note">03/12: đã hoàn tất mức bản nền tối thiểu theo phê duyệt. Run model free run_c1afc0e47942 đã chốt BE-1/BE-2/BE-3/FE-1/FE-2 và baseline tích hợp 1094c2a. Đã push cả 11 feature và nhánh khoa-sky/baseline-integration-20261203; fetch xác nhận tất cả ahead/behind 0/0. Kiểm thử bản hợp nhất đạt; không merge hoặc push main. Chờ Lead giao đợt 4 người tiếp theo; coverage 55%, Lighthouse, báo cáo và hosted CI vẫn chưa nghiệm thu.</p>
${days.map(day => '<details class="day-plan" open><summary>' + escapeHtml(day.title) + '</summary><p>' + escapeHtml(day.objective) + '</p>' + renderTasks(day.taskIds.map(id => taskMap.get(id)), 'day-' + day.date) + '</details>').join("")}</section>
<section id="work-log"><h3>Nhật ký · 03/12/2026</h3><p>03/12/2026 11:06: chốt baseline nội bộ 1094c2a trên nhánh khoa-sky/baseline-integration-20261203, chưa merge main. .NET 93/93, frontend 26/26 + lint/typecheck/build, DB/cache live 5/5, Newman 24/24, E2E 1/1 và 5 container healthy. Conflict test auth giữ cả OOP-2/BE-1; proxy trust-all bị review từ chối và đã sửa bằng model free khác. Coverage 1364/3329 = 40,97%, giữ nguyên gate55; Lighthouse/hồ sơ/hosted CI dành đợt tiếp. Nguồn ứng dụng cuối không còn NotImplementedException.</p><p>10:13: merge-tree kiểm tra không đổi nhánh: OOP-2/3/4, BE-3, FE-3/4 merge tuần tự vào main không conflict. FE-1 conflict add/add tại frontend/.dockerignore. BE-1/2, OOP-1, FE-2 không có commit mới ngoài main; BE-1/2 còn sửa dở. Main local đang hơn origin/main 40 commit; các sửa tài liệu index còn chưa commit. Chưa merge, chưa chạy test bản hợp nhất, chưa xác nhận CI xanh.</p><p>Đã push atomic thành công cả 11 nhánh feature lên GitHub; fetch xác nhận ahead/behind = 0/0 cho từng nhánh. Không merge hoặc push main. File chưa commit vẫn ở máy, không được đưa lên remote.</p><p>10:00: fetch GitHub thành công. Cả 11 nhánh feature có remote nhưng đều còn commit local chưa push; BE-1/BE-2/FE-1 còn file chưa commit. Chỉ kiểm tra, chưa push.</p><h3>Nhật ký · 02/12/2026</h3><ul>
<li>7/11 worktree có commit mới: OOP-2/3/4, BE-3, FE-1/3/4. Đây là số nhánh có commit, không phải tỷ lệ hoàn thành dự án.</li>
<li>23:23: Docker 5/5 healthy; BE-3 báo UI/Swagger/Health trả 200. Main ở fe1da12, chưa tích hợp commit hôm nay.</li>
<li>Newman 21/24 assertion đạt; E2E 0/1, dừng tại reports 500. BE-2 có bản sửa Dapper nhưng chưa commit/xác minh trên stack này.</li>
<li>Coverage baseline BE-3 35,48% (1116/3145 dòng), mục tiêu ≥55%; 46/46 backend test đạt. Số liệu nhánh khác không thay kết quả tích hợp.</li>
<li>BE-1: logout còn NotImplementedException, proxy IP cần rà soát. FE-2 cần đồng bộ FE-1 rồi kiểm thử lại.</li>
<li>Bổ sung bảng theo dõi: 29 task dự án, 20 task ngày 02/12; kiểm tra tick đồng bộ, persistence, reset và đếm không lặp trong Orca browser đạt. Tiến độ bảng này lưu trong repository, các sửa nghiệp vụ hôm nay vẫn chờ tích hợp.</li>
</ul><p><b>Tiếp theo:</b> Lead review bản nền 1094c2a → tự quyết định merge main → chia nhánh đợt 4 người → nâng coverage ≥55%, kiểm thử bổ sung, Lighthouse, minh chứng, báo cáo và demo. Không tự mở thêm công việc ngoài bản nền đã duyệt.</p>
<p class="meta">Minh chứng: commit 4fbe4ce và infra/postman/README.md tại nhánh feature/be3-infra-nginx-devops. <a href="../KIEM_THU_VA_MINH_CHUNG.md">Checklist nghiệm thu 3 môn</a>.</p></section>
<details><summary>Checklist yêu cầu SRS hiện có</summary><p class="meta">Các thẻ đếm mục checklist đã tick; không phải phần trăm nghiệm thu hoặc chất lượng phần mềm.</p><div class="cards" id="cards"></div></details>
`
  });
})();
