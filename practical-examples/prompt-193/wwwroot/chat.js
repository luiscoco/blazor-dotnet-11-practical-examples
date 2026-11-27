let connection;
export async function connect(room) {
  if (connection) await connection.stop();
  const signalR = await import("https://cdn.jsdelivr.net/npm/@microsoft/signalr@10.0.0/+esm");
  connection = new signalR.HubConnectionBuilder()
    .withUrl("/workshop")
    .withAutomaticReconnect()
    .build();
  connection.on("metric", (metric) => {
    document.getElementById("status").textContent =
      `Managed memory: ${Math.round(metric.managedBytes / 1048576)} MiB · Working set: ${Math.round(metric.workingSet / 1048576)} MiB · ${metric.time}`;
  });
  connection.on("message", (who, text) => {
    const li = document.createElement("li");
    li.textContent = who + ": " + text;
    document.getElementById("messages").append(li);
  });
  connection.onreconnecting(() => (document.getElementById("status").textContent = "Reconnecting"));
  connection.onreconnected(async () => {
    await connection.invoke("Join", room);
    document.getElementById("status").textContent = "Connected";
  });
  await connection.start();
  await connection.invoke("Join", room);
  document.getElementById("status").textContent = "Connected to " + room;
}
export async function send(room, message) {
  await connection.invoke("Send", room, message);
}
export async function dispose() {
  if (connection) await connection.stop();
}
