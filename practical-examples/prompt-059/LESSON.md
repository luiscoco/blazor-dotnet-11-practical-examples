# Build a debounced search box with cancellation support

Each edit cancels the previous delay/request. Only a quiet interval starts the latest search. Passing the token to the API helps prevent stale work.

1. **Type several characters rapidly** Canceled delays do not finish searches for earlier input.
2. **Pause typing** Only the latest query updates the results and request count.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
