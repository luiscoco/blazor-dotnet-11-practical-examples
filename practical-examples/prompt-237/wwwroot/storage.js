const dbPromise = new Promise((resolve, reject) => {
  const r = indexedDB.open("workshop-catalog", 1);
  r.onupgradeneeded = () => {
    r.result.createObjectStore("products", { keyPath: "id" });
    r.result.createObjectStore("outbox", { keyPath: "operationId" });
  };
  r.onsuccess = () => resolve(r.result);
  r.onerror = () => reject(r.error);
});
async function put(store, rows) {
  const db = await dbPromise;
  return new Promise((resolve, reject) => {
    const t = db.transaction(store, "readwrite");
    for (const row of rows) t.objectStore(store).put(row);
    t.oncomplete = () => resolve();
    t.onerror = () => reject(t.error);
    t.onabort = () => reject(t.error || new Error("Transaction aborted"));
  });
}
async function all(store) {
  const db = await dbPromise;
  return new Promise((resolve, reject) => {
    const t = db.transaction(store, "readonly");
    const r = t.objectStore(store).getAll();
    t.oncomplete = () => resolve(r.result);
    t.onerror = () => reject(t.error);
  });
}
export async function save(name) {
  const current = (await all("products"))[0];
  await put("products", [{ id: 1, name, version: current?.version || 0 }]);
  return "Saved to IndexedDB";
}
export async function load() {
  return JSON.stringify(await all("products"));
}
export async function queue(name) {
  const current = (await all("products"))[0];
  const operationId = crypto.randomUUID();
  await put("outbox", [{ operationId, name, version: current?.version || 0 }]);
  return operationId;
}
export async function sync(endpoint) {
  const db = await dbPromise;
  for (const row of await all("outbox")) {
    const response = await fetch(endpoint, {
      method: "POST",
      headers: { "Content-Type": "application/json", "Idempotency-Key": row.operationId },
      body: JSON.stringify(row),
    });
    if (response.status === 409) {
      const conflict = await response.json();
      if (conflict.current) await put("products", [conflict.current]);
      throw new Error(
        "Version conflict. Server record loaded; review and queue a new change. The old outbox entry is retained.",
      );
    }
    if (!response.ok) throw new Error(`Sync failed: ${response.status}`);
    const result = await response.json();
    if (result.id) await put("products", [result]);
    await new Promise((resolve, reject) => {
      const t = db.transaction("outbox", "readwrite");
      t.objectStore("outbox").delete(row.operationId);
      t.oncomplete = resolve;
      t.onerror = () => reject(t.error);
    });
  }
  return "Outbox synchronized";
}
export async function notify() {
  if (!("Notification" in window)) return "Notifications unavailable";
  const permission = await Notification.requestPermission();
  if (permission === "granted")
    new Notification("Workshop reminder", { body: "Your Blazor workshop starts soon." });
  return permission;
}

let syncEndpoint;
async function retry() {
  if (syncEndpoint) {
    try {
      await sync(syncEndpoint);
    } catch (error) {
      console.info("Outbox retained:", error.message);
    }
  }
}
export function connect(endpoint) {
  syncEndpoint = endpoint;
  window.addEventListener("online", retry);
}
export function dispose() {
  window.removeEventListener("online", retry);
}
export async function outbox() {
  return JSON.stringify(await all("outbox"));
}
export async function resolveConflict(operationId, name) {
  const current = (await all("products"))[0];
  if (!current) throw new Error("Synchronize first to load the current server version");
  const db = await dbPromise;
  return new Promise((resolve, reject) => {
    const t = db.transaction("outbox", "readwrite");
    const store = t.objectStore("outbox");
    const request = store.get(operationId);
    request.onsuccess = () => {
      if (!request.result) {
        t.abort();
        return;
      }
      store.delete(operationId);
      store.put({ operationId: crypto.randomUUID(), name, version: current.version });
    };
    t.oncomplete = () => resolve("Conflicting operation replaced after explicit review");
    t.onerror = () => reject(t.error);
    t.onabort = () => reject(new Error("Choose an existing outbox operation ID"));
  });
}
