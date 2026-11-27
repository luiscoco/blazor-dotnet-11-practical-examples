# Demonstrate OnInitialized and OnInitializedAsync

Synchronous initialization sets up immediate state. Async initialization awaits I/O without blocking the renderer. Delay stands in for an external operation.

1. **Click an ordinary event several times** The instance rerenders but initialization entries do not repeat.
2. **Reload the page** A fresh instance records synchronous and asynchronous initialization.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
