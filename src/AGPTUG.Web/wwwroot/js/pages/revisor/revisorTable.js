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

const render = (revisores) => {
  const tbody = document.querySelector("#revisoresTableBody");
  const emptyState = document.querySelector("#revisoresEmptyState");
  const errorState = document.querySelector("#revisoresErrorState");

  errorState.classList.add("d-none");

  if (!revisores.length) {
    tbody.innerHTML = "";
    emptyState.classList.remove("d-none");
    return;
  }

  emptyState.classList.add("d-none");

  tbody.innerHTML = revisores
    .map(
      (revisor) => `
        <tr>
            <td class="ps-3">
                <div class="fw-semibold">
                    ${escapeHtml(revisor.nombreCompleto)}
                </div>
                <div class="small text-secondary">
                    ${escapeHtml(revisor.cedula)}
                    <span class="mx-1">·</span>
                    ${escapeHtml(revisor.correo)}
                </div>
            </td>

            <td>
                <span class="fw-semibold">
                    ${revisor.totalAsignaciones}
                </span>
            </td>

            <td>
                <span class="badge rounded-pill bg-warning-subtle text-warning-emphasis">
                    ${revisor.revisionesPendientes}
                </span>
            </td>

            <td>
                <span class="badge rounded-pill bg-info-subtle text-info-emphasis">
                    ${revisor.revisionesEnProceso}
                </span>
            </td>

            <td>
                <span class="badge rounded-pill bg-success-subtle text-success-emphasis">
                    ${revisor.revisionesFinalizadas}
                </span>
            </td>

            <td class="text-end pe-3">
                <button
                    type="button"
                    class="btn btn-sm btn-outline-primary"
                    data-action="view-detail"
                    data-revisor-id="${revisor.id}">
                    <i class="bi bi-eye me-1"></i>
                    Detalle
                </button>
            </td>
        </tr>
    `,
    )
    .join("");
};

const renderLoading = () => {
  const tbody = document.querySelector("#revisoresTableBody");

  document.querySelector("#revisoresEmptyState").classList.add("d-none");
  document.querySelector("#revisoresErrorState").classList.add("d-none");

  tbody.innerHTML = `
        <tr>
            <td colspan="6" class="text-center py-5">
                <div class="spinner-border spinner-border-sm text-primary"
                     role="status"></div>
                <span class="small text-secondary ms-2">
                    Cargando revisores...
                </span>
            </td>
        </tr>
    `;
};

const renderError = (message) => {
  document.querySelector("#revisoresTableBody").innerHTML = "";
  document.querySelector("#revisoresEmptyState").classList.add("d-none");

  const errorState = document.querySelector("#revisoresErrorState");

  document.querySelector("#revisoresErrorMessage").textContent =
    message || "Ocurrió un error al consultar la información.";

  errorState.classList.remove("d-none");
};

const renderCount = (count) => {
  document.querySelector("#revisoresCount").textContent =
    `${count} ${count === 1 ? "revisor" : "revisores"}`;
};

export default {
  render,
  renderLoading,
  renderError,
  renderCount,
};
