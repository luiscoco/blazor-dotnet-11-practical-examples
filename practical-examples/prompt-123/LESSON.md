# Implement parent-child state coordination

Parent-owned state flows to children as values; typed callbacks report requested changes. This keeps one authoritative value.

1. **Request a change from either child** The parent accepts and sends the value to both children.
2. **Reset in the parent** Both parameter views update because state remains parent-owned.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
