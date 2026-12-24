import { contenedor } from "./elementosComponent.js";

const TAMANO_PAGINA = 10;

let resultadosActuales = [];
let paginaActual = 1;
let buscando = false;
let cancelando = false;
let timeoutRender = null;

const escaparHtml = (valor) => {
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

const obtenerUrlSegura = (valor) => {
  try {
    const url = new URL(valor);

    if (url.protocol === "http:" || url.protocol === "https:") {
      return escaparHtml(url.href);
    }

    return null;
  } catch {
    return null;
  }
};

const renderEstadoBusqueda = () => {
  if (cancelando) {
    return `
      <div class="alert alert-warning mb-3">
        <span class="spinner-border spinner-border-sm me-2"></span>
        Cancelando búsqueda. Esperando respuesta del servidor...
      </div>
    `;
  }

  if (buscando) {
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

const renderSinResultados = () => {
  contenedor.innerHTML = `
    ${renderEstadoBusqueda()}

    <div class="text-center py-5">
      <i class="bi bi-search text-muted fs-1"></i>

      <p class="text-muted mt-3 mb-0">
        ${
          buscando
            ? "Buscando coincidencias..."
            : "No se encontraron resultados."
        }
      </p>
    </div>
  `;
};

const renderPaginacion = (totalPaginas) => {
  if (totalPaginas <= 1) {
    return "";
  }

  let botones = "";

  for (let pagina = 1; pagina <= totalPaginas; pagina++) {
    botones += `
      <li class="page-item ${pagina === paginaActual ? "active" : ""}">
        <button
          type="button"
          class="page-link"
          data-pagina="${pagina}"
          ${pagina === paginaActual ? 'aria-current="page"' : ""}>
          ${pagina}
        </button>
      </li>
    `;
  }

  return `
    <div class="d-flex flex-column flex-md-row justify-content-between align-items-center gap-3 mt-3">

      <span class="text-muted small">
        Página ${paginaActual} de ${totalPaginas}
      </span>

      <nav aria-label="Paginación de resultados">
        <ul class="pagination pagination-sm mb-0">

          <li class="page-item ${paginaActual === 1 ? "disabled" : ""}">
            <button
              type="button"
              class="page-link"
              data-pagina="${paginaActual - 1}"
              ${paginaActual === 1 ? "disabled" : ""}>
              Anterior
            </button>
          </li>

          ${botones}

          <li class="page-item ${paginaActual === totalPaginas ? "disabled" : ""}">
            <button
              type="button"
              class="page-link"
              data-pagina="${paginaActual + 1}"
              ${paginaActual === totalPaginas ? "disabled" : ""}>
              Siguiente
            </button>
          </li>

        </ul>
      </nav>

    </div>
  `;
};

export const renderResultados = () => {
  if (!resultadosActuales || resultadosActuales.length === 0) {
    renderSinResultados();
    return;
  }

  const totalResultados = resultadosActuales.length;

  const totalPaginas = Math.ceil(totalResultados / TAMANO_PAGINA);

  paginaActual = Math.min(paginaActual, totalPaginas);

  const inicio = (paginaActual - 1) * TAMANO_PAGINA;

  const resultadosPagina = resultadosActuales.slice(
    inicio,
    inicio + TAMANO_PAGINA,
  );

  const filas = resultadosPagina
    .map((tesis, index) => {
      const nombre = escaparHtml(tesis.nombre);
      const porcentaje = escaparHtml(tesis.porcentajeSimilitud);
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
          ${
            uri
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
              `
          }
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

  contenedor.innerHTML = `
    ${renderEstadoBusqueda()}

    <div class="d-flex justify-content-between align-items-center mb-3">
      <span class="text-muted small">
        ${buscando ? "Mejores coincidencias actuales" : "Resultados encontrados"}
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

    ${renderPaginacion(totalPaginas)}
  `;
};

export const iniciarBusqueda = () => {
  clearTimeout(timeoutRender);

  resultadosActuales = [];
  paginaActual = 1;
  buscando = true;
  cancelando = false;

  renderResultados();
};

export const establecerCancelacion = (valor) => {
  cancelando = valor;
  renderResultados();
};

export const finalizarBusqueda = (resultados = resultadosActuales) => {
  clearTimeout(timeoutRender);

  resultadosActuales = resultados ?? [];
  buscando = false;
  cancelando = false;

  renderResultados();
};

export const programarRender = (resultados) => {
  resultadosActuales = resultados ?? [];

  const totalPaginas = Math.ceil(resultadosActuales.length / TAMANO_PAGINA);

  if (totalPaginas > 0) {
    paginaActual = Math.min(paginaActual, totalPaginas);
  } else {
    paginaActual = 1;
  }

  clearTimeout(timeoutRender);

  timeoutRender = setTimeout(() => {
    renderResultados();
    timeoutRender = null;
  }, 300);
};

// Delegación de eventos para los botones de paginación.
contenedor.addEventListener("click", (event) => {
  const boton = event.target.closest("[data-pagina]");

  if (!boton || boton.disabled) {
    return;
  }

  const nuevaPagina = Number(boton.dataset.pagina);

  if (!Number.isInteger(nuevaPagina)) {
    return;
  }

  const totalPaginas = Math.ceil(resultadosActuales.length / TAMANO_PAGINA);

  if (nuevaPagina < 1 || nuevaPagina > totalPaginas) {
    return;
  }

  paginaActual = nuevaPagina;
  renderResultados();
});
