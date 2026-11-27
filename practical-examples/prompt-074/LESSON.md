# Implement component-specific styles using CSS isolation

A matching .razor.css file scopes selectors to the component's rendered elements. Blazor generates scoped attributes and a bundled stylesheet.

1. **Compare the two highlight class names** Only the child receives the isolated selector.
2. **Inspect the child CSS** The stylesheet is collocated and scoped to that component.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
