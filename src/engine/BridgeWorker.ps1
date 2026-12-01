# Gwen SYSTEM bridge worker.
# Runs as SYSTEM inside the interactive console session (session 1).
#
# Why this exists: Windows refuses ChangeDisplaySettingsEx writes issued from a
# thread that is not on the desktop currently receiving input. While the lock
# screen is up that desktop is WinSta0\Winlogon, which only SYSTEM may open
# (an elevated admin gets ACCESS_DENIED), so a user-level watcher can never
# change the mode while the PC is locked. This worker binds to the input
# desktop and applies the mode on request.
#
# IPC (files in C:\ProgramData\Gwen\bridge, shared with the user watcher):
#   req.txt   "id|width|height|hz"
#   res.txt   "id|rc|actualMode"
#   worker.alive   heartbeat, refreshed every ~2s
#   worker.pid     this process id
#   bridge.log     log
# ASCII only.

$ErrorActionPreference = 'Stop'
$dir     = 'C:\ProgramData\Gwen\bridge'
$logFile = Join-Path $dir 'bridge.log'
$reqFile = Join-Path $dir 'req.txt'


$resFile = Join-Path $dir 'res.txt'
$alive   = Join-Path $dir 'worker.alive'
$pidFile = Join-Path $dir 'worker.pid'

function Write-BridgeLog([string]$msg) {
    try {
        $fi = New-Object System.IO.FileInfo($logFile)
        if ($fi.Exists -and $fi.Length -gt 512000) { $fi.Delete() }
        Add-Content -Path $logFile -Value ('[' + (Get-Date -Format 'yyyy-MM-dd HH:mm:ss.fff') + '] ' + $msg) -Encoding UTF8
    } catch { }
}
# A request that outlived the process which wrote it must never be replayed at logon:
# it used to switch the desktop to an old streaming resolution on every boot.
try {
    if (Test-Path $reqFile) {
        $age = ((Get-Date) - (Get-Item $reqFile).LastWriteTime).TotalSeconds
        if ($age -gt 45) {
            Remove-Item -Path $reqFile -Force -ErrorAction SilentlyContinue
            Write-BridgeLog ('discarded stale mode request (age {0:N0}s)' -f $age)
        }
    }
} catch { }

Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
using System.Threading;

public static class SSBridge
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
        public ushort dmSpecVersion;
        public ushort dmDriverVersion;
        public ushort dmSize;
        public ushort dmDriverExtra;
        public uint dmFields;
        public int dmPositionX;
        public int dmPositionY;
        public uint dmDisplayOrientation;
        public uint dmDisplayFixedOutput;
        public short dmColor;
        public short dmDuplex;
        public short dmYResolution;
        public short dmTTOption;
        public short dmCollate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
        public ushort dmLogPixels;
        public uint dmBitsPerPel;
        public uint dmPelsWidth;
        public uint dmPelsHeight;
        public uint dmDisplayFlags;
        public uint dmDisplayFrequency;
        public uint dmICMMethod;
        public uint dmICMIntent;
        public uint dmMediaType;
        public uint dmDitherType;
        public uint dmReserved1;
        public uint dmReserved2;
        public uint dmPanningWidth;
        public uint dmPanningHeight;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct DISPLAY_DEVICE
    {
        public int cb;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceString;
        public int StateFlags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceID;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceKey;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplaySettingsW(string dev, int mode, ref DEVMODE dm);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int ChangeDisplaySettingsExW(string dev, ref DEVMODE dm, IntPtr hwnd, uint flags, IntPtr param);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevicesW(string dev, uint i, ref DISPLAY_DEVICE d, uint flags);
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr OpenInputDesktop(uint flags, bool inherit, uint access);
    [DllImport("user32.dll", SetLastError = true)] static extern bool CloseDesktop(IntPtr h);
    [DllImport("user32.dll", SetLastError = true)] static extern bool SetThreadDesktop(IntPtr h);
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr GetThreadDesktop(uint tid);
    [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
    [DllImport("kernel32.dll")] static extern bool ProcessIdToSessionId(uint pid, out int sid);
    [DllImport("kernel32.dll")] static extern uint GetCurrentProcessId();

    const uint CDS_UPDATEREGISTRY = 0x00000001;
    const uint GENERIC_ALL = 0x10000000;
    const uint DESKTOP_READOBJECTS = 0x00000001;

    public static int MySession()
    {
        int s = -1;
        ProcessIdToSessionId(GetCurrentProcessId(), out s);
        return s;
    }

    public static string PrimaryDevice()
    {
        for (uint i = 0; i < 8; i++)
        {
            DISPLAY_DEVICE d = new DISPLAY_DEVICE();
            d.cb = Marshal.SizeOf(typeof(DISPLAY_DEVICE));
            if (!EnumDisplayDevicesW(null, i, ref d, 0)) break;
            if ((d.StateFlags & 1) == 0) continue;
            DEVMODE dm = new DEVMODE();
            dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODE));
            if (EnumDisplaySettingsW(d.DeviceName, -1, ref dm)) return d.DeviceName;
        }
        return "\\\\.\\DISPLAY1";
    }

    public static string Current(string dev)
    {
        DEVMODE dm = new DEVMODE();
        dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODE));
        if (!EnumDisplaySettingsW(dev, -1, ref dm)) return "ERR";
        return dm.dmPelsWidth + "x" + dm.dmPelsHeight + "@" + dm.dmDisplayFrequency;
    }

    static int SetModeRaw(string dev, int w, int h, int hz, bool persist)
    {
        DEVMODE best = new DEVMODE();
        int bestHz = -1;
        bool found = false;
        for (int i = 0; i < 2000; i++)
        {
            DEVMODE dm = new DEVMODE();
            dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODE));
            if (!EnumDisplaySettingsW(dev, i, ref dm)) break;
            if ((int)dm.dmPelsWidth != w || (int)dm.dmPelsHeight != h) continue;
            int cand = (int)dm.dmDisplayFrequency;
            if (!found || Math.Abs(cand - hz) < Math.Abs(bestHz - hz))
            {
                best = dm;
                bestHz = cand;
                found = true;
            }
        }
        if (!found) return -98;
        return ChangeDisplaySettingsExW(dev, ref best, IntPtr.Zero, persist ? CDS_UPDATEREGISTRY : 0, IntPtr.Zero);
    }

    // Applies the mode from a thread bound to the input desktop (Winlogon while
    // the workstation is locked). Returns the ChangeDisplaySettingsEx result.
    public static string ApplyEx(string dev, int w, int h, int hz, bool persist, out int rc)
    {
        int localRc = -1;
        string bindState = "none";
        Thread t = new Thread(delegate()
        {
            IntPtr prev = GetThreadDesktop(GetCurrentThreadId());
            IntPtr input = OpenInputDesktop(0, false, GENERIC_ALL);
            int err = Marshal.GetLastWin32Error();
            if (input == IntPtr.Zero)
            {
                input = OpenInputDesktop(0, false, DESKTOP_READOBJECTS);
                if (input == IntPtr.Zero) err = Marshal.GetLastWin32Error();
            }
            bool bound = false;
            if (input != IntPtr.Zero)
            {
                bound = SetThreadDesktop(input);
                if (!bound) err = Marshal.GetLastWin32Error();
            }
            bindState = bound ? "bound" : ("unbound(err=" + err + ")");
            localRc = SetModeRaw(dev, w, h, hz, persist);
            if (bound) SetThreadDesktop(prev);
            if (input != IntPtr.Zero) CloseDesktop(input);
        });
        t.IsBackground = true;
        t.Start();
        bool finished = t.Join(8000);
        rc = localRc;
        return finished ? bindState : "timeout";
    }
}
'@

Set-Content -Path $pidFile -Value ([string]$PID) -Encoding ASCII -ErrorAction SilentlyContinue

$dev = [SSBridge]::PrimaryDevice()
Write-BridgeLog ('worker started pid=' + $PID + ' session=' + [SSBridge]::MySession() + ' dev=' + $dev)

$lastId = ''
$tick = 0
while ($true) {
    try {
        $tick++
        if ($tick -ge 13) {
            $tick = 0
            Set-Content -Path $alive -Value ((Get-Date).ToString('o')) -Encoding ASCII -ErrorAction SilentlyContinue
        }
        if (Test-Path $reqFile) {
            $raw = $null
            try { $raw = [System.IO.File]::ReadAllText($reqFile) } catch { $raw = $null }
            if ($raw) {
                $parts = $raw.Trim().Split('|')
                if ($parts.Count -ge 4 -and $parts[0] -ne $lastId) {
                    $lastId = $parts[0]
                    $w = [int]$parts[1]
                    $h = [int]$parts[2]
                    $hz = [int]$parts[3]
                    $persist = $false
                    if ($parts.Count -ge 5) { $persist = ($parts[4] -eq '1') }
                    $rc = -1
                    $bind = [SSBridge]::ApplyEx($dev, $w, $h, $hz, $persist, [ref]$rc)
                    $now = [SSBridge]::Current($dev)
                    $tmp = $resFile + '.tmp'
                    [System.IO.File]::WriteAllText($tmp, ($lastId + '|' + $rc + '|' + $now))
                    Move-Item -Path $tmp -Destination $resFile -Force -ErrorAction SilentlyContinue
                    Remove-Item -Path $reqFile -Force -ErrorAction SilentlyContinue
                    Write-BridgeLog ('apply ' + $w + 'x' + $h + '@' + $hz + ' bind=' + $bind + ' rc=' + $rc + ' now=' + $now)
                }
            }
        }
    } catch {
        Write-BridgeLog ('loop error: ' + $_.Exception.Message)
    }
    Start-Sleep -Milliseconds 150
}

