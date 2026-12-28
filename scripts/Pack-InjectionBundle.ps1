#requires -Version 7.2
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern("^\d+\.\d+\.\d+$")][string]$GameVersion,
    [Parameter(Mandatory)][string]$PluginDll,
    [Parameter(Mandatory)][string]$FullTrustExe,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][string]$TrustedSignerSha256,
    [string]$NoticesPath
)

$ErrorActionPreference = 'Stop'
$plugin = (Resolve-Path -LiteralPath $PluginDll).Path
$helper = (Resolve-Path -LiteralPath $FullTrustExe).Path
if ([IO.Path]::GetExtension($plugin) -ne '.dll') { throw 'PluginDll must be a DLL.' }
if ([IO.Path]::GetExtension($helper) -ne '.exe') { throw 'FullTrustExe must be an EXE.' }
$signature = Get-AuthenticodeSignature -LiteralPath $plugin
if ($signature.SignerCertificate -isnot [Security.Cryptography.X509Certificates.X509Certificate2]) { throw 'The injection plugin has no Authenticode signer certificate.' }
$actualSigner = $signature.SignerCertificate.GetCertHashString([Security.Cryptography.HashAlgorithmName]::SHA256)
if ($actualSigner -ne $TrustedSignerSha256) { throw "Plugin signer mismatch: $actualSigner" }
if ($signature.Status -notin @('Valid', 'UnknownError')) { throw "Unexpected Authenticode status: $($signature.Status)" }

$output = Join-Path ([IO.Path]::GetFullPath($OutputDirectory)) $GameVersion
New-Item -ItemType Directory -Force -Path $output | Out-Null
$pluginName = [IO.Path]::GetFileName($plugin)
$helperName = [IO.Path]::GetFileName($helper)
$bundleName = "Snap.Hutao.Injection.$GameVersion.zip"
$bundlePath = Join-Path $output $bundleName
if (Test-Path -LiteralPath $bundlePath) { Remove-Item -LiteralPath $bundlePath -Force }
$inputs = @($plugin, $helper)
if ($NoticesPath) { $inputs += (Resolve-Path -LiteralPath $NoticesPath).Path }
Compress-Archive -LiteralPath $inputs -DestinationPath $bundlePath -CompressionLevel Optimal
$bundle = Get-Item -LiteralPath $bundlePath
$bundleHash = (Get-FileHash -LiteralPath $bundlePath -Algorithm SHA256).Hash.ToLowerInvariant()
$pluginItem = Get-Item -LiteralPath $plugin
$helperItem = Get-Item -LiteralPath $helper
$manifest = [ordered]@{
    schemaVersion = 1
    gameVersion = $GameVersion
    bundleFileName = $bundleName
    bundleSha256 = $bundleHash
    bundleSize = $bundle.Length
    generatedAtUtc = [DateTimeOffset]::UtcNow.ToString('O')
    artifact = [ordered]@{
        fileName = $pluginName
        sha256 = (Get-FileHash -LiteralPath $plugin -Algorithm SHA256).Hash.ToLowerInvariant()
        size = $pluginItem.Length
        signerSha256 = $actualSigner
    }
    fullTrust = [ordered]@{
        fileName = $helperName
        sha256 = (Get-FileHash -LiteralPath $helper -Algorithm SHA256).Hash.ToLowerInvariant()
        size = $helperItem.Length
    }
}
$json = $manifest | ConvertTo-Json -Depth 6
[IO.File]::WriteAllText((Join-Path $output 'manifest.json'), $json + [Environment]::NewLine, [Text.UTF8Encoding]::new($false))
Write-Output "Packed $GameVersion -> $bundlePath ($($bundle.Length) bytes, SHA-256 $bundleHash)."
