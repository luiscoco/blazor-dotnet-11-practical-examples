export function locate() {
  return new Promise((resolve, reject) =>
    navigator.geolocation.getCurrentPosition(
      (p) => resolve(`${p.coords.latitude}, ${p.coords.longitude}; accuracy ${p.coords.accuracy}m`),
      (e) => reject(new Error(e.message)),
      { timeout: 10000 },
    ),
  );
}
export function dispose() {}
