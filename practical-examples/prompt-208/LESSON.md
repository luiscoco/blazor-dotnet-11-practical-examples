# Optimize HTTP requests and browser caching

Fingerprint-aware static asset URLs support long-lived caching and correct invalidation when content changes.

1. **Load a resource twice and inspect HTTP headers** The actual cache policy controls revalidation and transfer.
2. **Read the implementation and repeat under the same conditions** Compare actual behavior; the app does not fabricate performance scores.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
