self.importScripts("./service-worker-assets.js");
const name = "workshop-" + self.assetsManifest.version;
const urls = self.assetsManifest.assets
  .filter((x) => !x.url.endsWith(".gz") && !x.url.endsWith(".br") && x.url !== "service-worker.js")
  .map((x) => new Request(x.url, { integrity: x.hash, cache: "no-cache" }));
self.addEventListener("install", (e) => e.waitUntil(caches.open(name).then((c) => c.addAll(urls))));
self.addEventListener("activate", (e) =>
  e.waitUntil(
    caches
      .keys()
      .then((keys) =>
        Promise.all(
          keys.filter((k) => k.startsWith("workshop-") && k !== name).map((k) => caches.delete(k)),
        ),
      ),
  ),
);
self.addEventListener("fetch", (e) => {
  if (e.request.method === "GET" && new URL(e.request.url).origin === location.origin)
    e.respondWith(caches.match(e.request).then((c) => c || (e.request.mode === "navigate" ? caches.match("index.html").then((shell) => shell || fetch(e.request)) : fetch(e.request))));
});
