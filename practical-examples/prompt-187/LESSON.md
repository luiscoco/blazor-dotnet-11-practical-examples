# Demonstrate CSRF protection for static SSR forms in .NET 11

CSRF protection prevents another site from using a victim's browser session to perform unintended state-changing requests. Use the framework's current validation pipeline.

1. **Submit the static SSR form normally, then omit its antiforgery token** The legitimate form succeeds; the tokenless request is rejected by antiforgery middleware.
2. **Read the implementation and configuration** Observe the actual middleware, connection, or lifecycle API rather than a simulated result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
