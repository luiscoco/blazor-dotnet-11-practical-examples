let observer;
export function observe(dotnet) {
  observer = new ResizeObserver((entries) => {
    const r = entries[0].contentRect;
    dotnet.invokeMethodAsync("Changed", `${r.width.toFixed(0)} × ${r.height.toFixed(0)}`);
  });
  observer.observe(document.getElementById("observed"));
}
export function dispose() {
  observer?.disconnect();
}
