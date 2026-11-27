param(
    [Parameter(Mandatory=$true)][string]$ResourceGroup,
    [Parameter(Mandatory=$true)][string]$AppName
)
$ErrorActionPreference="Stop"
dotnet publish -c Release -o ./publish
if($LASTEXITCODE -ne 0){throw "Publish failed"}
Compress-Archive -Path ./publish/* -DestinationPath ./publish.zip -Force
az webapp deploy --resource-group $ResourceGroup --name $AppName --src-path ./publish.zip --type zip
