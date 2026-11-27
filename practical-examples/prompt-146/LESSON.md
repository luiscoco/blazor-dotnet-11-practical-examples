# Implement request cancellation and timeouts

Cancellation makes pending I/O stop cooperatively. A timeout token bounds how long this operation should remain active.

1. **Start the slow request and cancel it** The CancellationToken aborts the actual HTTP request.
2. **Inspect the request implementation** The cancellation, authentication, or streaming behavior is in the actual code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
