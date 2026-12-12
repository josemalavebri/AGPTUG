import connection from "../signalr/connection.js";

import { input, contenedor, btnBuscar, btnCancelar } from "../ui/elementos.js";

import { limpiarResultados } from "../estado/resultadosState.js";

export const cancelar = async () => {
  try {
    await connection.invoke("CancelarBusqueda");

    btnCancelar.disabled = true;
    btnBuscar.disabled = false;

    limpiarResultados();

    contenedor.innerHTML = `
      <div class="alert alert-warning mb-0">
        <i class="bi bi-exclamation-circle me-2"></i>
        Solicitud de cancelación enviada.
      </div>
    `;
  } catch (error) {
    console.error("Error al cancelar la búsqueda:", error);

    contenedor.textContent = "No se pudo cancelar la búsqueda.";
  }
};
