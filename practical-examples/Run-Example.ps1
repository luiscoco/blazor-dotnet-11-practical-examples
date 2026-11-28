param(
    [Parameter(Mandatory = $true)]
    [ValidateRange(1, 280)]
    [int]$Number
)
$ErrorActionPreference = 'Stop'
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
$folder = Join-Path $PSScriptRoot ('prompt-{0:000}' -f $Number)
Push-Location -LiteralPath $folder
try {
    if ($Number -in @(241, 242, 243, 244, 245, 246, 247, 250)) {
        & $dotnet run --framework net11.0-windows10.0.19041.0
    } elseif ($Number -eq 260) {
        & $dotnet run --project AppHost/AppHost.csproj --launch-profile course-local
    } else {
        & $dotnet run
    }
    if ($LASTEXITCODE -ne 0) { throw "Example exited with code $LASTEXITCODE. Check its README for workload and provider requirements." }
} finally { Pop-Location }
