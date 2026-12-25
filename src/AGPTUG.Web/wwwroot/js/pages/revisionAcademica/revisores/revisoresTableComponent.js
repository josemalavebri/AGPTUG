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
  return Boolean(dom && dom.revisoresEmptyStateElement && dom.revisoresErrorStateElement && dom.revisoresTableBodyElement && dom.revisoresErrorMessageElement && dom.revisoresCountElement);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const escapeHtml = (context, value) => {
  return String(value ?? "").replace(/[&<>"']/g, (character) => ({
    "&": "&amp;",
    "<": "&lt;",
    ">": "&gt;",
    '"': "&quot;",
    "'": "&#039;"
  })[character]);
};
// ======================================================
// RENDERIZADO
// ======================================================

const render = (context, revisores) => {
  const tbody = context.dom.revisoresTableBodyElement;
  const emptyState = context.dom.revisoresEmptyStateElement;
  const errorState = context.dom.revisoresErrorStateElement;
  errorState.classList.add("d-none");
  if (!revisores.length) {
    tbody.innerHTML = "";
    emptyState.classList.remove("d-none");
    return;
  }
  emptyState.classList.add("d-none");
  tbody.innerHTML = revisores.map((revisor) => `
<tr>
<td class="ps-3">
 <div class="fw-semibold">
 ${escapeHtml(context, revisor.nombreCompleto)}
 </div>
 <div class="small text-secondary">
 ${escapeHtml(context, revisor.cedula)}
 <span class="mx-1">·</span>
 ${escapeHtml(context, revisor.correo)}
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
`).join("");
};

const renderLoading = (context) => {
  const tbody = context.dom.revisoresTableBodyElement;
  context.dom.revisoresEmptyStateElement.classList.add("d-none");
  context.dom.revisoresErrorStateElement.classList.add("d-none");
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

const renderError = (context, message) => {
  context.dom.revisoresTableBodyElement.innerHTML = "";
  context.dom.revisoresEmptyStateElement.classList.add("d-none");
  const errorState = context.dom.revisoresErrorStateElement;
  context.dom.revisoresErrorMessageElement.textContent = message || "Ocurrió un error al consultar la información.";
  errorState.classList.remove("d-none");
};

const renderCount = (context, count) => {
  context.dom.revisoresCountElement.textContent = `${count} ${count === 1 ? "revisor" : "revisores"}`;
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

export default { init, render, renderLoading, renderError, renderCount, validateDom };
