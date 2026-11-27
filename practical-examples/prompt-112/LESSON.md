# Compare dependency injection lifetimes in Server and WebAssembly

The same registration has different practical lifetimes: an Interactive Server circuit has its own scope, while client-side WebAssembly scoped services behave like per-app singletons.

1. **Compare the two actual runtime panels** The renderer and browser flag confirm which DI container is being observed.
2. **Open another browser tab** The server singleton remains process-wide; the browser container is a new instance.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
