window.coursePwa = {
  inspect: async () => {
    const registration =
      "serviceWorker" in navigator ? await navigator.serviceWorker.getRegistration() : null;
    return JSON.stringify(
      {
        online: navigator.onLine,
        secureContext: window.isSecureContext,
        displayMode: matchMedia("(display-mode: standalone)").matches ? "standalone" : "browser",
        serviceWorkerScope: registration?.scope || null,
        activeWorker: registration?.active?.scriptURL || null,
        controller: navigator.serviceWorker?.controller?.scriptURL || null,
        caches: "caches" in window ? await caches.keys() : [],
        notificationPermission: "Notification" in window ? Notification.permission : "unsupported",
        baseURI: document.baseURI,
      },
      null,
      2,
    );
  },
};
