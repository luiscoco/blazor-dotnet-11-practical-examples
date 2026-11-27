# Build a shared state container using dependency injection

A shared state container owns data and announces changes. Components consume one service instead of duplicating state.

1. **Add a seat in the picker** The separate summary reads the shared state container.
2. **Clear the cart** Both consumers observe the same state transition.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
