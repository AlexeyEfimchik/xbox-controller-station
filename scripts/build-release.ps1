#Requires -Version 5.1
<#
.SYNOPSIS
    Builds Xbox Controller Station in the Release configuration and packs it into a zip archive.

.DESCRIPTION
    Runs the unit tests, publishes the app as a single self-contained win-x64 executable into
    release_{version} in the repository root, copies README.md and LICENSE next to it and creates
    release_{version}.zip.
    The version is read from Directory.Build.props. An existing folder or archive of the same
    version is replaced.

.EXAMPLE
    .\scripts\build-release.ps1
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

function Invoke-Dotnet {
    param([Parameter(Mandatory)][string[]] $Arguments)

    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
    }
}

$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'src\XboxControllerStation.App\XboxControllerStation.App.csproj'

$version = (& dotnet msbuild $project -getProperty:Version | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($version)) {
    throw 'Could not read the product version from the build.'
}

$releaseDir = Join-Path $root "release_$version"
$archive = "$releaseDir.zip"

Write-Host "Building Xbox Controller Station $version" -ForegroundColor Cyan

Write-Host 'Running tests...' -ForegroundColor Cyan
Invoke-Dotnet @('test', (Join-Path $root 'XboxControllerStation.slnx'), '--configuration', 'Release')

foreach ($path in @($releaseDir, $archive)) {
    if (Test-Path $path) {
        Remove-Item $path -Recurse -Force
    }
}

Write-Host 'Publishing...' -ForegroundColor Cyan
Invoke-Dotnet @('publish', $project, '--configuration', 'Release', '-p:PublishProfile=win-x64', '--output', $releaseDir)

Copy-Item (Join-Path $root 'README.md') $releaseDir
Copy-Item (Join-Path $root 'LICENSE') $releaseDir

Write-Host 'Packing...' -ForegroundColor Cyan
Compress-Archive -Path (Join-Path $releaseDir '*') -DestinationPath $archive

Write-Host ''
Write-Host "Release folder: $releaseDir" -ForegroundColor Green
Write-Host "Archive:        $archive" -ForegroundColor Green
