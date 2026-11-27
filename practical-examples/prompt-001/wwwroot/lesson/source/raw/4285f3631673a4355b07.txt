$ErrorActionPreference='Stop'
$version = dotnet --version
if ($LASTEXITCODE -ne 0 -or $version -notlike '11.*') { throw 'Install the .NET 11 SDK first.' }
dotnet --info
dotnet build
