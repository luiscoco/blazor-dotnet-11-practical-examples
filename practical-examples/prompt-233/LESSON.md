# Cache application resources for offline access

The published Blazor PWA worker builds a versioned app-shell cache from its asset manifest. Its default strategy serves cached app assets first.

1. **Offline shell caching** Publish Release, visit once online, then reload offline. Development workers intentionally do not provide the published cache behavior.
2. **Inspect browser state** The values come from the real browser APIs and this application origin.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
