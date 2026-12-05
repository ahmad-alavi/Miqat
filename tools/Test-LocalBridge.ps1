# Run in PowerShell on .NET 10 with the existing MiqatBridge Release build.
param(
    [string]$BridgeAssembly = (Join-Path $PSScriptRoot '../../MiqatBridge/src/Bridge.Core/bin/Release/net10.0/Bridge.Core.dll')
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
[void][Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $BridgeAssembly).Path)
$id = 'local-probe-' + [guid]::NewGuid().ToString('N')
$inbox = [IO.Directory]::CreateDirectory((Join-Path $root 'Inbox')).FullName
$outbox = [IO.Directory]::CreateDirectory((Join-Path $root 'Outbox')).FullName
$queue = [Bridge.Core.InboxQueue]::new((Join-Path $root 'artifacts/local-bridge-test/history'))

function Write-NewJson($path, $value) {
    $staging = "$path.$([guid]::NewGuid().ToString('N')).tmp"
    try {
        [IO.File]::WriteAllText($staging, ($value | ConvertTo-Json -Compress), [Text.UTF8Encoding]::new($false))
        [IO.File]::Move($staging, $path, $false)
    } finally {
        [IO.File]::Delete($staging)
    }
}

$inputPath = Join-Path $inbox "$id.json"
Write-NewJson $inputPath ([ordered]@{
    schema_version = 1
    task_id = $id
    project_id = 'miqat-bridge'
    kind = 'manual_bootstrap'
    execute = $false
    requires_local_approval = $true
    title = 'Local delivery test'
    instruction = 'Synthetic message for transport verification.'
    acceptance_criteria = @('Verify the received bytes.')
    expected_report = "$id-report.json"
})

$sourceHash = (Get-FileHash -LiteralPath $inputPath -Algorithm SHA256).Hash
$scan = $queue.Scan($inbox)
$row = @($scan.Rows | Where-Object { $_.Available -and $_.Key.Id -ceq $id })
if (!$scan.FolderRead -or $row.Count -ne 1 -or $row[0].Key.Hash -cne $sourceHash) {
    throw 'The local queue did not return the expected ID and hash.'
}
$received = [DateTimeOffset]::UtcNow.ToString('o')
$receiptPath = Join-Path $outbox "$id-receipt.json"
Write-NewJson $receiptPath ([ordered]@{
    kind = 'transport_receipt'
    task_id = $id
    input_sha256 = $sourceHash
    received_utc = $received
    executed = $false
})
$receipt = Get-Content -Raw -LiteralPath $receiptPath | ConvertFrom-Json
if ($receipt.task_id -cne $id -or $receipt.input_sha256 -cne $sourceHash -or $receipt.executed -ne $false) {
    throw 'Local receipt verification failed.'
}
[ordered]@{
    task_id = $id
    input_sha256 = $sourceHash
    received_utc = $received
    receipt_sha256 = (Get-FileHash -LiteralPath $receiptPath -Algorithm SHA256).Hash
    receipt_verified_utc = [DateTimeOffset]::UtcNow.ToString('o')
} | ConvertTo-Json
