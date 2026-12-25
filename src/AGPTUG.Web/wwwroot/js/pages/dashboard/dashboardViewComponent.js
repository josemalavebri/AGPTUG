// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => ({ dom, dependencies, onError, state: {} });

const initializeState = (context) => {
  context.state.elementos = {
    contenido: "#dashboardContenido",
    sinCiclo: "#sinCicloEmptyState",
    cicloNombre: "#cicloNombre",
    cicloFechas: "#cicloFechas",
    pilotosDisponibles: "#pilotosDisponibles",
    pilotosPorVencer: "#pilotosPorVencer",
    pilotosConvertidos: "#pilotosConvertidos",
    pilotosVencidos: "#pilotosVencidos",
    totalPropuestas: "#totalPropuestas",
    propuestasSinRevisor: "#propuestasSinRevisor",
    asignacionesPendientes: "#asignacionesPendientes",
    asignacionesCambio: "#asignacionesCambio",
    revisionesPendientes: "#revisionesPendientes",
    revisionesEnProceso: "#revisionesEnProceso",
    revisionesEstudiante: "#revisionesEstudiante",
    revisionesFinalizadas: "#revisionesFinalizadas"
  };
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => Boolean(dom?.appRoot);
// ======================================================
// HELPERS INTERNOS
// ======================================================

const formatDate = (context, date) => {
  if (!date)
    return "--/--/----";
  const [year, month, day] = date.split("-");
  if (year && month && day) {
    return `${day}/${month}/${year}`;
  }
  return date;
};
// ======================================================
// RENDERIZADO
// ======================================================

const setText = (context, selector, value) => {
  const element = context.dom.bySelector[selector];
  if (element) {
    element.textContent = value ?? 0;
  }
  return true;
};

const renderCiclo = (context, ciclo) => {
  setText(context, context.state.elementos.cicloNombre, ciclo.nombre);
  setText(context, context.state.elementos.cicloFechas, `${formatDate(context, ciclo.fechaInicio)} - ${formatDate(context, ciclo.fechaFin)}`);
};

const renderPilotos = (context, resumen) => {
  setText(context, context.state.elementos.pilotosDisponibles, resumen.pilotosDisponiblesParaConversion);
  setText(context, context.state.elementos.pilotosPorVencer, resumen.pilotosPorVencer);
  setText(context, context.state.elementos.pilotosConvertidos, resumen.pilotosConvertidosEsteCiclo);
  setText(context, context.state.elementos.pilotosVencidos, resumen.pilotosVencidos);
};

const renderPropuestas = (context, resumen) => {
  setText(context, context.state.elementos.totalPropuestas, resumen.totalPropuestas);
  setText(context, context.state.elementos.propuestasSinRevisor, resumen.propuestasSinRevisor);
};

const renderAsignaciones = (context, resumen) => {
  setText(context, context.state.elementos.asignacionesPendientes, resumen.asignacionesPendientes);
  setText(context, context.state.elementos.asignacionesCambio, resumen.asignacionesConCambioSolicitado);
};

const renderRevisiones = (context, resumen) => {
  setText(context, context.state.elementos.revisionesPendientes, resumen.revisionesPendientes);
  setText(context, context.state.elementos.revisionesEnProceso, resumen.revisionesEnProceso);
  setText(context, context.state.elementos.revisionesEstudiante, resumen.revisionesPendientesEstudiante);
  setText(context, context.state.elementos.revisionesFinalizadas, resumen.revisionesFinalizadas);
};

const renderDashboard = (context, data) => {
  const { cicloAcademico, resumen } = data;
  if (!cicloAcademico?.id) {
    context.dom.bySelector[context.state.elementos.contenido]?.classList.add("d-none");
    context.dom.bySelector[context.state.elementos.sinCiclo]?.classList.remove("d-none");
    return;
  }
  context.dom.bySelector[context.state.elementos.sinCiclo]?.classList.add("d-none");
  context.dom.bySelector[context.state.elementos.contenido]?.classList.remove("d-none");
  renderCiclo(context, cicloAcademico);
  renderPilotos(context, resumen);
  renderPropuestas(context, resumen);
  renderAsignaciones(context, resumen);
  renderRevisiones(context, resumen);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!dom?.appRoot)
    return null;
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  return context;
};

export default { init, renderDashboard, validateDom };
