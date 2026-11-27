# Implement optimistic concurrency with version checks

A concurrency token is included in the update/delete condition. If another writer changed the row, EF reports a conflict instead of silently overwriting it.

1. **Load snapshots, save A, then save B** B reports a concurrency conflict; it cannot overwrite A.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
