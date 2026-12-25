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
  return Boolean(dom && dom.container && dom.emptyState && dom.loadingState && dom.resultsCount);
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
    "'": "&#39;"
  })[character]);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderPropuestas = (context, propuestas) => {
  context.dom.container.innerHTML = "";
  context.dom.emptyState.classList.toggle("d-none", propuestas.length > 0);
  if (!propuestas.length)
    return;
  context.dom.container.innerHTML = propuestas.map((propuesta) => `
<tr>
<td class="ps-3">${propuesta.id}</td>
<td>${escapeHtml(context, propuesta.carrera)}</td>
<td>${escapeHtml(context, propuesta.numero)}</td>
<td class="fw-semibold">${escapeHtml(context, propuesta.titulo)}</td>
<td>${escapeHtml(context, propuesta.autores)}</td>
<td>${escapeHtml(context, propuesta.tutor)}</td>
<td>${escapeHtml(context, propuesta.estudiantes)}</td>
<td>${escapeHtml(context, propuesta.fechaIngresoBiblioteca)}</td>
<td>${escapeHtml(context, propuesta.anioPublicacion)}</td>
<td>${escapeHtml(context, propuesta.ejemplares)}</td>
<td>${escapeHtml(context, propuesta.codigoInventario)}</td>
<td>${escapeHtml(context, propuesta.cd)}</td>
<td>${escapeHtml(context, propuesta.estadoRepositorio)}</td>
<td>${escapeHtml(context, propuesta.estado)}</td>
<td>
 ${propuesta.url ? `<a href="${escapeHtml(context, propuesta.url)}"
 target="_blank"
 rel="noopener noreferrer">
 Consultar
 </a>` : "-"}
</td>
</tr>
`).join("");
};

const renderCount = (context, totalRecords) => {
  context.dom.resultsCount.textContent = `${totalRecords} ${totalRecords === 1 ? "registro" : "registros"}`;
};

const showLoading = (context, loading) => {
  context.dom.loadingState.classList.toggle("d-none", !loading);
  context.dom.container.classList.toggle("d-none", loading);
  return true;
};

const renderEmpty = (context) => {
  context.dom.container.innerHTML = "";
  context.dom.emptyState.classList.remove("d-none");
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

export default { init, renderPropuestas, renderCount, showLoading, renderEmpty, validateDom };
