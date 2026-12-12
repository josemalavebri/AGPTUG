import { contenedor } from "./elementos.js";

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

const renderSinResultados = () => {
  contenedor.innerHTML = `
    <div class="text-center py-5">
      <i class="bi bi-search text-muted fs-1"></i>

      <p class="text-muted mt-3 mb-0">
        No se encontraron resultados.
      </p>
    </div>
  `;
};

export const renderResultados = (resultados) => {
  contenedor.innerHTML = "";

  if (!resultados || resultados.length === 0) {
    renderSinResultados();
    return;
  }

  let filas = "";

  resultados.forEach((tesis, index) => {
    const nombre = escaparHtml(tesis.nombre);
    const porcentaje = escaparHtml(tesis.porcentajeSimilitud);
    const uri = obtenerUrlSegura(tesis.uri);

    filas += `
      <tr>
        <td class="text-muted">${index + 1}</td>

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
  });

  contenedor.innerHTML = `
    <div class="d-flex justify-content-between align-items-center mb-3">
      <span class="text-muted small">
        Resultados encontrados
      </span>

      <span class="badge text-bg-secondary">
        ${resultados.length} registros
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
  `;

  console.log(`Resultados renderizados: ${resultados.length}`);
};

export const programarRender = (resultados) => {
  if (timeoutRender) {
    clearTimeout(timeoutRender);
  }

  timeoutRender = setTimeout(() => {
    renderResultados(resultados);
    timeoutRender = null;
  }, 500);
};
