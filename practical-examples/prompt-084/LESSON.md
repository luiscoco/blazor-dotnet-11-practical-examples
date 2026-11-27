# Enable streaming rendering for asynchronous server-side content

StreamRendering lets the server send initial HTML before an asynchronous load completes, then stream the updated UI.

1. **Reload the page** A placeholder arrives before asynchronous content completes.
2. **Read the later content** StreamRendering delivers the completed region in a later response segment.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
