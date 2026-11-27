# Demonstrate .NET 11 client-side validation for static SSR forms

Static SSR forms emit .NET 11 client-validation metadata by default. Opting out of that browser check leaves authoritative server validation intact.

1. **Submit an invalid email in the first form** With JavaScript active the client rejects it before a POST.
2. **Submit the same invalid email in the server-only form** The request reaches the server and is rejected there.
3. **Submit a valid email** The real server submission count increments only on successful validation.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
