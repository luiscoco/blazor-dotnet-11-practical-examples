param(
    [Parameter(Mandatory=$true)][string]$DeploymentToken
)
dotnet publish -c Release
npx @azure/static-web-apps-cli deploy ./bin/Release/net11.0/publish/wwwroot --deployment-token $DeploymentToken --env production
