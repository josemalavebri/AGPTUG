import connection from "../signalr/connection.js";

import { input, contenedor } from "../ui/elementos.js";

import { limpiarResultados } from "../estado/resultadosState.js";

export const buscar = async () => {
  const nombre = input.value.trim();

  if (!nombre) return;

  limpiarResultados();

  contenedor.innerHTML = "<p>Conectando con el servidor...</p>";

  try {
    await connection.invoke("BuscarTesis", nombre);

    contenedor.innerHTML = "<p>Iniciando Proceso de comparacion..</p>";
  } catch (error) {
    contenedor.innerHTML = "<p>Ocurrio un error al conectar al servidor...</p>";

    console.error(error);
  }
};
