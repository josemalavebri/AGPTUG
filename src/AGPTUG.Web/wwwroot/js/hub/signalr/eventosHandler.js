import connection from "./signalrConnection.js";

import * as resultadosState from "../estado/resultadosState.js";

import { programarRender, finalizarBusqueda } from "../ui/resultadosRenderer.js";

import {
  contenedor,
  btnBuscar,
  btnCancelar,
  connectionStatus,
} from "../ui/elementosComponent.js";

export const registrarEventosSignalR = () => {
  connection.on("ActualizarTop100", (top100) => {
    console.log(`Top actualizado (${top100.length} registros)`);

    resultadosState.reemplazarResultados(top100);

    programarRender(resultadosState.obtenerResultados());
  });

  connection.on("ProcesoFinalizado", () => {
    console.log("Proceso finalizado");

    finalizarBusqueda(resultadosState.obtenerResultados());

    btnBuscar.disabled = false;
    btnCancelar.disabled = true;
  });

  connection.on("ProcesoCancelado", () => {
    console.log("Proceso cancelado");

    finalizarBusqueda(resultadosState.obtenerResultados());

    contenedor.insertAdjacentHTML(
      "afterbegin",
      `
        <div class="alert alert-warning mb-3">
          <i class="bi bi-exclamation-circle me-2"></i>
          Búsqueda cancelada. Se muestran los resultados obtenidos hasta el momento.
        </div>
      `,
    );

    btnBuscar.disabled = false;
    btnCancelar.disabled = true;
  });

  connection.on("ErrorBusqueda", (mensaje) => {
    finalizarBusqueda(resultadosState.obtenerResultados());

    const alerta = document.createElement("div");

    alerta.className = "alert alert-danger mb-3";
    alerta.textContent = mensaje;

    contenedor.prepend(alerta);

    btnBuscar.disabled = false;
    btnCancelar.disabled = true;
  });

  connection.onreconnecting(() => {
    connectionStatus.textContent = "Reconectando...";
    connectionStatus.className = "badge text-bg-warning";
  });

  connection.onreconnected(() => {
    connectionStatus.textContent = "Conectado";
    connectionStatus.className = "badge text-bg-success";
  });

  connection.onclose(() => {
    connectionStatus.textContent = "Desconectado";
    connectionStatus.className = "badge text-bg-secondary";

    btnBuscar.disabled = true;
    btnCancelar.disabled = true;
  });
};
