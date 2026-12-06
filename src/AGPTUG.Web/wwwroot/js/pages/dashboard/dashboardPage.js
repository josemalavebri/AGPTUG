import dashboardService from "../../services/dashboardService.js";
import alertUI from "../../components/ui/alert.js";

import { MESSAGES } from "../../constants/messages.js";

const cicloNombre = document.querySelector("#cicloNombre");
const cicloFechas = document.querySelector("#cicloFechas");

const novedadesContainer = document.querySelector("#novedadesContainer");
const revisionesContainer = document.querySelector("#revisionesContainer");
const revisoresContainer = document.querySelector("#revisoresContainer");

const novedadesCount = document.querySelector("#novedadesCount");

const novedadesEmptyState = document.querySelector("#novedadesEmptyState");
const revisionesEmptyState = document.querySelector("#revisionesEmptyState");
const revisoresEmptyState = document.querySelector("#revisoresEmptyState");

const formatDate = (value) => {
  if (!value) return "—";

  return new Date(value).toLocaleDateString("es-EC", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
};

const escapeHtml = (value) => {
  return String(value ?? "").replace(/[&<>"']/g, (character) => {
    const entities = {
      "&": "&amp;",
      "<": "&lt;",
      ">": "&gt;",
      '"': "&quot;",
      "'": "&#39;",
    };

    return entities[character];
  });
};

const renderCiclo = (ciclo) => {
  cicloNombre.textContent = ciclo?.nombre ?? "Sin ciclo vigente";

  cicloFechas.textContent = ciclo
    ? `${formatDate(ciclo.fechaInicio)} - ${formatDate(ciclo.fechaFin)}`
    : "No hay un ciclo académico vigente.";
};

const renderResumen = (resumen) => {
  const indicators = {
    totalPropuestas: resumen.totalPropuestas,
    propuestasSinRevisor: resumen.propuestasSinRevisor,
    asignacionesPendientes: resumen.asignacionesPendientes,
    asignacionesCambio: resumen.asignacionesConCambioSolicitado,
    revisionesPendientes: resumen.revisionesPendientes,
    revisionesEnProceso: resumen.revisionesEnProceso,
    revisionesEstudiante: resumen.revisionesPendientesEstudiante,
    revisionesFinalizadas: resumen.revisionesFinalizadas,
    pilotosActivos: resumen.pilotosActivos,
    pilotosPorVencer: resumen.pilotosPorVencer,
  };

  Object.entries(indicators).forEach(([id, value]) => {
    const element = document.getElementById(id);

    if (element) {
      element.textContent = value ?? 0;
    }
  });
};

const getPriorityClass = (priority) => {
  const normalized = priority?.toLowerCase();

  if (normalized === "alta") return "danger";
  if (normalized === "media") return "warning";

  return "secondary";
};

const renderNovedades = (novedades = []) => {
  novedadesCount.textContent = novedades.length;

  novedadesEmptyState.classList.toggle("d-none", novedades.length > 0);
  novedadesContainer.innerHTML = "";

  novedades.forEach((novedad) => {
    const priorityClass = getPriorityClass(novedad.prioridad);

    novedadesContainer.insertAdjacentHTML(
      "beforeend",
      `
            <div class="px-4 py-3 border-bottom">
                <div class="d-flex flex-wrap justify-content-between align-items-start gap-2">

                    <div class="flex-grow-1">
                        <div class="d-flex flex-wrap align-items-center gap-2 mb-1">
                            <span class="fw-semibold small">
                                ${escapeHtml(novedad.tipo)}
                            </span>

                            <span class="badge bg-${priorityClass}-subtle text-${priorityClass}">
                                ${escapeHtml(novedad.prioridad)}
                            </span>
                        </div>

                        <div class="small fw-medium">
                            ${escapeHtml(novedad.tituloPropuesta)}
                        </div>

                        <p class="text-muted small mb-0 mt-1">
                            ${escapeHtml(novedad.descripcion)}
                        </p>
                    </div>

                    <small class="text-muted text-nowrap">
                        ${formatDate(novedad.fecha)}
                    </small>

                </div>
            </div>
            `,
    );
  });
};

const getRevisionBadge = (estado) => {
  const normalized = estado?.toLowerCase();

  const classes = {
    pendiente: "warning",
    "en proceso": "primary",
    cambio: "danger",
    "pendiente-estudiante": "info",
    aprobado: "success",
    rechazado: "danger",
  };

  return classes[normalized] ?? "secondary";
};

const renderRevisiones = (revisiones = []) => {
  revisionesEmptyState.classList.toggle("d-none", revisiones.length > 0);
  revisionesContainer.innerHTML = "";

  revisiones.forEach((revision) => {
    const badgeClass = getRevisionBadge(revision.estadoRevision);

    revisionesContainer.insertAdjacentHTML(
      "beforeend",
      `
            <tr>
                <td class="ps-4">
                    <span class="fw-medium small">
                        ${escapeHtml(revision.tituloPropuesta)}
                    </span>
                </td>

                <td>
                    <span class="badge bg-light text-dark border">
                        V${revision.numeroVersion}
                    </span>
                </td>

                <td class="small">
                    ${escapeHtml(revision.revisor)}
                </td>

                <td>
                    <span class="badge bg-${badgeClass}-subtle text-${badgeClass}">
                        ${escapeHtml(revision.estadoRevision)}
                    </span>
                </td>

                <td class="small text-muted pe-4">
                    ${formatDate(revision.fechaRevision)}
                </td>
            </tr>
            `,
    );
  });
};

const renderRevisores = (revisores = []) => {
  revisoresEmptyState.classList.toggle("d-none", revisores.length > 0);
  revisoresContainer.innerHTML = "";

  revisores.forEach((revisor) => {
    revisoresContainer.insertAdjacentHTML(
      "beforeend",
      `
            <tr>
                <td class="ps-4">
                    <span class="fw-medium small">
                        ${escapeHtml(revisor.nombreCompleto)}
                    </span>
                </td>

                <td class="text-center fw-semibold">
                    ${revisor.totalAsignaciones ?? 0}
                </td>

                <td class="text-center">
                    ${revisor.revisionesPendientes ?? 0}
                </td>

                <td class="text-center">
                    ${revisor.revisionesEnProceso ?? 0}
                </td>

                <td class="text-center">
                    ${revisor.revisionesPendientesEstudiante ?? 0}
                </td>

                <td class="text-center pe-4">
                    ${revisor.revisionesFinalizadas ?? 0}
                </td>
            </tr>
            `,
    );
  });
};

const renderDashboard = (dashboard) => {
  renderCiclo(dashboard.cicloAcademico);
  renderResumen(dashboard.resumen);
  renderNovedades(dashboard.novedades);
  renderRevisiones(dashboard.revisiones);
  renderRevisores(dashboard.revisores);
};

const loadDashboard = async () => {
  try {
    const dashboard = await dashboardService.getDashboard();

    renderDashboard(dashboard);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const init = async () => {
  await loadDashboard();
};

export default {
  init,
};
