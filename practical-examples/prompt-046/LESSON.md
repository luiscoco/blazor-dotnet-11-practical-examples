# Trigger UI updates safely using StateHasChanged

StateHasChanged requests a render. Awaiting an incomplete task lets the renderer display intermediate state; multiple requests can be coalesced.

1. **Run the staged import** Each stage becomes visible before the next wait.
2. **Read timestamps in the trace** Explicit render requests expose intermediate asynchronous state.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
