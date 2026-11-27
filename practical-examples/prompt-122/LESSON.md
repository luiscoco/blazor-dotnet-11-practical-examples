# Synchronize state changes across unrelated components

Subscribers request a render when shared state changes. InvokeAsync marshals external notifications to the component renderer.

1. **Change state from a sibling component** The summary updates without a parent parameter chain.
2. **Inspect change subscription and disposal** Consumers subscribe to and release state notifications.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
