# Stop event propagation between nested components

stopPropagation prevents this event from propagating through Blazor's event scope to the parent's handler.

1. **Click the nested button** Only the child count changes.
2. **Click the surrounding parent area** The parent handler runs when propagation is not stopped.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
