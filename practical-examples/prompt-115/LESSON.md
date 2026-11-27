# Configure strongly typed settings with the Options pattern

The Options pattern binds a named configuration section to a typed settings class. Consumers depend on settings rather than raw string keys.

1. **Inspect strongly typed booking settings** Options binding supplies the actual title and capacity.
2. **Set an invalid capacity and restart** ValidateOnStart rejects settings outside the declared range.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
