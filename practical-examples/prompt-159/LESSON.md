# Add server-side filtering, sorting and pagination

Filter and page in the database rather than downloading the full table. A deterministic ordering is essential for repeatable page boundaries.

1. **Search and move between pages** Filtering, ordering, Skip and Take execute in the database.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
