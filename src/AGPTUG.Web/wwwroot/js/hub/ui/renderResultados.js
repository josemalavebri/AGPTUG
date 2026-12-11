import { contenedor } from "./elementos.js";

let timeoutRender = null;

export const renderResultados = (resultados) => {
  if ($.fn.DataTable.isDataTable("#tablaTesis")) {
    $("#tablaTesis").DataTable().destroy();
  }

  contenedor.innerHTML = "";

  if (resultados.length === 0) {
    contenedor.innerHTML = "<p>No se encontraron resultados</p>";

    return;
  }

  let tabla = `
    <table
      id="tablaTesis"
      class="table table-striped table-bordered"
      style="width:100%">
      <thead>
        <tr>
          <th>Nombre</th>
          <th>URI</th>
          <th>Similitud (%)</th>
        </tr>
      </thead>
      <tbody>
  `;

  resultados.forEach((tesis) => {
    tabla += `
      <tr>
        <td>${tesis.nombre}</td>

        <td>
          <a
            href="${tesis.uri}"
            target="_blank">
            Ver
          </a>
        </td>

        <td>
          ${tesis.porcentajeSimilitud}
        </td>
      </tr>
    `;
  });

  tabla += `
      </tbody>
    </table>
  `;

  contenedor.innerHTML = tabla;

  $("#tablaTesis").DataTable({
    pageLength: 10,
    lengthMenu: [10, 25, 50, 100],
    responsive: true,
    searching: true,
    paging: true,
    ordering: false,
    info: true,
    language: {
      url: "https://cdn.datatables.net/plug-ins/2.3.2/i18n/es-ES.json",
    },
  });

  console.log("Escribiendo TABLA");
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
