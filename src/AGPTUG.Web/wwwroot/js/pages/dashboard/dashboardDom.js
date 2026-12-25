// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initDashboardPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"dashboardPage\"]");
  dom.bySelector = {
    "#dashboardContenido": root.querySelector("#dashboardContenido"),
    "#sinCicloEmptyState": root.querySelector("#sinCicloEmptyState"),
    "#cicloNombre": root.querySelector("#cicloNombre"),
    "#cicloFechas": root.querySelector("#cicloFechas"),
    "#pilotosDisponibles": root.querySelector("#pilotosDisponibles"),
    "#pilotosPorVencer": root.querySelector("#pilotosPorVencer"),
    "#pilotosConvertidos": root.querySelector("#pilotosConvertidos"),
    "#pilotosVencidos": root.querySelector("#pilotosVencidos"),
    "#totalPropuestas": root.querySelector("#totalPropuestas"),
    "#propuestasSinRevisor": root.querySelector("#propuestasSinRevisor"),
    "#asignacionesPendientes": root.querySelector("#asignacionesPendientes"),
    "#asignacionesCambio": root.querySelector("#asignacionesCambio"),
    "#revisionesPendientes": root.querySelector("#revisionesPendientes"),
    "#revisionesEnProceso": root.querySelector("#revisionesEnProceso"),
    "#revisionesEstudiante": root.querySelector("#revisionesEstudiante"),
    "#revisionesFinalizadas": root.querySelector("#revisionesFinalizadas")
  };
  return dom;
};

export default { initDashboardPageDom };
