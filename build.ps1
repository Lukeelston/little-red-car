param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath
)
$ErrorActionPreference = 'Stop'
$referenceRoot = Join-Path $PSScriptRoot '.build-refs'
$internalRoot = Join-Path $referenceRoot 'smapi-internal'
New-Item -ItemType Directory -Force -Path $internalRoot | Out-Null
# Xbox installations protect the executable. Copy only real reference DLLs so
# MSBuild never probes that executable. Never include these DLLs in a release.
foreach ($name in @('Stardew Valley.dll','StardewValley.GameData.dll','StardewModdingAPI.dll','MonoGame.Framework.dll','xTile.dll')) {
    Copy-Item -LiteralPath (Join-Path $GamePath $name) -Destination $referenceRoot
}
foreach ($name in @('0Harmony.dll','SMAPI.Toolkit.CoreInterfaces.dll')) {
    Copy-Item -LiteralPath (Join-Path (Join-Path $GamePath 'smapi-internal') $name) -Destination $internalRoot
}
& dotnet build (Join-Path $PSScriptRoot 'LittleRedCar.csproj') -c Release --ignore-failed-sources "-p:GamePath=$referenceRoot" -p:NuGetAudit=false -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
& dotnet run --project (Join-Path $PSScriptRoot 'tests\PlacementTests.csproj') -p:NuGetAudit=false -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw 'Placement tests failed.' }
