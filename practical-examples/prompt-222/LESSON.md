# Add keyboard navigation to menus, dialogs and interactive controls

A native dialog opened with showModal participates in modal focus behavior and Escape cancellation. A custom widget must implement its documented keyboard interaction.

1. **Open the dialog and navigate it with the keyboard** Focus enters the dialog, stays within its modal scope, and returns on close.
2. **Inspect the component and supporting code** Follow the actual event, state, culture, or accessibility implementation.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
