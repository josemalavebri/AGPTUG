// ======================================================
// IMPORTACIONES
// ======================================================

import loader from "../components/ui/feedback/loader.js";
import { initSidebar } from "../components/ui/navigation/sidebar.js";
import errorHandler from "../components/ui/feedback/errorHandlerComponent.js";
import sessionWatcher from "../auth/sessionWatcher.js";
import { pages, publicPages } from "./routes.js";

// ======================================================
// DEPENDENCIAS Y COMPONENTES GLOBALES
// ======================================================

const createDependencies = () => {
  return {
    handleError: errorHandler.init({
      fallbackAlert: globalThis.window?.alert?.bind(globalThis.window),
    }),
  };
};

const getCurrentPage = () => {
  return document.getElementById("app")?.dataset.page;
};

const initializeGlobalComponents = () => {
  loader.init();
  initSidebar();
  sessionWatcher.init();
  return true;
};

// ======================================================
// CARGA DE LA PÁGINA
// ======================================================

const loadPage = async (pageName, dependencies) => {
  if (!pageName) return { success: true };

  const loadModule = pages[pageName];
  if (typeof loadModule !== "function") {
    if (publicPages.includes(pageName)) return { success: true };
    return dependencies.handleError(null, { reason: "initialization" });
  }

  const module = await loadModule();
  if (typeof module.default?.init !== "function") {
    return dependencies.handleError(null, { reason: "initialization" });
  }

  const result = await module.default.init(dependencies);
  if (result?.success === false && !result.handled) {
    return dependencies.handleError(null, { reason: result.reason ?? "initialization" });
  }

  return result;
};

// ======================================================
// INICIALIZACIÓN DE LA APLICACIÓN
// ======================================================

const initializeApplication = async () => {
  const dependencies = createDependencies();
  try {
    const pageName = getCurrentPage();
    console.log("[AGPTUG sesión] Aplicación iniciada", {
      pagina: pageName ?? null,
      layoutAutenticado: Boolean(document.getElementById("appShell")),
    });
    initializeGlobalComponents();
    return await loadPage(pageName, dependencies);
  } catch (error) {
    return dependencies.handleError(error, { reason: "initialization" });
  }
};

const initEvent = () => {
  document.addEventListener("DOMContentLoaded", initializeApplication);
  return true;
};

initEvent();
