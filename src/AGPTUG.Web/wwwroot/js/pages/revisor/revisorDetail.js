const escapeHtml = (value) => {
  return String(value ?? "").replace(
    /[&<>"']/g,
    (character) =>
      ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#039;",
      })[character],
  );
};

const formatDate = (value) => {
  if (!value) return "No disponible";

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return "No disponible";

  return date.toLocaleDateString("es-EC", {
    day: "2-digit",
    month: "short",
    year: "numeric",
  });
};

const getStatusBadge = (estado) => {
  const normalized = (estado ?? "").trim().toLowerCase();

  const statuses = {
    pendiente: "bg-warning-subtle text-warning-emphasis",
    "en proceso": "bg-info-subtle text-info-emphasis",
    cambio: "bg-danger-subtle text-danger-emphasis",
    "pendiente-estudiante": "bg-secondary-subtle text-secondary-emphasis",
    aprobado: "bg-success-subtle text-success-emphasis",
    rechazado: "bg-danger-subtle text-danger-emphasis",
  };

  const cssClass =
    statuses[normalized] ?? "bg-secondary-subtle text-secondary-emphasis";

  return `
        <span class="badge rounded-pill ${cssClass}">
            ${escapeHtml(estado || "Sin revisión")}
        </span>
    `;
};

const renderLoading = () => {
  document.querySelector("#revisorDetailContent").innerHTML = `
        <div class="text-center py-5">
            <div class="spinner-border text-primary" role="status"></div>
            <p class="small text-secondary mt-2 mb-0">
                Cargando información...
            </p>
        </div>
    `;
};

const renderError = (message) => {
  document.querySelector("#revisorDetailContent").innerHTML = `
        <div class="alert alert-danger mb-0" role="alert">
            <i class="bi bi-exclamation-circle me-2"></i>
            ${escapeHtml(message || "No fue posible cargar el detalle.")}
        </div>
    `;
};

const render = (revisor) => {
  const asignaciones = revisor.asignaciones ?? [];

  const asignacionesHtml = asignaciones.length
    ? asignaciones
        .map(
          (asignacion) => `
            <tr>
                <td>
                    <div class="fw-semibold">
                        ${escapeHtml(asignacion.tituloPropuesta)}
                    </div>
                    <small class="text-secondary">
                        Propuesta #${asignacion.propuestaId}
                    </small>
                </td>

                <td>
                    ${
                      asignacion.numeroVersion
                        ? `Versión ${asignacion.numeroVersion}`
                        : "Sin versión"
                    }
                </td>

                <td>
                    ${getStatusBadge(asignacion.estadoRevision)}
                </td>

                <td class="text-nowrap">
                    ${formatDate(asignacion.fechaAsignacion)}
                </td>
            </tr>
        `,
        )
        .join("")
    : `
            <tr>
                <td colspan="4" class="text-center text-secondary py-4">
                    No existen asignaciones vigentes.
                </td>
            </tr>
        `;

  document.querySelector("#revisorDetailContent").innerHTML = `
        <div class="mb-4">
            <div class="d-flex align-items-center gap-3">
                <div class="rounded-circle bg-primary-subtle text-primary
                            d-flex align-items-center justify-content-center"
                     style="width: 48px; height: 48px;">
                    <i class="bi bi-person fs-4"></i>
                </div>

                <div>
                    <h3 class="h6 fw-bold mb-1">
                        ${escapeHtml(revisor.nombreCompleto)}
                    </h3>
                    <div class="small text-secondary">
                        ${escapeHtml(revisor.cedula)}
                    </div>
                </div>
            </div>

            <div class="row g-3 mt-2">
                <div class="col-md-6">
                    <div class="small text-secondary">Correo electrónico</div>
                    <div class="small fw-medium text-break">
                        ${escapeHtml(revisor.correo)}
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="small text-secondary">Teléfono</div>
                    <div class="small fw-medium">
                        ${escapeHtml(revisor.telefono || "No registrado")}
                    </div>
                </div>
            </div>
        </div>

        <div class="row g-2 mb-4">
            <div class="col-6 col-md">
                <div class="border rounded p-2 h-100">
                    <div class="small text-secondary">Asignaciones</div>
                    <div class="fs-5 fw-bold">
                        ${revisor.totalAsignaciones}
                    </div>
                </div>
            </div>

            <div class="col-6 col-md">
                <div class="border rounded p-2 h-100">
                    <div class="small text-secondary">Pendientes</div>
                    <div class="fs-5 fw-bold text-warning">
                        ${revisor.revisionesPendientes}
                    </div>
                </div>
            </div>

            <div class="col-6 col-md">
                <div class="border rounded p-2 h-100">
                    <div class="small text-secondary">En proceso</div>
                    <div class="fs-5 fw-bold text-info">
                        ${revisor.revisionesEnProceso}
                    </div>
                </div>
            </div>

            <div class="col-6 col-md">
                <div class="border rounded p-2 h-100">
                    <div class="small text-secondary">Finalizadas</div>
                    <div class="fs-5 fw-bold text-success">
                        ${revisor.revisionesFinalizadas}
                    </div>
                </div>
            </div>
        </div>

        <div>
            <h4 class="h6 fw-bold mb-3">Asignaciones vigentes</h4>

            <div class="table-responsive border rounded">
                <table class="table table-sm table-hover align-middle mb-0">
                    <thead class="table-light">
                        <tr>
                            <th>Propuesta</th>
                            <th>Versión</th>
                            <th>Estado</th>
                            <th>Asignación</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${asignacionesHtml}
                    </tbody>
                </table>
            </div>
        </div>
    `;
};

export default {
  render,
  renderLoading,
  renderError,
};
