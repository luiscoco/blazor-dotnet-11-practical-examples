const timers = new Map();
export function attach(element) {
  const id = crypto.randomUUID();
  element.textContent = new Date().toLocaleTimeString();
  timers.set(
    id,
    setInterval(() => (element.textContent = new Date().toLocaleTimeString()), 1000),
  );
  return id;
}
export function detach(id) {
  clearInterval(timers.get(id));
  timers.delete(id);
}
export function active() {
  return timers.size;
}
