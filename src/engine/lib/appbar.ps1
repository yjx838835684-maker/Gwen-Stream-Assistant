# Taskbar auto-hide via the documented shell appbar API (applies live, no explorer restart).
if (-not ('SSAppbar' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;

public static class SSAppbar
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int left, top, right, bottom; }

    [StructLayout(LayoutKind.Sequential)]
    public struct APPBARDATA
    {
        public int cbSize;
        public IntPtr hWnd;
        public uint uCallbackMessage;
        public uint uEdge;
        public RECT rc;
        public IntPtr lParam;
    }

    private const uint ABM_GETSTATE = 0x00000004;
    private const uint ABM_SETSTATE = 0x0000000A;
    private const uint ABS_AUTOHIDE = 0x00000001;
    private const uint ABS_ALWAYSONTOP = 0x00000002;

    [DllImport("shell32.dll")]
    private static extern UIntPtr SHAppBarMessage(uint dwMessage, ref APPBARDATA p);

    public static uint GetState()
    {
        APPBARDATA d = new APPBARDATA();
        d.cbSize = Marshal.SizeOf(typeof(APPBARDATA));
        UIntPtr r = SHAppBarMessage(ABM_GETSTATE, ref d);
        return (uint)r.ToUInt64();
    }

    public static bool IsAutoHide()
    {
        return (GetState() & ABS_AUTOHIDE) != 0;
    }

    public static bool SetAutoHide(bool enable)
    {
        uint state = GetState();
        APPBARDATA d = new APPBARDATA();
        d.cbSize = Marshal.SizeOf(typeof(APPBARDATA));
        uint newState = enable ? (state | ABS_AUTOHIDE) : (state & ~ABS_AUTOHIDE);
        d.lParam = (IntPtr)newState;
        SHAppBarMessage(ABM_SETSTATE, ref d);
        return IsAutoHide() == enable;
    }
}
'@
}
