import pagination from "../../components/data/localPagination.js";
import { escapeHtml } from "../../utils/presentation/text.js";
import errors from "../../infrastructure/errors.js";
// HELPERS Y RENDERIZADO



const obtenerUrlSegura = (context, valor) => {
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

const renderEstadoBusqueda = (context) => {
  if (context.state.cancelando) {
    return `
  <div class="alert alert-warning mb-3">
  <span class="spinner-border spinner-border-sm me-2"></span>
  Cancelando búsqueda. Esperando respuesta del servidor...
  </div>
 `;
  }
  if (context.state.buscando) {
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

const renderSinResultados = (context) => {
  context.dom.contenedor.innerHTML = `
 ${renderEstadoBusqueda(context)}

 <div class="text-center py-5">
  <i class="bi bi-search text-muted fs-1"></i>

  <p class="text-muted mt-3 mb-0">
  ${context.state.buscando ? "Buscando coincidencias..."
    : "No se encontraron resultados."}
  </p>
 </div>
 `;
};

const renderResultados = (context) => {
  pagination.render(context, context.state.resultadosActuales ?? [], (items, start) => renderPage(context, items, start), { reset: context.resetPagination ?? false });
  context.resetPagination = false;
};

const renderPage = (context, resultadosPagina, inicio) => {
  if (!context.state.resultadosActuales || context.state.resultadosActuales.length === 0) {
    renderSinResultados(context);
    return;
  }
  const filas = resultadosPagina
    .map((tesis, index) => {
    const nombre = escapeHtml(tesis.nombre);
    const porcentaje = escapeHtml(tesis.porcentajeSimilitud);
    const uri = obtenerUrlSegura(context, tesis.uri);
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
 ${renderEstadoBusqueda(context)}

 <div class="d-flex justify-content-between align-items-center mb-3">
  <span class="text-muted small">
  ${context.state.buscando ? "Mejores coincidencias actuales" : "Resultados encontrados"}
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

const iniciarBusqueda = (context) => {
  context.resetPagination = true;
  clearTimeout(context.state.timeoutRender);
  context.state.resultadosActuales = [];
  context.state.paginaActual = 1;
  context.state.buscando = true;
  context.state.cancelando = false;
  renderResultados(context);
};

const establecerCancelacion = (context, valor) => {
  context.state.cancelando = valor;
  renderResultados(context);
};

const finalizarBusqueda = (context, resultados = context.state.resultadosActuales) => {
  clearTimeout(context.state.timeoutRender);
  context.state.resultadosActuales = resultados ?? [];
  context.state.buscando = false;
  context.state.cancelando = false;
  renderResultados(context);
};

const programarRender = (context, resultados) => {
  context.state.resultadosActuales = resultados ?? [];
  clearTimeout(context.state.timeoutRender);
  context.state.timeoutRender = setTimeout(() => {
    try {
      renderResultados(context);
    }
    catch (error) {
      context.onError(errors.createClientError(error));
    }
    context.state.timeoutRender = null;
  }, 300);
};
// EVENTOS

// INICIALIZACIÓN

const init = (dom, dependencies, onError) => {
  if (!dom?.contenedor)
    return null;
  const context = { dom, dependencies, onError, state: { resultadosActuales: [], paginaActual: 1, buscando: false, cancelando: false, timeoutRender: null } };

  return context;
};
// ======================================================
// ESTADOS DE LA INTERFAZ
// ======================================================

const renderConnectionState = (context, state) => {
  const connected = state === "Connected";
  const reconnecting = state === "Reconnecting";
  context.dom.connectionStatus.textContent = connected ? "Conectado" : reconnecting ? "Reconectando..." : "Desconectado";
  context.dom.connectionStatus.className = `badge ${connected ? "text-bg-success" : reconnecting ? "text-bg-warning" : "text-bg-secondary"}`;
  context.dom.btnBuscar.disabled = !connected || context.state.buscando;
  context.dom.btnCancelar.disabled = !connected || !context.state.buscando || context.state.cancelando;
};

const renderCancelled = (context) => {
  const message = context.dependencies.root.createElement("div");
  message.className = "alert alert-warning mb-3";
  message.textContent = "Búsqueda cancelada. Se muestran los resultados obtenidos hasta el momento.";
  context.dom.contenedor.prepend(message);
};

export default { init, renderResultados, iniciarBusqueda, establecerCancelacion, finalizarBusqueda, programarRender, renderConnectionState, renderCancelled };
