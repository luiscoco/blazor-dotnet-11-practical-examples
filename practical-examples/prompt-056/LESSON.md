# Execute post-binding logic using @bind:after

@bind:after runs a delegate after the bound value has been assigned. The callback reads the updated query.

1. **Commit a search term** The after-binding callback reads the already-updated query.
2. **Inspect result matching** Filtering uses the new model value.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
