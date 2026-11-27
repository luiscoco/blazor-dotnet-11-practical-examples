# Use CascadingValue to share application-level UI context

One ancestor can share UI context with many descendants. CascadingParameter consumers rerender when the supplied value changes.

1. **Change the shared UI theme** Consumers at different depths see one context.
2. **Match cascade names** The named value supplies the intended application context.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
