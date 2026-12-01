# Gwen SYSTEM bridge spawner.
# Registered as a SYSTEM scheduled task (runs in session 0 at boot / every 5 min).
# Its only job: make sure one BridgeWorker.ps1 is alive as SYSTEM inside the
# interactive console session (session 1), where it can bind to the Winlogon
# desktop and change the display mode while the PC is locked.
# ASCII only.

param([int]$MaxWaitSeconds = 360)

$ErrorActionPreference = 'Continue'
$dir     = 'C:\ProgramData\Gwen\bridge'
$root    = if ($env:GWEN_ROOT) { $env:GWEN_ROOT } else { Split-Path -Parent $MyInvocation.MyCommand.Path }
$spawnLog = Join-Path $dir 'spawn.log'
$alive   = Join-Path $dir 'worker.alive'
$pidFile = Join-Path $dir 'worker.pid'

function Write-SpawnLog([string]$msg) {
    try {
        $fi = New-Object System.IO.FileInfo($spawnLog)
        if ($fi.Exists -and $fi.Length -gt 256000) { $fi.Delete() }
        Add-Content -Path $spawnLog -Value ('[' + (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + '] ' + $msg) -Encoding UTF8
    } catch { }
}

New-Item -ItemType Directory -Force -Path $dir | Out-Null

try {
    Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;

public static class SSSpawn
{
    [StructLayout(LayoutKind.Sequential)]
    struct STARTUPINFO
    {
        public int cb;
        public IntPtr lpReserved;
        [MarshalAs(UnmanagedType.LPWStr)] public string lpDesktop;
        public IntPtr lpTitle;
        public int dwX, dwY, dwXSize, dwYSize, dwXCountChars, dwYCountChars, dwFillAttribute, dwFlags;
        public short wShowWindow, cbReserved2;
        public IntPtr lpReserved2, hStdInput, hStdOutput, hStdError;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PROCESS_INFORMATION
    {
        public IntPtr hProcess, hThread;
        public int dwProcessId, dwThreadId;
    }

    [DllImport("kernel32.dll", SetLastError = true)] static extern bool OpenProcessToken(IntPtr p, uint access, out IntPtr tok);
    [DllImport("advapi32.dll", SetLastError = true)] static extern bool DuplicateTokenEx(IntPtr tok, uint access, IntPtr attrs, int impLevel, int tokType, out IntPtr newTok);
    [DllImport("advapi32.dll", SetLastError = true)] static extern bool SetTokenInformation(IntPtr tok, int cls, ref int info, int len);
    [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)] static extern bool CreateProcessAsUserW(IntPtr tok, string app, string cmd, IntPtr pa, IntPtr ta, bool inherit, uint flags, IntPtr env, string cwd, ref STARTUPINFO si, out PROCESS_INFORMATION pi);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll")] static extern int WTSGetActiveConsoleSessionId();

    public static int ConsoleSession() { return WTSGetActiveConsoleSessionId(); }

    // Launches cmdline as SYSTEM inside the given session, on WinSta0\Default.
    public static string Spawn(string cmdline, int sessionId, string workdir)
    {
        IntPtr tok, dup;
        if (!OpenProcessToken((IntPtr)(-1), 0x000F01FF, out tok)) return "OpenProcessToken err=" + Marshal.GetLastWin32Error();
        if (!DuplicateTokenEx(tok, 0x02000000, IntPtr.Zero, 2, 1, out dup)) return "DuplicateTokenEx err=" + Marshal.GetLastWin32Error();
        int sid = sessionId;
        if (!SetTokenInformation(dup, 12, ref sid, 4)) return "SetTokenInformation err=" + Marshal.GetLastWin32Error();
        STARTUPINFO si = new STARTUPINFO();
        si.cb = Marshal.SizeOf(typeof(STARTUPINFO));
        si.lpDesktop = "winsta0\\default";
        PROCESS_INFORMATION pi;
        bool ok = CreateProcessAsUserW(dup, null, cmdline, IntPtr.Zero, IntPtr.Zero, false, 0x08000000, IntPtr.Zero, workdir, ref si, out pi);
        int err = Marshal.GetLastWin32Error();
        CloseHandle(dup);
        CloseHandle(tok);
        if (!ok) return "CreateProcessAsUser err=" + err;
        CloseHandle(pi.hProcess);
        CloseHandle(pi.hThread);
        return "ok pid=" + pi.dwProcessId;
    }
}
'@
} catch {
    Write-SpawnLog ('Add-Type failed: ' + $_.Exception.Message)
    exit 2
}

function Test-WorkerAlive {
    if (-not (Test-Path $alive)) { return $false }
    $age = ((Get-Date) - (Get-Item $alive).LastWriteTime).TotalSeconds
    return ($age -lt 20)
}

if (Test-WorkerAlive) {
    Write-SpawnLog 'worker alive - nothing to do'
    exit 0
}

# heartbeat stale: kill whatever stale worker pid is left behind
if (Test-Path $pidFile) {
    $oldPid = (Get-Content $pidFile -Raw -ErrorAction SilentlyContinue)
    if ($oldPid) {
        $oldPid = $oldPid.Trim()
        $p = Get-Process -Id ([int]$oldPid) -ErrorAction SilentlyContinue
        if ($p -and $p.ProcessName -eq 'powershell') {
            Write-SpawnLog ('killing stale worker pid=' + $oldPid)
            Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
            Start-Sleep -Milliseconds 300
        }
    }
}

$sid = [SSSpawn]::ConsoleSession()
if ($sid -lt 1) {
    $exp = Get-Process -Name explorer -ErrorAction SilentlyContinue | Sort-Object StartTime | Select-Object -Last 1
    if ($exp) { $sid = $exp.SessionId }
}
if ($sid -lt 1) {
    Write-SpawnLog 'no interactive session found - abort'
    exit 0
}

$cmd = 'powershell.exe -NoProfile -ExecutionPolicy Bypass -File "' + (Join-Path $root 'BridgeWorker.ps1') + '"'
Write-SpawnLog ('spawn request: session=' + $sid + ' maxWait=' + $MaxWaitSeconds + 's cmd=' + $cmd)

# WinSta0\Default does not exist until someone logs on, so a boot-time attempt
# can fail with "desktop not found". Keep retrying instead of giving up: the
# worker must be up before the first locked stream, not minutes later.
$deadline = (Get-Date).AddSeconds([Math]::Max(5, $MaxWaitSeconds))
$attempt = 0
while ((Get-Date) -lt $deadline) {
    if (Test-WorkerAlive) { Write-SpawnLog ('worker heartbeat ok (attempt ' + $attempt + ')'); exit 0 }
    $attempt++
    try {
        $r = [SSSpawn]::Spawn($cmd, [int]$sid, $root)
    } catch {
        $r = 'EXCEPTION: ' + $_.Exception.Message
    }
    if ([string]::IsNullOrEmpty($r)) { $r = 'EMPTY RESULT (type missing?)' }
    Write-SpawnLog ('attempt ' + $attempt + ' -> ' + $r)
    for ($i = 0; $i -lt 10; $i++) {
        Start-Sleep -Milliseconds 500
        if (Test-WorkerAlive) { Write-SpawnLog ('worker heartbeat ok after attempt ' + $attempt); exit 0 }
    }
}
Write-SpawnLog 'worker heartbeat still missing after all attempts'
exit 1

