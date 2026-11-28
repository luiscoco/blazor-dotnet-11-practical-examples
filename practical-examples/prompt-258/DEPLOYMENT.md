# Deploy this application from GitHub Actions

The student repository includes the manual workflow at `.github/workflows/prompt-258-deploy.yml` in the repository root. A matching copy is included inside this application folder for reference. GitHub only runs workflows from the repository-root directory.

Create your own Azure web app with the .NET 11 runtime and configure an Entra workload identity with a GitHub federated credential. The workflow uses the repository's main-branch OIDC subject, not a stored client secret. Scope its deployment permission to your demonstration web app.

Set these repository Actions variables to your own values: `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `AZURE_WEBAPP_NAME`, `AZURE_RESOURCE_GROUP`, and `AZURE_WEBAPP_URL`. Use the actual HTTPS application URL returned by Azure. Supplying the resource group lets the deployment action target that app directly. Run **Deploy prompt 258 to Azure** from the Actions page on the main branch.

The workflow builds the real application, writes the commit and run URL into `deployment.json`, publishes the app, uploads the deployable files as a workflow artifact, and deploys to Azure. Its final step requests the live `/deployment` endpoint and verifies the returned commit matches the workflow commit. The application links to that same endpoint so you can inspect the deployed provenance yourself.

The checked-in `deployment.json` describes local development. It is not evidence of a completed cloud deployment. Hosting may incur charges; remove your own demonstration resources when finished.
