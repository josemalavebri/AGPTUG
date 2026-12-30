// ======================================================
// IMPORTACIONES
// ======================================================

import loader from "../components/ui/feedback/loader.js";
import { initSidebar } from "../components/ui/navigation/sidebar.js";
import errorHandler from "../components/ui/feedback/errorHandlerComponent.js";
import sessionWatcher from "../auth/sessionWatcher.js";
import multiSelectChoices from "../components/ui/forms/multiSelectChoices.js";
import fieldRequirement from "../components/ui/forms/fieldRequirement.js";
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

const logApplicationStart = (pageName) => {
  const authenticatedLayout = Boolean(document.getElementById("appShell"));
  console.log("[AGPTUG sesión] Aplicación iniciada", {
    pagina: pageName ?? null,
    layoutAutenticado: authenticatedLayout,
  });
};

const initializeGlobalComponents = () => {
  loader.init();
  initSidebar();
  sessionWatcher.init();
  multiSelectChoices.init();
  fieldRequirement.init();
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
    return dependencies.handleError(null, {
      reason: result.reason ?? "initialization",
    });
  }

  return result;
};

// ======================================================
// INICIALIZACIÓN DE LA APLICACIÓN
// ======================================================

const handleInitializationError = (error, dependencies) => {
  return dependencies.handleError(error, { reason: "initialization" });
};

const initializeApplication = async () => {
  const dependencies = createDependencies();
  try {
    const pageName = getCurrentPage();
    logApplicationStart(pageName);
    initializeGlobalComponents();
    const pageResult = await loadPage(pageName, dependencies);
    return pageResult;
  } catch (error) {
    return handleInitializationError(error, dependencies);
  }
};

const initEvent = () => {
  document.addEventListener("DOMContentLoaded", initializeApplication);
  return true;
};

initEvent();
