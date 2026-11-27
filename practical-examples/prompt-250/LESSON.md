# Build a cross-platform offline-first Hybrid application with synchronization

A portable Hybrid UI can coordinate native local storage, an outbox and an authenticated API through an injected sync service.

1. **Native offline outbox** Save a local note, then synchronize its durable queued operation with the real configured endpoint.
2. **Read the host and service implementation** The Razor UI calls the platform implementation through DI.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
