# Organize data access behind an application service

An application service owns the use case and hides persistence details from the component. Different implementations can use a context factory or a remote API.

1. **Use the catalog actions** The component delegates persistence to CatalogService.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
