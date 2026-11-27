let connection;
export async function attach(dotnet) {
  const signalR = await import("https://cdn.jsdelivr.net/npm/@microsoft/signalr@10.0.0/+esm");
  connection = new signalR.HubConnectionBuilder()
    .withUrl("/workspace-events")
    .withAutomaticReconnect()
    .build();
  connection.on("changed", () => dotnet.invokeMethodAsync("ProjectsChanged"));
  await connection.start();
}
export async function dispose() {
  if (connection) await connection.stop();
}
