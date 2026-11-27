# Avoid duplicate API requests during prerendering and hydration

A prerendered and interactive instance normally initialize separately. Persisting the result and guarding the load prevents duplicate requests across that transition.

1. **Inspect request count after hydration** Initialization does not repeat the catalog fetch.
2. **Inspect the null guard and PersistentState** Restored data prevents a duplicate request.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
