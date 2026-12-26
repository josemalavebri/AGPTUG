import authService from "../../../services/auth/authService.js";
import alertUI from "../feedback/alert.js";

/**
 * Configuración
 */

const MOBILE_BREAKPOINT = 767.98;

const SELECTORS = {
  appShell: "#appShell",
  sidebar: ".app-sidebar",
  toggle: "#sidebarToggle",
  logout: "#logoutButton",
};

const CLASSES = {
  mobileOpen: "sidebar-mobile-open",
  desktopCollapsed: "sidebar-collapsed",
};

const ICONS = {
  open: "bi bi-layout-sidebar-inset",
  closed: "bi bi-layout-sidebar",
};

const LABELS = {
  open: "Ocultar menú",
  closed: "Mostrar menú",
};

/**
 * Control del Sidebar
 * Mobile Offcanvas & Desktop Collapse
 */

const setupSidebar = () => {
  const appShell = document.querySelector(SELECTORS.appShell);
  const sidebar = document.querySelector(SELECTORS.sidebar);
  const toggle = document.querySelector(SELECTORS.toggle);

  if (!appShell || !sidebar || !toggle) return;

  const mediaQuery = window.matchMedia(`(max-width: ${MOBILE_BREAKPOINT}px)`);

  // Estado

  const isMobile = () => mediaQuery.matches;

  const isMobileOpen = () => appShell.classList.contains(CLASSES.mobileOpen);

  const isDesktopCollapsed = () =>
    appShell.classList.contains(CLASSES.desktopCollapsed);

  // Interfaz

  const updateToggle = (isExpanded) => {
    toggle.setAttribute("aria-expanded", String(isExpanded));
    toggle.setAttribute("aria-label", isExpanded ? LABELS.open : LABELS.closed);

    const icon = toggle.querySelector("i");

    if (icon) {
      icon.className = isExpanded ? ICONS.open : ICONS.closed;
    }
  };

  // Estado del Sidebar

  const openMobile = () => {
    appShell.classList.add(CLASSES.mobileOpen);
    updateToggle(true);
  };

  const closeMobile = () => {
    appShell.classList.remove(CLASSES.mobileOpen);
    updateToggle(false);
  };

  const toggleMobile = () => {
    if (isMobileOpen()) {
      closeMobile();
      return;
    }

    openMobile();
  };

  const toggleDesktop = () => {
    appShell.classList.toggle(CLASSES.desktopCollapsed);
    updateToggle(!isDesktopCollapsed());
  };

  const toggleSidebar = () => {
    if (isMobile()) {
      toggleMobile();
      return;
    }

    toggleDesktop();
  };

  // Eventos

  const handleToggleClick = (event) => {
    event.stopPropagation();
    toggleSidebar();
  };

  const handleOutsideClick = (event) => {
    if (!isMobile() || !isMobileOpen()) return;

    const clickedInsideSidebar = sidebar.contains(event.target);
    const clickedToggle = toggle.contains(event.target);

    if (!clickedInsideSidebar && !clickedToggle) {
      closeMobile();
    }
  };

  const handleKeydown = (event) => {
    if (event.key === "Escape" && isMobileOpen()) {
      closeMobile();
    }
  };

  const handleBreakpointChange = (event) => {
    if (event.matches) {
      appShell.classList.remove(CLASSES.desktopCollapsed);
      updateToggle(isMobileOpen());
      return;
    }

    appShell.classList.remove(CLASSES.mobileOpen);
    updateToggle(!isDesktopCollapsed());
  };

  // Inicialización

  toggle.addEventListener("click", handleToggleClick);
  document.addEventListener("click", handleOutsideClick);
  document.addEventListener("keydown", handleKeydown);
  mediaQuery.addEventListener("change", handleBreakpointChange);

  handleBreakpointChange(mediaQuery);
};

/**
 * Cierre de sesión
 */

const initLogout = () => {
  const logoutButton = document.querySelector(SELECTORS.logout);

  if (!logoutButton) return;

  logoutButton.addEventListener("click", handleLogoutClick);
};

const handleLogoutClick = async (event) => {
  event.preventDefault();

  const confirmed = await alertUI.confirm({
    title: "Cerrar sesión",
    message: "¿Desea cerrar sesión?",
    confirmText: "Sí, cerrar sesión",
    cancelText: "Cancelar",
  });

  if (!confirmed) return;

  try {
    await authService.logout();

    window.location.href = "/Auth/Index";
  } catch (error) {
    if (error?.sessionExpired) return;

    const message = error?.userMessage || "No se pudo cerrar la sesión.";

    alertUI.toast(message, "warning");
  }
};

/**
 * Inicialización del componente
 */

export const initSidebar = () => {
  setupSidebar();
  initLogout();
};

export default {
  init: setupSidebar,
};
