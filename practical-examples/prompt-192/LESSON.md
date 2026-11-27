# Explain the difference between Blazor Server circuits and custom SignalR hubs

Interactive Server uses an internal SignalR circuit to deliver UI events and render updates. A custom hub is a separate application messaging endpoint and contract.

1. **Use the circuit counter and the hub chat separately** The circuit and custom hub use separate connections and responsibilities.
2. **Read the implementation and configuration** Observe the actual middleware, connection, or lifecycle API rather than a simulated result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
