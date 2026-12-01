# SSNative: display mode + Win32 helpers. ASCII only.
if (-not ('SSNative' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public static class SSNative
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

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplaySettingsW(string dev, int mode, ref DEVMODE dm);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int ChangeDisplaySettingsExW(string dev, ref DEVMODE dm, IntPtr hwnd, uint flags, IntPtr param);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplayDevicesW(string dev, uint i, ref DISPLAY_DEVICE d, uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessageTimeoutW(IntPtr hWnd, uint msg, UIntPtr wParam, string lParam, uint flags, uint timeout, out UIntPtr result);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr OpenInputDesktop(uint flags, bool inherit, uint access);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool CloseDesktop(IntPtr h);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool GetUserObjectInformationW(IntPtr h, int idx, StringBuilder buf, int len, out int needed);

    // True while the lock / logon screen owns the input desktop. Display writes are
    // refused in that state unless the caller sits on WinSta0\Winlogon (SYSTEM only),
    // and the desktop shell may not have laid out icons yet.
    public static bool IsLocked()
    {
        IntPtr h = OpenInputDesktop(0, false, 0x0001);
        if (h == IntPtr.Zero) return true;
        try
        {
            StringBuilder sb = new StringBuilder(256);
            int needed;
            if (!GetUserObjectInformationW(h, 2, sb, 512, out needed)) return true;
            return (sb.ToString().Trim().ToLowerInvariant() != "default");
        }
        finally { CloseDesktop(h); }
    }

    private const uint CDS_UPDATEREGISTRY = 0x00000001;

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
        return dm.dmPelsWidth + "x" + dm.dmPelsHeight + "@" + dm.dmDisplayFrequency + "/" + dm.dmBitsPerPel;
    }

    public static int CurrentHz(string dev)
    {
        DEVMODE dm = new DEVMODE();
        dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODE));
        if (!EnumDisplaySettingsW(dev, -1, ref dm)) return 0;
        return (int)dm.dmDisplayFrequency;
    }

    public static string[] Modes(string dev)
    {
        List<string> list = new List<string>();
        for (int i = 0; i < 2000; i++)
        {
            DEVMODE dm = new DEVMODE();
            dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODE));
            if (!EnumDisplaySettingsW(dev, i, ref dm)) break;
            list.Add(dm.dmPelsWidth + "x" + dm.dmPelsHeight + "@" + dm.dmDisplayFrequency);
        }
        return list.ToArray();
    }

    public static byte[] Snapshot(string dev)
    {
        DEVMODE dm = new DEVMODE();
        dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODE));
        if (!EnumDisplaySettingsW(dev, -1, ref dm)) return null;
        int size = Marshal.SizeOf(typeof(DEVMODE));
        byte[] buf = new byte[size];
        IntPtr p = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(dm, p, false);
            Marshal.Copy(p, buf, 0, size);
        }
        finally { Marshal.FreeHGlobal(p); }
        return buf;
    }

    public static int ApplyBytes(string dev, byte[] buf, bool persist)
    {
        int size = Marshal.SizeOf(typeof(DEVMODE));
        if (buf == null || buf.Length != size) return -99;
        IntPtr p = Marshal.AllocHGlobal(size);
        DEVMODE dm;
        try
        {
            Marshal.Copy(buf, 0, p, size);
            dm = (DEVMODE)Marshal.PtrToStructure(p, typeof(DEVMODE));
        }
        finally { Marshal.FreeHGlobal(p); }
        return ChangeDisplaySettingsExW(dev, ref dm, IntPtr.Zero, persist ? CDS_UPDATEREGISTRY : 0, IntPtr.Zero);
    }

    public static int SetMode(string dev, int w, int h, int hz, bool persist)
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

    public static void Broadcast(string setting)
    {
        UIntPtr result;
        SendMessageTimeoutW((IntPtr)0xffff, 0x001A, UIntPtr.Zero, setting, 0x0002, 3000, out result);
    }
}
'@
}

# Win+Alt+B is the Windows 11 HDR on/off hotkey. Used to keep the desktop colour
# space and the encoder colour space consistent (HDR desktop + SDR client = washed out).
if (-not ('SSKeys' -as [type])) {
    Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
using System.Threading;
public static class SSKeys
{
    [DllImport("user32.dll")] private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
    private const byte VK_LWIN = 0x5B;
    private const byte VK_MENU = 0x12;
    private const byte VK_B = 0x42;
    private static void Down(byte vk) { keybd_event(vk, 0, 0, UIntPtr.Zero); Thread.Sleep(30); }
    private static void Up(byte vk) { keybd_event(vk, 0, 2, UIntPtr.Zero); Thread.Sleep(30); }
    public static void SendHdrToggle()
    {
        Down(VK_LWIN); Down(VK_MENU); Down(VK_B);
        Up(VK_B); Up(VK_MENU); Up(VK_LWIN);
    }
}
"@
}