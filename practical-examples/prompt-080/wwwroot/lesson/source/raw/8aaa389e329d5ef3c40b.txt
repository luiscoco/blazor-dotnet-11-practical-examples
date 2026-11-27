export function apply(theme) {
  if (theme !== "light" && theme !== "dark") theme = "light";
  document.documentElement.dataset.theme = theme;
  localStorage.setItem("workshop-theme", theme);
}
export function restore() {
  const theme = localStorage.getItem("workshop-theme") === "dark" ? "dark" : "light";
  apply(theme);
  return theme;
}
