import pagination from "../../../components/data/localPagination.js";
import { escapeHtml } from "../../../utils/presentation/text.js";

// Renderizado
const obtenerUrlSegura = (valor) => {
  try {
    const url = new URL(valor);
    if (url.protocol === "http:" || url.protocol === "https:") {
      return escapeHtml(url.href);
    }
    return null;
  }
  catch {
    return null;
  }
};

const renderEstadoBusqueda = (state) => {
  if (state.cancelando) {
    return `
  <div class="alert alert-warning mb-3">
  <span class="spinner-border spinner-border-sm me-2"></span>
  Cancelando búsqueda. Esperando respuesta del servidor...
  </div>
 `;
  }
  if (state.buscando) {
    return `
  <div class="alert alert-primary mb-3">
  <span class="spinner-border spinner-border-sm me-2"></span>
  Comparando tesis históricas...
  <span class="d-block small mt-1">
   Los resultados se actualizarán conforme avance el procesamiento.
  </span>
  </div>
 `;
  }
  return "";
};

const renderSinResultados = (context, state) => {
  context.dom.contenedor.innerHTML = `
 ${renderEstadoBusqueda(state)}

 <div class="text-center py-5">
  <i class="bi bi-search text-muted fs-1"></i>

  <p class="text-muted mt-3 mb-0">
  ${state.buscando ? "Buscando coincidencias..."
    : "No se encontraron resultados."}
  </p>
 </div>
 `;
};

const renderPage = (context, state, resultadosPagina, inicio) => {
  if (resultadosPagina.length === 0) {
    renderSinResultados(context, state);
    return;
  }
  const filas = resultadosPagina
    .map((tesis, index) => {
    const nombre = escapeHtml(tesis.nombre);
    const porcentaje = escapeHtml(tesis.porcentajeSimilitud);
    const uri = obtenerUrlSegura(tesis.uri);
    return `
  <tr>
  <td class="text-muted">
   ${inicio + index + 1}
  </td>

  <td class="fw-medium">
   ${nombre}
  </td>

  <td>
   ${uri
      ? `
    <a
     href="${uri}"
     target="_blank"
     rel="noopener noreferrer"
     class="btn btn-sm btn-ghost btn-ghost--row"
     title="Ver documento" aria-label="Ver documento PDF">
     <i class="bi bi-file-earmark-pdf" aria-hidden="true"></i>
    </a>
    `
      : `
    <span class="text-muted">
     No disponible
    </span>
    `}
  </td>

  <td>
   <span class="badge text-bg-primary">
   ${porcentaje}
   </span>
  </td>
  </tr>
 `;
  })
    .join("");
  context.dom.contenedor.innerHTML = `
 ${renderEstadoBusqueda(state)}

 <div class="d-flex justify-content-between align-items-center mb-3">
  <span class="text-muted small">
  ${state.buscando ? "Mejores coincidencias actuales" : "Resultados encontrados"}
  </span>


 </div>

 <div class="table-responsive">
  <table class="table tabla-datos table-sm table-hover table-striped">

  <thead class="table-light">
   <tr>
   <th scope="col" class="tabla-datos__col-compacta">#</th>
   <th scope="col" class="tabla-datos__col-amplia">Nombre de la tesis</th>
   <th scope="col" class="tabla-datos__col-compacta">Documento</th>
   <th scope="col" class="tabla-datos__col-compacta">Similitud</th>
   </tr>
  </thead>

  <tbody>
   ${filas}
  </tbody>

  </table>
 </div>


 `;
};

const init = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, timeout: null };
};

const render = (context, state, { reset = false } = {}) => {
  clearTimeout(context.timeout);
  context.timeout = null;
  pagination.render(context, state.items, renderPage.bind(null, context, { ...state }), { reset });
};

const scheduleRender = (context, state) => {
  clearTimeout(context.timeout);
  context.timeout = setTimeout(() => {
    try {
      render(context, state);
    } catch (error) {
      context.onError(error);
    }
  }, 300);
};

const renderCancelled = (context) => {
  const message = context.dependencies.root.createElement("div");
  message.className = "alert alert-warning mb-3";
  message.textContent = "Búsqueda cancelada. Se muestran los resultados obtenidos hasta el momento.";
  context.dom.contenedor.prepend(message);
};

export default { init, render, scheduleRender, renderCancelled };
