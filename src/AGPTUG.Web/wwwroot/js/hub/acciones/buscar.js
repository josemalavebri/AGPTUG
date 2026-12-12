import connection from "../signalr/connection.js";

import { input, contenedor, btnBuscar, btnCancelar } from "../ui/elementos.js";

import { limpiarResultados } from "../estado/resultadosState.js";

export const buscar = async () => {
  const nombre = input.value.trim();

  if (!nombre) {
    input.focus();
    return;
  }

  if (connection.state !== signalR.HubConnectionState.Connected) {
    contenedor.textContent = "No existe conexión con el servidor.";
    return;
  }

  limpiarResultados();

  contenedor.innerHTML = `
    <div class="text-center py-5">
      <div class="spinner-border text-primary" role="status"></div>
      <p class="text-muted mt-3 mb-0">
        Iniciando comparación...
      </p>
    </div>
  `;

  btnBuscar.disabled = true;
  btnCancelar.disabled = false;

  try {
    await connection.send("CompararTesisNombre", nombre);
  } catch (error) {
    console.error("Error al iniciar la comparación:", error);

    contenedor.textContent = "Ocurrió un error al iniciar la comparación.";

    btnBuscar.disabled = false;
    btnCancelar.disabled = true;
  }
};
