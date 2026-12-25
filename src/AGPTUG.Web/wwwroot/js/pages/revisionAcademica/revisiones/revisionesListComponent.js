// ======================================================
// IMPORTACIONES
// ======================================================
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.estadosRevision = {
    Pendiente: {
      nombre: "Pendiente",
      clase: "bg-secondary-subtle text-secondary"
    },
    "En proceso": {
      nombre: "En proceso",
      clase: "bg-primary-subtle text-primary"
    },
    Cambio: {
      nombre: "Cambio de revisor",
      clase: "bg-warning-subtle text-warning-emphasis"
    },
    "Pendiente-Estudiante": {
      nombre: "Pendiente del estudiante",
      clase: "bg-info-subtle text-info-emphasis"
    },
    Aprobado: {
      nombre: "Aprobado",
      clase: "bg-success-subtle text-success"
    },
    Rechazado: {
      nombre: "Rechazado",
      clase: "bg-danger-subtle text-danger"
    }
  };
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
// HELPERS INTERNOS
// ======================================================

const formatDate = (context, fecha) => {
  if (!fecha)
    return "—";
  const date = new Date(fecha);
  if (Number.isNaN(date.getTime()))
    return "—";
  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium"
  }).format(date);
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
    return `<span class="d-block">${nombre}</span>`;
  })
    .join("");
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
      numeroVersion.textContent = `V${revision.numeroVersion ?? "—"}`;
    }
    if (estudiantes) {
      estudiantes.innerHTML = renderStudents(context, revision.estudiantes);
    }
    if (fechaAsignacion) {
      fechaAsignacion.textContent = formatDate(context, revision.fechaAsignacion);
    }
    if (estadoAsignacion) {
      estadoAsignacion.innerHTML = createStatusBadge(context, revision.estadoAsignacion, context.state.estadosAsignacion);
    }
    if (estadoRevision) {
      estadoRevision.innerHTML = createStatusBadge(context, revision.estadoRevision, context.state.estadosRevision);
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
