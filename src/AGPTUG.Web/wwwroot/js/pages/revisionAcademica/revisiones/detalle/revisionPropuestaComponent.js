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
  return Boolean(dom && dom.propuestaId && dom.propuestaCiclo && dom.propuestaFechaRegistro && dom.propuestaEstado && dom.propuestaPiloto);
};
// ======================================================
// RENDERIZADO
// ======================================================

const render = (context, propuesta) => {
  context.dom.propuestaId.textContent = propuesta.id;
  context.dom.propuestaCiclo.textContent = propuesta.cicloAcademico || "—";
  context.dom.propuestaFechaRegistro.textContent = formatMediumDateTime(propuesta.fechaRegistro);
  context.dom.propuestaEstado.textContent = propuesta.activa ? "Activa" : "Inactiva";
  context.dom.propuestaEstado.className = propuesta.activa ? "text-success fw-medium" : "text-danger fw-medium";
  context.dom.propuestaPiloto.textContent = propuesta.propuestaPilotoAntecedenteId ? "Sí" : "No";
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
