// ======================================================
// REGISTRO DE EVENTOS DE SIGNALR
// ======================================================

const initEvents = (connection, actions) => {
  connection.on("ActualizarTop100", actions.onResults);
  connection.on("ProcesoFinalizado", actions.onFinished);
  connection.on("ProcesoCancelado", actions.onCancelled);
  connection.on("ErrorBusqueda", actions.onError);
  connection.onreconnecting(actions.onReconnecting);
  connection.onreconnected(actions.onReconnected);
  connection.onclose(actions.onDisconnected);
  return true;
};

export default { initEvents };
