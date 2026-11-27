let url, drop, picker;
function preview(file) {
  if (!file || !file.type.startsWith("image/") || file.size > 5000000) return;
  if (url) URL.revokeObjectURL(url);
  url = URL.createObjectURL(file);
  const image = document.getElementById("preview");
  image.src = url;
  image.hidden = false;
}
function over(e) {
  e.preventDefault();
}
function receive(e) {
  e.preventDefault();
  preview(e.dataTransfer.files[0]);
}
function choose(e) {
  preview(e.target.files[0]);
}
export function attach() {
  drop = document.getElementById("drop");
  picker = document.getElementById("picker");
  drop.addEventListener("dragover", over);
  drop.addEventListener("drop", receive);
  picker.addEventListener("change", choose);
}
export function dispose() {
  if (url) URL.revokeObjectURL(url);
  drop?.removeEventListener("dragover", over);
  drop?.removeEventListener("drop", receive);
  picker?.removeEventListener("change", choose);
}
