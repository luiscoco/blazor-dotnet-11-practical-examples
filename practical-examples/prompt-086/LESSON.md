# Persist prerendered data using PersistentComponentState

Persistent component state transfers serialized prerendered data to the interactive instance. The null check preserves restored data instead of fetching again.

1. **Start a fresh server and load the page** The catalog call count is one after activation.
2. **Compare persisted data** The interactive component reuses prerendered data.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
