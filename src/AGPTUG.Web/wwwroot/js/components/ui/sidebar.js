/**
 * Control del Sidebar (Mobile Offcanvas & Desktop Collapse)
 */
export function initSidebar() {
  const appShell = document.querySelector("#appShell");
  const sidebar = document.querySelector(".app-sidebar");
  const sidebarToggle = document.querySelector("#sidebarToggle");

  if (!appShell || !sidebar || !sidebarToggle) return;

  const mobileBreakpoint = 767.98;

  const isMobile = () =>
    window.matchMedia(`(max-width: ${mobileBreakpoint}px)`).matches;

  const isMobileSidebarOpen = () =>
    appShell.classList.contains("sidebar-mobile-open");

  const updateButton = (isOpen) => {
    sidebarToggle.setAttribute("aria-expanded", String(isOpen));
    sidebarToggle.setAttribute(
      "aria-label",
      isOpen ? "Ocultar menú" : "Mostrar menú",
    );

    const icon = sidebarToggle.querySelector("i");
    if (icon) {
      icon.className = isOpen
        ? "bi bi-layout-sidebar-inset"
        : "bi bi-layout-sidebar";
    }
  };

  const closeMobileSidebar = () => {
    if (!isMobile()) return;
    appShell.classList.remove("sidebar-mobile-open");
    updateButton(false);
  };

  const toggleSidebar = () => {
    if (isMobile()) {
      const isOpen = appShell.classList.toggle("sidebar-mobile-open");
      updateButton(isOpen);
      return;
    }

    const isCollapsed = appShell.classList.toggle("sidebar-collapsed");
    updateButton(!isCollapsed);
  };

  /* Event Listeners */
  sidebarToggle.addEventListener("click", (event) => {
    event.stopPropagation();
    toggleSidebar();
  });

  /* Clic fuera en móviles */
  document.addEventListener("click", (event) => {
    if (!isMobile() || !isMobileSidebarOpen()) return;

    const clickedInsideSidebar = sidebar.contains(event.target);
    const clickedToggle = sidebarToggle.contains(event.target);

    if (!clickedInsideSidebar && !clickedToggle) {
      closeMobileSidebar();
    }
  });

  /* Tecla Escape */
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && isMobileSidebarOpen()) {
      closeMobileSidebar();
    }
  });

  /* Manejo de Resize */
  window.addEventListener("resize", () => {
    if (!isMobile()) {
      appShell.classList.remove("sidebar-mobile-open");
      updateButton(!appShell.classList.contains("sidebar-collapsed"));
      return;
    }

    appShell.classList.remove("sidebar-collapsed");
    updateButton(isMobileSidebarOpen());
  });
}
