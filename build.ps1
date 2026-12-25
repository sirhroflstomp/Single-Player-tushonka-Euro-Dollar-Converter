# Builds the mod and packs dist\<name>-<version>.zip for GitHub and the Forge.
param([string]$TarkovDir = "E:\Games\Tarkov SPT 5.0")
$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$guid = "com.sirhroflstomp.eurodollarcurrencyconverter"
$name = "sirhroflstomp-EuroDollarCurrencyConverter"
$version = [regex]::Match((Get-Content "$root/Plugin.cs" -Raw), 'VERSION = "([^"]+)"').Groups[1].Value

# Start clean so an old DLL can never end up in the release.
foreach ($dir in "bin", "obj", "dist") {
    if (Test-Path "$root/$dir") { Remove-Item "$root/$dir" -Recurse -Force }
}

dotnet build "$root/SptCurrencyConverter.csproj" -c Release "-p:TarkovDir=$TarkovDir"
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

$dll = "$root/bin/Release/net10.0/SptCurrencyConverter.dll"
$text = [System.Text.Encoding]::UTF8.GetString([System.IO.File]::ReadAllBytes($dll))
if (-not $text.Contains($guid)) { throw "Built DLL does not declare GUID $guid" }
if (-not $text.Contains($version)) { throw "Built DLL does not declare version $version" }

# Written entry by entry so paths use forward slashes (Compress-Archive on Windows PowerShell may not).
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
New-Item -ItemType Directory "$root/dist" | Out-Null
$zipPath = "$root/dist/$name-$version.zip"
$zip = [System.IO.Compression.ZipFile]::Open($zipPath, "Create")
try {
    [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $dll, "BepInEx/plugins/SptCurrencyConverter.dll") | Out-Null
}
finally { $zip.Dispose() }

Write-Host "Release zip: $zipPath"
