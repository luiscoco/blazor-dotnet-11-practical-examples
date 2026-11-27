# Create components accepting ChildContent

ChildContent is the conventional parameter for markup placed between component tags. A wrapper controls the outer layout while callers supply the contents.

1. **Inspect the caller's heading and paragraph** They are placed inside the reusable panel.
2. **Compare parent and Panel** The wrapper accepts ChildContent instead of hardcoding caller content.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
