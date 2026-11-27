# Implement infinite-scroll detection using IntersectionObserver

A sentinel near the list end triggers loading when it enters the viewport. Guarding concurrent loads avoids duplicate requests.

1. **Scroll to the sentinel** IntersectionObserver requests the next batch.
2. **Read the module and component snippets** Follow the JS boundary and cleanup in the actual source.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
