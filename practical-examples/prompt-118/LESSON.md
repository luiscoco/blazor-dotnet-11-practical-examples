# Build a simple feature-flag service

A feature-flag service exposes a configuration decision read at startup. This immutable singleton does not automatically reload configuration changes.

1. **Change Features:NewCheckout in server configuration** The service reads the real feature flag.
2. **Trigger another UI event** The consumer evaluates the currently configured flag.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
