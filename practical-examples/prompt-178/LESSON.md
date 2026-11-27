# Integrate an external OpenID Connect identity provider

A local cookie maintains the app session while OpenID Connect handles the external identity-provider challenge and callback. Authorization Code with PKCE protects the code exchange.

1. **External provider sign-in** Configure the real OIDC authority, client ID, secret and redirect URI. The authorization-code flow returns through the server.
2. **Linked external accounts** Compare the actual account state, response, or authorization result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
