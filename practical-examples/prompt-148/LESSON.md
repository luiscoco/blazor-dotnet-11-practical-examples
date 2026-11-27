# Implement authenticated API calls without exposing server secrets

An authenticated request sends a user-scoped token issued by the configured identity system. The backend independently validates identity and permissions.

1. **Configure the upstream API on the server and call it** The server adds its secret; the browser receives only the upstream result.
2. **Inspect the request implementation** The cancellation, authentication, or streaming behavior is in the actual code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
