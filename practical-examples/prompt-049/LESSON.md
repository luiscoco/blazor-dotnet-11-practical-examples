# Implement asynchronous resource cleanup with IAsyncDisposable

IAsyncDisposable supports awaited cleanup. This example releases a previously imported JS module reference and tolerates a disconnected server circuit.

1. **Mount then inspect browser resources** The module reports an actual interval handle.
2. **Remove then inspect again** IAsyncDisposable awaited JavaScript cleanup and the count returns to zero.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
