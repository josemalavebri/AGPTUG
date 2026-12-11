import connection from "../signalr/connection.js";

import { registrarEventosSignalR } from "../signalr/eventos.js";

import { btnBuscar, btnCancelar } from "../ui/elementos.js";

import { buscar } from "../acciones/buscar.js";

import { cancelar } from "../acciones/cancelar.js";

const conectar = async () => {
  if (connection.state === signalR.HubConnectionState.Connected) {
    return;
  }

  await connection.start();

  console.log("SignalR conectado");
};

const init = async () => {
  registrarEventosSignalR();

  await conectar();

  btnBuscar.addEventListener("click", buscar);

  btnCancelar.addEventListener("click", cancelar);
  
};

export default {
  init,
};
