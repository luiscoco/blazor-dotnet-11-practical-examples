# Integrate Chart.js into a reusable Blazor chart component

A reusable Blazor wrapper supplies data and a canvas reference to a Chart.js module, then manages chart updates and disposal.

1. **Add bookings** The first chart updates its existing Chart.js instance.
2. **Compare the second chart and inspect cleanup** The second instance retains its data; each component destroys its chart on disposal.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
