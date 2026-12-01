# Read/write desktop icon positions straight from the shell's ListView.
# The registry "bag" is only a cache; the ListView is what the user actually sees. ASCII only.
if (-not ('SSIcons' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public static class SSIcons
{
    private delegate bool EnumProc(IntPtr h, IntPtr p);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern bool EnumWindows(EnumProc cb, IntPtr p);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr h, StringBuilder sb, int n);
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("kernel32.dll")] private static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
    [DllImport("kernel32.dll")] private static extern IntPtr VirtualAllocEx(IntPtr h, IntPtr addr, IntPtr size, uint type, uint prot);
    [DllImport("kernel32.dll")] private static extern bool VirtualFreeEx(IntPtr h, IntPtr addr, IntPtr size, uint type);
    [DllImport("kernel32.dll")] private static extern bool ReadProcessMemory(IntPtr h, IntPtr addr, byte[] buf, IntPtr size, out IntPtr read);
    [DllImport("kernel32.dll")] private static extern bool WriteProcessMemory(IntPtr h, IntPtr addr, byte[] buf, IntPtr size, out IntPtr written);
    [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr h);
    [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr h, int index);
    [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr h, int index, int value);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);

    private const uint LVM_GETITEMCOUNT = 0x1004;
    private const uint LVM_SETITEMPOSITION = 0x100F;
    private const uint LVM_GETITEMPOSITION = 0x1010;
    private const uint LVM_GETITEMSPACING = 0x1033;
    private const uint LVM_GETITEMTEXTW = 0x1073;
    private const uint LVIF_TEXT = 0x0001;

    public static IntPtr FindDesktopListView()
    {
        IntPtr progman = FindWindow("Progman", null);
        IntPtr defview = IntPtr.Zero;
        if (progman != IntPtr.Zero) defview = FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
        if (defview == IntPtr.Zero)
        {
            IntPtr found = IntPtr.Zero;
            EnumWindows(delegate(IntPtr h, IntPtr p)
            {
                StringBuilder sb = new StringBuilder(64);
                GetClassName(h, sb, 64);
                if (sb.ToString() == "WorkerW" && IsWindowVisible(h))
                {
                    IntPtr dv = FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (dv != IntPtr.Zero) { found = dv; return false; }
                }
                return true;
            }, IntPtr.Zero);
            defview = found;
        }
        if (defview == IntPtr.Zero) return IntPtr.Zero;
        return FindWindowEx(defview, IntPtr.Zero, "SysListView32", null);
    }

    private static List<string> ReadItems(IntPtr lv, IntPtr hp, IntPtr lvitemPtr, IntPtr textPtr, IntPtr pointPtr, int count)
    {
        List<string> result = new List<string>();
        byte[] lvitem = new byte[96];
        BitConverter.GetBytes(LVIF_TEXT).CopyTo(lvitem, 0);
        BitConverter.GetBytes((long)textPtr.ToInt64()).CopyTo(lvitem, 24);
        BitConverter.GetBytes(260).CopyTo(lvitem, 32);
        IntPtr written;
        byte[] textBuf = new byte[520];
        byte[] pt = new byte[8];
        for (int i = 0; i < count; i++)
        {
            BitConverter.GetBytes(i).CopyTo(lvitem, 4);
            WriteProcessMemory(hp, lvitemPtr, lvitem, (IntPtr)96, out written);
            SendMessage(lv, LVM_GETITEMTEXTW, (IntPtr)i, lvitemPtr);
            ReadProcessMemory(hp, textPtr, textBuf, (IntPtr)520, out written);
            string name = Encoding.Unicode.GetString(textBuf).Split('\0')[0];
            SendMessage(lv, LVM_GETITEMPOSITION, (IntPtr)i, pointPtr);
            ReadProcessMemory(hp, pointPtr, pt, (IntPtr)8, out written);
            result.Add(name + "|" + BitConverter.ToInt32(pt, 0) + "|" + BitConverter.ToInt32(pt, 4));
        }
        return result;
    }

    /// <summary>Live desktop view style (LVS_*). LVS_AUTOARRANGE = 0x0100.</summary>
    public static int GetViewStyle()
    {
        IntPtr lv = FindDesktopListView();
        if (lv == IntPtr.Zero) return 0;
        return GetWindowLong(lv, -16);
    }

    /// <summary>Put the desktop ListView style back; returns the style it found.</summary>
    public static int RestoreViewStyle(int style)
    {
        if (style == 0) return 0;
        IntPtr lv = FindDesktopListView();
        if (lv == IntPtr.Zero) return -1;
        int cur = GetWindowLong(lv, -16);
        if (cur == style) return cur;
        SetWindowLong(lv, -16, style);
        SetWindowPos(lv, IntPtr.Zero, 0, 0, 0, 0, 0x0002 | 0x0004 | 0x0020);
        return cur;
    }

    /// <summary>Current desktop icon cell size in px: [cx, cy] from LVM_GETITEMSPACING.</summary>
    public static int[] GetItemSpacing()
    {
        IntPtr lv = FindDesktopListView();
        if (lv == IntPtr.Zero) return new int[] { 0, 0 };
        IntPtr r = SendMessage(lv, LVM_GETITEMSPACING, IntPtr.Zero, IntPtr.Zero);
        int v = r.ToInt32();
        return new int[] { v & 0xFFFF, (v >> 16) & 0xFFFF };
    }

    public static string[] Snapshot()
    {
        IntPtr lv = FindDesktopListView();
        if (lv == IntPtr.Zero) return null;
        int count = (int)SendMessage(lv, LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero);
        if (count <= 0) return new string[0];
        uint pid;
        GetWindowThreadProcessId(lv, out pid);
        IntPtr hp = OpenProcess(0x8 | 0x10 | 0x20 | 0x400, false, pid);
        if (hp == IntPtr.Zero) return null;
        IntPtr lvitemPtr = VirtualAllocEx(hp, IntPtr.Zero, (IntPtr)96, 0x3000, 4);
        IntPtr textPtr = VirtualAllocEx(hp, IntPtr.Zero, (IntPtr)520, 0x3000, 4);
        IntPtr pointPtr = VirtualAllocEx(hp, IntPtr.Zero, (IntPtr)16, 0x3000, 4);
        try
        {
            return ReadItems(lv, hp, lvitemPtr, textPtr, pointPtr, count).ToArray();
        }
        finally
        {
            VirtualFreeEx(hp, lvitemPtr, IntPtr.Zero, 0x8000);
            VirtualFreeEx(hp, textPtr, IntPtr.Zero, 0x8000);
            VirtualFreeEx(hp, pointPtr, IntPtr.Zero, 0x8000);
            CloseHandle(hp);
        }
    }

    public static int Apply(string[] items)
    {
        if (items == null || items.Length == 0) return 0;
        IntPtr lv = FindDesktopListView();
        if (lv == IntPtr.Zero) return -1;

        // Icons can share a display name (two shortcuts called KANALI). Keying by
        // name alone would send both to the same slot, so queue the targets per
        // name and hand them out in list order.
        Dictionary<string, Queue<string>> want = new Dictionary<string, Queue<string>>(StringComparer.Ordinal);
        foreach (string it in items)
        {
            string[] p = it.Split('|');
            if (p.Length < 3) continue;
            if (!want.ContainsKey(p[0])) want[p[0]] = new Queue<string>();
            want[p[0]].Enqueue(p[1] + "|" + p[2]);
        }

        int count = (int)SendMessage(lv, LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero);
        uint pid;
        GetWindowThreadProcessId(lv, out pid);
        // PROCESS_VM_WRITE is mandatory: without it WriteProcessMemory fails
        // silently, LVM_GETITEMTEXTW never receives the LVITEM, every name reads
        // back empty, no item matches, and the restore becomes a silent no-op.
        IntPtr hp = OpenProcess(0x8 | 0x10 | 0x20 | 0x400, false, pid);
        if (hp == IntPtr.Zero) return -2;
        IntPtr lvitemPtr = VirtualAllocEx(hp, IntPtr.Zero, (IntPtr)96, 0x3000, 4);
        IntPtr textPtr = VirtualAllocEx(hp, IntPtr.Zero, (IntPtr)520, 0x3000, 4);
        IntPtr pointPtr = VirtualAllocEx(hp, IntPtr.Zero, (IntPtr)16, 0x3000, 4);
        int moved = 0;
        try
        {
            List<string> current = ReadItems(lv, hp, lvitemPtr, textPtr, pointPtr, count);
            int readable = 0;
            foreach (string s in current) if (s.Length > 2 && s[0] != '|') readable++;
            if (readable == 0) return -3;
            for (int i = 0; i < current.Count; i++)
            {
                string[] c = current[i].Split('|');
                if (c.Length < 3) continue;
                string key = c[0];
                if (!want.ContainsKey(key) || want[key].Count == 0) continue;
                string[] w = want[key].Dequeue().Split('|');
                int x = int.Parse(w[0]);
                int y = int.Parse(w[1]);
                if (int.Parse(c[1]) == x && int.Parse(c[2]) == y) continue;
                IntPtr lp = (IntPtr)((y << 16) | (x & 0xFFFF));
                SendMessage(lv, LVM_SETITEMPOSITION, (IntPtr)i, lp);
                moved++;
            }
        }
        finally
        {
            VirtualFreeEx(hp, lvitemPtr, IntPtr.Zero, 0x8000);
            VirtualFreeEx(hp, textPtr, IntPtr.Zero, 0x8000);
            VirtualFreeEx(hp, pointPtr, IntPtr.Zero, 0x8000);
            CloseHandle(hp);
        }
        return moved;
    }
}
'@
}
