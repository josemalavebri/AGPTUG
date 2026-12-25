// ======================================================
// CREACIÓN DE LA CONEXIÓN
// ======================================================

const init = (signalR) => {
  return new signalR.HubConnectionBuilder()
    .withUrl("/hubs/propuestas")
    .withAutomaticReconnect()
    .build();
};

export default { init };
