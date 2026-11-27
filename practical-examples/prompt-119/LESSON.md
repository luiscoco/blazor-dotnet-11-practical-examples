# Configure safe browser-accessible settings without exposing secrets

Browser configuration is downloadable public data. Public endpoint locations and presentation flags are suitable; connection strings and API secrets are not.

1. **Open the public configuration endpoint** Only the explicit public whitelist is returned.
2. **Configure a server-only secret** The page can show that it exists without rendering its value.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
