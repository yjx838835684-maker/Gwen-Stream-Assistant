# Monitor control for the "turn the PC screen off while streaming" option.
#
# WHY NOT DPMS: tested on the real machine, SC_MONITORPOWER=2 (DPMS off) makes
# Windows/DWM stop presenting frames, so Sunshine's DXGI desktop duplication stalls and
# the phone stream freezes on a black frame (Sunshine log: repeated encoder teardown /
# "DuplicateOutput failed"). Any input also powers the panel back on within ~250 ms.
# DPMS is therefore unusable together with streaming.
#
# WHAT WE DO INSTEAD: switch the monitor itself to an *unused* input (DDC/CI VCP 0x60).
# The panel loses sync and goes dark/standby, while Windows still renders to the active
# DisplayPort output, so Sunshine keeps capturing frames and the phone keeps working.
# DDC/CI stays responsive on this monitor while it displays another input, so switching
# back at the end of the stream is reliable and fully software-controlled.
#
# Notes from the real machine:
#  * VCP 0x60 (input source) IS supported; VCP 0xD6 (power mode) is NOT (write is
#    accepted by the driver but the panel ignores it).
#  * The active input was DP 0x0F; supported values are 0x0F / 0x11 (HDMI1) / 0x12 (HDMI2).
#  * DDC reads/writes keep working while the monitor shows an input without signal, and
#    the monitor does not auto-switch back (verified over a 20 s hold).
#
# Type names are versioned because the long-lived watcher process cannot redefine an
# already-loaded Add-Type; a fresh name lets an updated lib take effect without
# restarting the watcher.
if (-not ('GwenDdcV1.Native' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
using System.Text;

public static class GwenDdcV1
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct PHYSICAL_MONITOR
    {
        public IntPtr hPhysicalMonitor;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string szPhysicalMonitorDescription;
    }

    public delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdc, ref RECT rect, IntPtr data);

    [DllImport("user32.dll")] public static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr rect, MonitorEnumProc proc, IntPtr data);
    [DllImport("dxva2.dll")] public static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, uint count, [Out] PHYSICAL_MONITOR[] monitors);
    [DllImport("dxva2.dll")] public static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, out uint count);
    [DllImport("dxva2.dll")] public static extern bool GetVCPFeatureAndVCPFeatureReply(IntPtr hMonitor, byte code, out uint type, out uint current, out uint maximum);
    [DllImport("dxva2.dll")] public static extern bool SetVCPFeature(IntPtr hMonitor, byte code, uint value);
    [DllImport("dxva2.dll")] public static extern bool DestroyPhysicalMonitor(IntPtr hMonitor);
    [DllImport("dxva2.dll")] public static extern bool GetCapabilitiesStringLength(IntPtr hMonitor, out uint length);
    [DllImport("dxva2.dll")] public static extern bool CapabilitiesRequestAndCapabilitiesReply(IntPtr hMonitor, StringBuilder reply, uint length);
    [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);

    private static IntPtr mon = IntPtr.Zero;

    public static IntPtr Find()
    {
        mon = IntPtr.Zero;
        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, new MonitorEnumProc(OnMon), IntPtr.Zero);
        return mon;
    }

    private static bool OnMon(IntPtr hMon, IntPtr hdc, ref RECT r, IntPtr d)
    {
        uint n;
        if (GetNumberOfPhysicalMonitorsFromHMONITOR(hMon, out n) && n > 0)
        {
            var arr = new PHYSICAL_MONITOR[n];
            if (GetPhysicalMonitorsFromHMONITOR(hMon, n, arr))
            {
                mon = arr[0].hPhysicalMonitor;
                return false;
            }
        }
        return true;
    }

    private static bool ReadRaw(IntPtr m, byte code, out uint current, out uint maximum)
    {
        uint t;
        current = 0;
        maximum = 0;
        return GetVCPFeatureAndVCPFeatureReply(m, code, out t, out current, out maximum);
    }

    public static int Read(IntPtr m, byte code)
    {
        uint cur, max;
        if (!ReadRaw(m, code, out cur, out max)) return -1;
        return (int)cur;
    }

    public static bool Write(IntPtr m, byte code, uint value)
    {
        return SetVCPFeature(m, code, value);
    }

    public static string Caps(IntPtr m)
    {
        uint len;
        if (!GetCapabilitiesStringLength(m, out len) || len == 0) return "";
        var sb = new StringBuilder((int)len + 2);
        if (!CapabilitiesRequestAndCapabilitiesReply(m, sb, len + 2)) return "";
        return sb.ToString();
    }

    // Last-resort wake: DPMS on + a synthetic input. Mostly harmless if the display is
    // already on; helps some panels re-sync after DDC experiments.
    public static void DpmsOnAndInput()
    {
        IntPtr result;
        try { SendMessageTimeout(new IntPtr(0xFFFF), 0x0112, new IntPtr(0xF170), new IntPtr(-1), 0x0002, 2500, out result); } catch { }
        try { System.Threading.Thread.Sleep(150); } catch { }
    }

    public static void Destroy(IntPtr m)
    {
        if (m != IntPtr.Zero) { try { DestroyPhysicalMonitor(m); } catch { } }
    }
}
'@
}

# ---------------------------------------------------------------------------
# DDC input-source helpers
# ---------------------------------------------------------------------------

function Get-MonitorInputStatePath {
    return (Join-Path $script:StateDir 'monitor-off.json')
}

function Get-GwenMonitorHandle {
    try { return [GwenDdcV1]::Find() } catch { return [IntPtr]::Zero }
}

function Get-MonitorInputValue {
    # Current input source (VCP 0x60) or -1 when DDC is unavailable.
    param([IntPtr]$Handle = [IntPtr]::Zero)
    if ($Handle -eq [IntPtr]::Zero) { $Handle = Get-GwenMonitorHandle }
    if ($Handle -eq [IntPtr]::Zero) { return -1 }
    try { return [GwenDdcV1]::Read($Handle, 0x60) } catch { return -1 }
}

function Get-MonitorSupportedInputs {
    # Parse "vcp(... 60(11 12 0F ) ...)" from the monitor capabilities string.
    param([IntPtr]$Handle = [IntPtr]::Zero)
    $fallback = @(0x0F, 0x11, 0x12)
    if ($Handle -eq [IntPtr]::Zero) { $Handle = Get-GwenMonitorHandle }
    if ($Handle -eq [IntPtr]::Zero) { return $fallback }
    try {
        $caps = [GwenDdcV1]::Caps($Handle)
        if (-not $caps) { return $fallback }
        $m = [regex]::Match($caps, '60\(([^)]*)\)')
        if (-not $m.Success) { return $fallback }
        $list = @()
        foreach ($tok in ($m.Groups[1].Value -split '\s+')) {
            if (-not $tok) { continue }
            try { $list += [Convert]::ToInt32($tok, 16) } catch { }
        }
        if ($list.Count -ge 2) { return $list }
        return $fallback
    } catch {
        return $fallback
    }
}

function Get-MonitorInputName {
    # Friendly name for a DDC VCP 0x60 input-source value.
    param([int]$Value)
    switch ($Value) {
        0x01 { return 'VGA' }
        0x03 { return 'DVI' }
        0x05 { return 'Composite' }
        0x0F { return 'DisplayPort' }
        0x10 { return 'DisplayPort 2' }
        0x11 { return 'HDMI 1' }
        0x12 { return 'HDMI 2' }
        0x13 { return 'HDMI 3' }
        default { return ('输入 0x{0:x}' -f $Value) }
    }
}

function Get-MonitorInputsInfo {
    # Data for the UI: current input, supported inputs (value/name) and whether DDC works.
    $handle = Get-GwenMonitorHandle
    $result = [ordered]@{
        ok        = $false
        current   = -1
        supported = @()
        reason    = ''
    }
    if ($handle -eq [IntPtr]::Zero) {
        $result.reason = 'no-ddc-monitor'
        return $result
    }
    try {
        $current = Get-MonitorInputValue -Handle $handle
        if ($current -lt 0) {
            $result.reason = 'ddc-read-failed'
            return $result
        }
        $result.ok = $true
        $result.current = $current
        $list = @()
        foreach ($v in (Get-MonitorSupportedInputs -Handle $handle)) {
            $list += [ordered]@{ value = [int]$v; name = (Get-MonitorInputName -Value ([int]$v)) }
        }
        $result.supported = $list
        return $result
    } finally {
        [GwenDdcV1]::Destroy($handle)
    }
}

function Set-MonitorInputValue {
    # Switch the monitor input and verify by reading it back. Returns $true on success.
    param([int]$Value, [IntPtr]$Handle = [IntPtr]::Zero)
    if ($Value -le 0) { return $false }
    if ($Handle -eq [IntPtr]::Zero) { $Handle = Get-GwenMonitorHandle }
    if ($Handle -eq [IntPtr]::Zero) { return $false }
    for ($attempt = 1; $attempt -le 3; $attempt++) {
        try {
            if (-not [GwenDdcV1]::Write($Handle, 0x60, [uint32]$Value)) {
                Start-Sleep -Milliseconds 250
                continue
            }
        } catch {
            Start-Sleep -Milliseconds 250
            continue
        }
        # give the monitor time to apply, then verify
        for ($i = 0; $i -lt 8; $i++) {
            Start-Sleep -Milliseconds 200
            $now = Get-MonitorInputValue -Handle $Handle
            if ($now -eq $Value) { return $true }
            if ($now -lt 0) { break }
        }
    }
    return $false
}

function Read-MonitorInputState {
    # Saved state: @{ original = <int>; target = <int> } from state\monitor-off.json
    param()
    try {
        $p = Get-MonitorInputStatePath
        if (-not (Test-Path $p)) { return $null }
        $raw = Get-Content -Path $p -Raw -Encoding UTF8
        if (-not $raw) { return $null }
        $orig = -1
        $targ = -1
        $m1 = [regex]::Match($raw, '"original"\s*:\s*(\d+)')
        $m2 = [regex]::Match($raw, '"target"\s*:\s*(\d+)')
        if ($m1.Success) { $orig = [int]$m1.Groups[1].Value }
        if ($m2.Success) { $targ = [int]$m2.Groups[1].Value }
        if ($orig -le 0) { return $null }
        return @{ original = $orig; target = $targ }
    } catch {
        return $null
    }
}

function Write-MonitorInputState {
    param([int]$Original, [int]$Target)
    try {
        $p = Get-MonitorInputStatePath
        $obj = [ordered]@{
            original  = $Original
            target    = $Target
            updatedAt = (Get-Date).ToString('o')
        }
        $obj | ConvertTo-Json -Depth 4 | Set-Content -Path $p -Encoding UTF8
        return $true
    } catch {
        return $false
    }
}

function Remove-MonitorInputState {
    try { Remove-Item -Path (Get-MonitorInputStatePath) -Force -ErrorAction SilentlyContinue } catch { }
}

function Get-MonitorBlankTarget {
    # Pick an input that is not the current one. HDMI1/HDMI2 are normally unused when
    # the PC is on DisplayPort; the order below keeps it deterministic.
    param([int]$Current, [int[]]$Supported)
    $preferred = @(0x11, 0x12, 0x0F, 0x10, 0x0E)
    foreach ($cand in $preferred) {
        if ($cand -ne $Current -and ($Supported -contains $cand)) { return $cand }
    }
    foreach ($cand in $Supported) {
        if ($cand -ne $Current) { return $cand }
    }
    return 0
}

function Invoke-MonitorBlank {
    # Blank the physical screen by switching the monitor to an unused input.
    # -Preferred: optional DDC input value chosen in the settings page (0 = automatic).
    # Returns @{ ok; original; target; reason }
    param([int]$Preferred = 0)
    $handle = Get-GwenMonitorHandle
    if ($handle -eq [IntPtr]::Zero) {
        return @{ ok = $false; original = -1; target = -1; reason = 'no-ddc-monitor' }
    }
    try {
        $current = Get-MonitorInputValue -Handle $handle
        if ($current -lt 0) {
            return @{ ok = $false; original = -1; target = -1; reason = 'ddc-read-failed' }
        }
        $saved = Read-MonitorInputState
        if ($null -ne $saved) {
            # A previous blank was not restored cleanly; use the recorded original so we
            # never lose the real PC input.
            $original = $saved.original
        } else {
            $original = $current
        }
        $supported = Get-MonitorSupportedInputs -Handle $handle
        $target = 0
        if ($Preferred -gt 0 -and $Preferred -ne $original -and ($supported -contains $Preferred)) {
            # user picked a specific input in the settings page
            $target = $Preferred
        } elseif ($null -ne $saved -and $saved.target -gt 0 -and $saved.target -ne $original) {
            $target = $saved.target
        } else {
            $target = Get-MonitorBlankTarget -Current $original -Supported $supported
        }
        if ($target -le 0) {
            return @{ ok = $false; original = $original; target = 0; reason = 'no-free-input' }
        }
        $null = Write-MonitorInputState -Original $original -Target $target
        if (Set-MonitorInputValue -Value $target -Handle $handle) {
            return @{ ok = $true; original = $original; target = $target; reason = '' }
        }
        return @{ ok = $false; original = $original; target = $target; reason = 'switch-failed' }
    } finally {
        [GwenDdcV1]::Destroy($handle)
    }
}

function Invoke-MonitorUnblank {
    # Restore the original monitor input (always wakes the panel).
    # Returns $true when the display ended up on the original input or DDC says so.
    $saved = Read-MonitorInputState
    $handle = Get-GwenMonitorHandle
    try {
        $original = -1
        if ($null -ne $saved) { $original = $saved.original }
        if ($handle -eq [IntPtr]::Zero) {
            if ($original -gt 0) { Write-GwenLog ('monitor restore skipped: no DDC monitor (original 0x{0:x})' -f $original) }
            return $false
        }
        if ($original -le 0) {
            # no saved state: nothing reliable to restore
            $current = Get-MonitorInputValue -Handle $handle
            if ($current -ge 0) { $original = $current }
        }
        if ($original -le 0) { return $false }
        # fast path: already on the original input
        $now = Get-MonitorInputValue -Handle $handle
        if ($now -eq $original) {
            Remove-MonitorInputState
            return $true
        }
        for ($attempt = 1; $attempt -le 6; $attempt++) {
            if (Set-MonitorInputValue -Value $original -Handle $handle) {
                Remove-MonitorInputState
                return $true
            }
            try { [GwenDdcV1]::DpmsOnAndInput() } catch { }
            Start-Sleep -Milliseconds 400
        }
        Write-GwenLog ('monitor restore FAILED: original input 0x{0:x}' -f $original)
        return $false
    } finally {
        [GwenDdcV1]::Destroy($handle)
    }
}

# ---------------------------------------------------------------------------
# Keeper management (compatible function names used by the engine)
# ---------------------------------------------------------------------------

function Get-MonitorOffKeeperPid {
    try {
        $p = Join-Path $script:StateDir 'monitor-off.pid'
        if (-not (Test-Path $p)) { return 0 }
        $raw = (Get-Content -Path $p -Raw -ErrorAction Stop).Trim()
        if (-not $raw) { return 0 }
        $keeperPid = [int]$raw
        if (Get-Process -Id $keeperPid -ErrorAction SilentlyContinue) { return $keeperPid }
        return 0
    } catch {
        return 0
    }
}

function Get-MonitorOffKeeperProcesses {
    $result = @()
    try {
        $procs = Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" -ErrorAction SilentlyContinue
        foreach ($p in $procs) {
            if ($p.CommandLine -and $p.CommandLine -like '*Gwen.MonitorOff.ps1*') {
                $result += [int]$p.ProcessId
            }
        }
    } catch { }
    return $result
}

function Stop-MonitorOffKeeper {
    try {
        $stopFlag = Join-Path $script:StateDir 'monitor-off-stop'
        try { Set-Content -Path $stopFlag -Value '1' -Encoding ASCII } catch { }
        $keeperPid = Get-MonitorOffKeeperPid
        if ($keeperPid -gt 0) {
            for ($i = 0; $i -lt 30; $i++) {
                if (-not (Get-Process -Id $keeperPid -ErrorAction SilentlyContinue)) { break }
                Start-Sleep -Milliseconds 200
            }
            if (Get-Process -Id $keeperPid -ErrorAction SilentlyContinue) {
                Stop-Process -Id $keeperPid -Force -ErrorAction SilentlyContinue
                Write-GwenLog ('monitor-off keeper pid {0} did not exit in time - killed' -f $keeperPid)
            }
        }
        foreach ($opid in @(Get-MonitorOffKeeperProcesses)) {
            if ($opid -ne $PID) { Stop-Process -Id $opid -Force -ErrorAction SilentlyContinue }
        }
    } catch { }
    try { Remove-Item -Path (Join-Path $script:StateDir 'monitor-off.pid') -Force -ErrorAction SilentlyContinue } catch { }
}

function Start-MonitorOffKeeper {
    try {
        Stop-MonitorOffKeeper
        try {
            Remove-Item -Path (Join-Path $script:StateDir 'monitor-off-stop') -Force -ErrorAction SilentlyContinue
            Remove-Item -Path (Join-Path $script:StateDir 'monitor-off.pid') -Force -ErrorAction SilentlyContinue
        } catch { }
        $scriptPath = Join-Path $script:EngineRoot 'Gwen.MonitorOff.ps1'
        if (-not (Test-Path $scriptPath)) { return 0 }
        Start-Process -FilePath 'powershell.exe' -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-WindowStyle', 'Hidden', '-File', $scriptPath) -WindowStyle Hidden | Out-Null
        for ($i = 0; $i -lt 40; $i++) {
            Start-Sleep -Milliseconds 100
            $keeperPid = Get-MonitorOffKeeperPid
            if ($keeperPid -gt 0) {
                Write-GwenLog ('monitor-off keeper started (pid={0})' -f $keeperPid)
                return $keeperPid
            }
        }
        Write-GwenLog 'monitor-off keeper failed to start'
        return 0
    } catch {
        Write-GwenLog ('monitor-off keeper start failed: ' + $_.Exception.Message)
        return 0
    }
}

function Invoke-DisplayWake {
    # Kept as the engine's "make sure the screen is back" entry point.
    $ok = Invoke-MonitorUnblank
    if (-not $ok) {
        try { [GwenDdcV1]::DpmsOnAndInput() } catch { }
        Start-Sleep -Milliseconds 300
    }
    return $ok
}
