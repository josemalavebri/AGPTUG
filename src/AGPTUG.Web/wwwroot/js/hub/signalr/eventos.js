import connection from "./connection.js";

import * as resultadosState from "../estado/resultadosState.js";

import { programarRender } from "../ui/renderResultados.js";

import {
  contenedor,
  btnBuscar,
  btnCancelar,
  connectionStatus,
} from "../ui/elementos.js";

export const registrarEventosSignalR = () => {
  connection.on("ActualizarTop100", (top100) => {
    console.log(`Top actualizado (${top100.length} registros)`);

    resultadosState.reemplazarResultados(top100);

    programarRender(resultadosState.obtenerResultados());
  });

  connection.on("ProcesoFinalizado", () => {
    console.log("Proceso finalizado");

    programarRender(resultadosState.obtenerResultados());

    btnBuscar.disabled = false;
    btnCancelar.disabled = true;
  });

  connection.on("ProcesoCancelado", () => {
    console.log("Proceso cancelado");

    contenedor.innerHTML = `
      <div class="alert alert-warning mb-0">
        <i class="bi bi-exclamation-circle me-2"></i>
        Búsqueda cancelada.
      </div>
    `;

    btnBuscar.disabled = false;
    btnCancelar.disabled = true;
  });

  connection.on("ErrorBusqueda", (mensaje) => {
    const alerta = document.createElement("div");

    alerta.className = "alert alert-danger mb-0";
    alerta.textContent = mensaje;

    contenedor.replaceChildren(alerta);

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
