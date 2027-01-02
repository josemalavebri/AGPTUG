import { formatMediumDateTime } from "../../../../utils/presentation/date.js";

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
  return Boolean(dom && dom.asignacionRevisor && dom.asignacionEstado && dom.asignacionFecha && dom.asignacionFechaFinalizacion);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getStatusClass = (context, estado) => {
  const classes = {
    Pendiente: "bg-secondary",
    Asignado: "bg-success",
    "Pendiente-Cambio-Asignacion": "bg-warning text-dark"
  };
  return classes[estado] ?? "bg-secondary";
};
// ======================================================
// RENDERIZADO
// ======================================================

const render = (context, asignacion) => {
  context.dom.asignacionRevisor.textContent = asignacion.revisor || "—";
  context.dom.asignacionEstado.textContent = asignacion.estadoAsignacion || "Sin estado";
  context.dom.asignacionEstado.className = `badge ${getStatusClass(context, asignacion.estadoAsignacion)}`;
  context.dom.asignacionFecha.textContent = formatMediumDateTime(asignacion.fechaAsignacion);
  context.dom.asignacionFechaFinalizacion.textContent = formatMediumDateTime(asignacion.fechaFinalizacion);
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
