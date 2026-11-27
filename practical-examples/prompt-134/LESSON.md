# Implement JavaScript object reference cleanup

Owned JS references need explicit disposal. On Interactive Server, the browser may already be disconnected when component cleanup runs.

1. **Mount, use, and remove the browser object** The object reference is disposed when its component is removed.
2. **Read the module and component snippets** Follow the JS boundary and cleanup in the actual source.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
