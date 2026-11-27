param(
    [string]$Output="./publish"
)
dotnet publish -c Release -o $Output
# Install the .NET 11 Hosting Bundle on IIS and point an application pool with No Managed Code at this directory.
