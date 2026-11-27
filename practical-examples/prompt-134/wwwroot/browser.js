let timer;
export function start() {
  clearInterval(timer);
  timer = setInterval(() => {
    const el = document.getElementById("clock");
    if (el) el.textContent = new Date().toLocaleTimeString();
  }, 1000);
}
export function dispose() {
  clearInterval(timer);
}
