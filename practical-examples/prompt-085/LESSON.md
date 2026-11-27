# Create loading placeholders that work with streaming SSR

An explicit null loading state distinguishes pending work from a successful empty result. Streaming SSR can replace the placeholder when the load finishes.

1. **Reload with network throttling** An accessible loading placeholder is visible while content is pending.
2. **Wait for completion** The final list replaces the loading state.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
