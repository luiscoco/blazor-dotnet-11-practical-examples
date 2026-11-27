# Implement secure login and logout with authentication cookies

SignInManager validates credentials and issues or removes the authentication cookie. Sign-in results can require two-factor authentication or report account restrictions.

1. **Sign in** Compare the private route before and after signing in; logout uses the antiforgery-protected account form.
2. **Account settings and logout** Compare the actual account state, response, or authorization result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
