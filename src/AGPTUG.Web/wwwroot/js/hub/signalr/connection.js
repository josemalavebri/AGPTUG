const connection = new signalR.HubConnectionBuilder()
  .withUrl("/tesisHub")
  .withAutomaticReconnect()
  .build();

export default connection;
