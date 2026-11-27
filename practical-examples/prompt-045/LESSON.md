# Implement conditional rendering using ShouldRender

ShouldRender can suppress later UI renders, but it does not stop event handlers or field changes. The initial render always occurs.

1. **Click the parent button three times** Parent ticks advance every time; child snapshots update by revision bucket.
2. **Read the child render count** ShouldRender gates actual child rendering even though ParentTick changes.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
