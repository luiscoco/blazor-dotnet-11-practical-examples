# Implement component cleanup with IDisposable

Dispose releases resources the component owns. Cancelling an owned token source tells pending operations to stop before disposing the source.

1. **Mount the timer child** The real owned-resource count becomes one.
2. **Remove the child** IDisposable stops its timer and the count returns to zero.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
