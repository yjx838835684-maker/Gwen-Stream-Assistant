# Gwen bridge client.
# Asks the SYSTEM worker (BridgeWorker.ps1, session 1) to change the display
# mode. Needed because Windows refuses ChangeDisplaySettingsEx from a thread
# that is not on the input desktop, and while the lock screen is up that
# desktop is WinSta0\Winlogon - which only SYSTEM can open.
# ASCII only.

$script:SSBridgeDir = 'C:\ProgramData\Gwen\bridge'

function Test-BridgeReady {
    $alive = Join-Path $script:SSBridgeDir 'worker.alive'
    if (-not (Test-Path $alive)) { return $false }
    return (((Get-Date) - (Get-Item $alive).LastWriteTime).TotalSeconds -lt 20)
}

function Start-BridgeWorker {
    try { & schtasks.exe /Run /TN GwenBridge 2>$null | Out-Null } catch { }
    Start-Sleep -Milliseconds 800
}

# Returns a ChangeDisplaySettingsEx-style rc: 0 = success, negative = bridge
# own error codes (-90 no dir, -91 timeout, -92 io error).
function Invoke-BridgeMode {
    param(
        [int]$Width,
        [int]$Height,
        [int]$Hz,
        [int]$TimeoutMs = 3500,
        [bool]$Persist = $true
    )

    $dir = $script:SSBridgeDir
    if (-not (Test-Path $dir)) { return -90 }
    if (-not (Test-BridgeReady)) { Start-BridgeWorker }
    if (-not (Test-BridgeReady)) { return -93 }

    $req = Join-Path $dir 'req.txt'
    $res = Join-Path $dir 'res.txt'
    $id = (Get-Date -Format 'HHmmssfff') + '-' + (Get-Random -Minimum 100 -Maximum 999)
    $tmp = Join-Path $dir ('req-' + $id + '.tmp')

    try {
        $persistFlag = $(if ($Persist) { '1' } else { '0' })
        [System.IO.File]::WriteAllText($tmp, ('{0}|{1}|{2}|{3}|{4}' -f $id, $Width, $Height, $Hz, $persistFlag))
        Move-Item -Force -Path $tmp -Destination $req
    } catch {
        return -92
    }

    $deadline = (Get-Date).AddMilliseconds($TimeoutMs)
    while ((Get-Date) -lt $deadline) {
        Start-Sleep -Milliseconds 70
        try {
            if (-not (Test-Path $res)) { continue }
            $line = [System.IO.File]::ReadAllText($res)
            if (-not $line) { continue }
            $parts = $line.Trim().Split('|')
            if ($parts.Count -ge 2 -and $parts[0] -eq $id) { return [int]$parts[1] }
        } catch { }
    }
    return -91
}

