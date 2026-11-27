# Implement flash messages using Blazor's .NET 11 TempData support

TempData carries short-lived values across HTTP requests, useful for a post-redirect-get success message. Reading normally consumes the value.

1. **Save the static SSR form** TempData carries a message through the redirect.
2. **Refresh again** The one-time message has been consumed.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
