# Implement conditional UI with AuthorizeView

AuthorizeView adapts visible UI to authentication or authorization state. It is a presentation tool, not the enforcement boundary.

1. **Sign in** AuthorizeView changes visible content. The protected API and route still enforce authorization independently.
2. **Protected operation** Compare the actual account state, response, or authorization result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
