# Implement password reset and account lockout

Password reset uses a server-generated token rather than revealing the old password. Lockout limits repeated failed sign-in attempts.

1. **Request reset email** Request the real reset email through SMTP; repeated failed sign-in attempts exercise the configured lockout.
2. **Sign in** Compare the actual account state, response, or authorization result.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
