# Configure resilient HTTP requests using retries and backoff

A resilience handler combines policies such as retries, timeout and circuit breaking around outgoing HTTP calls. Retry policy must respect operation semantics.

1. **Run the HTTP retry probe** The response reports three attempts after two real 503 errors and backoff.
2. **Inspect the request implementation** The cancellation, authentication, or streaming behavior is in the actual code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
