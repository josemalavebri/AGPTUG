import { escapeHtml } from "../../../utils/presentation/text.js";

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
const renderCd = (value) => {
  if (value === 1 || value === "1" || value === true)
    return '<span class="badge badge-success">Sí</span>';
  if (value === 0 || value === "0" || value === false)
    return '<span class="badge badge-secondary">No</span>';
  return "—";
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
<td>${escapeHtml(propuesta.carrera)}</td>
<td>${escapeHtml(propuesta.numero)}</td>
<td class="fw-semibold">${escapeHtml(propuesta.titulo)}</td>
<td>${escapeHtml(propuesta.autores)}</td>
<td>${escapeHtml(propuesta.tutor)}</td>
<td>${escapeHtml(propuesta.estudiantes)}</td>
<td>${escapeHtml(propuesta.fechaIngresoBiblioteca)}</td>
<td>${escapeHtml(propuesta.anioPublicacion)}</td>
<td>${escapeHtml(propuesta.ejemplares)}</td>
<td>${escapeHtml(propuesta.codigoInventario)}</td>
<td>${renderCd(propuesta.cd)}</td>
<td>${escapeHtml(propuesta.estadoRepositorio)}</td>
<td>${escapeHtml(propuesta.estado)}</td>
<td>
 ${propuesta.url ? `<a href="${escapeHtml(propuesta.url)}"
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
