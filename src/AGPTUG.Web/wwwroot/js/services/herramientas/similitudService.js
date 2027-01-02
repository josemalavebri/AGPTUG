const createConnection = (signalR) => {
  return new signalR.HubConnectionBuilder()
    .withUrl("/hubs/propuestas")
    .withAutomaticReconnect()
    .build();
};

const connect = async (connection) => {
  if (connection.state !== "Connected") {
    await connection.start();
  }
};

const subscribe = (connection, actions) => {
  connection.on("ActualizarTop100", actions.onResults);
  connection.on("ProcesoFinalizado", actions.onFinished);
  connection.on("ProcesoCancelado", actions.onCancelled);
  connection.on("ErrorBusqueda", actions.onError);
  connection.onreconnecting(actions.onReconnecting);
  connection.onreconnected(actions.onReconnected);
  connection.onclose(actions.onDisconnected);
};

const buscar = (connection, nombre) => connection.send("CompararPropuestasNombre", nombre);
const cancelar = (connection) => connection.invoke("CancelarBusqueda");

export default { createConnection, connect, subscribe, buscar, cancelar };
