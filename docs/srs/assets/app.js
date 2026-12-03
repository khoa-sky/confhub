(function () {
  const STORAGE_KEY = "confhub-spec-v2";
  const THEME_KEY = "confhub-spec-theme";
  const sections = window.SRS_SECTIONS || [];

  const tabListEl = document.getElementById("tabList");
  const contentPanelEl = document.getElementById("contentPanel");
  const contentScrollEl = document.getElementById("contentScroll");
  const tabSearchEl = document.getElementById("tabSearch");
  const prevBtn = document.getElementById("prevBtn");
  const nextBtn = document.getElementById("nextBtn");
  const pagerHint = document.getElementById("pagerHint");
  const sidebarEl = document.getElementById("sidebar");
  const backdropEl = document.getElementById("sidebarBackdrop");
  const openSidebarBtn = document.getElementById("openSidebar");
  const closeSidebarBtn = document.getElementById("closeSidebar");
  const themeToggleBtn = document.getElementById("themeToggle");
  const printBtn = document.getElementById("printBtn");
  const resetProgressBtn = document.getElementById("resetProgressBtn");

  let activeId = null;
  let state = loadState();
  let mermaidSeq = 0;

  // Quét trước toàn bộ checkbox (data-k, data-g) từ mọi file phụ để bảng Tiến độ luôn chính xác 100%
  const sectionCheckboxes = {};
  const allCheckboxes = [];
  const sourceDefaults = {};
  const seenKeys = new Set();

  sections.forEach(function (sec) {
    const tmp = document.createElement("div");
    tmp.innerHTML = sec.html;
    const items = Array.from(tmp.querySelectorAll("input[data-k]")).map(function (cb) {
      if (cb.dataset.revision) {
        sourceDefaults[cb.dataset.k] = { checked: cb.defaultChecked, revision: cb.dataset.revision };
      }
      return {
        key: cb.dataset.k,
        group: cb.dataset.g || "Khác",
        member: cb.dataset.member || "",
        course: cb.dataset.course || "",
        excludeProgress: cb.dataset.excludeProgress === "true"
      };
    });
    const countedItems = items.filter(function (item) { return !item.excludeProgress; });
    sectionCheckboxes[sec.id] = Array.from(new Map(countedItems.map(function (item) { return [item.key, item]; })).values());
    countedItems.forEach(function (it) {
      if (!seenKeys.has(it.key)) {
        seenKeys.add(it.key);
        allCheckboxes.push(it);
      }
    });
  });
  applySourceDefaults();

  function applySourceDefaults() {
    const revisions = state._sourceRevisions || {};
    Object.keys(sourceDefaults).forEach(function (key) {
      const source = sourceDefaults[key];
      if (revisions[key] !== source.revision) state[key] = source.checked;
      revisions[key] = source.revision;
    });
    state._sourceRevisions = revisions;
    saveState();
  }

  function loadState() {
    try {
      const saved = JSON.parse(localStorage.getItem(STORAGE_KEY) || "{}");
      return saved && typeof saved === "object" && !Array.isArray(saved) ? saved : {};
    } catch (e) {
      return {};
    }
  }

  function saveState() {
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
    } catch (e) {}
  }

  // ===== Theme Sáng / Tối =====
  function initTheme() {
    const saved = localStorage.getItem(THEME_KEY);
    if (saved === "dark" || saved === "light") {
      document.documentElement.setAttribute("data-theme", saved);
    }
  }

  function isDarkTheme() {
    const attr = document.documentElement.getAttribute("data-theme");
    if (attr === "dark") return true;
    if (attr === "light") return false;
    return !!(window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches);
  }

  if (themeToggleBtn) {
    themeToggleBtn.addEventListener("click", function () {
      const next = isDarkTheme() ? "light" : "dark";
      document.documentElement.setAttribute("data-theme", next);
      try {
        localStorage.setItem(THEME_KEY, next);
      } catch (e) {}
      renderMermaidInPanel();
    });
  }

  // ===== Tính toán tiến độ toàn dự án =====
  function computeProgress() {
    const groups = {};
    const members = {};
    const courses = {};
    const total = [0, 0];
    allCheckboxes.forEach(function (item) {
      if (!groups[item.group]) groups[item.group] = [0, 0];
      groups[item.group][1]++;
      total[1]++;
      const isDone = !!state[item.key];
      if (isDone) {
        groups[item.group][0]++;
        total[0]++;
      }
      if (item.member) {
        if (!members[item.member]) members[item.member] = [0, 0];
        members[item.member][1]++;
        if (isDone) members[item.member][0]++;
      }
      if (item.course) {
        if (!courses[item.course]) courses[item.course] = [0, 0];
        courses[item.course][1]++;
        if (isDone) courses[item.course][0]++;
      }
    });
    return { groups: groups, members: members, courses: courses, total: total };
  }

  function updateSidebarOverallProgress() {
    const prog = computeProgress();
    const done = prog.total[0];
    const total = prog.total[1];
    const pct = total ? Math.round((done * 100) / total) : 0;

    const pctEl = document.getElementById("sidebarPct");
    const barEl = document.getElementById("sidebarBar");
    const countEl = document.getElementById("sidebarCount");
    if (pctEl) pctEl.textContent = pct + "%";
    if (barEl) barEl.style.width = pct + "%";
    if (countEl) countEl.textContent = done + " / " + total + " mục hoàn thành";
  }

  function updateProgressCardsIfVisible() {
    const cardsEl = document.getElementById("cards");
    const memberCardsEl = document.getElementById("memberCards");
    if (!cardsEl && !memberCardsEl) return;

    const prog = computeProgress();
    function makeCard(name, pair) {
      const p = pair[1] ? Math.round((pair[0] * 100) / pair[1]) : 0;
      return (
        '<div class="card">' +
        "<b>" + name + "</b>" +
        '<div class="pct">' + p + "%</div>" +
        '<span class="meta">' + pair[0] + "/" + pair[1] + " mục</span>" +
        '<div class="bar"><i style="width:' + p + '%"></i></div>' +
        "</div>"
      );
    }

    if (memberCardsEl) {
      let mHtml = "";
      [
        ["Khoa", "Đinh Lê Anh Khoa (Lead)"],
        ["Kiệt", "Nguyễn Hoàng Thái Kiệt"],
        ["Kiên", "Nguyễn Trung Kiên"],
        ["Thái", "Lăng Quang Thái"]
      ].forEach(function (pair) {
        if (prog.members[pair[0]]) mHtml += makeCard(pair[1], prog.members[pair[0]]);
      });
      [
        ["IN4211", "Việc môn IN4211 (OOP)"],
        ["IN4533", "Việc môn IN4533 (BE)"],
        ["IN4529", "Việc môn IN4529 (FE)"]
      ].forEach(function (pair) {
        if (prog.courses[pair[0]]) mHtml += makeCard(pair[1], prog.courses[pair[0]]);
      });
      memberCardsEl.innerHTML = mHtml;
    }

    if (!cardsEl) return;
    let html = makeCard("Tổng thể", prog.total);
    [
      ["OOP", "Nhóm OOP · IN4211"],
      ["BE", "Nhóm BE · IN4533"],
      ["FE", "Nhóm FE · IN4529"],
      ["Công việc", "Todo dự án"],
      ["Lộ trình", "Lộ trình"],
      ["UAT", "Nghiệm thu UAT"],
      ["DoD", "Definition of Done"]
    ].forEach(function (pair) {
      if (prog.groups[pair[0]]) {
        html += makeCard(pair[1], prog.groups[pair[0]]);
      }
    });

    cardsEl.innerHTML = html;
  }

  function updateTaskSummaries() {
    contentPanelEl.querySelectorAll("[data-task-summary]").forEach(function (summary) {
      const list = document.getElementById(summary.dataset.taskSummary);
      if (!list) return;
      const keys = new Set(Array.from(list.querySelectorAll("input[data-k]")).map(function (cb) { return cb.dataset.k; }));
      const done = Array.from(keys).filter(function (key) { return !!state[key]; }).length;
      summary.textContent = done + " / " + keys.size + " việc đã tick";
    });
  }

  // ===== Render danh sách tab cột trái =====
  function renderTabs(filterText) {
    const q = (filterText || "").trim().toLowerCase();
    tabListEl.innerHTML = "";

    sections.forEach(function (sec) {
      const searchable = (sec.code + " " + sec.title + " " + (sec.file || "")).toLowerCase();
      if (q && searchable.indexOf(q) === -1) return;

      const btn = document.createElement("button");
      btn.type = "button";
      btn.className = "tab-btn" + (sec.id === activeId ? " active" : "");
      btn.setAttribute("role", "tab");
      btn.setAttribute("aria-selected", sec.id === activeId ? "true" : "false");
      btn.dataset.id = sec.id;

      const items = sectionCheckboxes[sec.id] || [];
      let badgeHtml = "";
      if (items.length > 0) {
        const done = items.filter(function (i) { return !!state[i.key]; }).length;
        const allDone = done === items.length;
        badgeHtml =
          '<span class="tab-badge' + (allDone ? " done" : "") + '">' +
          (allDone ? "✓ " : "") + done + "/" + items.length +
          "</span>";
      }

      btn.innerHTML =
        '<span class="tab-code">' + sec.code + "</span>" +
        '<span class="tab-title">' + sec.title + "</span>" +
        badgeHtml;

      btn.addEventListener("click", function () {
        selectSection(sec.id, true);
        closeMobileSidebar();
      });

      tabListEl.appendChild(btn);
    });
  }

  // ===== Render nội dung cột phải =====
  function selectSection(id, updateHash) {
    const idx = sections.findIndex(function (s) { return s.id === id; });
    if (idx === -1) return;

    const sec = sections[idx];
    activeId = sec.id;

    if (updateHash) {
      try {
        history.replaceState(null, "", "#" + sec.id);
      } catch (e) {
        window.location.hash = sec.id;
      }
    }

    const fileBadge = sec.file
      ? '<span class="file-pill" title="Chỉnh sửa mục này tại file phụ này">sections/' + sec.file + "</span>"
      : "";

    contentPanelEl.innerHTML =
      '<div class="section-header-bar">' +
      "<h2>" + sec.heading + "</h2>" +
      fileBadge +
      "</div>" +
      sec.html;

    contentPanelEl.querySelectorAll("[data-task-jump]").forEach(function (link) {
      link.addEventListener("click", function (event) {
        event.preventDefault();
        const target = document.getElementById(link.dataset.taskJump);
        if (target) target.scrollIntoView({ behavior: "smooth", block: "start" });
      });
    });

    // Gắn sự kiện checkbox cho các ô tick trong tab hiện tại
    const boxes = contentPanelEl.querySelectorAll("input[data-k]");
    boxes.forEach(function (cb) {
      cb.checked = !!state[cb.dataset.k];
      cb.addEventListener("change", function () {
        state[cb.dataset.k] = cb.checked;
        boxes.forEach(function (other) {
          if (other.dataset.k === cb.dataset.k) other.checked = cb.checked;
        });
        saveState();
        updateTaskSummaries();
        updateSidebarOverallProgress();
        updateProgressCardsIfVisible();
        renderTabs(tabSearchEl ? tabSearchEl.value : "");
      });
    });

    // Cập nhật tiến độ & tab active
    updateProgressCardsIfVisible();
    updateTaskSummaries();
    updateSidebarOverallProgress();
    renderTabs(tabSearchEl ? tabSearchEl.value : "");

    // Cập nhật nút Trước / Tiếp
    prevBtn.disabled = idx <= 0;
    nextBtn.disabled = idx >= sections.length - 1;
    prevBtn.textContent = idx > 0 ? "← " + sections[idx - 1].title : "← Mục trước";
    nextBtn.textContent = idx < sections.length - 1 ? sections[idx + 1].title + " →" : "Mục tiếp →";
    pagerHint.textContent = "Mục " + (idx + 1) + " / " + sections.length;

    // Cuộn lên đầu khung phải
    if (contentScrollEl) contentScrollEl.scrollTop = 0;

    // Render sơ đồ Mermaid nếu tab có sơ đồ
    renderMermaidInPanel();
  }

  // ===== Render Mermaid diagram (tuần tự để tránh xung đột parser khi có nhiều sơ đồ) =====
  async function renderMermaidInPanel() {
    if (typeof window.mermaid === "undefined") return;
    const pres = Array.from(contentPanelEl.querySelectorAll("pre.mermaid"));
    if (!pres.length) return;

    const dark = isDarkTheme();
    window.mermaid.initialize({
      startOnLoad: false,
      securityLevel: "strict",
      theme: dark ? "dark" : "default"
    });

    for (let i = 0; i < pres.length; i++) {
      const pre = pres[i];
      const src = pre.getAttribute("data-src") || pre.textContent.trim();
      pre.setAttribute("data-src", src);

      const oldMount = pre.previousElementSibling;
      if (oldMount && oldMount.classList.contains("mermaid-diagram")) {
        oldMount.remove();
      }

      const mount = document.createElement("div");
      mount.className = "mermaid-diagram";
      const renderId = "srs-mermaid-" + ++mermaidSeq;

      try {
        const res = await window.mermaid.render(renderId, src);
        mount.innerHTML = res.svg;
        pre.parentNode.insertBefore(mount, pre);
        pre.style.display = "none";
      } catch (e) {
        pre.style.display = "";
      }
    }
  }

  // ===== Điều hướng & sự kiện phụ =====
  prevBtn.addEventListener("click", function () {
    const idx = sections.findIndex(function (s) { return s.id === activeId; });
    if (idx > 0) selectSection(sections[idx - 1].id, true);
  });

  nextBtn.addEventListener("click", function () {
    const idx = sections.findIndex(function (s) { return s.id === activeId; });
    if (idx >= 0 && idx < sections.length - 1) selectSection(sections[idx + 1].id, true);
  });

  if (tabSearchEl) {
    tabSearchEl.addEventListener("input", function () {
      renderTabs(tabSearchEl.value);
    });
  }

  function openMobileSidebar() {
    sidebarEl.classList.add("open");
    backdropEl.classList.add("open");
  }

  function closeMobileSidebar() {
    sidebarEl.classList.remove("open");
    backdropEl.classList.remove("open");
  }

  if (openSidebarBtn) openSidebarBtn.addEventListener("click", openMobileSidebar);
  if (closeSidebarBtn) closeSidebarBtn.addEventListener("click", closeMobileSidebar);
  if (backdropEl) backdropEl.addEventListener("click", closeMobileSidebar);

  if (printBtn) {
    printBtn.addEventListener("click", function () {
      window.print();
    });
  }

  if (resetProgressBtn) {
    resetProgressBtn.addEventListener("click", function () {
      if (!confirm("Xóa tick cá nhân và khôi phục tiến độ đã xác nhận trong repository?")) return;
      state = {};
      applySourceDefaults();
      selectSection(activeId, false);
    });
  }

  window.addEventListener("hashchange", function () {
    const hashId = window.location.hash.replace(/^#/, "");
    if (hashId && sections.some(function (s) { return s.id === hashId; })) {
      selectSection(hashId, false);
    }
  });

  // ===== Khởi chạy =====
  initTheme();
  const initialHash = window.location.hash.replace(/^#/, "");
  const initialId =
    sections.some(function (s) { return s.id === initialHash; })
      ? initialHash
      : (sections[0] ? sections[0].id : null);

  if (initialId) {
    selectSection(initialId, false);
  }
})();
