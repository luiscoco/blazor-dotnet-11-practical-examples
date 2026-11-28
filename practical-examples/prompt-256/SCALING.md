# Observe a stateful Blazor circuit across a scaled deployment

Configure the real Azure SignalR connection string through `Azure__SignalR__ConnectionString`. `AddAzureSignalR` uses `ServerStickyMode.Required` so the circuit's transport reaches its serving application instance.

Build and push the supplied Dockerfile, create a Kubernetes Secret named `azure-signalr` with key `connectionString`, and replace the registry/image placeholder in the deployment manifest. Both manifests run two application pods and inject their actual pod names into the UI.

`kubernetes.yaml` uses an NGINX ingress with cookie affinity. `kubernetes.recording.yaml` is a small alternative using a public LoadBalancer with client-IP affinity and preserved client IPs. Initial rendering and negotiation must reach the same pod. Persisted recovery state and shared Data Protection keys should be configured when your recovery or authentication requirements need them.

Wait for both pods to become ready. Open the app and select **Increment this circuit** several times. Its event count should increase while the serving pod remains stable. Verify the browser's SignalR connection uses your real service endpoint. See [Microsoft's Blazor and Azure SignalR guidance](https://learn.microsoft.com/en-us/azure/azure-signalr/signalr-tutorial-build-blazor-server-chat-app).
