# Implement an IHostedService in Blazor WebAssembly

In .NET 11 WebAssembly hosting can manage IHostedService startup and shutdown. Hosted work still runs under browser capabilities and page lifetime.

1. **Keep the browser app open for several ticks** The registered browser hosted service updates the visible state.
2. **Read the implementation and configuration** Observe the actual middleware, connection, or lifecycle API rather than a simulated result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
