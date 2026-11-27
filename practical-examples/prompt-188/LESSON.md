# Prevent cross-site scripting and unsafe markup injection

Normal Razor string expressions are HTML-encoded. The markup-like value is displayed as text rather than interpreted as trusted HTML.

1. **Enter HTML and compare encoded versus explicitly trusted rendering** Normal Razor output displays text; only deliberate MarkupString rendering interprets markup.
2. **Read the implementation and configuration** Observe the actual middleware, connection, or lifecycle API rather than a simulated result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
