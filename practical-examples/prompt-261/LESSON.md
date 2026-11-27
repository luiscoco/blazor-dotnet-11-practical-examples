# Build a streaming AI chatbot using Microsoft.Extensions.AI and IChatClient

IChatClient returns an asynchronous stream of response updates. Append text incrementally and rerender through the component dispatcher.

1. **Send a question to Azure OpenAI** Tokens stream through the real IChatClient; cancel stops the request.
2. **Inspect the transport and provider snippets** These examples require the configured real Azure OpenAI deployment and do not synthesize provider answers.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
