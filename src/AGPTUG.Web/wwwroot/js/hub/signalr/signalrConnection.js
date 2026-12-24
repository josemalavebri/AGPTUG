const connection = new signalR.HubConnectionBuilder()
  .withUrl("/hubs/propuestas")
  .withAutomaticReconnect()
  .build();

export default connection;
