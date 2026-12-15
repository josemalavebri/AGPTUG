const container = document.getElementById("propuestasHistoricasContainer");

const emptyState = document.getElementById("emptyState");
const loadingState = document.getElementById("loadingState");
const resultsCount = document.getElementById("resultsCount");

const escapeHtml = (value) => {
  return String(value ?? "").replace(
    /[&<>"']/g,
    (character) =>
      ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;",
      })[character],
  );
};

const renderPropuestas = (propuestas) => {
  container.innerHTML = "";

  emptyState.classList.toggle("d-none", propuestas.length > 0);

  if (!propuestas.length) return;

  container.innerHTML = propuestas
    .map(
      (propuesta) => `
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
            <td>${escapeHtml(propuesta.cd)}</td>
            <td>${escapeHtml(propuesta.estadoRepositorio)}</td>
            <td>${escapeHtml(propuesta.estado)}</td>
            <td>
                ${
                  propuesta.url
                    ? `<a href="${escapeHtml(propuesta.url)}"
                              target="_blank"
                              rel="noopener noreferrer">
                              Consultar
                           </a>`
                    : "-"
                }
            </td>
        </tr>
    `,
    )
    .join("");
};

const renderCount = (totalRecords) => {
  resultsCount.textContent = `${totalRecords} ${totalRecords === 1 ? "registro" : "registros"}`;
};

const showLoading = (loading) => {
  loadingState.classList.toggle("d-none", !loading);
  container.classList.toggle("d-none", loading);
};

const renderEmpty = () => {
  container.innerHTML = "";
  emptyState.classList.remove("d-none");
};

export default {
  renderPropuestas,
  renderCount,
  showLoading,
  renderEmpty,
};
