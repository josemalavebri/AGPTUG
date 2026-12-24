import { iniciarBusqueda, finalizarBusqueda } from "../ui/resultadosRenderer.js";

import connection from "../signalr/signalrConnection.js";

import { input, contenedor, btnBuscar, btnCancelar } from "../ui/elementosComponent.js";

import { limpiarResultados } from "../estado/resultadosState.js";

export const buscar = async () => {
  const nombre = input.value.trim();

  if (!nombre) {
    input.focus();
    return;
  }

  if (connection.state !== "Connected") {
    contenedor.textContent = "No existe conexión con el servidor.";
    return;
  }

  limpiarResultados();

  btnBuscar.disabled = true;
  btnCancelar.disabled = false;

  iniciarBusqueda();

  try {
    await connection.send("CompararPropuestasNombre", nombre);
  } catch (error) {
    console.error("Error al iniciar la comparación:", error);

    finalizarBusqueda();

    contenedor.textContent = "Ocurrió un error al iniciar la comparación.";

    btnBuscar.disabled = false;
    btnCancelar.disabled = true;
  }
};
