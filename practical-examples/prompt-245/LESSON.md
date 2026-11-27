# Implement native file selection and upload

Native file selection returns a FileResult. Stream its content to an authenticated upload endpoint instead of assuming a usable filesystem path.

1. **Native file selection** Choose a real file in the operating-system picker; configure the real upload endpoint to send it.
2. **Read the host and service implementation** The Razor UI calls the platform implementation through DI.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
