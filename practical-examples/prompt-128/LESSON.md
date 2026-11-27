# Persist static SSR state with [SupplyParameterFromSession]

The .NET 11 session supplier exposes a session value during static SSR. Unlike TempData, reading does not consume the value.

1. **Create a new session cart and reload** The session-supplied cart identifier persists across requests.
2. **Open a private browser session** The session cookie identifies a separate cart context.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
