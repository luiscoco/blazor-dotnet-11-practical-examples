# Design tenant isolation for a multi-tenant Blazor application

An instance-scoped tenant value can parameterize database query filtering. Tenant identity must come from trusted server-side authentication and authorization.

1. **Request tenant records** The server derives tenant_id from the authenticated claims. An account without a tenant claim is forbidden.
2. **Inspect authenticated identity** Compare the actual account state, response, or authorization result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
