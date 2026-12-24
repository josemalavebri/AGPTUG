import connection from "../signalr/signalrConnection.js";

import { btnCancelar } from "../ui/elementosComponent.js";

import { establecerCancelacion } from "../ui/resultadosRenderer.js";

export const cancelar = async () => {
  try {
    btnCancelar.disabled = true;

    establecerCancelacion(true);

    await connection.invoke("CancelarBusqueda");
  } catch (error) {
    console.error("Error al cancelar la búsqueda:", error);

    establecerCancelacion(false);

    btnCancelar.disabled = false;
  }
};
