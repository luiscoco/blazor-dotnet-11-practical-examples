export async function notify(dotnet) {
  await dotnet.invokeMethodAsync(
    "Receive",
    "Browser event received at " + new Date().toISOString(),
  );
}
export function dispose() {}
