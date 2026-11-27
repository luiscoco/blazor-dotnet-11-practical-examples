# Implement soft deletion and query filters

Soft deletion marks data instead of physically removing it. A global query filter excludes marked rows from normal queries.

1. **Delete a product and query again** The query filter hides it while the database retains the deleted row.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
