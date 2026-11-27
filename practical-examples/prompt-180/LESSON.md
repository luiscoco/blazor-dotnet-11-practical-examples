# Implement a secure browser-to-backend authentication architecture

A backend-for-frontend keeps confidential tokens and service credentials on the server. The browser uses its application session to call authorized same-origin endpoints.

1. **Sign in through server** The browser uses an HttpOnly authentication cookie. A server secret is never copied to browser code.
2. **Call protected backend** Compare the actual account state, response, or authorization result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
