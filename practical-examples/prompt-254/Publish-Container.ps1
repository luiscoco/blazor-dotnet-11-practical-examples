param(
    [string]$Image="workshop-web"
)
dotnet publish -c Release -t:PublishContainer -p:ContainerRepository=$Image
# Requires a running local container runtime or configured remote registry.
