# Configure your own services

These applications use real providers. Keys and provider resources are not supplied.

## Azure OpenAI

Create a compatible deployment, then configure the selected server-side application:

~~~powershell
cd practical-examples/prompt-261
dotnet user-secrets set "Foundry:Endpoint" "https://YOUR-RESOURCE.openai.azure.com/"
dotnet user-secrets set "Foundry:Deployment" "YOUR-DEPLOYMENT-NAME"
dotnet user-secrets set "Foundry:ApiKey" "YOUR-API-KEY"
dotnet run
~~~

Use the deployment name from your own resource. The adapter uses the Azure OpenAI v1 Responses endpoint. Your deployment must support the requested capability, including image input for multimodal lessons.

Alternatively set server environment variables Foundry__Endpoint, Foundry__Deployment and Foundry__ApiKey. Keep them server-side. Configure the individual application you are running.

## Other providers

- **SMTP:** use your real SMTP host, sender, user and password for Identity email workflows.
- **SQL Server:** set ConnectionStrings__Catalog for prompt 152.
- **Redis:** set ConnectionStrings__Redis for prompt 257.
- **Entra ID / OIDC:** register your application and configure its authority, client ID, server-side secret and callback URL.
- **Cloud:** use your own subscription, resource group, hostname, registry and deployment credentials.
- **Offline synchronization:** start the included SyncApi where provided and configure the documented endpoint.

Do not commit secrets or environment files. Checked-in appsettings values are configuration templates.
