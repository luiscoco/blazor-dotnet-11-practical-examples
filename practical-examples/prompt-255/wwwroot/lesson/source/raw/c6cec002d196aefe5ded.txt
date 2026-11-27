param(
    [Parameter(Mandatory=$true)][string]$ResourceGroup,
    [Parameter(Mandatory=$true)][string]$Name,
    [Parameter(Mandatory=$true)][string]$Image
)
az containerapp update --resource-group $ResourceGroup --name $Name --image $Image
