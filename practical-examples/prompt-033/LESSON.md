# Implement child-to-parent communication with EventCallback<T>

EventCallback<T> carries a typed value to a parent handler. InvokeAsync lets asynchronous handlers finish before the event task completes.

1. **Edit values in the child and send** The parent displays the exact typed payload and callback count.
2. **Inspect EventCallback<SaveRequest>** The callback is the child-to-parent communication boundary.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
