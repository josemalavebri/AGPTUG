const revisionTableBody = document.querySelector("#revisionTableBody");
const emptyState = document.querySelector("#emptyState");
const revisionCount = document.querySelector("#revisionCount");
const revisionItemTemplate = document.querySelector("#revisionItemTemplate");

const estadosRevision = {
  Pendiente: {
    nombre: "Pendiente",
    clase: "bg-secondary-subtle text-secondary",
  },
  "En proceso": {
    nombre: "En proceso",
    clase: "bg-primary-subtle text-primary",
  },
  Cambio: {
    nombre: "Cambio de revisor",
    clase: "bg-warning-subtle text-warning-emphasis",
  },
  "Pendiente-Estudiante": {
    nombre: "Pendiente del estudiante",
    clase: "bg-info-subtle text-info-emphasis",
  },
  Aprobado: {
    nombre: "Aprobado",
    clase: "bg-success-subtle text-success",
  },
  Rechazado: {
    nombre: "Rechazado",
    clase: "bg-danger-subtle text-danger",
  },
};

const estadosAsignacion = {
  Pendiente: {
    nombre: "Pendiente",
    clase: "bg-secondary-subtle text-secondary",
  },
  Asignado: {
    nombre: "Asignado",
    clase: "bg-success-subtle text-success",
  },
  "Pendiente-Cambio-Asignacion": {
    nombre: "Cambio de revisor solicitado",
    clase: "bg-warning-subtle text-warning-emphasis",
  },
};

const renderStudents = (estudiantes = []) => {
  if (!estudiantes.length) {
    return '<span class="text-muted">Sin participantes</span>';
  }

  return estudiantes
    .map((estudiante) => {
      const nombre =
        `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`.trim();

      return `<span class="d-block">${nombre}</span>`;
    })
    .join("");
};

const createStatusBadge = (estado, catalogo) => {
  const estadoEncontrado = catalogo[estado];

  const nombre = estadoEncontrado?.nombre ?? estado ?? "Desconocido";
  const clase = estadoEncontrado?.clase ?? "bg-light text-dark";

  return `<span class="badge ${clase}">${nombre}</span>`;
};

const formatDate = (fecha) => {
  if (!fecha) return "—";

  const date = new Date(fecha);

  if (Number.isNaN(date.getTime())) return "—";

  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
  }).format(date);
};

const render = (revisiones = []) => {
  if (!revisionTableBody || !revisionItemTemplate) return;

  revisionTableBody.replaceChildren();

  revisionCount.textContent = revisiones.length;

  if (!revisiones.length) {
    emptyState?.classList.remove("d-none");
    return;
  }

  emptyState?.classList.add("d-none");

  const fragment = document.createDocumentFragment();

  revisiones.forEach((revision) => {
    const row = revisionItemTemplate.content.firstElementChild.cloneNode(true);

    row.dataset.revisionId = revision.id;

    const titulo = row.querySelector('[data-field="titulo"]');
    const numeroVersion = row.querySelector('[data-field="numeroVersion"]');
    const estudiantes = row.querySelector('[data-field="estudiantes"]');
    const fechaAsignacion = row.querySelector('[data-field="fechaAsignacion"]');
    const estadoAsignacion = row.querySelector(
      '[data-field="estadoAsignacion"]',
    );
    const estadoRevision = row.querySelector('[data-field="estadoRevision"]');
    const detalleLink = row.querySelector('[data-field="detalleLink"]');

    if (titulo) {
      titulo.textContent = revision.titulo ?? "Sin título";
    }

    if (numeroVersion) {
      numeroVersion.textContent = `V${revision.numeroVersion ?? "—"}`;
    }

    if (estudiantes) {
      estudiantes.innerHTML = renderStudents(revision.estudiantes);
    }

    if (fechaAsignacion) {
      fechaAsignacion.textContent = formatDate(revision.fechaAsignacion);
    }

    if (estadoAsignacion) {
      estadoAsignacion.innerHTML = createStatusBadge(
        revision.estadoAsignacion,
        estadosAsignacion,
      );
    }

    if (estadoRevision) {
      estadoRevision.innerHTML = createStatusBadge(
        revision.estadoRevision,
        estadosRevision,
      );
    }

    if (detalleLink) {
      detalleLink.href = `/Revision/Detalle/${revision.asignacionId}`;
    }

    fragment.appendChild(row);
  });

  revisionTableBody.appendChild(fragment);
};

export default {
  render,
};
