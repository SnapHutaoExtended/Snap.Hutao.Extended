[CmdletBinding()]
param([Parameter(Mandatory)][string]$AssemblyPath)

$ErrorActionPreference = 'Stop'
$client = Join-Path $PSScriptRoot '../src/Snap.Hutao.Extended/Snap.Hutao.Extended'
$launch = Join-Path $client 'Service/Game/Launching'
$factory = Get-Content -LiteralPath "$launch/GameProcessFactory.cs" -Raw
$ordinary = $factory.Split('public static IProcess CreateForEmbeddedYae')[0]
if ($ordinary -notmatch 'CreateUsingShellExecuteRunAs' -or $ordinary -match 'Island|Suspended|EmbeddedYaeConsent') {
    throw 'Default launch must use the ordinary shell path regardless of stored settings.'
}

foreach ($name in 'Default', 'Resume', 'Yae') {
    $pipeline = Get-Content -LiteralPath "$launch/Invoker/$($name)LaunchExecutionInvoker.cs" -Raw
    if ($pipeline -match 'GameIslandHandler|ContentDeliveryHandler' -or $pipeline -notmatch 'GameLifeCycleHandler') {
        throw "Unexpected dependencies on $name launch."
    }

    if ($name -eq 'Yae' -and $pipeline -notmatch 'LaunchExecutionYaeNamedPipeHandler') {
        throw 'Embedded Yae must retain its own pipeline.'
    }
}

$yae = Get-Content -LiteralPath "$launch/Handler/LaunchExecutionYaeNamedPipeHandler.cs" -Raw
if ($yae -match 'IsIslandEnabled' -or ([regex]::Matches($yae, 'IsEmbeddedYaeConsentGranted').Count -ne 2) -or $yae -notmatch 'IsProcessElevated') {
    throw 'Embedded Yae must check consent and elevation independently.'
}

$stream = [IO.File]::OpenRead((Resolve-Path -LiteralPath $AssemblyPath))
try {
    $pe = [System.Reflection.PortableExecutable.PEReader]::new($stream)
    $reader = [System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
    $types = foreach ($handle in $reader.TypeDefinitions) {
        $reader.GetString($reader.GetTypeDefinition($handle).Name)
    }

    foreach ($name in 'LaunchExecutionGameIslandHandler','GameIslandInterop','LaunchExecutionContentDeliveryHandler') {
        if ($name -in $types) { throw "$name must not be compiled into the client." }
    }
    foreach ($name in 'DefaultLaunchExecutionInvoker','ResumeLaunchExecutionInvoker','YaeLaunchExecutionInvoker','LaunchExecutionYaeNamedPipeHandler') {
        if ($name -notin $types) { throw "Missing $name." }
    }
} finally {
    if ($pe) { $pe.Dispose() }
    $stream.Dispose()
}

'Launch isolation contracts passed.'
