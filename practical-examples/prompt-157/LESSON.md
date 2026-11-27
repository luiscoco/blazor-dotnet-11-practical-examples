# Implement database transactions for multi-step operations

A transaction groups multiple database operations into one atomic unit. If the unit fails before commit, disposing the transaction rolls it back.

1. **Compare commit with failure after the first insert** Commit adds two rows; rollback leaves the row count unchanged.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
