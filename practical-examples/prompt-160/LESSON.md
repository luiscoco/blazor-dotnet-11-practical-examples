# Expose a secure data API for WebAssembly clients

WebAssembly obtains protected data through an authorized backend endpoint. The database and its credentials remain on the server.

1. **Sign in and request the protected API** The API enforces Identity authentication before returning data.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
