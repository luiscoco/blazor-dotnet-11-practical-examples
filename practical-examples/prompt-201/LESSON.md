# Benchmark static SSR, Interactive Server and WebAssembly rendering

Measure the same page and workload across rendering modes. Navigation timings describe document loading; they do not measure when C# UI becomes interactive.

1. **Compare the four real render islands and timing panel** Static SSR cannot handle events; Server and WASM activate through their own runtimes. Page timing includes all islands.
2. **Read the implementation and repeat under the same conditions** Compare actual behavior; the app does not fabricate performance scores.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
