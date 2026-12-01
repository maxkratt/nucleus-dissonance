<#
.SYNOPSIS
Builds the Assets-style .unitypackage of Nucleus Dissonance, which installs to Assets/Dissonance/Integrations/Nucleus beside
Dissonance's own integrations.

.DESCRIPTION
Packs the files git tracks, as they are in the working tree, without needing the Unity editor. Untracked files are left out.
The archive has one folder per asset GUID, holding asset, asset.meta and pathname. GUIDs are kept, so the demo's references
still resolve.

Runtime goes to the integration's root. Editor and Installer keep their names, and the Quick Start sample
becomes Demo. README.txt and dissonance-integration-metadata.json come from Tools~/UnityPackage. Tests, Skills~, package.json and README.md are left out.

.PARAMETER OutputPath
Where to write the archive. Defaults to Builds/Nucleus-Dissonance-<version>.unitypackage in the Unity project that holds
this package.
#>
[CmdletBinding()]
param(
    [string]$OutputPath
)

$ErrorActionPreference = 'Stop'

$packageRoot = Split-Path -Parent $PSScriptRoot
$destinationRoot = 'Assets/Dissonance/Integrations/Nucleus'
$version = (Get-Content -Raw (Join-Path $packageRoot 'package.json') | ConvertFrom-Json).version

if (-not $OutputPath)
{
    $projectRoot = Split-Path -Parent (Split-Path -Parent $packageRoot)
    $OutputPath = Join-Path $projectRoot "Builds/Nucleus-Dissonance-$version.unitypackage"
}

function Get-DestinationPath([string]$sourcePath)
{
    switch -Regex ($sourcePath)
    {
        '^Runtime$' { return $destinationRoot }
        '^Runtime/(.+)$' { return "$destinationRoot/$($Matches[1])" }
        '^(Editor|Installer)(/.+)?$' { return "$destinationRoot/$sourcePath" }
        '^Samples~/QuickStart$' { return "$destinationRoot/Demo" }
        '^Samples~/QuickStart/(.+)$' { return "$destinationRoot/Demo/$($Matches[1])" }
        '^(CHANGELOG|LICENSE)\.md$' { return "$destinationRoot/$sourcePath" }
        '^Tools~/UnityPackage/(.+)$' { return "$destinationRoot/$($Matches[1])" }
    }

    return $null
}

$trackedPaths = @(git -C $packageRoot ls-files)

if ($LASTEXITCODE -ne 0)
{
    throw "git ls-files failed in $packageRoot."
}

$trackedSet = [System.Collections.Generic.HashSet[string]]::new([string[]]$trackedPaths)

foreach ($path in $trackedPaths)
{
    if ($path.EndsWith('.meta') -or -not (Get-DestinationPath $path))
    {
        continue
    }

    if (-not $trackedSet.Contains("$path.meta"))
    {
        throw "$path is tracked without its .meta file."
    }
}

$stagingRoot = Join-Path ([System.IO.Path]::GetTempPath()) "nucleus-dissonance-unitypackage-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $stagingRoot | Out-Null

try
{
    $guids = [System.Collections.Generic.List[string]]::new()
    $destinationsByGuid = @{}

    foreach ($metaPath in $trackedPaths | Where-Object { $_.EndsWith('.meta') })
    {
        $sourcePath = $metaPath.Substring(0, $metaPath.Length - '.meta'.Length)
        $destinationPath = Get-DestinationPath $sourcePath

        if (-not $destinationPath)
        {
            continue
        }

        $metaFullPath = Join-Path $packageRoot $metaPath
        $guidMatch = Select-String -Path $metaFullPath -Pattern '^guid: ([0-9a-f]{32})$'

        if (-not $guidMatch)
        {
            throw "$metaPath has no guid line."
        }

        $guid = $guidMatch.Matches[0].Groups[1].Value

        if ($destinationsByGuid.ContainsKey($guid))
        {
            throw "$destinationPath and $($destinationsByGuid[$guid]) share the guid $guid."
        }

        $destinationsByGuid[$guid] = $destinationPath
        $guids.Add($guid)

        $entryRoot = Join-Path $stagingRoot $guid
        New-Item -ItemType Directory -Path $entryRoot | Out-Null
        Copy-Item -LiteralPath $metaFullPath -Destination (Join-Path $entryRoot 'asset.meta')
        [System.IO.File]::WriteAllText((Join-Path $entryRoot 'pathname'), $destinationPath)

        $sourceFullPath = Join-Path $packageRoot $sourcePath

        if (Test-Path -LiteralPath $sourceFullPath -PathType Leaf)
        {
            Copy-Item -LiteralPath $sourceFullPath -Destination (Join-Path $entryRoot 'asset')
        }
    }

    $outputDirectory = Split-Path -Parent $OutputPath
    New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null

    if (Test-Path -LiteralPath $OutputPath)
    {
        Remove-Item -LiteralPath $OutputPath
    }

    & "$env:SystemRoot\System32\tar.exe" --format ustar -czf $OutputPath -C $stagingRoot @guids

    if ($LASTEXITCODE -ne 0)
    {
        throw "tar failed with exit code $LASTEXITCODE."
    }

    Write-Host "Wrote $($guids.Count) assets to $OutputPath"
}
finally
{
    Remove-Item -LiteralPath $stagingRoot -Recurse -Force
}
