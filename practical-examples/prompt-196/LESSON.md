# Implement SignalR authentication refresh in .NET 11

In .NET 11 a hub can accept refreshed credentials without replacing the active connection. The refreshed principal must identify the same SignalR user.

1. **Run the included authenticated client and refresh its token** The reconnecting SignalR connection requests a current token.
2. **Read the implementation and configuration** Observe the actual middleware, connection, or lifecycle API rather than a simulated result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
