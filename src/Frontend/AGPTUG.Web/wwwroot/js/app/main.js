import loader from "../components/ui/loader.js";
import logout from "../auth/logout.js";
import { initSidebar } from "../components/ui/sidebar.js";

import { pages } from "./routes.js";

const getCurrentPage = () => {
  return document.getElementById("app")?.dataset.page;
};

const initializeGlobalComponents = () => {
  loader.init();
  logout.init();
  initSidebar();
};

const loadPage = async (pageName) => {
  
  const loadModule = pages[pageName];

  if (!loadModule) {
    return;
  }

  try {
    const module = await loadModule();
    await module.default?.init?.();
  } catch (error) {
    console.error(`[SGTS] Error al cargar la página "${pageName}":`, error);
  }
};

const initializeApplication = async () => {
  const pageName = getCurrentPage();
  console.log("main.js cargado");

  initializeGlobalComponents();

  await loadPage(pageName);
};

document.addEventListener("DOMContentLoaded", initializeApplication);
