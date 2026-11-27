# Queue offline changes and synchronize when connectivity returns

An outbox stores changes durably before transmission. Retry uses a stable operation ID so the server can deduplicate requests.

1. **Durable offline outbox** Queue a change while offline; synchronize when the real backend is available.
2. **Inspect browser state** The values come from the real browser APIs and this application origin.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
