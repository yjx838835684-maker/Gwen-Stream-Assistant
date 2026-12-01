# Detached keeper for the "turn the PC screen off while streaming" option.
#
# It keeps the physical monitor switched to an unused input (see lib\monitor.ps1 for why
# DDC input switching is used instead of DPMS), and guarantees the panel is switched back
# to the real PC input when the stream ends or anything goes wrong.
#
# While it runs it also:
#  * re-asserts the blank input periodically (in case the monitor/user changes it),
#  * watches low-level input hooks - two physical mouse/keyboard events close together
#    mean a person is at the PC, so it restores the screen and exits instead of fighting,
#  * exits if the user manually switches the monitor back (input == original),
#  * exits (and restores the screen) when: stop flag, inflight file gone, option turned
#    off, watcher heartbeat stale (>90s, engine/app died) or the 6h safety timeout.
[CmdletBinding()]
param(
    [int]$MaxSeconds = 21600
)

$ErrorActionPreference = 'Continue'
$root = $PSScriptRoot
. (Join-Path $root 'lib\config.ps1')
. (Join-Path $root 'lib\monitor.ps1')
Initialize-GwenPaths

$pidPath = Join-Path $script:StateDir 'monitor-off.pid'
try { Set-Content -Path $pidPath -Value $PID -Encoding ASCII } catch { }

$statePath = Join-Path $script:StateDir 'monitor-off.json'
$stopFlagPath = Join-Path $script:StateDir 'monitor-off-stop'
$inflightPath = $script:InflightPath
$configPath = $script:ConfigPath
$heartbeatPath = Join-Path $script:StateDir 'heartbeat.txt'
$keeperLog = Join-Path $script:StateDir 'monitor-off.log'

if (-not ('GwenKeeperV2.Keeper' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace GwenKeeperV2
{
    public static class Keeper
    {
        private const int WM_TIMER = 0x0113;
        private const int WH_KEYBOARD_LL = 13;
        private const int WH_MOUSE_LL = 14;
        private const uint TIMER_ID = 1;
        private const uint LLMHF_INJECTED = 0x00000001;
        private const uint LLMHF_LOWER_IL_INJECTED = 0x00000002;
        private const uint LLKHF_INJECTED = 0x00000010;
        private const uint LLKHF_LOWER_IL_INJECTED = 0x00000002;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct PHYSICAL_MONITOR
        {
            public IntPtr hPhysicalMonitor;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szPhysicalMonitorDescription;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public int ptX; public int ptY; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT { public int ptX; public int ptY; public uint mouseData; public uint flags; public uint time; public IntPtr dwExtraInfo; }

        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT { public uint vkCode; public uint scanCode; public uint flags; public uint time; public IntPtr dwExtraInfo; }

        private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
        private delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdc, ref RECT rect, IntPtr data);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateWindowEx(uint exStyle, string className, string windowName, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
        [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int index, IntPtr newProc);
        [DllImport("user32.dll")] private static extern IntPtr SetTimer(IntPtr hWnd, uint id, uint interval, IntPtr timerProc);
        [DllImport("user32.dll")] private static extern bool KillTimer(IntPtr hWnd, uint id);
        [DllImport("user32.dll")] private static extern bool GetMessage(out MSG msg, IntPtr hWnd, uint min, uint max);
        [DllImport("user32.dll")] private static extern bool TranslateMessage(ref MSG msg);
        [DllImport("user32.dll")] private static extern IntPtr DispatchMessage(ref MSG msg);
        [DllImport("user32.dll")] private static extern void PostQuitMessage(int code);
        [DllImport("user32.dll")] private static extern IntPtr SetWindowsHookEx(int idHook, HookProc proc, IntPtr hMod, uint threadId);
        [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(IntPtr hook);
        [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hook, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)] private static extern IntPtr GetModuleHandle(string moduleName);
        [DllImport("user32.dll", SetLastError = true)] private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);

        [DllImport("user32.dll")] private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr rect, MonitorEnumProc proc, IntPtr data);
        [DllImport("dxva2.dll")] private static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, uint count, [Out] PHYSICAL_MONITOR[] monitors);
        [DllImport("dxva2.dll")] private static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, out uint count);
        [DllImport("dxva2.dll")] private static extern bool GetVCPFeatureAndVCPFeatureReply(IntPtr hMonitor, byte code, out uint type, out uint current, out uint maximum);
        [DllImport("dxva2.dll")] private static extern bool SetVCPFeature(IntPtr hMonitor, byte code, uint value);
        [DllImport("dxva2.dll")] private static extern bool DestroyPhysicalMonitor(IntPtr hMonitor);

        private static string statePath;
        private static string stopFlagPath;
        private static string inflightPath;
        private static string configPath;
        private static string heartbeatPath;
        private static string logPath;
        private static int maxSeconds = 21600;
        private static IntPtr hwnd = IntPtr.Zero;
        private static IntPtr mouseHook = IntPtr.Zero;
        private static IntPtr kbdHook = IntPtr.Zero;
        private static DateTime startedUtc;
        private static DateTime lastPhysicalUtc = DateTime.MinValue;
        private static int physicalCount;
        private static string exitReason = "";
        private static int originalInput = -1;
        private static int targetInput = -1;
        private static int readFailures;
        private static bool hooksOk;
        private static IntPtr ddc = IntPtr.Zero;

        private static WndProcDelegate wndDelegate;
        private static HookProc mouseDelegate;
        private static HookProc kbdDelegate;

        private static void Log(string line)
        {
            try
            {
                File.AppendAllText(logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + line + "\r\n", new UTF8Encoding(false));
            }
            catch { }
        }

        private static void ParseState()
        {
            try
            {
                if (!File.Exists(statePath)) return;
                string raw = File.ReadAllText(statePath);
                int o = raw.IndexOf("\"original\"", StringComparison.OrdinalIgnoreCase);
                int t = raw.IndexOf("\"target\"", StringComparison.OrdinalIgnoreCase);
                if (o >= 0) originalInput = ParseNumber(raw, o);
                if (t >= 0) targetInput = ParseNumber(raw, t);
            }
            catch { }
        }

        private static int ParseNumber(string raw, int keyIndex)
        {
            int colon = raw.IndexOf(':', keyIndex);
            if (colon < 0) return -1;
            int end = colon + 1;
            while (end < raw.Length && (raw[end] == ' ' || raw[end] == '\t')) end++;
            int start = end;
            while (end < raw.Length && raw[end] >= '0' && raw[end] <= '9') end++;
            if (end == start) return -1;
            int value;
            if (int.TryParse(raw.Substring(start, end - start), out value)) return value;
            return -1;
        }

        private static bool ReadInput(out int value)
        {
            value = -1;
            if (ddc == IntPtr.Zero) return false;
            uint t, cur, max;
            if (!GetVCPFeatureAndVCPFeatureReply(ddc, 0x60, out t, out cur, out max)) return false;
            value = (int)cur;
            return true;
        }

        private static bool WriteInput(int value)
        {
            if (ddc == IntPtr.Zero) return false;
            try { return SetVCPFeature(ddc, 0x60, (uint)value); } catch { return false; }
        }

        private static IntPtr FindMonitor()
        {
            IntPtr found = IntPtr.Zero;
            EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate(IntPtr hMon, IntPtr hdc, ref RECT r, IntPtr data)
            {
                uint n;
                if (GetNumberOfPhysicalMonitorsFromHMONITOR(hMon, out n) && n > 0)
                {
                    PHYSICAL_MONITOR[] arr = new PHYSICAL_MONITOR[n];
                    if (GetPhysicalMonitorsFromHMONITOR(hMon, n, arr))
                    {
                        found = arr[0].hPhysicalMonitor;
                        return false;
                    }
                }
                return true;
            }, IntPtr.Zero);
            return found;
        }

        private static bool ConfigWantsOff()
        {
            try
            {
                string text = File.ReadAllText(configPath);
                int idx = text.LastIndexOf("\"monitorOff\"", StringComparison.OrdinalIgnoreCase);
                if (idx < 0) return true;
                int colon = text.IndexOf(':', idx);
                if (colon < 0) return true;
                int end = colon + 24;
                if (end > text.Length) end = text.Length;
                string tail = text.Substring(colon + 1, end - colon - 1);
                int t = tail.IndexOf("true", StringComparison.OrdinalIgnoreCase);
                int f = tail.IndexOf("false", StringComparison.OrdinalIgnoreCase);
                if (f >= 0 && (t < 0 || f < t)) return false;
                return true;
            }
            catch { return true; }
        }

        private static bool HeartbeatStale()
        {
            try
            {
                if (!File.Exists(heartbeatPath)) return false;
                DateTime last = File.GetLastWriteTimeUtc(heartbeatPath);
                return (DateTime.UtcNow - last).TotalSeconds > 90.0;
            }
            catch { return false; }
        }

        private static void CheckExit()
        {
            if (exitReason.Length > 0) return;
            if (File.Exists(stopFlagPath)) { exitReason = "stop-flag"; return; }
            if (!File.Exists(inflightPath)) { exitReason = "inflight-gone"; return; }
            if (!ConfigWantsOff()) { exitReason = "config-off"; return; }
            if (HeartbeatStale()) { exitReason = "heartbeat-stale"; return; }
            if ((DateTime.UtcNow - startedUtc).TotalSeconds > maxSeconds) { exitReason = "timeout"; return; }
        }

        private static void MarkPhysical()
        {
            DateTime now = DateTime.UtcNow;
            if (lastPhysicalUtc != DateTime.MinValue && (now - lastPhysicalUtc).TotalSeconds < 1.5) physicalCount++;
            else physicalCount = 1;
            lastPhysicalUtc = now;
            if (physicalCount >= 2 && exitReason.Length == 0)
            {
                exitReason = "physical-input";
                Log("physical input detected - user is at the PC, restoring the screen");
                PostQuitMessage(0);
            }
        }

        private static IntPtr MouseHookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                if (nCode >= 0)
                {
                    MSLLHOOKSTRUCT info = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
                    if ((info.flags & (LLMHF_INJECTED | LLMHF_LOWER_IL_INJECTED)) == 0) MarkPhysical();
                }
            }
            catch { }
            return CallNextHookEx(mouseHook, nCode, wParam, lParam);
        }

        private static IntPtr KbdHookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                if (nCode >= 0)
                {
                    KBDLLHOOKSTRUCT info = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                    if ((info.flags & (LLKHF_INJECTED | LLKHF_LOWER_IL_INJECTED)) == 0) MarkPhysical();
                }
            }
            catch { }
            return CallNextHookEx(kbdHook, nCode, wParam, lParam);
        }

        private static void Maintain()
        {
            if (targetInput <= 0 || originalInput <= 0) { CheckExit(); return; }
            int current;
            if (!ReadInput(out current))
            {
                readFailures++;
                if (readFailures == 3) Log("DDC read failed 3 times - monitor may be asleep, will retry restore later");
                return;
            }
            readFailures = 0;
            if (current == originalInput)
            {
                // The screen is already back (user pressed the monitor input button or the
                // monitor switched back by itself) - stop keeping it blank.
                exitReason = "user-restored";
                Log("monitor already on the original input - leaving it alone");
                PostQuitMessage(0);
                return;
            }
            if (current != targetInput)
            {
                Log("monitor input changed to 0x" + current.ToString("x") + " - re-asserting blank input 0x" + targetInput.ToString("x"));
                WriteInput(targetInput);
            }
            CheckExit();
        }

        private static IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                if (msg == WM_TIMER) Maintain();
            }
            catch { }
            return DefWindowProc(hWnd, msg, wParam, lParam);
        }

        private static void Cleanup()
        {
            try { if (hwnd != IntPtr.Zero) KillTimer(hwnd, TIMER_ID); } catch { }
            try { if (mouseHook != IntPtr.Zero) UnhookWindowsHookEx(mouseHook); } catch { }
            try { if (kbdHook != IntPtr.Zero) UnhookWindowsHookEx(kbdHook); } catch { }
            try { if (hwnd != IntPtr.Zero) DestroyWindow(hwnd); } catch { }
            try { if (ddc != IntPtr.Zero) DestroyPhysicalMonitor(ddc); } catch { }
            ddc = IntPtr.Zero;
            hwnd = IntPtr.Zero;
            mouseHook = IntPtr.Zero;
            kbdHook = IntPtr.Zero;
        }

        private static bool RestoreOriginal()
        {
            if (originalInput <= 0) return false;
            ddc = FindMonitor();
            if (ddc == IntPtr.Zero) { Log("restore failed: no DDC monitor"); return false; }
            int current;
            if (ReadInput(out current) && current == originalInput) { Log("restore check: already on original input"); return true; }
            for (int attempt = 1; attempt <= 20; attempt++)
            {
                WriteInput(originalInput);
                for (int i = 0; i < 5; i++)
                {
                    Thread.Sleep(150);
                    if (ReadInput(out current) && current == originalInput)
                    {
                        Log("restore ok: monitor input back to 0x" + originalInput.ToString("x") + " (attempt " + attempt + ")");
                        return true;
                    }
                }
                if (attempt % 4 == 0)
                {
                    IntPtr res;
                    try { SendMessageTimeout(new IntPtr(0xFFFF), 0x0112, new IntPtr(0xF170), new IntPtr(-1), 0x0002, 2500, out res); } catch { }
                }
            }
            Log("restore FAILED: could not switch monitor back to 0x" + originalInput.ToString("x"));
            return false;
        }

        public static string Run(string state, string stopFlag, string inflight, string config, string heartbeat, string log, int maxSec)
        {
            statePath = state;
            stopFlagPath = stopFlag;
            inflightPath = inflight;
            configPath = config;
            heartbeatPath = heartbeat;
            logPath = log;
            maxSeconds = maxSec;
            startedUtc = DateTime.UtcNow;
            Log("keeper start (max " + maxSec + "s)");

            ParseState();
            if (originalInput <= 0 || targetInput <= 0)
            {
                Log("no saved monitor state - nothing to keep blank");
                return "no-state";
            }
            if (!File.Exists(inflightPath)) { Log("no inflight state"); return "no-inflight"; }
            if (File.Exists(stopFlagPath)) { Log("stop flag present"); return "stop-flag"; }

            ddc = FindMonitor();
            if (ddc == IntPtr.Zero) { Log("no DDC monitor - cannot keep screen blank"); return "no-ddc"; }

            try
            {
                wndDelegate = WndProc;
                mouseDelegate = MouseHookProc;
                kbdDelegate = KbdHookProc;
                hwnd = CreateWindowEx(0, "STATIC", "GwenMonitorKeeper", 0, 0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                if (hwnd != IntPtr.Zero)
                {
                    SetWindowLongPtr(hwnd, -4, Marshal.GetFunctionPointerForDelegate(wndDelegate));
                    SetTimer(hwnd, TIMER_ID, 900, IntPtr.Zero);
                }
                IntPtr module = GetModuleHandle(null);
                mouseHook = SetWindowsHookEx(WH_MOUSE_LL, mouseDelegate, module, 0);
                kbdHook = SetWindowsHookEx(WH_KEYBOARD_LL, kbdDelegate, module, 0);
                hooksOk = mouseHook != IntPtr.Zero && kbdHook != IntPtr.Zero;
                Log("ready: original=0x" + originalInput.ToString("x") + " target=0x" + targetInput.ToString("x") + " hooks=" + hooksOk);

                int current;
                if (ReadInput(out current) && current != targetInput)
                {
                    Log("re-asserting blank input at start (current 0x" + current.ToString("x") + ")");
                    WriteInput(targetInput);
                }

                MSG msg;
                while (GetMessage(out msg, IntPtr.Zero, 0, 0))
                {
                    TranslateMessage(ref msg);
                    DispatchMessage(ref msg);
                    if (exitReason.Length > 0) break;
                }
            }
            catch (Exception ex)
            {
                exitReason = "error: " + ex.Message;
                Log("keeper error: " + ex.Message);
            }
            finally
            {
                CheckExit();
                Cleanup();
                if (exitReason != "user-restored")
                {
                    RestoreOriginal();
                }
                else
                {
                    Log("exit: screen already restored by the user");
                }
            }

            Log("keeper exit (" + exitReason + ")");
            return exitReason.Length == 0 ? "quit" : exitReason;
        }
    }
}
'@
}

$reason = 'error'
try {
    $reason = [GwenKeeperV2.Keeper]::Run($statePath, $stopFlagPath, $inflightPath, $configPath, $heartbeatPath, $keeperLog, $MaxSeconds)
    Write-GwenLog ('monitor-off keeper exit: ' + $reason)
} catch {
    Write-GwenLog ('monitor-off keeper failed: ' + $_.Exception.Message)
    try { $null = Invoke-MonitorUnblank } catch { }
} finally {
    try { Remove-Item -Path $pidPath -Force -ErrorAction SilentlyContinue } catch { }
}
