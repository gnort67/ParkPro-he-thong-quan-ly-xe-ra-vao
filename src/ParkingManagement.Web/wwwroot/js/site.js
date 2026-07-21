// ==========================================================================
// ParkPro - site.js
// Xử lý sidebar responsive, ghi nhớ tùy chọn người dùng (localStorage),
// toast thông báo, hộp thoại xác nhận xóa.
// ==========================================================================

(function () {
  "use strict";

  const STORAGE_KEYS = {
    sidebarCollapsed: "parkpro.sidebarCollapsed",
    pageSize: "parkpro.pageSize",
    tableDensity: "parkpro.tableDensity",
  };

  const sidebar = document.getElementById("sidebar");
  const mainWrapper = document.getElementById("main-wrapper");
  const btnCollapse = document.getElementById("btn-toggle-collapse");
  const btnMobileOpen = document.getElementById("btn-toggle-mobile");
  const overlay = document.getElementById("sidebar-overlay");

  // ---- Khôi phục trạng thái sidebar thu gọn từ localStorage ----
  function applyCollapsedState() {
    const collapsed = localStorage.getItem(STORAGE_KEYS.sidebarCollapsed) === "1";
    if (!sidebar) return;
    if (collapsed) {
      sidebar.classList.add("collapsed");
    } else {
      sidebar.classList.remove("collapsed");
    }
  }
  applyCollapsedState();

  if (btnCollapse) {
    btnCollapse.addEventListener("click", function () {
      sidebar.classList.toggle("collapsed");
      const isCollapsed = sidebar.classList.contains("collapsed");
      localStorage.setItem(STORAGE_KEYS.sidebarCollapsed, isCollapsed ? "1" : "0");
    });
  }

  // ---- Mở / đóng sidebar trên mobile ----
  function openMobileSidebar() {
    sidebar.classList.add("mobile-open");
    if (overlay) overlay.classList.remove("hidden");
    document.body.style.overflow = "hidden";
  }
  function closeMobileSidebar() {
    sidebar.classList.remove("mobile-open");
    if (overlay) overlay.classList.add("hidden");
    document.body.style.overflow = "";
  }
  if (btnMobileOpen) {
    btnMobileOpen.addEventListener("click", openMobileSidebar);
  }
  if (overlay) {
    overlay.addEventListener("click", closeMobileSidebar);
  }
  window.closeMobileSidebar = closeMobileSidebar;

  // ---- Ghi nhớ kích thước trang (page size) cho các danh sách ----
  document.querySelectorAll("[data-page-size-select]").forEach(function (select) {
    const saved = localStorage.getItem(STORAGE_KEYS.pageSize);
    if (saved && !select.dataset.noRestore) {
      select.value = saved;
    }
    select.addEventListener("change", function () {
      localStorage.setItem(STORAGE_KEYS.pageSize, select.value);
      select.form?.submit();
    });
  });

  // ---- Toast tự động ẩn ----
  document.querySelectorAll("[data-toast]").forEach(function (toast) {
    setTimeout(function () {
      toast.classList.add("opacity-0", "-translate-y-2");
      setTimeout(() => toast.remove(), 300);
    }, 4000);
  });

  // ---- Hộp thoại xác nhận xóa cho các form có data-confirm ----
  document.querySelectorAll("form[data-confirm]").forEach(function (form) {
    form.addEventListener("submit", function (e) {
      const message = form.getAttribute("data-confirm") || "Bạn có chắc chắn muốn thực hiện thao tác này?";
      if (!window.confirm(message)) {
        e.preventDefault();
      }
    });
  });

  // ---- Đóng dropdown khi click bên ngoài ----
  document.addEventListener("click", function (e) {
    document.querySelectorAll("[data-dropdown-menu]:not(.hidden)").forEach(function (menu) {
      const trigger = document.querySelector('[data-dropdown-trigger="' + menu.dataset.dropdownMenu + '"]');
      if (!menu.contains(e.target) && trigger && !trigger.contains(e.target)) {
        menu.classList.add("hidden");
      }
    });
  });

  document.querySelectorAll("[data-dropdown-trigger]").forEach(function (trigger) {
    trigger.addEventListener("click", function (e) {
      e.stopPropagation();
      const target = document.querySelector('[data-dropdown-menu="' + trigger.dataset.dropdownTrigger + '"]');
      if (target) target.classList.toggle("hidden");
    });
  });

  // ---- Đồng hồ thời gian thực (nếu có phần tử #live-clock) ----
  const liveClock = document.getElementById("live-clock");
  if (liveClock) {
    function updateClock() {
      const now = new Date();
      liveClock.textContent = now.toLocaleString("vi-VN", {
        hour: "2-digit",
        minute: "2-digit",
        second: "2-digit",
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
      });
    }
    updateClock();
    setInterval(updateClock, 1000);
  }

  // ---- Ghi nhớ mật độ hiển thị bảng (compact / comfortable) ----
  const densityToggle = document.getElementById("btn-table-density");
  function applyDensity() {
    const density = localStorage.getItem(STORAGE_KEYS.tableDensity) || "comfortable";
    document.querySelectorAll(".data-table").forEach(function (table) {
      table.classList.toggle("density-compact", density === "compact");
    });
  }
  applyDensity();
  if (densityToggle) {
    densityToggle.addEventListener("click", function () {
      const current = localStorage.getItem(STORAGE_KEYS.tableDensity) || "comfortable";
      const next = current === "compact" ? "comfortable" : "compact";
      localStorage.setItem(STORAGE_KEYS.tableDensity, next);
      applyDensity();
    });
  }

  // ---- Auto-tính phí ước tính khi checkout (nếu có phần tử liên quan) ----
  // ---- Sắp xếp cột bảng dùng chung (điều hướng qua query string) ----
  window.parkproSort = function (field) {
    const url = new URL(window.location.href);
    const currentSortBy = url.searchParams.get("sortBy");
    const currentDir = url.searchParams.get("sortDir") || "asc";
    let newDir = "asc";
    if (currentSortBy === field) {
      newDir = currentDir === "asc" ? "desc" : "asc";
    }
    url.searchParams.set("sortBy", field);
    url.searchParams.set("sortDir", newDir);
    url.searchParams.set("page", "1");
    window.location.href = url.toString();
  };

  window.formatCurrency = function (value) {
    return new Intl.NumberFormat("vi-VN").format(value) + " đ";
  };
})();
