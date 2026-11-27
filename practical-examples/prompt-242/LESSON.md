# Share Razor components between Blazor Web and MAUI Hybrid

A Razor class library shares UI and presentation logic between web and Hybrid hosts. Host-specific services adapt platform capabilities.

1. **Shared Razor UI** Edit the same NoteEditor component in this native host and its WebHost companion.
2. **Read the host and service implementation** The Razor UI calls the platform implementation through DI.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
