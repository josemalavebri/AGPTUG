import errors from "../../infrastructure/errors.js";
// HELPERS Y RENDERIZADO

const TAMANO_PAGINA = 10;

const escaparHtml = (context, valor) => {
  return String(valor ?? "").replace(/[&<>"']/g, (caracter) => {
    const entidades = {
      "&": "&amp;",
      "<": "&lt;",
      ">": "&gt;",
      '"': "&quot;",
      "'": "&#39;",
    };
    return entidades[caracter];
  });
};

const obtenerUrlSegura = (context, valor) => {
  try {
    const url = new URL(valor);
    if (url.protocol === "http:" || url.protocol === "https:") {
      return escaparHtml(context, url.href);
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

const renderPaginacion = (context, totalPaginas) => {
  if (totalPaginas <= 1) {
    return "";
  }
  let botones = "";
  for (let pagina = 1; pagina <= totalPaginas; pagina++) {
    botones += `
  <li class="page-item ${pagina === context.state.paginaActual ? "active" : ""}">
  <button
   type="button"
   class="page-link"
   data-pagina="${pagina}"
   ${pagina === context.state.paginaActual ? 'aria-current="page"' : ""}>
   ${pagina}
  </button>
  </li>
 `;
  }
  return `
 <div class="d-flex flex-column flex-md-row justify-content-between align-items-center gap-3 mt-3">

  <span class="text-muted small">
  Página ${context.state.paginaActual} de ${totalPaginas}
  </span>

  <nav aria-label="Paginación de resultados">
  <ul class="pagination pagination-sm mb-0">

   <li class="page-item ${context.state.paginaActual === 1 ? "disabled" : ""}">
   <button
    type="button"
    class="page-link"
    data-pagina="${context.state.paginaActual - 1}"
    ${context.state.paginaActual === 1 ? "disabled" : ""}>
    Anterior
   </button>
   </li>

   ${botones}

   <li class="page-item ${context.state.paginaActual === totalPaginas ? "disabled" : ""}">
   <button
    type="button"
    class="page-link"
    data-pagina="${context.state.paginaActual + 1}"
    ${context.state.paginaActual === totalPaginas ? "disabled" : ""}>
    Siguiente
   </button>
   </li>

  </ul>
  </nav>

 </div>
 `;
};

const renderResultados = (context) => {
  if (!context.state.resultadosActuales || context.state.resultadosActuales.length === 0) {
    renderSinResultados(context);
    return;
  }
  const totalResultados = context.state.resultadosActuales.length;
  const totalPaginas = Math.ceil(totalResultados / TAMANO_PAGINA);
  context.state.paginaActual = Math.min(context.state.paginaActual, totalPaginas);
  const inicio = (context.state.paginaActual - 1) * TAMANO_PAGINA;
  const resultadosPagina = context.state.resultadosActuales.slice(inicio, inicio + TAMANO_PAGINA);
  const filas = resultadosPagina
    .map((tesis, index) => {
    const nombre = escaparHtml(context, tesis.nombre);
    const porcentaje = escaparHtml(context, tesis.porcentajeSimilitud);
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
     class="btn btn-sm btn-outline-primary">

     <i class="bi bi-file-earmark-pdf me-1"></i>
     Ver documento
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

  <span class="badge text-bg-secondary">
  ${totalResultados} registros
  </span>
 </div>

 <div class="table-responsive">
  <table class="table table-hover table-striped align-middle mb-0">

  <thead class="table-light">
   <tr>
   <th style="width: 60px;">#</th>
   <th>Nombre de la tesis</th>
   <th>Documento</th>
   <th style="width: 140px;">Similitud</th>
   </tr>
  </thead>

  <tbody>
   ${filas}
  </tbody>

  </table>
 </div>

 ${renderPaginacion(context, totalPaginas)}
 `;
};

const iniciarBusqueda = (context) => {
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
  const totalPaginas = Math.ceil(context.state.resultadosActuales.length / TAMANO_PAGINA);
  if (totalPaginas > 0) {
    context.state.paginaActual = Math.min(context.state.paginaActual, totalPaginas);
  }
  else {
    context.state.paginaActual = 1;
  }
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

const handlePagination = async (context, event) => {
  try {
    const boton = event.target.closest("[data-pagina]");
    if (!boton || boton.disabled) {
      return;
    }
    const nuevaPagina = Number(boton.dataset.pagina);
    if (!Number.isInteger(nuevaPagina)) {
      return;
    }
    const totalPaginas = Math.ceil(context.state.resultadosActuales.length / TAMANO_PAGINA);
    if (nuevaPagina < 1 || nuevaPagina > totalPaginas) {
      return;
    }
    context.state.paginaActual = nuevaPagina;
    renderResultados(context);
  }
  catch (error) {
    return context.onError(errors.createClientError(error));
  }
};

const initEvent = (context) => { context.dom.contenedor.addEventListener("click", handlePagination.bind(null, context)); return true; };
// INICIALIZACIÓN

const init = (dom, dependencies, onError) => {
  if (!dom?.contenedor)
    return null;
  const context = { dom, dependencies, onError, state: { resultadosActuales: [], paginaActual: 1, buscando: false, cancelando: false, timeoutRender: null } };
  initEvent(context);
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
