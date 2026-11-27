# Build a retrieval-augmented generation (RAG) chatbot with source citations

A RAG answer should reference retrieved documents the user is allowed to access. Map citations to verified retrieval IDs rather than accepting invented model URLs.

1. **Ask a question about the provided corpus** The retrieval code supplies matching source excerpts; the answer includes source citations.
2. **Inspect the transport and provider snippets** These examples require the configured real Azure OpenAI deployment and do not synthesize provider answers.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
