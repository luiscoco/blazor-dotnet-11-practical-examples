# Demonstrate @key, @ref, and Razor render fragments

@ref captures an element after interactive rendering. RenderFragment stores reusable UI code. In lists, @key="item.Id" preserves identity among siblings.

1. **Edit a row then reverse the list** The keyed DOM input follows its stable person identity.
2. **Click Focus attendee** An element reference focuses the real input; a fragment supplies reusable markup.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
