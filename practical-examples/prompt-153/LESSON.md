# Implement CRUD operations using IDbContextFactory

IDbContextFactory creates a context for one unit of work. Disposing it after the operation avoids holding a non-thread-safe context for an entire server circuit.

1. **Add and edit records** Each service operation creates and disposes its own DbContext.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
