# Implement an AI agent that proposes database changes requiring explicit approval

Have the agent create a proposal, then let the user inspect the exact change before a separately authorized server operation applies it.

1. **Sign in, request a change, review it, then approve** The owner-scoped immutable proposal is checked and applied only after explicit confirmation.
2. **Inspect the transport and provider snippets** These examples require the configured real Azure OpenAI deployment and do not synthesize provider answers.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
