# Handle connection loss and automatic reconnection

Automatic reconnect handles a dropped established connection. UI state should tell users when updates are temporarily unavailable.

1. **Disconnect the network, then reconnect** The hub reports connection transitions and retries automatically.
2. **Read the implementation and configuration** Observe the actual middleware, connection, or lifecycle API rather than a simulated result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
