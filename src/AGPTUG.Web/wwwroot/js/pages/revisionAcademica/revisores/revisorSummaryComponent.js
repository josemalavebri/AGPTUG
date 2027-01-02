// ======================================================
// IMPORTACIONES
// ======================================================
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.totalRevisoresElement && dom.totalAsignacionesElement && dom.totalRevisionesPendientesElement && dom.totalRevisionesEnProcesoElement);
};
// ======================================================
// RENDERIZADO
// ======================================================

const render = (context, revisores) => {
  const resumen = revisores.reduce((acc, revisor) => {
    acc.asignaciones += revisor.totalAsignaciones;
    acc.pendientes += revisor.revisionesPendientes;
    acc.enProceso += revisor.revisionesEnProceso;
    return acc;
  }, {
    asignaciones: 0,
    pendientes: 0,
    enProceso: 0
  });
  context.dom.totalRevisoresElement.textContent = revisores.length;
  context.dom.totalAsignacionesElement.textContent = resumen.asignaciones;
  context.dom.totalRevisionesPendientesElement.textContent = resumen.pendientes;
  context.dom.totalRevisionesEnProcesoElement.textContent = resumen.enProceso;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  return context;
};

export default { init, render, validateDom };
