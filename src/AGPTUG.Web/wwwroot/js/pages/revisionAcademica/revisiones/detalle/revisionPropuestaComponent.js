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
  return Boolean(dom && dom.propuestaId && dom.propuestaCiclo && dom.propuestaFechaRegistro && dom.propuestaEstado && dom.propuestaPiloto);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const formatDate = (context, date) => {
  if (!date)
    return "—";
  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
    timeStyle: "short"
  }).format(new Date(date));
};
// ======================================================
// RENDERIZADO
// ======================================================

const render = (context, propuesta) => {
  context.dom.propuestaId.textContent = propuesta.id;
  context.dom.propuestaCiclo.textContent = propuesta.cicloAcademico || "—";
  context.dom.propuestaFechaRegistro.textContent = formatDate(context, propuesta.fechaRegistro);
  context.dom.propuestaEstado.textContent = propuesta.activa ? "Activa" : "Inactiva";
  context.dom.propuestaEstado.className = propuesta.activa ? "text-success fw-medium" : "text-danger fw-medium";
  context.dom.propuestaPiloto.textContent = propuesta.pilotoId ? "Sí" : "No";
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError);
  return context;
};

export default { init, render, validateDom };
