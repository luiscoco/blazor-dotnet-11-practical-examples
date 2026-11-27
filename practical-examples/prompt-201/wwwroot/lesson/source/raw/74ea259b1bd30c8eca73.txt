export function timings() {
  const n = performance.getEntriesByType("navigation")[0];
  return n
    ? `TTFB: ${n.responseStart.toFixed(1)} ms; DOM content loaded: ${n.domContentLoadedEventEnd.toFixed(1)} ms; transfer: ${n.transferSize} bytes`
    : "Navigation timing unavailable";
}
