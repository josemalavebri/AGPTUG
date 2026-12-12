import connection from "../signalr/connection.js";

import { btnCancelar } from "../ui/elementos.js";

import { establecerCancelacion } from "../ui/renderResultados.js";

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
