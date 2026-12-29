import { reviewListStatuses } from "../../../constants/reviewStatus.js";
import { formatLocalizedDate } from "../../../utils/presentation/date.js";
import { escapeHtml } from "../../../utils/presentation/text.js";

// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.estadosAsignacion = {
    Pendiente: {
      nombre: "Pendiente",
      clase: "bg-secondary-subtle text-secondary"
    },
    Asignado: {
      nombre: "Asignado",
      clase: "bg-success-subtle text-success"
    },
    "Pendiente-Cambio-Asignacion": {
      nombre: "Cambio de revisor solicitado",
      clase: "bg-warning-subtle text-warning-emphasis"
    }
  };
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.revisionTableBody && dom.revisionCount && dom.revisionItemTemplate) &&
    Boolean(dom.revisionItemTemplate?.content?.firstElementChild);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderStudents = (context, estudiantes = []) => {
  if (!estudiantes.length) {
    return '<span class="text-muted">Sin participantes</span>';
  }
  return estudiantes
    .map((estudiante) => {
    const nombre = `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`.trim();
    return `<span>${escapeHtml(nombre)}</span>`;
  })
    .join(", ");
};

const render = (context, revisiones = []) => {
  if (!context.dom.revisionTableBody || !context.dom.revisionItemTemplate)
    return;
  context.dom.revisionTableBody.replaceChildren();
  context.dom.revisionCount.textContent = revisiones.length;
  if (!revisiones.length) {
    context.dom.emptyState?.classList.remove("d-none");
    return;
  }
  context.dom.emptyState?.classList.add("d-none");
  const fragment = context.dependencies.root.createDocumentFragment();
  revisiones.forEach((revision) => {
    const row = context.dom.revisionItemTemplate.content.firstElementChild.cloneNode(true);
    row.dataset.revisionId = revision.id;
    const titulo = row.querySelector("[data-field=\"titulo\"]");
    const numeroVersion = row.querySelector("[data-field=\"numeroVersion\"]");
    const estudiantes = row.querySelector("[data-field=\"estudiantes\"]");
    const fechaAsignacion = row.querySelector("[data-field=\"fechaAsignacion\"]");
    const estadoAsignacion = row.querySelector("[data-field=\"estadoAsignacion\"]");
    const estadoRevision = row.querySelector("[data-field=\"estadoRevision\"]");
    const detalleLink = row.querySelector("[data-field=\"detalleLink\"]");
    if (titulo) {
      titulo.textContent = revision.titulo ?? "Sin título";
    }
    if (numeroVersion) {
      numeroVersion.textContent = String(revision.numeroVersion ?? "—");
    }
    if (estudiantes) {
      estudiantes.innerHTML = renderStudents(context, revision.estudiantes);
    }
    if (fechaAsignacion) {
      fechaAsignacion.textContent = formatLocalizedDate(revision.fechaAsignacion, { dateStyle: "medium" }, "—");
    }
    if (estadoAsignacion) {
      estadoAsignacion.innerHTML = createStatusBadge(context, revision.estadoAsignacion, context.state.estadosAsignacion);
    }
    if (estadoRevision) {
      estadoRevision.innerHTML = createStatusBadge(context, revision.estadoRevision, reviewListStatuses);
    }
    if (detalleLink) {
      detalleLink.href = `/Revision/Detalle/${revision.asignacionId}`;
    }
    fragment.appendChild(row);
  });
  context.dom.revisionTableBody.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createStatusBadge = (context, estado, catalogo) => {
  const estadoEncontrado = catalogo[estado];
  const nombre = estadoEncontrado?.nombre ?? estado ?? "Desconocido";
  const clase = estadoEncontrado?.clase ?? "bg-light text-dark";
  return `<span class="badge ${clase}">${nombre}</span>`;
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
  initializeState(context);
  return context;
};

export default { init, render, validateDom };
