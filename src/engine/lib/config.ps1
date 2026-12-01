# Gwen engine - shared paths, config access, logging, status writing. ASCII only.
$ErrorActionPreference = 'Stop'

$script:GwenVersion = '1.0.0'
$script:EngineRoot = Split-Path -Parent $PSScriptRoot
if ($env:GWEN_DATA) { $script:DataRoot = $env:GWEN_DATA } else { $script:DataRoot = 'C:\ProgramData\Gwen' }
$script:StateDir    = Join-Path $script:DataRoot 'state'
$script:SnapDir     = Join-Path $script:StateDir 'snapshots'
$script:ConfigPath  = Join-Path $script:DataRoot 'config.json'
$script:StatusPath  = Join-Path $script:StateDir 'status.json'
$script:InflightPath = Join-Path $script:StateDir 'inflight.json'
$script:EngineLog   = Join-Path $script:StateDir 'engine.log'
$script:WatcherLog  = Join-Path $script:StateDir 'watcher.log'
$script:HeartbeatPath = Join-Path $script:StateDir 'heartbeat.txt'
$script:PendingIcons = Join-Path $script:StateDir 'icons-pending.json'
$script:ClientFile  = Join-Path $script:StateDir 'client.json'
$script:PairClientFile = Join-Path $script:StateDir 'pair-client.json'
$script:PausedFile  = Join-Path $script:StateDir 'engine-paused'
$script:StopRequestFile = Join-Path $script:StateDir 'engine-stop-request'
$script:LastEventFile = Join-Path $script:StateDir 'last-event.json'
$script:WatcherPidFile = Join-Path $script:StateDir 'watcher.pid'
$script:BaselinePath    = Join-Path $script:StateDir 'desktop-baseline.json'
$script:LastStreamModePath = Join-Path $script:StateDir 'last-stream-mode.json'

# Sunshine listens for the phone's GameStream control channel (HTTPS 47984,
# HTTP 47989). Moonlight opens these connections for pairing and serverinfo too,
# so they must NOT be used to detect a stream: a pairing request during setup is
# not a stream and must never change the desktop resolution.
$script:SunshineControlPorts = @(47984, 47989)
# The SYSTEM bridge lives at a fixed machine path: it runs as SYSTEM and cannot
# see the dev-only GWEN_DATA override.
$script:BridgeDir   = 'C:\ProgramData\Gwen\bridge'

function Initialize-GwenPaths {
    foreach ($d in @($script:DataRoot, $script:StateDir, $script:SnapDir)) {
        if (-not (Test-Path $d)) { New-Item -ItemType Directory -Force -Path $d | Out-Null }
    }
}

function Write-GwenLog {
    param(
        [Parameter(Mandatory = $true)][string]$Message,
        [string]$File
    )
    if (-not $File) { $File = $script:EngineLog }
    try {
        $dir = Split-Path -Parent $File
        if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
        $fi = New-Object System.IO.FileInfo($File)
        if ($fi.Exists -and $fi.Length -gt 1048576) {
            $old = $File + '.1'
            Remove-Item -Path $old -Force -ErrorAction SilentlyContinue
            Move-Item -Path $File -Destination $old -Force -ErrorAction SilentlyContinue
        }
        Add-Content -Path $File -Value ("[{0:yyyy-MM-dd HH:mm:ss}] {1}" -f (Get-Date), $Message) -Encoding UTF8
    } catch { }
}

function Set-LastEvent {
    param([Parameter(Mandatory = $true)][string]$Text)
    try {
        [ordered]@{ at = (Get-Date).ToString('o'); text = $Text } |
            ConvertTo-Json | Set-Content -Path $script:LastEventFile -Encoding UTF8
    } catch { }
}

function Get-LastEvent {
    try {
        if (-not (Test-Path $script:LastEventFile)) { return $null }
        return (Get-Content -Path $script:LastEventFile -Raw -Encoding UTF8 | ConvertFrom-Json)
    } catch { return $null }
}

function Get-GwenConfig {
    $cfg = $null
    if (Test-Path $script:ConfigPath) {
        try { $cfg = Get-Content -Path $script:ConfigPath -Raw -Encoding UTF8 | ConvertFrom-Json } catch { $cfg = $null }
    }
    if ($null -eq $cfg) {
        $default = Join-Path $script:EngineRoot 'config.default.json'
        if (Test-Path $default) {
            try { $cfg = Get-Content -Path $default -Raw -Encoding UTF8 | ConvertFrom-Json } catch { $cfg = $null }
        }
    }
    if ($null -eq $cfg) {
        $cfg = [pscustomobject]@{
            version = 1
            devices = @([pscustomobject]@{
                id = 'dev-default'; name = 'Default'; enabled = $true
                phoneWidth = 1878; phoneHeight = 2670
                hostWidth = 2670; hostHeight = 1878; refreshHz = 120
                textScalePercent = 150; showTaskbar = $true; matchColorSpace = $true
                restoreIcons = $true; matchIps = @()
            })
            global = [pscustomobject]@{
                watch = [pscustomobject]@{
                    logPath = 'auto'; pollMs = 600; startDebounceMs = 1000; stopDebounceMs = 2000
                    processName = 'sunshine'; clientPorts = @(48010, 47984, 47989)
                }
                engine = [pscustomobject]@{ autoStart = $true; bridgeEnabled = $true; fallbackToClosestMode = $true; autoResolution = $true; monitorOff = $false }
            }
        }
    }
    return $cfg
}

function Get-CfgValue {
    # Safe nested reader: returns $Default when any level is missing.
    param($Object, [string]$Path, $Default)
    $cur = $Object
    foreach ($p in $Path.Split('.')) {
        if ($null -eq $cur) { return $Default }
        $prop = $cur.PSObject.Properties[$p]
        if ($null -eq $prop) { return $Default }
        $cur = $prop.Value
    }
    if ($null -eq $cur) { return $Default }
    return $cur
}

function Get-ClientInfo {
    try {
        if (-not (Test-Path $script:ClientFile)) { return $null }
        return (Get-Content -Path $script:ClientFile -Raw -Encoding UTF8 | ConvertFrom-Json)
    } catch { return $null }
}

function Select-Device {
    param($Config, [string]$ClientIp, [string]$DeviceId)

    $devices = @($Config.devices | Where-Object { $null -ne $_ })
    if ($devices.Count -eq 0) { return $null }

    if ($DeviceId) {
        foreach ($d in $devices) { if ([string]$d.id -eq $DeviceId) { return $d } }
    }
    if ($ClientIp) {
        foreach ($d in $devices) {
            if (-not $d.enabled) { continue }
            foreach ($ip in @($d.matchIps)) {
                if ($ip -and (([string]$ip).Trim() -eq $ClientIp)) { return $d }
            }
        }
        # an enabled device with no IP filter is the catch-all
        foreach ($d in $devices) {
            if (-not $d.enabled) { continue }
            $ips = @($d.matchIps | Where-Object { $_ })
            if ($ips.Count -eq 0) { return $d }
        }
    }
    foreach ($d in $devices) { if ($d.enabled) { return $d } }
    return $devices[0]
}

function Get-DisplayMode {
    param($Device)
    $hz = 0
    if ($null -ne $Device.refreshHz) { $hz = [int]$Device.refreshHz }
    return [ordered]@{
        width  = [int]$Device.hostWidth
        height = [int]$Device.hostHeight
        hz     = $hz
    }
}

function Find-ClosestMode {
    # Pick the available mode closest in pixel count, preferring the same aspect ratio.
    param([string]$Dev, [int]$Width, [int]$Height, [int]$Hz)
    $targetPx = [int64]$Width * $Height
    $best = $null
    $bestScore = [double]::MaxValue
    $targetAspect = if ($Height -gt 0) { [double]$Width / [double]$Height } else { 0 }
    foreach ($m in [SSNative]::Modes($Dev)) {
        $parts = $m -split 'x|@'
        if ($parts.Length -lt 3) { continue }
        $w = [int]$parts[0]; $h = [int]$parts[1]; $f = [int]$parts[2]
        if ($w -le 0 -or $h -le 0) { continue }
        $px = [int64]$w * $h
        $aspect = [double]$w / [double]$h
        $aspectPenalty = [Math]::Abs($aspect - $targetAspect) * 6.0
        $score = [Math]::Abs([double]$px - [double]$targetPx) / [double]$targetPx + $aspectPenalty + ([Math]::Abs($f - $Hz) / 1000.0)
        if ($score -lt $bestScore) { $bestScore = $score; $best = @{ width = $w; height = $h; hz = $f } }
    }
    return $best
}

function Write-GwenStatus {
    param([hashtable]$Status)
    try {
        $json = [ordered]@{
            updatedAt       = (Get-Date).ToString('o')
            engineRunning   = [bool]$Status.engineRunning
            inflight        = [bool]$Status.inflight
            deviceName      = [string]$Status.deviceName
            mode            = [string]$Status.mode
            textScale       = [int]$Status.textScale
            taskbarAutoHide = [bool]$Status.taskbarAutoHide
            locked          = [bool]$Status.locked
            bridgeAlive     = [bool]$Status.bridgeAlive
            bridgeInstalled = [bool]$Status.bridgeInstalled
            sunshinePath    = [string]$Status.sunshinePath
            sunshineFound   = [bool]$Status.sunshineFound
            lastEvent       = $Status.lastEvent
            version         = $script:GwenVersion
        }
        $tmp = $script:StatusPath + '.tmp'
        $json | ConvertTo-Json -Depth 6 | Set-Content -Path $tmp -Encoding UTF8
        Move-Item -Path $tmp -Destination $script:StatusPath -Force
    } catch { }
}

function Get-BridgeState {
    $alive = Join-Path $script:BridgeDir 'worker.alive'
    $installed = Test-Path $script:BridgeDir
    $fresh = $false
    if (Test-Path $alive) {
        $fresh = (((Get-Date) - (Get-Item $alive).LastWriteTime).TotalSeconds -lt 20)
    }
    return [ordered]@{ installed = $installed; alive = $fresh }
}

function Get-EngineRunning {
    # Heartbeat alone is not enough: a dead watcher keeps looking alive for up to
    # 25 seconds. Check the pid the watcher recorded as well.
    if (-not (Test-Path $script:HeartbeatPath)) { return $false }
    if (-not (Test-Path $script:WatcherPidFile)) { return $false }
    $wpid = 0
    try { $wpid = [int]((Get-Content -Path $script:WatcherPidFile -Raw -Encoding UTF8).Trim()) } catch { $wpid = 0 }
    if ($wpid -le 0) { return $false }
    $proc = Get-Process -Id $wpid -ErrorAction SilentlyContinue
    if (-not $proc -or $proc.ProcessName -ne 'powershell') { return $false }
    return (((Get-Date) - (Get-Item $script:HeartbeatPath).LastWriteTime).TotalSeconds -lt 25)
}

function Find-SunshineLog {
    $candidates = @(
        (Join-Path $env:ProgramFiles 'Sunshine\config\sunshine.log'),
        'C:\Program Files\Sunshine\config\sunshine.log',
        'C:\Program Files (x86)\Sunshine\config\sunshine.log',
        (Join-Path $env:LOCALAPPDATA 'Sunshine\config\sunshine.log'),
        (Join-Path $env:ProgramData 'Sunshine\config\sunshine.log')
    )
    foreach ($c in $candidates) {
        if ($c -and (Test-Path $c)) { return $c }
    }
    return ''
}

function Save-GwenConfig {
    # Atomically persist a config object the caller already mutated.
    param($Config)
    try {
        $tmp = $script:ConfigPath + '.tmp'
        $Config | ConvertTo-Json -Depth 10 | Set-Content -Path $tmp -Encoding UTF8
        Move-Item -Path $tmp -Destination $script:ConfigPath -Force
        return $true
    } catch {
        Write-GwenLog ('config save failed: ' + $_.Exception.Message)
        return $false
    }
}

function Get-TcpClients {
    # Established TCP connections from LAN clients on the given local ports.
    # Get-NetTCPConnection is CIM based and costs hundreds of ms; the .NET table
    # is the same data in ~2ms.
    param([int[]]$Ports)
    $found = @()
    try {
        $props = [System.Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties()
        foreach ($c in $props.GetActiveTcpConnections()) {
            if ($c.State -ne [System.Net.NetworkInformation.TcpState]::Established) { continue }
            if ($Ports -notcontains $c.LocalEndPoint.Port) { continue }
            $ra = $c.RemoteEndPoint.Address.ToString()
            if ($ra -match '^(127\.|::1|0\.0\.0\.0|::$)') { continue }
            $found += [pscustomobject]@{ port = $c.LocalEndPoint.Port; ip = $ra }
        }
    } catch { }
    return $found
}

function Get-RecentClientIp {
    # Returns @{ ip; source; at } for the most trustworthy recent client address.
    # Pairing captures win over old stream records, live connections win over both.
    param([int]$MaxAgeSeconds = 900)

    foreach ($spec in @(
            @{ file = $script:PairClientFile; source = 'pairing' },
            @{ file = $script:ClientFile; source = 'stream' })) {
        if (-not (Test-Path $spec.file)) { continue }
        try {
            $obj = Get-Content -Path $spec.file -Raw -Encoding UTF8 | ConvertFrom-Json
            $ip = [string]$obj.ip
            if (-not $ip) { continue }
            $at = $null
            if ($obj.at) { try { $at = [datetime]::Parse([string]$obj.at) } catch { $at = $null } }
            if ($null -eq $at) { $at = (Get-Item $spec.file).LastWriteTime }
            if (((Get-Date) - $at).TotalSeconds -gt $MaxAgeSeconds) { continue }
            return [ordered]@{ ip = $ip; source = $spec.source; at = $at.ToString('o') }
        } catch { }
    }

    $live = @(Get-TcpClients -Ports @(48010) + @($script:SunshineControlPorts))
    if ($live.Count -gt 0) {
        return [ordered]@{ ip = $live[0].ip; source = 'live'; at = (Get-Date).ToString('o') }
    }
    return $null
}

function Add-DeviceMatchIp {
    # Append an address to one device's matchIps list (no duplicates).
    param($Config, [string]$DeviceId, [string]$Ip)
    if (-not $Config -or -not $Ip) { return $false }
    foreach ($d in @($Config.devices)) {
        if ($null -eq $d) { continue }
        if ($DeviceId -and [string]$d.id -ne $DeviceId) { continue }
        $list = @($d.matchIps | Where-Object { $_ })
        foreach ($existing in $list) {
            if (([string]$existing).Trim() -eq $Ip) { return $false }
        }
        $newIps = @($list) + @($Ip)
        $d | Add-Member -NotePropertyName matchIps -NotePropertyValue $newIps -Force
        return $true
    }
    return $false
}


