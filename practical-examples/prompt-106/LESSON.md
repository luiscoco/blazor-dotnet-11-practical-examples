# Implement asynchronous validation using IAsyncValidatableObject

IAsyncValidatableObject can await I/O during model validation. The directory service reads a real file rather than returning a hardcoded UI status.

1. **Submit ada@example.com** The awaited file lookup rejects an existing email.
2. **Submit a new address** The async rule completes before the valid-submit callback runs.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
