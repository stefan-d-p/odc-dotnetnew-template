<#
.SYNOPSIS
    Builds the ODC External Logic library and packages it as a ZIP for upload to ODC.

.DESCRIPTION
    Runs the unit tests, publishes the library project for linux-x64 (the runtime ODC
    uses) and zips the contents of the publish folder to the root of the ZIP file.

.PARAMETER Configuration
    Build configuration. Default: Release.

.PARAMETER SkipTests
    Skip running the unit tests before publishing.

.EXAMPLE
    ./publish.ps1

.EXAMPLE
    ./publish.ps1 -SkipTests
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Release',
    [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'

$root        = $PSScriptRoot
$project     = Join-Path $root 'ODCExternalLogic.Library/ODCExternalLogic.Library.csproj'
$artifacts   = Join-Path $root 'artifacts'
$publishDir  = Join-Path $artifacts 'publish'
$zipFile     = Join-Path $artifacts 'ODCExternalLogic.zip'

if (-not $SkipTests) {
    Write-Host 'Running tests...' -ForegroundColor Cyan
    dotnet test (Join-Path $root 'ODCExternalLogic.sln') -c $Configuration
    if ($LASTEXITCODE -ne 0) { throw "Tests failed (exit code $LASTEXITCODE)." }
}

if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
if (Test-Path $zipFile)    { Remove-Item $zipFile -Force }

Write-Host 'Publishing library for linux-x64...' -ForegroundColor Cyan
dotnet publish $project -c $Configuration -r linux-x64 --self-contained false -o $publishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed (exit code $LASTEXITCODE)." }

Write-Host 'Creating ZIP...' -ForegroundColor Cyan
Compress-Archive -Path (Join-Path $publishDir '*') -DestinationPath $zipFile

Write-Host "Done: $zipFile" -ForegroundColor Green
Write-Host 'Upload this file in the ODC Portal under External Logic.'
