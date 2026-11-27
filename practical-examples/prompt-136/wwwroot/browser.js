let observer;
export function observe(dotnet) {
  observer = new IntersectionObserver((entries) => {
    if (entries[0].isIntersecting) dotnet.invokeMethodAsync("Changed", "Sentinel visible");
  });
  observer.observe(document.getElementById("sentinel"));
}
export function dispose() {
  observer?.disconnect();
}
