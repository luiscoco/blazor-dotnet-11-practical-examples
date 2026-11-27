# Implement an interactive component using Interactive Server

Render modes choose where component events execute. This lab reports the actual environment instead of hardcoding a renderer label.

1. **Read the renderer and browser flags** The values come from the current renderer, including prerendering and activation.
2. **Handle an event** The count and timestamp identify the environment that actually handled it.
3. **Stop the server after loading** The server-interactive connection is lost; event handling requires that connection.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
