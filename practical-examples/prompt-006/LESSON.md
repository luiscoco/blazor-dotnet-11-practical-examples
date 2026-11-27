# Create a Blazor Web App with Interactive Auto rendering

Render modes choose where component events execute. This lab reports the actual environment instead of hardcoding a renderer label.

1. **Read the renderer and browser flags** The values come from the current renderer, including prerendering and activation.
2. **Handle an event** The count and timestamp identify the environment that actually handled it.
3. **Revisit after the browser bundle finishes downloading** Auto can choose WebAssembly on a later visit; it does not move a live component mid-session.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
