import connection from "../signalr/signalrConnection.js";

import { registrarEventosSignalR } from "../signalr/eventosHandler.js";

import { btnBuscar, btnCancelar, connectionStatus } from "../ui/elementosComponent.js";

import { buscar } from "../acciones/buscarAction.js";

import { cancelar } from "../acciones/cancelarAction.js";

const conectar = async () => {
  if (connection.state === signalR.HubConnectionState.Connected) {
    return;
  }

  try {
    await connection.start();
    console.log("SignalR conectado");
    connectionStatus.textContent = "Conectado";
    connectionStatus.className = "badge text-bg-success";

    btnBuscar.disabled = false;

    console.log("SignalR conectado");
  } catch (error) {
    connectionStatus.textContent = "Desconectado";
    connectionStatus.className = "badge text-bg-secondary";
    btnBuscar.disabled = true;
    console.error("Error al conectar con SignalR:", error);
  }
};

const init = async () => {
  btnBuscar.disabled = true;
  btnCancelar.disabled = true;

  registrarEventosSignalR();

  btnBuscar.addEventListener("click", buscar);

  btnCancelar.addEventListener("click", cancelar);

  await conectar();
};

export default {
  init,
};
