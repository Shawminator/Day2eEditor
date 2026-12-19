<#
    Prepares a Day2eEditor release.

    Works out which parts changed since the last release, gives each of them the next
    version number, builds the solution in Release, collects the files to upload and
    writes the new versions and checksums into Manifest.json.

    It is run by .github/workflows/release.yml, which then uploads the files and pushes
    the version changes. It can also be run by hand to see what a release would contain:

        powershell -ExecutionPolicy Bypass -File build\release.ps1

    It changes the .csproj files and Manifest.json in place (undo with git) and puts the
    files to upload in release-out\.

    Rules:
      - A part is released when a file in its folder changed. Version number edits made
        by an earlier release don't count.
      - A Core change releases everything (every part is built against Core). A CoreUI
        change releases the main app and the plugins.
      - The new version is the manifest's version with the last number raised by one,
        unless the .csproj already has a higher version: then that one is used, so a
        minor or major bump can be made by editing the .csproj.
      - Every plugin in Plugins\<Name>\<Name>.csproj is published, except those in
        $excludedPlugins below. A plugin not in Manifest.json yet is added to it on its
        first release, with the version from its .csproj.
#>
param(
    [string]$OutDir = 'release-out',
    # Commit to compare against. Default: the last-release tag, or failing that the last
    # commit that changed Manifest.json.
    [string]$BaseRef = ''
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 2

$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Set-Location $root
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

# Plugins in the Plugins folder that are NOT published to users.
$excludedPlugins = @('CaparePlugin')

# Where plugin DLLs are downloaded from (the "plugins" release).
$pluginsReleaseUrl = 'https://github.com/Shawminator/Day2eEditor/releases/download/plugins/'

$solutionText = [IO.File]::ReadAllText((Join-Path $root 'Day2eEditor.sln'))
$plugins = @()
foreach ($dir in Get-ChildItem (Join-Path $root 'Plugins') -Directory | Sort-Object Name) {
    $name = $dir.Name
    if ($excludedPlugins -contains $name) { continue }
    if (-not (Test-Path (Join-Path $dir.FullName "$name.csproj"))) { continue }
    if (-not $solutionText.Contains("Plugins\$name\$name.csproj")) {
        Write-Warning "$name is not in Day2eEditor.sln, so it isn't built or published. Add it to the solution."
        continue
    }
    $plugins += $name
}

$components = @(
    @{ Key = 'Core';    Folders = @('Core');                   Project = 'Core\Core.csproj';               Anchor = '"Core"\s*:\s*\{';    Tag = 'Day2eEditor' }
    @{ Key = 'CoreUI';  Folders = @('CoreUI');                 Project = 'CoreUI\CoreUI.csproj';           Anchor = '"CoreUI"\s*:\s*\{';  Tag = 'Day2eEditor' }
    @{ Key = 'MainApp'; Folders = @('Day2eEditor', 'Updater'); Project = 'Day2eEditor\Day2eEditor.csproj'; Anchor = '"mainApp"\s*:\s*\{'; Tag = 'Day2eEditor' }
)
foreach ($p in $plugins) {
    $components += @{ Key = $p; Folders = @("Plugins/$p"); Project = "Plugins\$p\$p.csproj"; Anchor = "`"name`"\s*:\s*`"$p`""; Tag = 'plugins' }
}

function Invoke-Git {
    $out = & git @args
    if ($LASTEXITCODE -ne 0) { throw "git $($args -join ' ') failed" }
    return $out
}

function Read-Text([string]$path) {
    $bytes = [IO.File]::ReadAllBytes($path)
    $bom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
    $text = [Text.Encoding]::UTF8.GetString($bytes)
    if ($bom) { $text = $text.Substring(1) }
    return @{ Text = $text; Bom = $bom }
}

function Write-Text([string]$path, [string]$text, [bool]$bom) {
    [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding $bom))
}

function ConvertTo-Version([string]$s) {
    $v = [version]$s
    return New-Object Version $v.Major, $v.Minor, ([Math]::Max($v.Build, 0))
}

function Format-Version([version]$v) { return '{0}.{1}.{2}' -f $v.Major, $v.Minor, $v.Build }

# True when something in the folder changed, ignoring version number lines in .csproj files.
function Test-FolderChanged([string]$folder) {
    $files = @(Invoke-Git diff --name-only $base HEAD '--' $folder | Where-Object { $_ })
    foreach ($f in $files) {
        if ($f -notlike '*.csproj') { return $true }
        $lines = @(Invoke-Git diff -U0 $base HEAD '--' $f | Where-Object {
            $_ -match '^[+-]' -and
            $_ -notmatch '^(\+\+\+|---)' -and
            $_ -notmatch '<(AssemblyVersion|FileVersion|ProductVersion|Version)>'
        })
        if ($lines.Count -gt 0) { return $true }
    }
    return $false
}

# Position of a component's block in Manifest.json, from its anchor to the closing brace.
function Get-ManifestBlock([string]$text, [string]$anchor) {
    $m = [regex]::Match($text, $anchor)
    if (-not $m.Success) { throw "Manifest.json has no entry matching $anchor" }
    $end = $text.IndexOf('}', $m.Index)
    return @{ Start = $m.Index; Length = $end - $m.Index }
}

function Get-ManifestValue([string]$text, [string]$anchor, [string]$name) {
    $b = Get-ManifestBlock $text $anchor
    $m = [regex]::Match($text.Substring($b.Start, $b.Length), "`"$name`"\s*:\s*`"([^`"]*)`"", 'IgnoreCase')
    if (-not $m.Success) { throw "Manifest.json entry $anchor has no $name" }
    return $m.Groups[1].Value
}

function Set-ManifestValue([string]$text, [string]$anchor, [string]$name, [string]$value) {
    $b = Get-ManifestBlock $text $anchor
    $block = $text.Substring($b.Start, $b.Length)
    $re = New-Object Text.RegularExpressions.Regex "(`"$name`"\s*:\s*`")[^`"]*(`")", 'IgnoreCase'
    if (-not $re.IsMatch($block)) { throw "Manifest.json entry $anchor has no $name" }
    $block = $re.Replace($block, { param($m) $m.Groups[1].Value + $value + $m.Groups[2].Value }, 1)
    return $text.Substring(0, $b.Start) + $block + $text.Substring($b.Start + $b.Length)
}

function Test-ManifestEntry([string]$text, [string]$anchor) {
    return [regex]::IsMatch($text, $anchor)
}

# Adds an empty entry for a new plugin at the end of the "plugins" list; the version and
# checksum are filled in later like any other entry.
function Add-ManifestPlugin([string]$text, [string]$name) {
    $nl = if ($text.Contains("`r`n")) { "`r`n" } else { "`n" }
    $list = [regex]::Match($text, '"plugins"\s*:\s*\[', 'IgnoreCase')
    if (-not $list.Success) { throw 'Manifest.json has no "plugins" list' }
    $close = $text.IndexOf(']', $list.Index)
    $lastEntry = $text.LastIndexOf('}', $close)
    $entry = '    {' + $nl +
             "      `"name`": `"$name`"," + $nl +
             '      "version": "0.0.0",' + $nl +
             "      `"url`": `"$pluginsReleaseUrl$name.dll`"," + $nl +
             '      "checksum": ""' + $nl +
             '    }'
    if ($lastEntry -gt $list.Index) {
        # After the last plugin entry.
        return $text.Substring(0, $lastEntry + 1) + ',' + $nl + $entry + $text.Substring($lastEntry + 1)
    }
    # Empty list.
    return $text.Substring(0, $close).TrimEnd() + $nl + $entry + $nl + '  ' + $text.Substring($close)
}

function Get-ProjectVersion([string]$text) {
    $m = [regex]::Match($text, '<AssemblyVersion>([^<]*)</AssemblyVersion>')
    if (-not $m.Success) { throw 'no <AssemblyVersion> in project' }
    return $m.Groups[1].Value
}

function New-Zip([string]$sourceDir, [string]$zipPath) {
    $src = (Resolve-Path $sourceDir).Path.TrimEnd('\') + '\'
    $fs = [IO.File]::Open($zipPath, [IO.FileMode]::CreateNew)
    $zip = New-Object IO.Compression.ZipArchive($fs, [IO.Compression.ZipArchiveMode]::Create)
    try {
        # Folder entries first: the Updater only creates folders from these.
        foreach ($d in Get-ChildItem $src -Recurse -Directory | Sort-Object FullName) {
            [void]$zip.CreateEntry($d.FullName.Substring($src.Length).Replace('\', '/') + '/')
        }
        foreach ($f in Get-ChildItem $src -Recurse -File | Sort-Object FullName) {
            $name = $f.FullName.Substring($src.Length).Replace('\', '/')
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $f.FullName, $name, [IO.Compression.CompressionLevel]::Optimal)
        }
    }
    finally {
        $zip.Dispose()
        $fs.Dispose()
    }
}

function Set-Output([string]$name, [string]$value) {
    if ($env:GITHUB_OUTPUT) { Add-Content -Path $env:GITHUB_OUTPUT -Value "$name=$value" -Encoding utf8 }
}

# ---- What changed -------------------------------------------------------------------

if (-not $BaseRef) {
    & git rev-parse -q --verify 'refs/tags/last-release^{commit}' *> $null
    if ($LASTEXITCODE -eq 0) { $BaseRef = 'last-release' }
    else { $BaseRef = (Invoke-Git log -1 --format=%H '--' Manifest.json) }
}
$base = (Invoke-Git rev-parse "$BaseRef^{commit}")
$head = (Invoke-Git rev-parse HEAD)
Write-Host "Comparing $($base.Substring(0, 7)) ($BaseRef) with $($head.Substring(0, 7))"
Set-Output 'built_commit' $head

$release = @{}
foreach ($c in $components) {
    $release[$c.Key] = @($c.Folders | Where-Object { Test-FolderChanged $_ }).Count -gt 0
}
if ($release['Core']) {
    foreach ($c in $components) { $release[$c.Key] = $true }
}
elseif ($release['CoreUI']) {
    $release['MainApp'] = $true
    foreach ($p in $plugins) { $release[$p] = $true }
}
# A plugin that was never published goes out even if it didn't change.
$manifestText = [IO.File]::ReadAllText((Join-Path $root 'Manifest.json'))
foreach ($c in $components) {
    if ($c.Tag -eq 'plugins' -and -not (Test-ManifestEntry $manifestText $c.Anchor)) { $release[$c.Key] = $true }
}

$selected =@($components | Where-Object { $release[$_.Key] })
if ($selected.Count -eq 0) {
    Write-Host 'Nothing to release.'
    Set-Output 'released' 'false'
    return
}

# ---- New version numbers ------------------------------------------------------------

$manifestPath = Join-Path $root 'Manifest.json'
$manifest = Read-Text $manifestPath
$versions = @{}
foreach ($c in $selected) {
    $projPath = Join-Path $root $c.Project
    $proj = Read-Text $projPath
    $inProject = ConvertTo-Version (Get-ProjectVersion $proj.Text)
    if ($c.Tag -eq 'plugins' -and -not (Test-ManifestEntry $manifest.Text $c.Anchor)) {
        # A new plugin: add it to the manifest and release it at its .csproj version.
        $manifest.Text = Add-ManifestPlugin $manifest.Text $c.Key
        $current = $null
        $next = $inProject
    }
    else {
        $current = ConvertTo-Version (Get-ManifestValue $manifest.Text $c.Anchor 'version')
        if ($inProject -gt $current) { $next = $inProject }
        else { $next = New-Object Version $current.Major, $current.Minor, ($current.Build + 1) }
    }
    $v = Format-Version $next
    $versions[$c.Key] = $v

    $text = $proj.Text
    foreach ($tag in 'AssemblyVersion', 'FileVersion', 'ProductVersion') {
        $text = [regex]::Replace($text, "<$tag>[^<]*</$tag>", "<$tag>$v</$tag>")
    }
    Write-Text $projPath $text $proj.Bom
    $from = if ($current) { Format-Version $current } else { 'new' }
    Write-Host ("  {0,-22} {1} -> {2}" -f $c.Key, $from, $v)
}

# ---- Build --------------------------------------------------------------------------

& dotnet build (Join-Path $root 'Day2eEditor.sln') -c Release -nologo --no-incremental
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

# The target framework (e.g. net11.0-windows7.0) comes from the main app's project, so the
# build folders and the manifest's "runtime" follow it when the solution moves to a new .NET.
$mainProject = Read-Text (Join-Path $root 'Day2eEditor\Day2eEditor.csproj')
$tfmMatch = [regex]::Match($mainProject.Text, '<TargetFramework>(net(\d+)\.\d+[^<]*)</TargetFramework>')
if (-not $tfmMatch.Success) { throw 'Day2eEditor.csproj has no <TargetFramework>' }
$tfm = $tfmMatch.Groups[1].Value
$dotnetMajor = $tfmMatch.Groups[2].Value

$bin = Join-Path $root "Day2eEditor\bin\Release\$tfm"
$updaterBin = Join-Path $root "Updater\bin\Release\$tfm"
$out = Join-Path $root $OutDir
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory $out | Out-Null

# Each built file must report the version the manifest will announce, otherwise users
# would download it on every start.
function Assert-Version([string]$file, [string]$expected) {
    $actual = [Reflection.AssemblyName]::GetAssemblyName($file).Version
    if ((Format-Version $actual) -ne $expected) { throw "$file is version $actual, expected $expected" }
}

$files = @{}
foreach ($c in $selected) {
    switch ($c.Key) {
        'MainApp' {
            Assert-Version (Join-Path $bin 'Day2eEditor.dll') $versions['MainApp']
            $stage = Join-Path $out 'stage'
            Copy-Item $bin $stage -Recurse
            Remove-Item (Join-Path $stage 'Plugins') -Recurse -Force -ErrorAction SilentlyContinue
            # Use the Updater built from source rather than the copy kept in Day2eEditor\Updater.
            foreach ($n in 'Updater.exe', 'Updater.dll', 'Updater.deps.json', 'Updater.runtimeconfig.json') {
                Copy-Item (Join-Path $updaterBin $n) (Join-Path $stage "Updater\$n") -Force
            }
            # The Updater skips its own files while it runs, so existing installs get these
            # copies instead; the editor swaps them in on its next start.
            foreach ($n in 'Updater.exe', 'Updater.dll') {
                Copy-Item (Join-Path $updaterBin $n) (Join-Path $stage "Updater\$n.new") -Force
            }
            $files[$c.Key] = Join-Path $out 'Day2eEditor.zip'
            New-Zip $stage $files[$c.Key]
            Remove-Item $stage -Recurse -Force
        }
        { $_ -in 'Core', 'CoreUI' } {
            $files[$c.Key] = Join-Path $out "$($c.Key).dll"
            Copy-Item (Join-Path $bin "$($c.Key).dll") $files[$c.Key]
            Assert-Version $files[$c.Key] $versions[$c.Key]
        }
        default {
            $files[$c.Key] = Join-Path $out "$($c.Key).dll"
            Copy-Item (Join-Path $bin "Plugins\$($c.Key).dll") $files[$c.Key]
            Assert-Version $files[$c.Key] $versions[$c.Key]
        }
    }
}

# ---- Manifest -----------------------------------------------------------------------

$text = $manifest.Text
$summary = @()
foreach ($c in $selected) {
    $sum = 'sha256:' + (Get-FileHash $files[$c.Key] -Algorithm SHA256).Hash.ToLowerInvariant()
    $text = Set-ManifestValue $text $c.Anchor 'version' $versions[$c.Key]
    $text = Set-ManifestValue $text $c.Anchor 'checksum' $sum
    if ($c.Key -eq 'MainApp') {
        # Tells installed editors which .NET this release needs, so one without it asks the
        # user to install it instead of installing a version that won't start.
        $b = Get-ManifestBlock $text $c.Anchor
        if (-not [regex]::IsMatch($text.Substring($b.Start, $b.Length), '"runtime"\s*:', 'IgnoreCase')) {
            # First release with it: add the line after the entry's last value.
            $nl = if ($text.Contains("`r`n")) { "`r`n" } else { "`n" }
            $text = $text.Substring(0, $b.Start + $b.Length).TrimEnd() + ',' + $nl + "    `"runtime`": `"$dotnetMajor`"" + $nl + '  ' + $text.Substring($b.Start + $b.Length)
        } else {
            $text = Set-ManifestValue $text $c.Anchor 'runtime' $dotnetMajor
        }
    }
    $summary += "$($c.Key) $($versions[$c.Key])"
}
Write-Text $manifestPath $text $manifest.Bom

foreach ($tag in 'Day2eEditor', 'plugins') {
    $list = @($selected | Where-Object { $_.Tag -eq $tag } | ForEach-Object { $files[$_.Key] })
    if ($list.Count -gt 0) { [IO.File]::WriteAllLines((Join-Path $out "upload-$tag.txt"), [string[]]$list) }
}

$summaryText = $summary -join ', '
Write-Host "Ready to release: $summaryText"
Set-Output 'released' 'true'
Set-Output 'summary' $summaryText
