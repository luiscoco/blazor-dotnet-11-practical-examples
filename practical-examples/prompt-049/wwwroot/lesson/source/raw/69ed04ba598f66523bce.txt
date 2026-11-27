let previous;
export function attach() {
  previous = document.title;
  document.title = "Workshop ready";
}
export function detach() {
  document.title = previous;
}
