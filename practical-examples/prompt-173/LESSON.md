# Build user registration and email verification workflows

Registration and confirmation are separate steps. Identity generates a time-limited confirmation token and validates it when the user follows the link.

1. **Register** Configure real SMTP settings. An unconfirmed account cannot bypass the confirmation requirement.
2. **Resend confirmation** Compare the actual account state, response, or authorization result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
