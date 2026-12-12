const connection = new signalR.HubConnectionBuilder()
  .withUrl("/hubs/tesis")
  .withAutomaticReconnect()
  .build();

export default connection;
