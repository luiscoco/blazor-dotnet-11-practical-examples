# Create component-scoped services using appropriate DI scopes

OwningComponentBase<T> creates a scope owned by the component and exposes its resolved service through Service. Disposing the component disposes that scope.

1. **Compare the circuit ID and child IDs** Each OwningComponentBase creates its own scope.
2. **Recreate a child** Its owned scoped service changes without replacing the sibling.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
