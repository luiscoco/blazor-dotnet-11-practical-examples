# Reduce unnecessary component parameter updates

Small immutable parameters make unchanged inputs easier for the renderer to recognize. Passing a large mutable model can cause extra child work.

1. **Render the parent without changing the primitive** The complex object receives parameters again while the unchanged primitive child can be skipped.
2. **Read the implementation and repeat under the same conditions** Compare actual behavior; the app does not fabricate performance scores.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
