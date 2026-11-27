# Offload CPU-intensive work using the blazorwebworker template

The .NET 11 worker template creates a library for .NET execution in a browser Web Worker. Offloading heavy computation can keep the UI thread responsive.

1. **Start the worker CPU task** The worker computes the result while the main browser UI remains responsive.
2. **Read the implementation and repeat under the same conditions** Compare actual behavior; the app does not fabricate performance scores.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
