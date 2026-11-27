# Optimize component rendering using ShouldRender and @key

Stable keys preserve item identity within siblings. ShouldRender controls subsequent component rerenders; the first render still occurs.

1. **Update the parent and recreate a keyed child** Compare gated renders with a newly created component identity.
2. **Read the implementation and repeat under the same conditions** Compare actual behavior; the app does not fabricate performance scores.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
