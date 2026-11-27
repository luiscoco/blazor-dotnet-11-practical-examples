# Explain lifecycle differences between prerendering and interactivity

Prerendering creates server HTML. Interactive activation creates a new instance and runs its initialization again. After-render hooks run only for interactive rendering.

1. **Compare prerender and current instance IDs** The interactive component is a different instance.
2. **Reload and compare again** Prerendering and activation repeat with new real identifiers.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
