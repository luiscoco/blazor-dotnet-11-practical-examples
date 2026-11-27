# Preserve server culture during WebAssembly prerendering and activation

By default .NET11 transfers server CurrentCulture and CurrentUICulture to WebAssembly activation before satellite resources load.

1. **Select a culture before browser activation** The server and WebAssembly displays preserve the same culture and formatted values.
2. **Read the implementation alongside the infographic** The source excerpts identify the exact .NET 11 API and its observable role.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
