let button, nav, handler;
export function attach() {
  button = document.getElementById("toggle");
  nav = document.getElementById("workshop-nav");
  handler = () => {
    const open = button.getAttribute("aria-expanded") !== "true";
    button.setAttribute("aria-expanded", String(open));
    nav.hidden = !open;
  };
  button.addEventListener("click", handler);
}
export function dispose() {
  button?.removeEventListener("click", handler);
}
