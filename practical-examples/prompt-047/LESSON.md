# Implement safe UI updates through InvokeAsync

External notifications may arrive outside the renderer's synchronization context. InvokeAsync safely schedules state changes and a render on that context.

1. **Watch external timer ticks** UI updates arrive without a browser click.
2. **Inspect InvokeAsync** The external callback marshals changes onto the renderer dispatcher.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
