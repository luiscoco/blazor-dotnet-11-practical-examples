# Preserve state between prerendering and interactive rendering

PersistentState transfers a serializable property between prerender and interactive activation. The null guard avoids overwriting a restored value.

1. **Compare the quote ID before and after hydration** PersistentState carries prerender data into interactivity.
2. **Reload the document** A new request creates a fresh quote instead of claiming durable storage.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
