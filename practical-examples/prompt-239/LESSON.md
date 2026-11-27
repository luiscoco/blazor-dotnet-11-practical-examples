# Demonstrate runtime configuration and environment variables in WebAssembly

The .NET 11 WebAssembly configuration pipeline can expose runtime-provided environment values through IConfiguration.

1. **Public runtime configuration** Inspect the endpoint and feature flag supplied to the browser. Browser configuration must contain no secrets.
2. **Inspect browser state** The values come from the real browser APIs and this application origin.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
