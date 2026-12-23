[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release',
    [switch]$Package
)

$ErrorActionPreference = 'Stop'
$manifest = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'manifest.json') -Raw | ConvertFrom-Json
$project = Join-Path $PSScriptRoot 'CommunityProducts.csproj'
dotnet build $project -c $Configuration "-p:Version=$($manifest.version)"
if ($LASTEXITCODE) { throw "Community Products build failed with exit code $LASTEXITCODE." }
if (!$Package) { return }

$bundleManifest = 'AssetBundles/mafi_bundles.manifest'
$bundles = @(Get-Content -LiteralPath (Join-Path $PSScriptRoot $bundleManifest) |
    Where-Object { $_ -match '\S' })
if (!$bundles.Count) { throw 'Build the Fish asset bundle in Unity before packaging.' }
$translations = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'Translations') -File -Filter '*.json')
if (!$translations.Count) { throw 'No runtime translations were found.' }

$keys = @(
    "$($manifest.id).CP_Berries__desc",
    "$($manifest.id).CP_Berries__name",
    "$($manifest.id).CP_CannedSardines__desc",
    "$($manifest.id).CP_CannedSardines__name",
    "$($manifest.id).CP_Fish__desc",
    "$($manifest.id).CP_Fish__name",
    "$($manifest.id).CP_SardineFillets__desc",
    "$($manifest.id).CP_SardineFillets__name",
    "$($manifest.id).CP_PaddyRice__desc",
    "$($manifest.id).CP_PaddyRice__name",
    "$($manifest.id).CP_WhiteRice__desc",
    "$($manifest.id).CP_WhiteRice__name",
    "$($manifest.id).CP_LithiumOre__desc",
    "$($manifest.id).CP_LithiumOre__name",
    "$($manifest.id).CP_RefinedLithium__desc",
    "$($manifest.id).CP_RefinedLithium__name",
    "$($manifest.id).CP_NaturalGas__desc",
    "$($manifest.id).CP_NaturalGas__name",
    "$($manifest.id).CP_HeavyWater__desc",
    "$($manifest.id).CP_HeavyWater__name",
    "$($manifest.id).CP_HeavyWaterHigh__desc",
    "$($manifest.id).CP_HeavyWaterHigh__name",
    "$($manifest.id).CP_HeavyWaterHighTritium__desc",
    "$($manifest.id).CP_HeavyWaterHighTritium__name",
    "$($manifest.id).CP_HeavyWaterSuperPressurized__desc",
    "$($manifest.id).CP_HeavyWaterSuperPressurized__name",
    "$($manifest.id).CP_Deuterium__desc",
    "$($manifest.id).CP_Deuterium__name",
    "$($manifest.id).CP_Helium__desc",
    "$($manifest.id).CP_Helium__name",
    "$($manifest.id).CP_HeliumHigh__desc",
    "$($manifest.id).CP_HeliumHigh__name",
    "$($manifest.id).CP_Tritium__desc",
    "$($manifest.id).CP_Tritium__name",
    "$($manifest.id).CP_FusionCoreFuel__desc",
    "$($manifest.id).CP_FusionCoreFuel__name",
    "$($manifest.id).CP_PlasmaDirty__desc",
    "$($manifest.id).CP_PlasmaDirty__name",
    "$($manifest.id).CP_RefinedPlasma__desc",
    "$($manifest.id).CP_RefinedPlasma__name",
    "$($manifest.id).CP_Plasma__desc",
    "$($manifest.id).CP_Plasma__name",
    "$($manifest.id).CP_CanduRod__desc",
    "$($manifest.id).CP_CanduRod__name",
    "$($manifest.id).CP_DupicRod__desc",
    "$($manifest.id).CP_DupicRod__name",
    "$($manifest.id).CP_DupicSpentFuel__desc",
    "$($manifest.id).CP_DupicSpentFuel__name",
    "$($manifest.id).CP_IndustrialIsotopes__desc",
    "$($manifest.id).CP_IndustrialIsotopes__name",
    "$($manifest.id).CP_DepletedFissionProducts__desc",
    "$($manifest.id).CP_DepletedFissionProducts__name",
    "$($manifest.id).CP_PlasmaModule__desc",
    "$($manifest.id).CP_PlasmaModule__name",
    "$($manifest.id).CP_MedicalSupplies4__desc",
    "$($manifest.id).CP_MedicalSupplies4__name"
) | Sort-Object
foreach ($file in $translations) {
    $rows = ConvertFrom-Json -InputObject ([IO.File]::ReadAllText($file.FullName)) -NoEnumerate
    $actualKeys = @($rows | ForEach-Object {
        if ($_ -isnot [array] -or $_.Count -ne 2 -or $_[1] -isnot [string] -or [string]::IsNullOrWhiteSpace($_[1])) {
            throw "Malformed or empty translation in $($file.Name)."
        }
        $_[0]
    } | Sort-Object)
    if (($actualKeys -join '|') -cne ($keys -join '|')) {
        throw "$($file.Name) must translate all Community Products names and descriptions exactly once."
    }
}

$files = @('manifest.json', 'changelog.txt', 'LICENSE.md', 'ASSET_PROVENANCE.md', 'thumbnail.png', $bundleManifest)
$files += @($manifest.primary_dlls)
$files += @($bundles | ForEach-Object { "AssetBundles/$_" })
$files += @($translations | ForEach-Object { "Translations/$($_.Name)" })
foreach ($file in $files) {
    if (!(Test-Path -LiteralPath (Join-Path $PSScriptRoot $file) -PathType Leaf)) {
        throw "Missing package file: $file"
    }
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
$artifacts = Join-Path $PSScriptRoot 'artifacts'
[IO.Directory]::CreateDirectory($artifacts) | Out-Null
$zip = Join-Path $artifacts "$($manifest.id)-v$($manifest.version).zip"
if (Test-Path -LiteralPath $zip) { throw "Package already exists: $zip" }
$temporaryZip = Join-Path $artifacts ([Guid]::NewGuid().ToString() + '.zip')
try {
    $archive = [IO.Compression.ZipFile]::Open($temporaryZip, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($file in $files) {
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                $archive, (Join-Path $PSScriptRoot $file), "$($manifest.id)/$file",
                [IO.Compression.CompressionLevel]::Optimal) | Out-Null
        }
    } finally { $archive.Dispose() }
    Move-Item -LiteralPath $temporaryZip -Destination $zip
} finally {
    if (Test-Path -LiteralPath $temporaryZip) { Remove-Item -LiteralPath $temporaryZip }
}
Get-Item -LiteralPath $zip
