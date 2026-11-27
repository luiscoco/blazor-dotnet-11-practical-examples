# Build a multimodal AI chat with secure document uploads

A multimodal chat needs an application-owned upload pipeline before documents are sent to a model. Enforce limits, inspect content and apply access controls.

1. **Upload a supported document and ask about it** Validated file content is sent as untrusted data to the real Azure model.
2. **Inspect the transport and provider snippets** These examples require the configured real Azure OpenAI deployment and do not synthesize provider answers.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
