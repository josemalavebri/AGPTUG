import dashboardAcademicoService from "../../services/dashboard/dashboardAcademicoService.js";
import alertUI from "../../components/ui/alert.js";
import { MESSAGES } from "../../constants/messages.js";

const elementos = {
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
  revisionesFinalizadas: "#revisionesFinalizadas",
};

const setText = (selector, value) => {
  const element = document.querySelector(selector);

  if (element) {
    element.textContent = value ?? 0;
  }
};

const formatDate = (date) => {
  if (!date) return "--/--/----";

  const [year, month, day] = date.split("-");

  if (year && month && day) {
    return `${day}/${month}/${year}`;
  }

  return date;
};

const renderCiclo = (ciclo) => {
  setText(elementos.cicloNombre, ciclo.nombre);

  setText(
    elementos.cicloFechas,
    `${formatDate(ciclo.fechaInicio)} - ${formatDate(ciclo.fechaFin)}`,
  );
};

const renderPilotos = (resumen) => {
  setText(
    elementos.pilotosDisponibles,
    resumen.pilotosDisponiblesParaConversion,
  );

  setText(elementos.pilotosPorVencer, resumen.pilotosPorVencer);

  setText(elementos.pilotosConvertidos, resumen.pilotosConvertidosEsteCiclo);

  setText(elementos.pilotosVencidos, resumen.pilotosVencidos);
};

const renderPropuestas = (resumen) => {
  setText(elementos.totalPropuestas, resumen.totalPropuestas);

  setText(elementos.propuestasSinRevisor, resumen.propuestasSinRevisor);
};

const renderAsignaciones = (resumen) => {
  setText(elementos.asignacionesPendientes, resumen.asignacionesPendientes);

  setText(
    elementos.asignacionesCambio,
    resumen.asignacionesConCambioSolicitado,
  );
};

const renderRevisiones = (resumen) => {
  setText(elementos.revisionesPendientes, resumen.revisionesPendientes);

  setText(elementos.revisionesEnProceso, resumen.revisionesEnProceso);

  setText(
    elementos.revisionesEstudiante,
    resumen.revisionesPendientesEstudiante,
  );

  setText(elementos.revisionesFinalizadas, resumen.revisionesFinalizadas);
};

const renderDashboard = (data) => {
  const { cicloAcademico, resumen } = data;

  if (!cicloAcademico?.id) {
    document.querySelector(elementos.contenido)?.classList.add("d-none");
    document.querySelector(elementos.sinCiclo)?.classList.remove("d-none");
    return;
  }

  document.querySelector(elementos.sinCiclo)?.classList.add("d-none");
  document.querySelector(elementos.contenido)?.classList.remove("d-none");

  renderCiclo(cicloAcademico);
  renderPilotos(resumen);
  renderPropuestas(resumen);
  renderAsignaciones(resumen);
  renderRevisiones(resumen);
};

const loadDashboard = async () => {
  try {
    const response = await dashboardAcademicoService.getDashboardAcademico();

    renderDashboard(response);
  } catch (error) {
    console.error("Error al cargar el dashboard académico:", error);

    await alertUI.error(MESSAGES.ERROR.GENERIC);
  }
};

const init = () => {
  loadDashboard();
};

export default {
  init,
};
