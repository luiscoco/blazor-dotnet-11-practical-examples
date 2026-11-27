# Demonstrate OnAfterRender and OnAfterRenderAsync

After-render callbacks run when interactive UI has rendered and element references are usable. firstRender guards work needed only once per instance.

1. **Wait for activation** The actual input receives focus from OnAfterRenderAsync.
2. **Click Rerender** Later after-render calls do not steal focus again.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
