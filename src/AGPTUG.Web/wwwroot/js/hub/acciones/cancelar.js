import { input, contenedor } from "../ui/elementos.js";

import { limpiarResultados } from "../estado/resultadosState.js";
import connection from "../signalr/connection.js";

export const cancelar = async () => {
  console.log("Cancelar presionado");

  await connection.invoke("CancelarBusqueda");

  limpiarResultados();

  contenedor.innerHTML = "";

  input.value = "";
};
