# Resolve client-server data conflicts after offline editing

Optimistic concurrency rejects edits based on an outdated version so clients can choose a merge or reload.

1. **Conflict review** Use two clients to edit the same server version, inspect the conflict, then explicitly replace the reviewed operation.
2. **Inspect browser state** The values come from the real browser APIs and this application origin.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
