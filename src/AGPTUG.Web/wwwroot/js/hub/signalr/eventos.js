import connection from "./connection.js";

import * as resultadosState from "../estado/resultadosState.js";

import { programarRender } from "../ui/renderResultados.js";

import { contenedor } from "../ui/elementos.js";

export const registrarEventosSignalR = () => {
  connection.on("ActualizarTop100", (top100) => {
    console.log(`Top actualizado (${top100.length} registros)`);

    resultadosState.reemplazarResultados(top100);

    programarRender(resultadosState.obtenerResultados());
  });

  connection.on("ProcesoFinalizado", () => {
    console.log("Proceso finalizado");

    programarRender(resultadosState.obtenerResultados());
  });

  connection.on("ProcesoCancelado", () => {
    console.log("Proceso cancelado");

    contenedor.innerHTML = `
    <div class="alert alert-warning">
      Búsqueda cancelada por el usuario
    </div>
  `;

    console.log("Escribiendo CANCELADO");
  });

  connection.on("ErrorBusqueda", (mensaje) => {
    contenedor.innerHTML = `
      <div class="alert alert-danger">
        ${mensaje}
      </div>
    `;
  });
};
