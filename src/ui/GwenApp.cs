// ============================================================================
//  Gwen 的串流助手 — WPF UI
//  单文件、纯 C# 构建（不使用 XAML），目标 .NET Framework 4.8 / csc (C# 5)。
//  结构：Palette / Paths / Log / Json / Ui / Theme / Models / Services /
//        Controls / Pages / MainWindow / Program
// ============================================================================

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Windows.Threading;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using WinForms = System.Windows.Forms;
using Drawing = System.Drawing;
using WPath = System.Windows.Shapes.Path;
using WRectangle = System.Windows.Shapes.Rectangle;

namespace GwenApp
{
    // ------------------------------------------------------------------------
    //  基本信息
    // ------------------------------------------------------------------------
    internal static class AppInfo
    {
        public const string Name = "Gwen的串流助手";
        public const string Version = "1.0.0";
        public const string GitHubUrl = "https://github.com/gwen-project/gwen";
        public const string SingleInstanceMutex = "Local\\GwenStreamAssistant.UI.SingleInstance";
        public const string ActivateMessageName = "GwenStreamAssistant.UI.Activate.v1";
    }

    // ------------------------------------------------------------------------
    //  调色板
    // ------------------------------------------------------------------------
    internal static class Palette
    {
        public static readonly Color Bg = Color.FromRgb(0x0E, 0x10, 0x15);
        public static readonly Color SidebarBg = Color.FromRgb(0x0B, 0x0D, 0x12);
        public static readonly Color Card = Color.FromRgb(0x15, 0x19, 0x22);
        public static readonly Color CardBorder = Color.FromRgb(0x22, 0x28, 0x36);
        public static readonly Color Divider = Color.FromRgb(0x1E, 0x24, 0x31);
        public static readonly Color Text = Color.FromRgb(0xE9, 0xED, 0xF5);
        public static readonly Color TextSub = Color.FromRgb(0x8B, 0x93, 0xA7);
        public static readonly Color TextWeak = Color.FromRgb(0x5E, 0x66, 0x78);
        public static readonly Color Accent = Color.FromRgb(0x4A, 0x8F, 0xE7);
        public static readonly Color Accent2 = Color.FromRgb(0x7A, 0x6B, 0xE8);
        public static readonly Color Success = Color.FromRgb(0x3D, 0xBE, 0x7B);
        public static readonly Color Warning = Color.FromRgb(0xE5, 0xA9, 0x3D);
        public static readonly Color Danger = Color.FromRgb(0xE5, 0x48, 0x4D);
        public static readonly Color InputBg = Color.FromRgb(0x10, 0x14, 0x1C);
        public static readonly Color NavSelected = Color.FromRgb(0x1A, 0x20, 0x30);
        public static readonly Color NavHover = Color.FromRgb(0x15, 0x1A, 0x27);
        public static readonly Color SecondaryBg = Color.FromRgb(0x1B, 0x22, 0x30);
        public static readonly Color SecondaryBorder = Color.FromRgb(0x2A, 0x33, 0x45);
        public static readonly Color TrackOff = Color.FromRgb(0x2A, 0x30, 0x40);
        public static readonly Color ScrollThumb = Color.FromRgb(0x2C, 0x34, 0x44);
        public static readonly Color ScrollThumbHover = Color.FromRgb(0x3A, 0x44, 0x59);
        public static readonly Color OverlayBg = Color.FromRgb(0x17, 0x1C, 0x26);
        public static readonly Color WarnBg = Color.FromRgb(0x2A, 0x22, 0x12);
        public static readonly Color WarnBorder = Color.FromRgb(0x5A, 0x46, 0x1B);

        public static readonly SolidColorBrush BgBrush = MakeBrush(Bg);
        public static readonly SolidColorBrush SidebarBgBrush = MakeBrush(SidebarBg);
        public static readonly SolidColorBrush CardBrush = MakeBrush(Card);
        public static readonly SolidColorBrush CardBorderBrush = MakeBrush(CardBorder);
        public static readonly SolidColorBrush DividerBrush = MakeBrush(Divider);
        public static readonly SolidColorBrush TextBrush = MakeBrush(Text);
        public static readonly SolidColorBrush SubBrush = MakeBrush(TextSub);
        public static readonly SolidColorBrush WeakBrush = MakeBrush(TextWeak);
        public static readonly SolidColorBrush AccentBrush = MakeBrush(Accent);
        public static readonly SolidColorBrush Accent2Brush = MakeBrush(Accent2);
        public static readonly SolidColorBrush SuccessBrush = MakeBrush(Success);
        public static readonly SolidColorBrush WarningBrush = MakeBrush(Warning);
        public static readonly SolidColorBrush DangerBrush = MakeBrush(Danger);
        public static readonly SolidColorBrush InputBrush = MakeBrush(InputBg);
        public static readonly SolidColorBrush NavSelectedBrush = MakeBrush(NavSelected);
        public static readonly SolidColorBrush NavHoverBrush = MakeBrush(NavHover);
        public static readonly SolidColorBrush SecondaryBgBrush = MakeBrush(SecondaryBg);
        public static readonly SolidColorBrush SecondaryBorderBrush = MakeBrush(SecondaryBorder);
        public static readonly SolidColorBrush TrackOffBrush = MakeBrush(TrackOff);
        public static readonly SolidColorBrush ScrollThumbBrush = MakeBrush(ScrollThumb);
        public static readonly SolidColorBrush ScrollThumbHoverBrush = MakeBrush(ScrollThumbHover);
        public static readonly SolidColorBrush OverlayBrush = MakeBrush(OverlayBg);
        public static readonly SolidColorBrush WarnBgBrush = MakeBrush(WarnBg);
        public static readonly SolidColorBrush WarnBorderBrush = MakeBrush(WarnBorder);
        public static readonly SolidColorBrush WhiteBrush = MakeBrush(Colors.White);
        public static readonly SolidColorBrush TransparentBrush = MakeTransparent();
        public static readonly SolidColorBrush HoverLightBrush = MakeBrush(Color.FromArgb(0x14, 0xFF, 0xFF, 0xFF));

        public static readonly LinearGradientBrush AccentGradient = MakeGradient(Accent, Accent2);
        public static readonly LinearGradientBrush AccentGradientHover = MakeGradient(
            Color.FromRgb(0x5A, 0x9B, 0xEE), Color.FromRgb(0x88, 0x79, 0xEC));
        public static readonly LinearGradientBrush AccentGradientPressed = MakeGradient(
            Color.FromRgb(0x3E, 0x7D, 0xD0), Color.FromRgb(0x65, 0x59, 0xCC));
        public static readonly LinearGradientBrush AccentGradientHorizontal = MakeGradientHorizontal(Accent, Accent2);
        public static readonly LinearGradientBrush HeroGlow = MakeGradient(
            Color.FromArgb(0x22, 0x4A, 0x8F, 0xE7), Color.FromArgb(0x05, 0x7A, 0x6B, 0xE8));
        public static readonly LinearGradientBrush HeroFill = MakeGradient(
            Color.FromRgb(0x17, 0x1D, 0x2B), Color.FromRgb(0x13, 0x17, 0x20));

        public static SolidColorBrush MakeBrush(Color c)
        {
            var b = new SolidColorBrush(c);
            b.Freeze();
            return b;
        }

        public static SolidColorBrush MakeBrush(byte a, byte r, byte g, byte b)
        {
            return MakeBrush(Color.FromArgb(a, r, g, b));
        }

        public static SolidColorBrush MakeBrush(byte r, byte g, byte b)
        {
            return MakeBrush(Color.FromRgb(r, g, b));
        }

        private static SolidColorBrush MakeTransparent()
        {
            var b = new SolidColorBrush(Colors.Transparent);
            b.Freeze();
            return b;
        }

        public static LinearGradientBrush MakeGradient(Color a, Color b)
        {
            var g = new LinearGradientBrush(a, b, new Point(0, 0), new Point(1, 1));
            g.Freeze();
            return g;
        }

        public static LinearGradientBrush MakeGradientHorizontal(Color a, Color b)
        {
            var g = new LinearGradientBrush(a, b, new Point(0, 0.5), new Point(1, 0.5));
            g.Freeze();
            return g;
        }

        public static Color Lerp(Color a, Color b, double t)
        {
            if (t <= 0) return a;
            if (t >= 1) return b;
            return Color.FromArgb(
                (byte)(a.A + (b.A - a.A) * t),
                (byte)(a.R + (b.R - a.R) * t),
                (byte)(a.G + (b.G - a.G) * t),
                (byte)(a.B + (b.B - a.B) * t));
        }
    }

    // ------------------------------------------------------------------------
    //  路径
    // ------------------------------------------------------------------------
    internal static class Paths
    {
        public static readonly string ExePath;
        public static readonly string AppDir;
        public static readonly string DataRoot;
        public static readonly string ConfigPath;
        public static readonly string StateDir;
        public static readonly string StatusPath;
        public static readonly string EngineLogPath;
        public static readonly string UiLogPath;
        public static readonly string InstallRoot;
        public static readonly string PausedPath;
        public static readonly string PairClientPath;
        public static readonly string LastToastPath;
        public static readonly string GotoPagePath;

        static Paths()
        {
            try
            {
                ExePath = Process.GetCurrentProcess().MainModule.FileName;
            }
            catch
            {
                ExePath = "";
            }
            if (string.IsNullOrEmpty(ExePath))
            {
                try
                {
                    ExePath = Assembly.GetEntryAssembly().Location;
                }
                catch
                {
                    ExePath = "";
                }
            }
            if (string.IsNullOrEmpty(ExePath))
            {
                AppDir = Environment.CurrentDirectory;
            }
            else
            {
                AppDir = Path.GetDirectoryName(ExePath);
            }

            var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            if (string.IsNullOrEmpty(programData))
            {
                programData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            }
            DataRoot = Path.Combine(programData, "Gwen");
            ConfigPath = Path.Combine(DataRoot, "config.json");
            StateDir = Path.Combine(DataRoot, "state");
            StatusPath = Path.Combine(StateDir, "status.json");
            EngineLogPath = Path.Combine(StateDir, "engine.log");
            UiLogPath = Path.Combine(StateDir, "ui.log");
            PausedPath = Path.Combine(StateDir, "engine-paused");
            PairClientPath = Path.Combine(StateDir, "pair-client.json");
            LastToastPath = Path.Combine(StateDir, "last-toast.json");
            GotoPagePath = Path.Combine(StateDir, "goto-page.txt");
            InstallRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Gwen");
        }

        /// <summary>安装路径优先，其次向上寻找开发期 src\engine。找不到返回 null。</summary>
        public static string FindEngineScript()
        {
            try
            {
                string installed = Path.Combine(InstallRoot, "engine", "Gwen.Engine.ps1");
                if (File.Exists(installed)) return installed;

                var dir = new DirectoryInfo(AppDir);
                for (int i = 0; i < 6 && dir != null; i++)
                {
                    string dev = Path.Combine(dir.FullName, "src", "engine", "Gwen.Engine.ps1");
                    if (File.Exists(dev)) return dev;
                    string dev2 = Path.Combine(dir.FullName, "engine", "Gwen.Engine.ps1");
                    if (File.Exists(dev2)) return dev2;
                    dir = dir.Parent;
                }
            }
            catch
            {
            }
            return null;
        }

        public static bool EngineInstalled
        {
            get { return FindEngineScript() != null; }
        }

        /// <summary>依次在安装目录、exe 附近、开发期 assets 目录中寻找资源文件。</summary>
        public static string FindAsset(string fileName)
        {
            try
            {
                var candidates = new List<string>();
                // 优先使用程序目录附近的资源（开发版 build\\out 会向上找到 Gwen\\assets），
                // 这样替换 assets 里的图标后重新编译即可生效；安装版 AppDir 就是安装目录。
                candidates.Add(Path.Combine(AppDir, "assets", fileName));
                try
                {
                    var dir = new DirectoryInfo(AppDir);
                    for (int i = 0; i < 6 && dir != null; i++)
                    {
                        candidates.Add(Path.Combine(dir.FullName, "assets", fileName));
                        dir = dir.Parent;
                    }
                }
                catch
                {
                }
                candidates.Add(Path.Combine(InstallRoot, "assets", fileName));
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (!string.IsNullOrEmpty(candidates[i]) && File.Exists(candidates[i])) return candidates[i];
                }
            }
            catch
            {
            }
            return null;
        }
    }

    // ------------------------------------------------------------------------
    //  日志
    // ------------------------------------------------------------------------
    internal static class Log
    {
        private static readonly object Gate = new object();

        public static void Info(string message)
        {
            Write("INFO", message, null);
        }

        public static void Warn(string message)
        {
            Write("WARN", message, null);
        }

        public static void Error(string message, Exception ex)
        {
            Write("ERROR", message, ex);
        }

        private static void Write(string level, string message, Exception ex)
        {
            try
            {
                var sb = new StringBuilder();
                sb.Append('[').Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)).Append("] [").Append(level).Append("] ");
                sb.Append(message == null ? "" : message);
                if (ex != null)
                {
                    sb.Append(" | ").Append(ex.GetType().Name).Append(": ").Append(ex.Message);
                    if (ex.StackTrace != null)
                    {
                        sb.Append(" | ").Append(ex.StackTrace.Replace(Environment.NewLine, " "));
                    }
                }
                sb.Append(Environment.NewLine);
                lock (Gate)
                {
                    Directory.CreateDirectory(Paths.StateDir);
                    File.AppendAllText(Paths.UiLogPath, sb.ToString(), new UTF8Encoding(false));
                }
            }
            catch (Exception writeException)
            {
                // 数据目录不可写时，至少把原因留到临时目录，避免完全静默。
                try
                {
                    File.AppendAllText(Path.Combine(Path.GetTempPath(), "gwen-ui-fallback.log"),
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " [" + level + "] " + message +
                        " | write failed: " + writeException.GetType().Name + ": " + writeException.Message + Environment.NewLine,
                        new UTF8Encoding(false));
                }
                catch
                {
                }
            }
        }
    }

    // ------------------------------------------------------------------------
    //  极简 JSON（只服务本工程的契约结构，读写都可控）
    // ------------------------------------------------------------------------
    internal enum JKind
    {
        Null,
        Bool,
        Number,
        String,
        Array,
        Object
    }

    internal sealed class JValue
    {
        public JKind Kind;
        public bool BoolValue;
        public double NumberValue;
        public string StrValue;
        public List<JValue> Items;
        public List<KeyValuePair<string, JValue>> Props;

        public static JValue NewNull()
        {
            return new JValue { Kind = JKind.Null };
        }

        public static JValue NewObject()
        {
            return new JValue { Kind = JKind.Object, Props = new List<KeyValuePair<string, JValue>>() };
        }

        public static JValue NewArray()
        {
            return new JValue { Kind = JKind.Array, Items = new List<JValue>() };
        }

        public static JValue FromString(string s)
        {
            return new JValue { Kind = JKind.String, StrValue = s == null ? "" : s };
        }

        public static JValue FromNumber(double d)
        {
            return new JValue { Kind = JKind.Number, NumberValue = d };
        }

        public static JValue FromInt(int i)
        {
            return new JValue { Kind = JKind.Number, NumberValue = i };
        }

        public static JValue FromBool(bool b)
        {
            return new JValue { Kind = JKind.Bool, BoolValue = b };
        }

        public JValue Add(string key, JValue value)
        {
            if (Kind != JKind.Object)
            {
                Kind = JKind.Object;
                Props = new List<KeyValuePair<string, JValue>>();
            }
            Props.Add(new KeyValuePair<string, JValue>(key, value));
            return this;
        }

        public JValue Add(JValue value)
        {
            if (Kind != JKind.Array)
            {
                Kind = JKind.Array;
                Items = new List<JValue>();
            }
            Items.Add(value);
            return this;
        }

        public static readonly JValue Null = new JValue { Kind = JKind.Null };

        /// <summary>缺失字段返回共享的 Null 值，链式取值永远不会 NullReference。</summary>
        public JValue Get(string key)
        {
            if (Kind != JKind.Object || Props == null || key == null) return Null;
            for (int i = 0; i < Props.Count; i++)
            {
                if (string.Equals(Props[i].Key, key, StringComparison.Ordinal)) return Props[i].Value;
            }
            return Null;
        }

        public JValue GetPath(params string[] keys)
        {
            JValue cur = this;
            for (int i = 0; i < keys.Length; i++)
            {
                if (cur == null) return null;
                cur = cur.Get(keys[i]);
            }
            return cur;
        }

        public string AsString(string def)
        {
            if (Kind == JKind.String) return StrValue;
            if (Kind == JKind.Number) return NumberValue.ToString(CultureInfo.InvariantCulture);
            if (Kind == JKind.Bool) return BoolValue ? "true" : "false";
            return def;
        }

        public int AsInt(int def)
        {
            if (Kind == JKind.Number)
            {
                try
                {
                    return (int)Math.Round(NumberValue);
                }
                catch
                {
                    return def;
                }
            }
            if (Kind == JKind.String)
            {
                int parsed;
                if (int.TryParse(StrValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed)) return parsed;
            }
            if (Kind == JKind.Bool) return BoolValue ? 1 : 0;
            return def;
        }

        public double AsDouble(double def)
        {
            if (Kind == JKind.Number) return NumberValue;
            if (Kind == JKind.String)
            {
                double parsed;
                if (double.TryParse(StrValue, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed)) return parsed;
            }
            return def;
        }

        public bool AsBool(bool def)
        {
            if (Kind == JKind.Bool) return BoolValue;
            if (Kind == JKind.String) return string.Equals(StrValue, "true", StringComparison.OrdinalIgnoreCase);
            if (Kind == JKind.Number) return Math.Abs(NumberValue) > 0.0001;
            return def;
        }

        public List<JValue> AsList()
        {
            if (Kind == JKind.Array && Items != null) return Items;
            return new List<JValue>();
        }

        public double NumberOrZero()
        {
            return Kind == JKind.Number ? NumberValue : 0;
        }
    }

    internal static class Json
    {
        public static bool TryParse(string text, out JValue value)
        {
            value = null;
            if (text == null) return false;
            text = text.TrimStart('\uFEFF').Trim();
            if (text.Length == 0) return false;

            int start = -1;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '{' || c == '[')
                {
                    start = i;
                    break;
                }
            }
            if (start < 0) return false;

            for (int attempt = 0; attempt < 24; attempt++)
            {
                int candidate = -1;
                for (int i = start; i < text.Length; i++)
                {
                    char c = text[i];
                    if (c == '{' || c == '[')
                    {
                        candidate = i;
                        break;
                    }
                }
                if (candidate < 0) return false;
                try
                {
                    var parser = new JsonParser(text, candidate);
                    value = parser.ParseValue();
                    return value != null;
                }
                catch
                {
                    start = candidate + 1;
                    if (start >= text.Length) return false;
                }
            }
            return false;
        }

        public static string Serialize(JValue value)
        {
            var sb = new StringBuilder();
            WriteValue(sb, value, 0);
            return sb.ToString();
        }

        private static void WriteValue(StringBuilder sb, JValue v, int depth)
        {
            if (v == null)
            {
                sb.Append("null");
                return;
            }
            switch (v.Kind)
            {
                case JKind.Null:
                    sb.Append("null");
                    break;
                case JKind.Bool:
                    sb.Append(v.BoolValue ? "true" : "false");
                    break;
                case JKind.Number:
                    WriteNumber(sb, v.NumberValue);
                    break;
                case JKind.String:
                    WriteString(sb, v.StrValue);
                    break;
                case JKind.Array:
                    WriteArray(sb, v, depth);
                    break;
                case JKind.Object:
                    WriteObject(sb, v, depth);
                    break;
            }
        }

        private static void WriteNumber(StringBuilder sb, double d)
        {
            if (double.IsNaN(d) || double.IsInfinity(d))
            {
                sb.Append('0');
                return;
            }
            if (Math.Abs(d - Math.Round(d)) < 0.0000001)
            {
                sb.Append(((long)Math.Round(d)).ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                sb.Append(d.ToString("R", CultureInfo.InvariantCulture));
            }
        }

        private static void WriteArray(StringBuilder sb, JValue v, int depth)
        {
            if (v.Items == null || v.Items.Count == 0)
            {
                sb.Append("[]");
                return;
            }
            sb.Append('[');
            for (int i = 0; i < v.Items.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('\n').Append(Indent(depth + 1));
                WriteValue(sb, v.Items[i], depth + 1);
            }
            sb.Append('\n').Append(Indent(depth)).Append(']');
        }

        private static void WriteObject(StringBuilder sb, JValue v, int depth)
        {
            if (v.Props == null || v.Props.Count == 0)
            {
                sb.Append("{}");
                return;
            }
            sb.Append('{');
            for (int i = 0; i < v.Props.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('\n').Append(Indent(depth + 1));
                WriteString(sb, v.Props[i].Key);
                sb.Append(": ");
                WriteValue(sb, v.Props[i].Value, depth + 1);
            }
            sb.Append('\n').Append(Indent(depth)).Append('}');
        }

        private static string Indent(int depth)
        {
            return new string(' ', depth * 2);
        }

        private static void WriteString(StringBuilder sb, string s)
        {
            sb.Append('"');
            if (s != null)
            {
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
                    switch (c)
                    {
                        case '"': sb.Append("\\\""); break;
                        case '\\': sb.Append("\\\\"); break;
                        case '\b': sb.Append("\\b"); break;
                        case '\f': sb.Append("\\f"); break;
                        case '\n': sb.Append("\\n"); break;
                        case '\r': sb.Append("\\r"); break;
                        case '\t': sb.Append("\\t"); break;
                        default:
                            if (c < ' ')
                            {
                                sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                            }
                            else
                            {
                                sb.Append(c);
                            }
                            break;
                    }
                }
            }
            sb.Append('"');
        }

        private sealed class JsonParser
        {
            private readonly string _text;
            private int _index;

            public JsonParser(string text, int index)
            {
                _text = text;
                _index = index;
            }

            public JValue ParseValue()
            {
                SkipWhitespace();
                if (_index >= _text.Length) throw new FormatException("eof");
                char c = _text[_index];
                if (c == '{') return ParseObject();
                if (c == '[') return ParseArray();
                if (c == '"') return JValue.FromString(ParseString());
                if (c == 't' || c == 'f') return ParseBool();
                if (c == 'n') return ParseNull();
                if (c == '-' || (c >= '0' && c <= '9')) return ParseNumber();
                throw new FormatException("unexpected char");
            }

            private JValue ParseObject()
            {
                var obj = JValue.NewObject();
                _index++;
                SkipWhitespace();
                if (Peek() == '}')
                {
                    _index++;
                    return obj;
                }
                while (true)
                {
                    SkipWhitespace();
                    string key = ParseString();
                    SkipWhitespace();
                    if (Peek() != ':') throw new FormatException("expected :");
                    _index++;
                    JValue value = ParseValue();
                    obj.Add(key, value);
                    SkipWhitespace();
                    char c = Peek();
                    if (c == ',')
                    {
                        _index++;
                        continue;
                    }
                    if (c == '}')
                    {
                        _index++;
                        return obj;
                    }
                    throw new FormatException("expected , or }");
                }
            }

            private JValue ParseArray()
            {
                var arr = JValue.NewArray();
                _index++;
                SkipWhitespace();
                if (Peek() == ']')
                {
                    _index++;
                    return arr;
                }
                while (true)
                {
                    JValue value = ParseValue();
                    arr.Add(value);
                    SkipWhitespace();
                    char c = Peek();
                    if (c == ',')
                    {
                        _index++;
                        continue;
                    }
                    if (c == ']')
                    {
                        _index++;
                        return arr;
                    }
                    throw new FormatException("expected , or ]");
                }
            }

            private JValue ParseBool()
            {
                if (Matches("true"))
                {
                    _index += 4;
                    return JValue.FromBool(true);
                }
                if (Matches("false"))
                {
                    _index += 5;
                    return JValue.FromBool(false);
                }
                throw new FormatException("bad bool");
            }

            private JValue ParseNull()
            {
                if (Matches("null"))
                {
                    _index += 4;
                    return JValue.NewNull();
                }
                throw new FormatException("bad null");
            }

            private bool Matches(string token)
            {
                if (_index + token.Length > _text.Length) return false;
                return string.CompareOrdinal(_text, _index, token, 0, token.Length) == 0;
            }

            private JValue ParseNumber()
            {
                int start = _index;
                if (Peek() == '-') _index++;
                while (_index < _text.Length)
                {
                    char c = _text[_index];
                    if ((c >= '0' && c <= '9') || c == '.' || c == 'e' || c == 'E' || c == '+' || c == '-')
                    {
                        _index++;
                    }
                    else
                    {
                        break;
                    }
                }
                string raw = _text.Substring(start, _index - start);
                double d;
                if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                {
                    throw new FormatException("bad number");
                }
                return JValue.FromNumber(d);
            }

            private string ParseString()
            {
                if (Peek() != '"') throw new FormatException("expected string");
                _index++;
                var sb = new StringBuilder();
                while (_index < _text.Length)
                {
                    char c = _text[_index];
                    _index++;
                    if (c == '"') return sb.ToString();
                    if (c == '\\')
                    {
                        if (_index >= _text.Length) throw new FormatException("bad escape");
                        char e = _text[_index];
                        _index++;
                        switch (e)
                        {
                            case '"': sb.Append('"'); break;
                            case '\\': sb.Append('\\'); break;
                            case '/': sb.Append('/'); break;
                            case 'b': sb.Append('\b'); break;
                            case 'f': sb.Append('\f'); break;
                            case 'n': sb.Append('\n'); break;
                            case 'r': sb.Append('\r'); break;
                            case 't': sb.Append('\t'); break;
                            case 'u':
                                if (_index + 4 > _text.Length) throw new FormatException("bad unicode");
                                int code;
                                if (!int.TryParse(_text.Substring(_index, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code))
                                {
                                    throw new FormatException("bad unicode");
                                }
                                sb.Append((char)code);
                                _index += 4;
                                break;
                            default:
                                throw new FormatException("bad escape");
                        }
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
                throw new FormatException("unterminated string");
            }

            private char Peek()
            {
                if (_index >= _text.Length) throw new FormatException("eof");
                return _text[_index];
            }

            private void SkipWhitespace()
            {
                while (_index < _text.Length)
                {
                    char c = _text[_index];
                    if (c == ' ' || c == '\t' || c == '\r' || c == '\n' || c == '\uFEFF')
                    {
                        _index++;
                    }
                    else
                    {
                        return;
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------------------
    //  UI 小工具（文本 / 布局 / 卡片）
    // ------------------------------------------------------------------------
    internal static class Ui
    {
        public static readonly FontFamily FontFamily = new FontFamily("Segoe UI Variable Display, Microsoft YaHei UI");
        public static readonly FontFamily IconFont = new FontFamily("Segoe MDL2 Assets");

        public static TextBlock T(string text, double size, Brush foreground, FontWeight weight)
        {
            var tb = new TextBlock();
            tb.Text = text == null ? "" : text;
            tb.FontSize = size;
            tb.Foreground = foreground;
            tb.FontWeight = weight;
            tb.FontFamily = FontFamily;
            tb.TextTrimming = TextTrimming.CharacterEllipsis;
            tb.VerticalAlignment = VerticalAlignment.Center;
            TextOptions.SetTextFormattingMode(tb, TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(tb, TextRenderingMode.ClearType);
            return tb;
        }

        public static TextBlock T(string text, double size, Brush foreground)
        {
            return T(text, size, foreground, FontWeights.Normal);
        }

        public static TextBlock Title(string text)
        {
            return T(text, 20, Palette.TextBrush, FontWeights.SemiBold);
        }

        public static TextBlock CardTitle(string text)
        {
            return T(text, 13, Palette.TextBrush, FontWeights.SemiBold);
        }

        public static TextBlock Body(string text)
        {
            return T(text, 12, Palette.TextBrush, FontWeights.Normal);
        }

        public static TextBlock Sub(string text)
        {
            return T(text, 12, Palette.SubBrush, FontWeights.Normal);
        }

        public static TextBlock Weak(string text)
        {
            return T(text, 11, Palette.WeakBrush, FontWeights.Normal);
        }

        public static TextBlock Wrap(TextBlock block)
        {
            block.TextWrapping = TextWrapping.Wrap;
            block.TextTrimming = TextTrimming.None;
            return block;
        }

        public static StackPanel V(double gap, params UIElement[] items)
        {
            var panel = new StackPanel();
            panel.Orientation = System.Windows.Controls.Orientation.Vertical;
            if (items != null)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    if (items[i] == null) continue;
                    if (gap > 0 && i < items.Length - 1)
                    {
                        var fe = items[i] as FrameworkElement;
                        if (fe != null) fe.Margin = AddMargin(fe.Margin, 0, 0, 0, gap);
                    }
                    panel.Children.Add(items[i]);
                }
            }
            return panel;
        }

        public static StackPanel H(double gap, params UIElement[] items)
        {
            var panel = new StackPanel();
            panel.Orientation = System.Windows.Controls.Orientation.Horizontal;
            panel.VerticalAlignment = VerticalAlignment.Center;
            if (items != null)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    if (items[i] == null) continue;
                    if (gap > 0 && i < items.Length - 1)
                    {
                        var fe = items[i] as FrameworkElement;
                        if (fe != null) fe.Margin = AddMargin(fe.Margin, 0, 0, gap, 0);
                    }
                    panel.Children.Add(items[i]);
                }
            }
            return panel;
        }

        public static Thickness AddMargin(Thickness current, double left, double top, double right, double bottom)
        {
            return new Thickness(current.Left + left, current.Top + top, current.Right + right, current.Bottom + bottom);
        }

        public static T SetMargin<T>(T element, double left, double top, double right, double bottom) where T : FrameworkElement
        {
            element.Margin = new Thickness(left, top, right, bottom);
            return element;
        }

        public static Border Divider()
        {
            return new Border { Height = 1, Background = Palette.DividerBrush, SnapsToDevicePixels = true };
        }

        public static Border Card(UIElement body)
        {
            return new Border
            {
                Background = Palette.CardBrush,
                BorderBrush = Palette.CardBorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(18),
                SnapsToDevicePixels = true,
                Child = body
            };
        }

        public static Border Card(string title, string desc, UIElement body)
        {
            var panel = new StackPanel();
            if (!string.IsNullOrEmpty(title)) panel.Children.Add(CardTitle(title));
            if (!string.IsNullOrEmpty(desc))
            {
                var d = Wrap(Sub(desc));
                d.Margin = new Thickness(0, 4, 0, 0);
                panel.Children.Add(d);
            }
            if (body != null)
            {
                var marginBody = body as FrameworkElement;
                if (marginBody != null) marginBody.Margin = new Thickness(0, 16, 0, 0);
                panel.Children.Add(body);
            }
            return Card(panel);
        }

        public static Grid PageHeader(string title, string subtitle, UIElement action)
        {
            var grid = new Grid { Height = 56 };
            var left = new StackPanel();
            left.VerticalAlignment = VerticalAlignment.Center;
            left.Children.Add(Title(title));
            if (!string.IsNullOrEmpty(subtitle))
            {
                var st = T(subtitle, 11.5, Palette.SubBrush, FontWeights.Normal);
                st.Margin = new Thickness(0, 2, 0, 0);
                left.Children.Add(st);
            }
            grid.Children.Add(left);
            if (action != null)
            {
                var actionElement = action as FrameworkElement;
                if (actionElement != null)
                {
                    actionElement.HorizontalAlignment = HorizontalAlignment.Right;
                    actionElement.VerticalAlignment = VerticalAlignment.Center;
                }
                grid.Children.Add(action);
            }
            return grid;
        }

        public static ScrollHost Scroll(UIElement content)
        {
            return new ScrollHost(content);
        }

        public static void SetIcon(TextBlock block, string glyph)
        {
            block.FontFamily = IconFont;
            block.Text = glyph;
            TextOptions.SetTextFormattingMode(block, TextFormattingMode.Display);
        }

        public static TextBlock Glyph(string glyph, double size, Brush foreground)
        {
            var tb = new TextBlock();
            tb.FontFamily = IconFont;
            tb.FontSize = size;
            tb.Foreground = foreground;
            tb.Text = glyph;
            tb.VerticalAlignment = VerticalAlignment.Center;
            tb.HorizontalAlignment = HorizontalAlignment.Center;
            return tb;
        }

        /// <summary>把按钮切到“处理中…”状态，原内容暂存在 CommandParameter 中。</summary>
        public static void Busy(Button button, string busyText)
        {
            if (button == null) return;
            if (button.CommandParameter == null) button.CommandParameter = button.Content;
            button.Content = busyText;
            button.IsEnabled = false;
        }

        public static void Unbusy(Button button)
        {
            if (button == null) return;
            if (button.CommandParameter != null)
            {
                button.Content = button.CommandParameter;
                button.CommandParameter = null;
            }
            button.IsEnabled = true;
        }

        /// <summary>一行设置项：左侧标题 + 说明，右侧控件。</summary>
        public static Grid SettingRow(string title, string desc, UIElement control)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var texts = new StackPanel();
            texts.VerticalAlignment = VerticalAlignment.Center;
            texts.Children.Add(T(title, 12.5, Palette.TextBrush, FontWeights.Medium));
            if (!string.IsNullOrEmpty(desc))
            {
                var d = Wrap(T(desc, 11.5, Palette.WeakBrush, FontWeights.Normal));
                d.Margin = new Thickness(0, 3, 16, 0);
                texts.Children.Add(d);
            }
            grid.Children.Add(texts);

            var controlElement = control as FrameworkElement;
            if (controlElement != null)
            {
                controlElement.VerticalAlignment = VerticalAlignment.Center;
                controlElement.HorizontalAlignment = HorizontalAlignment.Right;
            }
            Grid.SetColumn(control, 1);
            grid.Children.Add(control);
            return grid;
        }

        public static Grid Row(UIElement left, UIElement right)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var leftElement = left as FrameworkElement;
            if (leftElement != null) leftElement.VerticalAlignment = VerticalAlignment.Center;
            grid.Children.Add(left);
            var rightElement = right as FrameworkElement;
            if (rightElement != null) rightElement.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(right, 1);
            grid.Children.Add(right);
            return grid;
        }

        public static Border Badge(string text, Color color)
        {
            var b = new Border();
            b.CornerRadius = new CornerRadius(999);
            b.Background = Palette.MakeBrush(Color.FromArgb(0x1F, color.R, color.G, color.B));
            b.BorderBrush = Palette.MakeBrush(Color.FromArgb(0x44, color.R, color.G, color.B));
            b.BorderThickness = new Thickness(1);
            b.Padding = new Thickness(8, 2, 8, 2);
            b.VerticalAlignment = VerticalAlignment.Center;
            b.Child = T(text, 10.5, Palette.MakeBrush(color), FontWeights.Medium);
            return b;
        }

        public static void OpenFolder(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return;
                if (!Directory.Exists(path) && File.Exists(path)) path = Path.GetDirectoryName(path);
                if (string.IsNullOrEmpty(path)) return;
                Directory.CreateDirectory(path);
                Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = "\"" + path + "\"", UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Log.Error("打开目录失败: " + path, ex);
            }
        }

        public static void OpenUrl(string url)
        {
            try
            {
                if (string.IsNullOrEmpty(url)) return;
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Log.Error("打开链接失败: " + url, ex);
            }
        }

        public static DropShadowEffect Shadow(double blur, double depth, double opacity, Color color)
        {
            var effect = new DropShadowEffect();
            effect.BlurRadius = blur;
            effect.ShadowDepth = depth;
            effect.Opacity = opacity;
            effect.Color = color;
            effect.Direction = 270;
            effect.RenderingBias = RenderingBias.Performance;
            return effect;
        }
    }

    // ------------------------------------------------------------------------
    //  图标字形（Segoe MDL2 Assets）
    // ------------------------------------------------------------------------
    internal static class Glyph
    {
        public const string Minimize = "\uE921";
        public const string Close = "\uE8BB";
        public const string ChevronDown = "\uE70D";
        public const string Refresh = "\uE72C";
        public const string Folder = "\uE8B7";
        public const string Play = "\uE768";
        public const string Stop = "\uE71A";
        public const string Settings = "\uE713";
        public const string Home = "\uE80F";
        public const string Display = "\uE7F4";
        public const string Add = "\uE710";
        public const string Copy = "\uE8C8";
        public const string Delete = "\uE74D";
        public const string Warning = "\uE7BA";
        public const string Check = "\uE73E";
        public const string Link = "\uE71B";
        public const string OpenFile = "\uE8E5";
        public const string Download = "\uE896";
        public const string Brush = "\uE790";
        public const string Globe = "\uE774";
        public const string Help = "\uE897";
        public const string External = "\uE8A7";
    }

    // ------------------------------------------------------------------------
    //  主题与控件样式
    // ------------------------------------------------------------------------
    internal static class Theme
    {
        private static Style _primaryButton;
        private static Style _secondaryButton;
        private static Style _dangerButton;
        private static Style _ghostButton;
        private static Style _linkButton;
        private static Style _iconButton;
        private static Style _closeButton;
        private static Style _textBox;
        private static Style _toolTip;

        public static Style PrimaryButtonStyle
        {
            get
            {
                if (_primaryButton == null) _primaryButton = BuildButtonStyle("primary");
                return _primaryButton;
            }
        }

        public static Style SecondaryButtonStyle
        {
            get
            {
                if (_secondaryButton == null) _secondaryButton = BuildButtonStyle("secondary");
                return _secondaryButton;
            }
        }

        public static Style DangerButtonStyle
        {
            get
            {
                if (_dangerButton == null) _dangerButton = BuildButtonStyle("danger");
                return _dangerButton;
            }
        }

        public static Style GhostButtonStyle
        {
            get
            {
                if (_ghostButton == null) _ghostButton = BuildButtonStyle("ghost");
                return _ghostButton;
            }
        }

        public static Style LinkButtonStyle
        {
            get
            {
                if (_linkButton == null) _linkButton = BuildButtonStyle("link");
                return _linkButton;
            }
        }

        public static Style IconButtonStyle
        {
            get
            {
                if (_iconButton == null) _iconButton = BuildButtonStyle("icon");
                return _iconButton;
            }
        }

        public static Style CloseButtonStyle
        {
            get
            {
                if (_closeButton == null) _closeButton = BuildButtonStyle("close");
                return _closeButton;
            }
        }

        public static Style TextBoxStyle
        {
            get
            {
                if (_textBox == null) _textBox = BuildTextBoxStyle();
                return _textBox;
            }
        }

        public static Style ToolTipStyle
        {
            get
            {
                if (_toolTip == null) _toolTip = BuildToolTipStyle();
                return _toolTip;
            }
        }

        public static void Register(Window window)
        {
            if (window == null) return;
            window.Resources[typeof(TextBox)] = TextBoxStyle;
            window.Resources[typeof(ToolTip)] = ToolTipStyle;
        }

        public static Button MakeButton(string text, Style style)
        {
            var button = new Button();
            button.Content = text;
            button.Style = style;
            return button;
        }

        public static Button PrimaryButton(string text)
        {
            return MakeButton(text, PrimaryButtonStyle);
        }

        public static Button SecondaryButton(string text)
        {
            return MakeButton(text, SecondaryButtonStyle);
        }

        public static Button DangerButton(string text)
        {
            return MakeButton(text, DangerButtonStyle);
        }

        public static Button GhostButton(string text)
        {
            return MakeButton(text, GhostButtonStyle);
        }

        public static Button LinkButton(string text)
        {
            return MakeButton(text, LinkButtonStyle);
        }

        public static Button IconButton(string glyph, string tooltip)
        {
            var button = MakeButton("", IconButtonStyle);
            button.Content = Ui.Glyph(glyph, 11, Palette.SubBrush);
            button.ToolTip = tooltip;
            return button;
        }

        public static Button SmallButton(string text)
        {
            var button = MakeButton(text, SecondaryButtonStyle);
            button.Height = 30;
            button.FontSize = 11.5;
            button.Padding = new Thickness(12, 0, 12, 0);
            return button;
        }

        public static Button SmallPrimaryButton(string text)
        {
            var button = MakeButton(text, PrimaryButtonStyle);
            button.Height = 30;
            button.FontSize = 11.5;
            button.Padding = new Thickness(12, 0, 12, 0);
            return button;
        }

        public static TextBox TextField(string placeholder)
        {
            var box = new TextBox();
            box.Style = TextBoxStyle;
            if (!string.IsNullOrEmpty(placeholder)) box.Tag = placeholder;
            box.FontSize = 12.5;
            return box;
        }

        public static TextBox NumberField(int value, double width)
        {
            var box = TextField("");
            box.Width = width;
            box.Text = value.ToString(CultureInfo.InvariantCulture);
            box.HorizontalContentAlignment = HorizontalAlignment.Left;
            AttachNumberFilter(box);
            return box;
        }

        public static void AttachNumberFilter(TextBox box)
        {
            box.PreviewTextInput += delegate(object sender, TextCompositionEventArgs e)
            {
                for (int i = 0; i < e.Text.Length; i++)
                {
                    if (!char.IsDigit(e.Text[i]))
                    {
                        e.Handled = true;
                        return;
                    }
                }
            };
            DataObject.AddPastingHandler(box, delegate(object sender, DataObjectPastingEventArgs e)
            {
                if (!e.SourceDataObject.GetDataPresent(DataFormats.UnicodeText, true))
                {
                    e.CancelCommand();
                    return;
                }
                var text = e.SourceDataObject.GetData(DataFormats.UnicodeText) as string;
                if (text == null) return;
                for (int i = 0; i < text.Length; i++)
                {
                    if (!char.IsDigit(text[i]) && text[i] != ' ')
                    {
                        e.CancelCommand();
                        return;
                    }
                }
            });
            box.PreviewKeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Space || e.Key == Key.OemMinus || e.Key == Key.Subtract)
                {
                    e.Handled = true;
                }
            };
        }

        // ---------------------------- 按钮模板 ----------------------------

        private static Style BuildButtonStyle(string kind)
        {
            var style = new Style(typeof(Button));
            double radius = 10;
            if (kind == "link") radius = 6;
            if (kind == "icon") radius = 8;
            if (kind == "close") radius = 0;

            style.Setters.Add(new Setter(Button.TemplateProperty, BuildButtonTemplate(radius)));
            style.Setters.Add(new Setter(FrameworkElement.SnapsToDevicePixelsProperty, true));
            style.Setters.Add(new Setter(Control.FontFamilyProperty, Ui.FontFamily));
            style.Setters.Add(new Setter(Control.FontSizeProperty, 12.5));
            style.Setters.Add(new Setter(Control.FontWeightProperty, FontWeights.SemiBold));
            style.Setters.Add(new Setter(Control.CursorProperty, Cursors.Hand));
            style.Setters.Add(new Setter(Button.FocusVisualStyleProperty, null));
            style.Setters.Add(new Setter(Button.BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(Button.HorizontalContentAlignmentProperty, HorizontalAlignment.Center));
            style.Setters.Add(new Setter(Button.VerticalContentAlignmentProperty, VerticalAlignment.Center));
            style.Setters.Add(new Setter(UIElement.SnapsToDevicePixelsProperty, true));

            switch (kind)
            {
                case "primary":
                    style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.AccentGradient));
                    style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.WhiteBrush));
                    style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(18, 0, 18, 0)));
                    style.Setters.Add(new Setter(FrameworkElement.HeightProperty, 36.0));
                    break;
                case "secondary":
                    style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.SecondaryBgBrush));
                    style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.TextBrush));
                    style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.SecondaryBorderBrush));
                    style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(16, 0, 16, 0)));
                    style.Setters.Add(new Setter(FrameworkElement.HeightProperty, 36.0));
                    break;
                case "danger":
                    style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.DangerBrush));
                    style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.DangerBrush));
                    style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(16, 0, 16, 0)));
                    style.Setters.Add(new Setter(FrameworkElement.HeightProperty, 36.0));
                    break;
                case "ghost":
                    style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.SubBrush));
                    style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(12, 0, 12, 0)));
                    style.Setters.Add(new Setter(FrameworkElement.HeightProperty, 32.0));
                    style.Setters.Add(new Setter(Control.FontWeightProperty, FontWeights.Normal));
                    break;
                case "link":
                    style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.AccentBrush));
                    style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(2, 2, 2, 2)));
                    style.Setters.Add(new Setter(FrameworkElement.HeightProperty, 22.0));
                    style.Setters.Add(new Setter(Control.FontSizeProperty, 11.5));
                    style.Setters.Add(new Setter(Control.FontWeightProperty, FontWeights.Normal));
                    break;
                case "icon":
                    style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.SubBrush));
                    style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(FrameworkElement.WidthProperty, 32.0));
                    style.Setters.Add(new Setter(FrameworkElement.HeightProperty, 28.0));
                    break;
                case "close":
                    style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.SubBrush));
                    style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.TransparentBrush));
                    style.Setters.Add(new Setter(FrameworkElement.WidthProperty, 44.0));
                    style.Setters.Add(new Setter(FrameworkElement.HeightProperty, 32.0));
                    break;
            }

            switch (kind)
            {
                case "primary":
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.BackgroundProperty, Palette.AccentGradientHover);
                    AddTrigger(style, Button.IsPressedProperty, true, Control.BackgroundProperty, Palette.AccentGradientPressed);
                    break;
                case "secondary":
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.BackgroundProperty, Palette.MakeBrush(0x22, 0x2B, 0x3B));
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.BorderBrushProperty, Palette.MakeBrush(0x39, 0x44, 0x5A));
                    AddTrigger(style, Button.IsPressedProperty, true, Control.BackgroundProperty, Palette.MakeBrush(0x16, 0x1C, 0x27));
                    break;
                case "danger":
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.BackgroundProperty, Palette.DangerBrush);
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.ForegroundProperty, Palette.WhiteBrush);
                    AddTrigger(style, Button.IsPressedProperty, true, Control.BackgroundProperty, Palette.MakeBrush(0xC6, 0x3A, 0x3F));
                    AddTrigger(style, Button.IsPressedProperty, true, Control.ForegroundProperty, Palette.WhiteBrush);
                    break;
                case "ghost":
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.BackgroundProperty, Palette.NavSelectedBrush);
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.ForegroundProperty, Palette.TextBrush);
                    AddTrigger(style, Button.IsPressedProperty, true, Control.BackgroundProperty, Palette.MakeBrush(0x14, 0x19, 0x26));
                    break;
                case "link":
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.ForegroundProperty, Palette.MakeBrush(0x7F, 0xB2, 0xF2));
                    break;
                case "icon":
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.BackgroundProperty, Palette.NavSelectedBrush);
                    AddTrigger(style, Button.IsPressedProperty, true, Control.BackgroundProperty, Palette.MakeBrush(0x25, 0x2D, 0x3E));
                    break;
                case "close":
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.BackgroundProperty, Palette.DangerBrush);
                    AddTrigger(style, Button.IsMouseOverProperty, true, Control.ForegroundProperty, Palette.WhiteBrush);
                    AddTrigger(style, Button.IsPressedProperty, true, Control.BackgroundProperty, Palette.MakeBrush(0xC6, 0x3A, 0x3F));
                    AddTrigger(style, Button.IsPressedProperty, true, Control.ForegroundProperty, Palette.WhiteBrush);
                    break;
            }

            var disabled = new Trigger();
            disabled.Property = UIElement.IsEnabledProperty;
            disabled.Value = false;
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.45));
            style.Triggers.Add(disabled);
            return style;
        }

        private static void AddTrigger(Style style, DependencyProperty property, object value, DependencyProperty targetProperty, object targetValue)
        {
            var trigger = new Trigger();
            trigger.Property = property;
            trigger.Value = value;
            trigger.Setters.Add(new Setter(targetProperty, targetValue));
            style.Triggers.Add(trigger);
        }

        private static ControlTemplate BuildButtonTemplate(double radius)
        {
            var border = new FrameworkElementFactory(typeof(Border), "Bd");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(radius));
            border.SetValue(Border.SnapsToDevicePixelsProperty, true);
            border.SetBinding(Border.BackgroundProperty, TemplatedBinding("Background"));
            border.SetBinding(Border.BorderBrushProperty, TemplatedBinding("BorderBrush"));
            border.SetBinding(Border.BorderThicknessProperty, TemplatedBinding("BorderThickness"));

            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            presenter.SetBinding(ContentPresenter.ContentProperty, TemplatedBinding("Content"));
            presenter.SetBinding(FrameworkElement.MarginProperty, TemplatedBinding("Padding"));
            presenter.SetValue(ContentPresenter.RecognizesAccessKeyProperty, false);
            border.AppendChild(presenter);

            var template = new ControlTemplate(typeof(Button));
            template.VisualTree = border;
            return template;
        }

        internal static Binding TemplatedBinding(string path)
        {
            var binding = new Binding(path);
            binding.RelativeSource = RelativeSource.TemplatedParent;
            binding.Mode = BindingMode.OneWay;
            return binding;
        }

        // ---------------------------- 输入框模板 ----------------------------

        private static Style BuildTextBoxStyle()
        {
            var border = new FrameworkElementFactory(typeof(Border), "Bd");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(10));
            border.SetValue(Border.SnapsToDevicePixelsProperty, true);
            border.SetBinding(Border.BackgroundProperty, TemplatedBinding("Background"));
            border.SetBinding(Border.BorderBrushProperty, TemplatedBinding("BorderBrush"));
            border.SetBinding(Border.BorderThicknessProperty, TemplatedBinding("BorderThickness"));

            var grid = new FrameworkElementFactory(typeof(Grid));
            grid.SetValue(Panel.BackgroundProperty, Palette.TransparentBrush);

            var host = new FrameworkElementFactory(typeof(ScrollViewer), "PART_ContentHost");
            host.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Hidden);
            host.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Hidden);
            host.SetBinding(FrameworkElement.MarginProperty, TemplatedBinding("Padding"));
            host.SetValue(FrameworkElement.FocusableProperty, false);
            grid.AppendChild(host);

            var placeholder = new FrameworkElementFactory(typeof(TextBlock), "Placeholder");
            placeholder.SetBinding(TextBlock.TextProperty, TemplatedBinding("Tag"));
            placeholder.SetValue(TextBlock.ForegroundProperty, Palette.WeakBrush);
            placeholder.SetValue(TextBlock.FontSizeProperty, 12.5);
            placeholder.SetBinding(FrameworkElement.MarginProperty, TemplatedBinding("Padding"));
            placeholder.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            placeholder.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
            placeholder.SetValue(UIElement.IsHitTestVisibleProperty, false);
            placeholder.SetValue(UIElement.VisibilityProperty, Visibility.Collapsed);
            grid.AppendChild(placeholder);
            border.AppendChild(grid);

            var template = new ControlTemplate(typeof(TextBox));
            template.VisualTree = border;
            var emptyTrigger = new Trigger();
            emptyTrigger.Property = TextBox.TextProperty;
            emptyTrigger.Value = "";
            var showPlaceholder = new Setter(UIElement.VisibilityProperty, Visibility.Visible);
            showPlaceholder.TargetName = "Placeholder";
            emptyTrigger.Setters.Add(showPlaceholder);
            template.Triggers.Add(emptyTrigger);

            var style = new Style(typeof(TextBox));
            style.Setters.Add(new Setter(TextBox.TemplateProperty, template));
            style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.InputBrush));
            style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.TextBrush));
            style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.CardBorderBrush));
            style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(12, 10, 12, 10)));
            style.Setters.Add(new Setter(Control.FontSizeProperty, 12.5));
            style.Setters.Add(new Setter(Control.FontFamilyProperty, Ui.FontFamily));
            style.Setters.Add(new Setter(TextBox.CaretBrushProperty, Palette.AccentBrush));
            style.Setters.Add(new Setter(TextBox.SelectionBrushProperty, Palette.MakeBrush(0x55, 0x4A, 0x8F, 0xE7)));
            style.Setters.Add(new Setter(FrameworkElement.SnapsToDevicePixelsProperty, true));
            style.Setters.Add(new Setter(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center));

            var focus = new Trigger();
            focus.Property = UIElement.IsKeyboardFocusWithinProperty;
            focus.Value = true;
            focus.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.AccentBrush));
            style.Triggers.Add(focus);

            var hover = new Trigger();
            hover.Property = UIElement.IsMouseOverProperty;
            hover.Value = true;
            hover.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.MakeBrush(0x2E, 0x36, 0x48)));
            style.Triggers.Add(hover);

            var disabled = new Trigger();
            disabled.Property = UIElement.IsEnabledProperty;
            disabled.Value = false;
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.5));
            style.Triggers.Add(disabled);
            return style;
        }

        private static Style BuildToolTipStyle()
        {
            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            border.SetBinding(Border.BackgroundProperty, TemplatedBinding("Background"));
            border.SetBinding(Border.BorderBrushProperty, TemplatedBinding("BorderBrush"));
            border.SetBinding(Border.BorderThicknessProperty, TemplatedBinding("BorderThickness"));
            border.SetBinding(Border.PaddingProperty, TemplatedBinding("Padding"));
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetBinding(ContentPresenter.ContentProperty, TemplatedBinding("Content"));
            border.AppendChild(presenter);
            var template = new ControlTemplate(typeof(ToolTip));
            template.VisualTree = border;

            var style = new Style(typeof(ToolTip));
            style.Setters.Add(new Setter(ToolTip.TemplateProperty, template));
            style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.OverlayBrush));
            style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.TextBrush));
            style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.SecondaryBorderBrush));
            style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(10, 6, 10, 6)));
            style.Setters.Add(new Setter(Control.FontSizeProperty, 11.5));
            style.Setters.Add(new Setter(Control.FontFamilyProperty, Ui.FontFamily));
            return style;
        }
    }

    // ------------------------------------------------------------------------
    //  自绘开关
    // ------------------------------------------------------------------------
    internal sealed class GwenToggle : ToggleButton
    {
        private static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
            "Progress", typeof(double), typeof(GwenToggle),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public GwenToggle()
        {
            Width = 40;
            Height = 22;
            Cursor = Cursors.Hand;
            Focusable = true;
            SnapsToDevicePixels = true;
            Background = Palette.TransparentBrush;
            BorderThickness = new Thickness(0);
            // 用空模板覆盖系统默认 ToggleButton 模板，否则主题轨道会盖在自绘画面上。
            var root = new FrameworkElementFactory(typeof(Grid));
            root.SetValue(Panel.BackgroundProperty, Palette.TransparentBrush);
            var template = new ControlTemplate(typeof(GwenToggle));
            template.VisualTree = root;
            Template = template;
        }

        public double Progress
        {
            get { return (double)GetValue(ProgressProperty); }
            set { SetValue(ProgressProperty, value); }
        }

        protected override void OnChecked(RoutedEventArgs e)
        {
            base.OnChecked(e);
            AnimateTo(1.0);
        }

        protected override void OnUnchecked(RoutedEventArgs e)
        {
            base.OnUnchecked(e);
            AnimateTo(0.0);
        }

        private void AnimateTo(double target)
        {
            if (!IsLoaded)
            {
                Progress = target;
                return;
            }
            var animation = new DoubleAnimation(target, TimeSpan.FromMilliseconds(150));
            animation.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BeginAnimation(ProgressProperty, animation);
        }

        protected override void OnMouseEnter(MouseEventArgs e)
        {
            base.OnMouseEnter(e);
            InvalidateVisual();
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 2 || h <= 2) return;
            double radius = h / 2.0;
            double p = Progress;
            if (p < 0) p = 0;
            if (p > 1) p = 1;

            var trackRect = new Rect(0, 0, w, h);
            dc.DrawRoundedRectangle(Palette.TrackOffBrush, null, trackRect, radius, radius);
            if (p > 0.001)
            {
                dc.PushOpacity(p);
                dc.DrawRoundedRectangle(Palette.AccentGradientHorizontal, null, trackRect, radius, radius);
                dc.Pop();
            }
            if (IsMouseOver)
            {
                dc.PushOpacity(0.06);
                dc.DrawRoundedRectangle(Palette.WhiteBrush, null, trackRect, radius, radius);
                dc.Pop();
            }

            double knob = h - 4;
            double travel = w - 4 - knob;
            double cx = 2 + knob / 2 + travel * p;
            double cy = h / 2;
            var shadow = Palette.MakeBrush(0x40, 0x00, 0x00, 0x00);
            dc.DrawEllipse(shadow, null, new Point(cx, cy + 1.2), knob / 2, knob / 2);
            dc.DrawEllipse(Palette.WhiteBrush, null, new Point(cx, cy), knob / 2, knob / 2);

            if (IsKeyboardFocused)
            {
                var pen = new Pen(Palette.AccentBrush, 1.2);
                dc.DrawRoundedRectangle(null, pen, new Rect(0.6, 0.6, w - 1.2, h - 1.2), radius, radius);
            }
        }
    }

    // ------------------------------------------------------------------------
    //  自绘滑块
    // ------------------------------------------------------------------------
    internal sealed class GwenSlider : Slider
    {
        private bool _dragging;

        public GwenSlider()
        {
            Height = 22;
            Cursor = Cursors.Hand;
            Focusable = true;
            SnapsToDevicePixels = true;
            Background = Palette.TransparentBrush;
            // 同上：避免默认 Slider 模板的轨道/滑块叠加在自绘图层上。
            var root = new FrameworkElementFactory(typeof(Grid));
            root.SetValue(Panel.BackgroundProperty, Palette.TransparentBrush);
            var template = new ControlTemplate(typeof(GwenSlider));
            template.VisualTree = root;
            Template = template;
        }

        protected override void OnValueChanged(double oldValue, double newValue)
        {
            base.OnValueChanged(oldValue, newValue);
            InvalidateVisual();
        }

        protected override void OnMouseEnter(MouseEventArgs e)
        {
            base.OnMouseEnter(e);
            InvalidateVisual();
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 20 || h <= 6) return;
            double cy = h / 2.0;
            double x0 = 9;
            double x1 = w - 9;
            if (x1 <= x0) return;

            double range = Maximum - Minimum;
            double p = range > 0 ? (Value - Minimum) / range : 0;
            if (p < 0) p = 0;
            if (p > 1) p = 1;

            var trackRect = new Rect(x0, cy - 2, x1 - x0, 4);
            dc.DrawRoundedRectangle(Palette.MakeBrush(0x24, 0x2B, 0x3A), null, trackRect, 2, 2);
            double fill = (x1 - x0) * p;
            if (fill > 0.5)
            {
                dc.DrawRoundedRectangle(Palette.AccentGradientHorizontal, null, new Rect(x0, cy - 2, fill, 4), 2, 2);
            }

            double tx = x0 + fill;
            bool hover = IsMouseOver || _dragging;
            if (hover && !_dragging)
            {
                dc.DrawEllipse(Palette.MakeBrush(0x22, 0x4A, 0x8F, 0xE7), null, new Point(tx, cy), 10, 10);
            }
            var shadow = Palette.MakeBrush(0x40, 0x00, 0x00, 0x00);
            dc.DrawEllipse(shadow, null, new Point(tx, cy + 1), 8, 8);
            dc.DrawEllipse(Palette.WhiteBrush, null, new Point(tx, cy), 8, 8);

            if (IsKeyboardFocused)
            {
                var pen = new Pen(Palette.AccentBrush, 1.2);
                dc.DrawEllipse(null, pen, new Point(tx, cy), 10, 10);
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (!IsEnabled) return;
            CaptureMouse();
            _dragging = true;
            Focus();
            SetFromX(e.GetPosition(this).X);
            InvalidateVisual();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging && e.LeftButton == MouseButtonState.Pressed)
            {
                SetFromX(e.GetPosition(this).X);
            }
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (_dragging)
            {
                _dragging = false;
                ReleaseMouseCapture();
                InvalidateVisual();
                e.Handled = true;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            double step = TickFrequency > 0 ? TickFrequency : (SmallChange > 0 ? SmallChange : 1);
            if (e.Key == Key.Left || e.Key == Key.Down)
            {
                Value = Math.Max(Minimum, Value - step);
                e.Handled = true;
            }
            else if (e.Key == Key.Right || e.Key == Key.Up)
            {
                Value = Math.Min(Maximum, Value + step);
                e.Handled = true;
            }
            else if (e.Key == Key.Home)
            {
                Value = Minimum;
                e.Handled = true;
            }
            else if (e.Key == Key.End)
            {
                Value = Maximum;
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        private void SetFromX(double x)
        {
            double x0 = 9;
            double x1 = ActualWidth - 9;
            if (x1 <= x0) return;
            double p = (x - x0) / (x1 - x0);
            if (p < 0) p = 0;
            if (p > 1) p = 1;
            double raw = Minimum + (Maximum - Minimum) * p;
            if (TickFrequency > 0)
            {
                raw = Minimum + Math.Round((raw - Minimum) / TickFrequency) * TickFrequency;
            }
            if (raw < Minimum) raw = Minimum;
            if (raw > Maximum) raw = Maximum;
            Value = raw;
        }
    }

    // ------------------------------------------------------------------------
    //  自绘细滚动条 + 滚动容器
    // ------------------------------------------------------------------------
    internal sealed class GwenScrollBar : FrameworkElement
    {
        private double _maximum;
        private double _viewport;
        private double _value;
        private bool _dragging;
        private double _dragOffset;

        public event EventHandler ValueChanged;

        public GwenScrollBar()
        {
            Width = 6;
            Cursor = Cursors.Hand;
            SnapsToDevicePixels = true;
        }

        public double Maximum
        {
            get { return _maximum; }
            set
            {
                if (Math.Abs(_maximum - value) < 0.01) return;
                _maximum = value;
                InvalidateVisual();
            }
        }

        public double ViewportSize
        {
            get { return _viewport; }
            set
            {
                if (Math.Abs(_viewport - value) < 0.01) return;
                _viewport = value;
                InvalidateVisual();
            }
        }

        public double Value
        {
            get { return _value; }
            set
            {
                double clamped = Math.Max(0, Math.Min(_maximum, value));
                if (Math.Abs(_value - clamped) < 0.01) return;
                _value = clamped;
                InvalidateVisual();
            }
        }

        private double ThumbHeight
        {
            get
            {
                double track = ActualHeight;
                if (track <= 0) return 0;
                if (_maximum <= 0.5) return track;
                double ratio = _viewport / (_maximum + _viewport);
                if (ratio < 0 || ratio > 1) ratio = 0.2;
                double h = Math.Max(28, track * ratio);
                return Math.Min(track, h);
            }
        }

        private Rect ThumbRect
        {
            get
            {
                double track = ActualHeight;
                double thumb = ThumbHeight;
                double top = 0;
                if (_maximum > 0.5 && track - thumb > 0)
                {
                    double p = _value / _maximum;
                    if (p < 0) p = 0;
                    if (p > 1) p = 1;
                    top = (track - thumb) * p;
                }
                return new Rect(0, top, Math.Max(1, ActualWidth), thumb);
            }
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 0 || h <= 2) return;
            if (_maximum <= 0.5) return;
            var rect = ThumbRect;
            var brush = IsMouseOver ? Palette.ScrollThumbHoverBrush : Palette.ScrollThumbBrush;
            dc.DrawRoundedRectangle(brush, null, new Rect(0, rect.Top, w, Math.Max(4, rect.Height)), w / 2, w / 2);
        }

        protected override void OnMouseEnter(MouseEventArgs e)
        {
            base.OnMouseEnter(e);
            InvalidateVisual();
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            InvalidateVisual();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (_maximum <= 0.5) return;
            var p = e.GetPosition(this);
            var rect = ThumbRect;
            if (p.Y >= rect.Top && p.Y <= rect.Bottom)
            {
                _dragging = true;
                _dragOffset = p.Y - rect.Top;
                CaptureMouse();
            }
            else
            {
                double page = Math.Max(40, _viewport * 0.9);
                SetValueRaised(p.Y < rect.Top ? _value - page : _value + page);
            }
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_dragging) return;
            double track = ActualHeight - ThumbHeight;
            if (track <= 0) return;
            double y = e.GetPosition(this).Y - _dragOffset;
            double p = y / track;
            if (p < 0) p = 0;
            if (p > 1) p = 1;
            SetValueRaised(p * _maximum);
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (_dragging)
            {
                _dragging = false;
                ReleaseMouseCapture();
                e.Handled = true;
            }
        }

        private void SetValueRaised(double value)
        {
            double clamped = Math.Max(0, Math.Min(_maximum, value));
            if (Math.Abs(_value - clamped) < 0.01) return;
            _value = clamped;
            InvalidateVisual();
            var handler = ValueChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }
    }

    internal sealed class ScrollHost : Grid
    {
        private readonly ScrollViewer _viewer;
        private readonly GwenScrollBar _bar;
        private bool _syncing;

        public ScrollHost(UIElement content)
        {
            _viewer = new ScrollViewer();
            _viewer.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
            _viewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            _viewer.CanContentScroll = false;
            _viewer.Focusable = false;
            _viewer.Padding = new Thickness(0, 0, 14, 0);
            _viewer.Content = content;

            _bar = new GwenScrollBar();
            _bar.HorizontalAlignment = HorizontalAlignment.Right;
            _bar.VerticalAlignment = VerticalAlignment.Stretch;
            _bar.Margin = new Thickness(0, 2, 2, 2);
            _bar.Visibility = Visibility.Collapsed;

            Children.Add(_viewer);
            Children.Add(_bar);
            _viewer.ScrollChanged += OnScrollChanged;
            _bar.ValueChanged += OnBarValue;
            _bar.PreviewMouseWheel += OnBarWheel;
            Loaded += OnLoaded;
        }

        public ScrollViewer Viewer
        {
            get { return _viewer; }
        }

        public double VerticalOffset
        {
            get { return _viewer.VerticalOffset; }
        }

        public void ScrollToTop()
        {
            try
            {
                _viewer.ScrollToTop();
            }
            catch
            {
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateBar();
        }

        private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            UpdateBar();
        }

        private void UpdateBar()
        {
            if (_syncing) return;
            _syncing = true;
            try
            {
                _bar.Maximum = _viewer.ScrollableHeight;
                _bar.ViewportSize = _viewer.ViewportHeight;
                _bar.Value = _viewer.VerticalOffset;
                _bar.Visibility = _viewer.ScrollableHeight > 0.5 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch
            {
            }
            finally
            {
                _syncing = false;
            }
        }

        private void OnBarValue(object sender, EventArgs e)
        {
            if (_syncing) return;
            _syncing = true;
            try
            {
                _viewer.ScrollToVerticalOffset(_bar.Value);
            }
            catch
            {
            }
            finally
            {
                _syncing = false;
            }
        }

        private void OnBarWheel(object sender, MouseWheelEventArgs e)
        {
            try
            {
                _viewer.ScrollToVerticalOffset(_viewer.VerticalOffset - e.Delta / 120.0 * 56);
                e.Handled = true;
            }
            catch
            {
            }
        }
    }

    // ------------------------------------------------------------------------
    //  内置手机型号库（iPhone / iPad / 双屏折叠的内屏分辨率与刷新率）
    //  保存设备时直接选型号即可，不用手输分辨率。
    // ------------------------------------------------------------------------
    internal sealed class PhonePreset
    {
        public string Name = "";
        public int Width;
        public int Height;
        public int Hz;

        public string Display
        {
            get
            {
                return Name + "  ·  " + Width.ToString(CultureInfo.InvariantCulture) + "×" +
                       Height.ToString(CultureInfo.InvariantCulture) + " @" + Hz.ToString(CultureInfo.InvariantCulture) + "Hz";
            }
        }
    }

    internal static class PhonePresets
    {
        private static List<PhonePreset> _all;

        public static List<PhonePreset> All
        {
            get
            {
                if (_all == null) _all = Build();
                return _all;
            }
        }

        /// <summary>下拉框列表：第一项是手动填写，其余按型号库顺序。</summary>
        public static List<DropdownItem> BuildItems()
        {
            var items = new List<DropdownItem>();
            items.Add(new DropdownItem("自定义（手动填写）", null));
            var all = All;
            for (int i = 0; i < all.Count; i++) items.Add(new DropdownItem(all[i].Display, all[i]));
            return items;
        }

        /// <summary>按横竖像素找匹配的型号（编辑已有设备时用来回显）。</summary>
        public static string MatchName(int width, int height)
        {
            int min = Math.Min(width, height);
            int max = Math.Max(width, height);
            var all = All;
            for (int i = 0; i < all.Count; i++)
            {
                if (Math.Min(all[i].Width, all[i].Height) == min && Math.Max(all[i].Width, all[i].Height) == max) return all[i].Name;
            }
            return "";
        }

        private static void Add(List<PhonePreset> list, string name, int width, int height, int hz)
        {
            var preset = new PhonePreset();
            preset.Name = name;
            preset.Width = width;
            preset.Height = height;
            preset.Hz = hz;
            list.Add(preset);
        }

        private static List<PhonePreset> Build()
        {
            var list = new List<PhonePreset>();
            // ---- iPhone（竖屏原生像素；Pro / Pro Max 支持 ProMotion 120Hz）----
            // iPhone Duo（苹果首款折叠屏）：内屏 7.6" 1878×2670 @120Hz，外屏 5.4" 1398×2034 @120Hz
            Add(list, "iPhone Duo（内屏）", 1878, 2670, 120);
            Add(list, "iPhone Duo（外屏）", 1398, 2034, 120);
            Add(list, "iPhone 18 Pro Max", 1320, 2868, 120);
            Add(list, "iPhone 18 Pro", 1206, 2622, 120);
            Add(list, "iPhone 17 Pro Max", 1320, 2868, 120);
            Add(list, "iPhone 17 Pro", 1206, 2622, 120);
            Add(list, "iPhone 17", 1206, 2622, 120);
            Add(list, "iPhone 17e", 1170, 2532, 60);
            Add(list, "iPhone Air", 1260, 2736, 120);
            Add(list, "iPhone 16 Pro Max", 1320, 2868, 120);
            Add(list, "iPhone 16e", 1170, 2532, 60);
            Add(list, "iPhone 16 Pro", 1206, 2622, 120);
            Add(list, "iPhone 16 Plus", 1290, 2796, 60);
            Add(list, "iPhone 16", 1179, 2556, 60);
            Add(list, "iPhone 15 Pro Max", 1290, 2796, 120);
            Add(list, "iPhone 15 Pro", 1179, 2556, 120);
            Add(list, "iPhone 15 Plus", 1290, 2796, 60);
            Add(list, "iPhone 15", 1179, 2556, 60);
            Add(list, "iPhone 14 Pro Max", 1290, 2796, 120);
            Add(list, "iPhone 14 Pro", 1179, 2556, 120);
            Add(list, "iPhone 14 Plus", 1284, 2778, 60);
            Add(list, "iPhone 14", 1170, 2532, 60);
            Add(list, "iPhone 13 Pro Max", 1284, 2778, 120);
            Add(list, "iPhone 13 Pro", 1170, 2532, 120);
            Add(list, "iPhone 13", 1170, 2532, 60);
            Add(list, "iPhone 13 mini", 1080, 2340, 60);
            Add(list, "iPhone 12 Pro Max", 1284, 2778, 60);
            Add(list, "iPhone 12 Pro", 1170, 2532, 60);
            Add(list, "iPhone 12", 1170, 2532, 60);
            Add(list, "iPhone 12 mini", 1080, 2340, 60);
            Add(list, "iPhone SE（第 3 代）", 750, 1334, 60);
            Add(list, "iPhone 11 Pro Max", 1242, 2688, 60);
            Add(list, "iPhone 11 Pro", 1125, 2436, 60);
            Add(list, "iPhone 11", 828, 1792, 60);
            Add(list, "iPhone XR", 828, 1792, 60);
            Add(list, "iPhone XS Max", 1242, 2688, 60);
            Add(list, "iPhone XS", 1125, 2436, 60);
            Add(list, "iPhone X", 1125, 2436, 60);
            Add(list, "iPhone 8 Plus", 1080, 1920, 60);
            Add(list, "iPhone 8", 750, 1334, 60);
            Add(list, "iPhone SE（第 2 代）", 750, 1334, 60);
            Add(list, "iPhone 7 Plus", 1080, 1920, 60);
            Add(list, "iPhone 7", 750, 1334, 60);
            Add(list, "iPhone 6s Plus", 1080, 1920, 60);
            Add(list, "iPhone 6s", 750, 1334, 60);

            // ---- iPad（竖屏原生像素；Pro 系列 ProMotion 120Hz）----
            Add(list, "iPad Pro 13（M4）", 2064, 2752, 120);
            Add(list, "iPad Pro 11（M4）", 1668, 2420, 120);
            Add(list, "iPad Pro 12.9（2018–2022）", 2048, 2732, 120);
            Add(list, "iPad Pro 11（2018–2022）", 1668, 2388, 120);
            Add(list, "iPad Pro 10.5", 1668, 2224, 120);
            Add(list, "iPad Pro 9.7", 1536, 2048, 60);
            Add(list, "iPad Air 13（M2 / M3）", 2048, 2732, 60);
            Add(list, "iPad Air 11（M2 / M3）", 1640, 2360, 60);
            Add(list, "iPad Air 10.9（M1 / 第 4 代）", 1640, 2360, 60);
            Add(list, "iPad Air 10.5（第 3 代）", 1668, 2224, 60);
            Add(list, "iPad mini 7", 1488, 2266, 60);
            Add(list, "iPad mini 6", 1488, 2266, 60);
            Add(list, "iPad mini 5", 1536, 2048, 60);
            Add(list, "iPad 11（2025）", 1640, 2360, 60);
            Add(list, "iPad 10（2022）", 1640, 2360, 60);
            Add(list, "iPad 9（2021）", 1620, 2160, 60);
            Add(list, "iPad 8", 1620, 2160, 60);
            Add(list, "iPad 7", 1620, 2160, 60);
            Add(list, "iPad 5 / 6", 1536, 2048, 60);

            // ---- 安卓双屏 / 折叠设备：用展开后的内屏分辨率（Surface Duo 系列已移除）----
            Add(list, "Galaxy Z Fold 6（内屏）", 2160, 1856, 120);
            Add(list, "Galaxy Z Fold 5（内屏）", 2176, 1812, 120);
            Add(list, "Galaxy Z Fold 4（内屏）", 2176, 1812, 120);
            Add(list, "Mate X5（内屏）", 2496, 2224, 120);
            return list;
        }
    }

    // ------------------------------------------------------------------------
    //  下拉（TextBox + 箭头 + 自绘 Popup + ListBox）
    // ------------------------------------------------------------------------
    internal sealed class DropdownItem
    {
        // 必须是属性：ListBox 的 DisplayMemberPath 通过 TypeDescriptor 反射属性。
        public string Display { get; set; }
        public object Tag { get; set; }

        public DropdownItem(string display, object tag)
        {
            Display = display;
            Tag = tag;
        }
    }

    internal sealed class DropdownSelectedEventArgs : EventArgs
    {
        public DropdownItem Item;

        public DropdownSelectedEventArgs(DropdownItem item)
        {
            Item = item;
        }
    }

    internal sealed class DropdownField : Grid
    {
        private readonly Border _border;
        private readonly TextBox _text;
        private readonly TextBlock _arrow;
        private readonly Popup _popup;
        private readonly ListBox _list;
        private readonly Border _popupBorder;
        private List<DropdownItem> _items = new List<DropdownItem>();

        public event EventHandler<DropdownSelectedEventArgs> Selected;
        public event EventHandler Committed;

        public DropdownField()
        {
            _border = new Border();
            _border.CornerRadius = new CornerRadius(10);
            _border.Background = Palette.InputBrush;
            _border.BorderBrush = Palette.CardBorderBrush;
            _border.BorderThickness = new Thickness(1);
            _border.SnapsToDevicePixels = true;
            _border.Cursor = Cursors.Hand;

            var inner = new Grid();
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });

            _text = new TextBox();
            _text.Style = Theme.TextBoxStyle;
            _text.Background = Palette.TransparentBrush;
            _text.BorderThickness = new Thickness(0);
            _text.Padding = new Thickness(12, 9, 4, 9);
            _text.FontSize = 12.5;
            _text.VerticalContentAlignment = VerticalAlignment.Center;
            _text.Cursor = Cursors.IBeam;
            _text.GotKeyboardFocus += delegate { _border.BorderBrush = Palette.AccentBrush; };
            _text.LostKeyboardFocus += delegate { _border.BorderBrush = Palette.CardBorderBrush; CommitText(); };
            _text.KeyDown += OnTextKeyDown;
            inner.Children.Add(_text);

            _arrow = Ui.Glyph(Glyph.ChevronDown, 10, Palette.SubBrush);
            _arrow.HorizontalAlignment = HorizontalAlignment.Center;
            _arrow.VerticalAlignment = VerticalAlignment.Center;
            _arrow.IsHitTestVisible = false;
            Grid.SetColumn(_arrow, 1);
            inner.Children.Add(_arrow);

            _border.Child = inner;
            Children.Add(_border);

            _border.MouseLeftButtonUp += delegate(object sender, MouseButtonEventArgs e)
            {
                if (!_text.IsKeyboardFocusWithin) TogglePopup();
            };
            _arrow.Cursor = Cursors.Hand;
            _border.MouseEnter += delegate { if (!_text.IsKeyboardFocusWithin) _border.BorderBrush = Palette.MakeBrush(0x2E, 0x36, 0x48); };
            _border.MouseLeave += delegate { if (!_text.IsKeyboardFocusWithin) _border.BorderBrush = Palette.CardBorderBrush; };

            _list = new ListBox();
            _list.Background = Palette.TransparentBrush;
            _list.BorderThickness = new Thickness(0);
            _list.MaxHeight = 264;
            _list.ItemContainerStyle = BuildItemStyle();
            var itemTemplate = new DataTemplate(typeof(DropdownItem));
            var itemText = new FrameworkElementFactory(typeof(TextBlock));
            itemText.SetBinding(TextBlock.TextProperty, new Binding("Display"));
            itemText.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            itemTemplate.VisualTree = itemText;
            _list.ItemTemplate = itemTemplate;
            _list.SelectionChanged += OnListSelection;
            ScrollViewer.SetVerticalScrollBarVisibility(_list, ScrollBarVisibility.Hidden);
            ScrollViewer.SetHorizontalScrollBarVisibility(_list, ScrollBarVisibility.Disabled);

            _popupBorder = new Border();
            _popupBorder.CornerRadius = new CornerRadius(12);
            _popupBorder.Background = Palette.OverlayBrush;
            _popupBorder.BorderBrush = Palette.SecondaryBorderBrush;
            _popupBorder.BorderThickness = new Thickness(1);
            _popupBorder.Padding = new Thickness(6);
            _popupBorder.Effect = Ui.Shadow(24, 6, 0.5, Colors.Black);
            _popupBorder.Margin = new Thickness(16, 16, 16, 16);
            _popupBorder.Child = _list;

            var host = new Grid();
            host.Children.Add(_popupBorder);

            _popup = new Popup();
            _popup.PlacementTarget = _border;
            _popup.Placement = PlacementMode.Custom;
            _popup.CustomPopupPlacementCallback = new CustomPopupPlacementCallback(PlacePopup);
            _popup.StaysOpen = false;
            _popup.AllowsTransparency = true;
            _popup.PopupAnimation = PopupAnimation.Fade;
            _popup.Child = host;
            _popup.Opened += delegate { _arrow.Foreground = Palette.AccentBrush; };
            _popup.Closed += delegate { _arrow.Foreground = Palette.SubBrush; };
        }

        private CustomPopupPlacement[] PlacePopup(Size popupSize, Size targetSize, Point offset)
        {
            // 弹层内容四周留了 16px 阴影边距：左边缘与输入框对齐，下方留 6px 间隙。
            var below = new CustomPopupPlacement(new Point(-16, targetSize.Height - 10), PopupPrimaryAxis.None);
            var above = new CustomPopupPlacement(new Point(-16, -popupSize.Height + 10), PopupPrimaryAxis.None);
            return new CustomPopupPlacement[] { below, above };
        }

        public string Text
        {
            get { return _text.Text; }
            set { _text.Text = value == null ? "" : value; }
        }

        public void SetItems(List<DropdownItem> items)
        {
            _items = items == null ? new List<DropdownItem>() : items;
            _list.ItemsSource = _items;
        }

        private void TogglePopup()
        {
            if (_popup.IsOpen)
            {
                _popup.IsOpen = false;
                return;
            }
            if (_items.Count == 0) return;
            _popupBorder.Width = Math.Max(220, _border.ActualWidth);
            _list.SelectedIndex = -1;
            _popup.IsOpen = true;
        }

        private void OnListSelection(object sender, SelectionChangedEventArgs e)
        {
            var item = _list.SelectedItem as DropdownItem;
            if (item == null) return;
            _text.Text = item.Display;
            _popup.IsOpen = false;
            var handler = Selected;
            if (handler != null) handler(this, new DropdownSelectedEventArgs(item));
        }

        private void OnTextKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CommitText();
                _text.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                e.Handled = true;
            }
            else if (e.Key == Key.Down && !_popup.IsOpen)
            {
                TogglePopup();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                _popup.IsOpen = false;
                e.Handled = true;
            }
        }

        private void CommitText()
        {
            var handler = Committed;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private static Style BuildItemStyle()
        {
            var border = new FrameworkElementFactory(typeof(Border), "Bd");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            border.SetBinding(Border.BackgroundProperty, Theme.TemplatedBinding("Background"));
            border.SetBinding(Border.PaddingProperty, Theme.TemplatedBinding("Padding"));
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetBinding(ContentPresenter.ContentProperty, Theme.TemplatedBinding("Content"));
            presenter.SetBinding(ContentPresenter.ContentTemplateProperty, Theme.TemplatedBinding("ContentTemplate"));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Left);
            border.AppendChild(presenter);
            var template = new ControlTemplate(typeof(ListBoxItem));
            template.VisualTree = border;

            var style = new Style(typeof(ListBoxItem));
            style.Setters.Add(new Setter(ListBoxItem.TemplateProperty, template));
            style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.TransparentBrush));
            style.Setters.Add(new Setter(Control.ForegroundProperty, Palette.SubBrush));
            style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(10, 7, 10, 7)));
            style.Setters.Add(new Setter(Control.FontSizeProperty, 12.0));
            style.Setters.Add(new Setter(Control.FontFamilyProperty, Ui.FontFamily));
            style.Setters.Add(new Setter(Control.CursorProperty, Cursors.Hand));
            style.Setters.Add(new Setter(FrameworkElement.MarginProperty, new Thickness(0, 1, 0, 1)));
            var hover = new Trigger();
            hover.Property = ListBoxItem.IsMouseOverProperty;
            hover.Value = true;
            hover.Setters.Add(new Setter(Control.BackgroundProperty, Palette.MakeBrush(0x1E, 0x26, 0x36)));
            hover.Setters.Add(new Setter(Control.ForegroundProperty, Palette.TextBrush));
            style.Triggers.Add(hover);
            var selected = new Trigger();
            selected.Property = ListBoxItem.IsSelectedProperty;
            selected.Value = true;
            selected.Setters.Add(new Setter(Control.BackgroundProperty, Palette.NavSelectedBrush));
            selected.Setters.Add(new Setter(Control.ForegroundProperty, Palette.TextBrush));
            style.Triggers.Add(selected);
            return style;
        }
    }

    // ------------------------------------------------------------------------
    //  状态指标胶囊
    // ------------------------------------------------------------------------
    internal sealed class MetricPill : Border
    {
        private readonly Border _dot;
        private readonly TextBlock _value;
        private readonly TextBlock _label;

        public MetricPill(string label)
        {
            CornerRadius = new CornerRadius(12);
            Background = Palette.InputBrush;
            BorderBrush = Palette.MakeBrush(0x1F, 0x26, 0x34);
            BorderThickness = new Thickness(1);
            Padding = new Thickness(12, 10, 12, 10);
            SnapsToDevicePixels = true;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _dot = new Border();
            _dot.Width = 6;
            _dot.Height = 6;
            _dot.CornerRadius = new CornerRadius(3);
            _dot.Background = Palette.WeakBrush;
            _dot.VerticalAlignment = VerticalAlignment.Center;
            _dot.HorizontalAlignment = HorizontalAlignment.Left;
            grid.Children.Add(_dot);

            var stack = new StackPanel();
            stack.Margin = new Thickness(9, 0, 0, 0);
            stack.VerticalAlignment = VerticalAlignment.Center;
            _value = Ui.T("—", 15.5, Palette.TextBrush, FontWeights.SemiBold);
            _label = Ui.T(label, 11, Palette.WeakBrush, FontWeights.Normal);
            _label.Margin = new Thickness(0, 1, 0, 0);
            stack.Children.Add(_value);
            stack.Children.Add(_label);
            Grid.SetColumn(stack, 1);
            grid.Children.Add(stack);

            Child = grid;
        }

        public void Set(string value, Color color)
        {
            _value.Text = value == null ? "—" : value;
            _dot.Background = Palette.MakeBrush(color);
        }

        public void SetValueOnly(string value)
        {
            _value.Text = value == null ? "—" : value;
        }
    }

    // ------------------------------------------------------------------------
    //  侧边栏导航项
    // ------------------------------------------------------------------------
    internal sealed class NavItem : Border
    {
        private readonly Border _accent;
        private readonly TextBlock _icon;
        private readonly TextBlock _label;
        private bool _selected;

        public event EventHandler Clicked;

        public NavItem(string glyph, string text)
        {
            Height = 40;
            CornerRadius = new CornerRadius(10);
            Margin = new Thickness(12, 2, 12, 2);
            Background = Palette.TransparentBrush;
            Cursor = Cursors.Hand;
            SnapsToDevicePixels = true;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(26) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _accent = new Border();
            _accent.Width = 3;
            _accent.Height = 18;
            _accent.CornerRadius = new CornerRadius(1.5);
            _accent.Background = Palette.AccentGradientHorizontal;
            _accent.HorizontalAlignment = HorizontalAlignment.Left;
            _accent.VerticalAlignment = VerticalAlignment.Center;
            _accent.Visibility = Visibility.Hidden;
            grid.Children.Add(_accent);

            _icon = Ui.Glyph(glyph, 13, Palette.WeakBrush);
            _icon.HorizontalAlignment = HorizontalAlignment.Left;
            Grid.SetColumn(_icon, 2);
            grid.Children.Add(_icon);

            _label = Ui.T(text, 12.5, Palette.SubBrush, FontWeights.Normal);
            Grid.SetColumn(_label, 3);
            grid.Children.Add(_label);

            Child = grid;
            MouseLeftButtonUp += delegate
            {
                var handler = Clicked;
                if (handler != null) handler(this, EventArgs.Empty);
            };
            MouseEnter += delegate { if (!_selected) Background = Palette.NavHoverBrush; };
            MouseLeave += delegate { if (!_selected) Background = Palette.TransparentBrush; };
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            if (selected)
            {
                Background = Palette.NavSelectedBrush;
                _accent.Visibility = Visibility.Visible;
                _label.Foreground = Palette.TextBrush;
                _label.FontWeight = FontWeights.SemiBold;
                _icon.Foreground = Palette.AccentBrush;
            }
            else
            {
                Background = Palette.TransparentBrush;
                _accent.Visibility = Visibility.Hidden;
                _label.Foreground = Palette.SubBrush;
                _label.FontWeight = FontWeights.Normal;
                _icon.Foreground = Palette.WeakBrush;
            }
        }
    }

    // ------------------------------------------------------------------------
    //  深色确认对话框
    // ------------------------------------------------------------------------
    internal sealed class ConfirmWindow : Window
    {
        private bool _accepted;

        private ConfirmWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            SizeToContent = SizeToContent.Height;
            Width = 420;
            ResizeMode = ResizeMode.NoResize;
            FontFamily = Ui.FontFamily;
        }

        public static bool Show(Window owner, string title, string message, string confirmText, bool danger)
        {
            var window = new ConfirmWindow();
            var border = new Border();
            border.CornerRadius = new CornerRadius(14);
            border.Background = Palette.CardBrush;
            border.BorderBrush = Palette.CardBorderBrush;
            border.BorderThickness = new Thickness(1);
            border.Padding = new Thickness(24, 22, 24, 20);
            border.Margin = new Thickness(20);
            border.Effect = Ui.Shadow(30, 8, 0.55, Colors.Black);

            var panel = new StackPanel();
            panel.Children.Add(Ui.T(title, 15, Palette.TextBrush, FontWeights.SemiBold));
            var msg = Ui.Wrap(Ui.T(message, 12, Palette.SubBrush, FontWeights.Normal));
            msg.Margin = new Thickness(0, 8, 0, 20);
            panel.Children.Add(msg);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            var cancel = Theme.SecondaryButton("取消");
            cancel.MinWidth = 80;
            cancel.Margin = new Thickness(0, 0, 10, 0);
            cancel.Click += delegate { window.Close(); };
            var confirm = danger ? Theme.DangerButton(confirmText) : Theme.PrimaryButton(confirmText);
            confirm.MinWidth = 80;
            confirm.Click += delegate
            {
                window._accepted = true;
                window.Close();
            };
            buttons.Children.Add(cancel);
            buttons.Children.Add(confirm);
            panel.Children.Add(buttons);

            border.Child = panel;
            var host = new Grid();
            host.Background = Brushes.Transparent;
            host.Children.Add(border);
            window.Content = host;
            window.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) window.Close();
            };

            if (owner != null && owner.IsVisible)
            {
                window.Owner = owner;
            }
            window.ShowDialog();
            return window._accepted;
        }
    }

    // ------------------------------------------------------------------------
    //  数据模型
    // ------------------------------------------------------------------------
    internal sealed class DeviceModel
    {
        public string Id = "";
        public string Name = "";
        public bool Enabled = true;
        public int PhoneWidth = 1080;
        public int PhoneHeight = 2400;
        public int HostWidth = 2400;
        public int HostHeight = 1080;
        public int RefreshHz = 120;
        public int TextScalePercent = 150;
        public bool ShowTaskbar = true;
        public bool MatchColorSpace = true;
        public bool RestoreIcons = true;
        public List<string> MatchIps = new List<string>();
        public bool HostManual;
        /// <summary>设备配置创建时间，用于判断「下一次配对」是否发生在这台设备添加之后。</summary>
        public DateTimeOffset CreatedAt = DateTimeOffset.MinValue;

        public static string NewId()
        {
            return "dev-" + Guid.NewGuid().ToString("N").Substring(0, 6);
        }

        public static DeviceModel CreateDefault(string name)
        {
            var d = new DeviceModel();
            d.Id = NewId();
            d.Name = string.IsNullOrEmpty(name) ? "新设备" : name;
            d.PhoneWidth = 1080;
            d.PhoneHeight = 2400;
            d.HostWidth = 2400;
            d.HostHeight = 1080;
            d.RefreshHz = 60;
            d.TextScalePercent = 150;
            d.ShowTaskbar = true;
            d.MatchColorSpace = true;
            d.RestoreIcons = true;
            d.MatchIps = new List<string>();
            d.HostManual = false;
            d.CreatedAt = DateTimeOffset.Now;
            return d;
        }

        public DeviceModel Clone()
        {
            var d = new DeviceModel();
            d.Id = Id;
            d.Name = Name;
            d.Enabled = Enabled;
            d.PhoneWidth = PhoneWidth;
            d.PhoneHeight = PhoneHeight;
            d.HostWidth = HostWidth;
            d.HostHeight = HostHeight;
            d.RefreshHz = RefreshHz;
            d.TextScalePercent = TextScalePercent;
            d.ShowTaskbar = ShowTaskbar;
            d.MatchColorSpace = MatchColorSpace;
            d.RestoreIcons = RestoreIcons;
            d.MatchIps = new List<string>(MatchIps);
            d.HostManual = HostManual;
            d.CreatedAt = CreatedAt;
            return d;
        }

        public string Subtitle
        {
            get { return HostWidth.ToString(CultureInfo.InvariantCulture) + "×" + HostHeight.ToString(CultureInfo.InvariantCulture) + "@" + RefreshHz.ToString(CultureInfo.InvariantCulture); }
        }

        public string PhoneLabel
        {
            get { return PhoneWidth.ToString(CultureInfo.InvariantCulture) + "×" + PhoneHeight.ToString(CultureInfo.InvariantCulture); }
        }
    }

    internal sealed class WatchConfig
    {
        public string LogPath = "auto";
        public int PollMs = 600;
        public int StartDebounceMs = 1000;
        public int StopDebounceMs = 2000;
        public string ProcessName = "sunshine";
        public List<int> ClientPorts = new List<int>();
    }

    internal sealed class EngineConfig
    {
        public bool AutoStart = true;
        public bool BridgeEnabled = true;
        public bool FallbackToClosestMode = true;
        /// <summary>串流时是否自动切换电脑分辨率（概览页可关；关闭后保持电脑当前分辨率和设置）。</summary>
        public bool AutoResolution = true;
        /// <summary>串流时关闭电脑显示器（把显示器切到空闲输入口黑屏；Windows 仍在渲染，串流采集不受影响）。</summary>
        public bool MonitorOff = false;
        /// <summary>关屏时切到哪个显示器输入口：0=自动挑一个空闲的，否则是 DDC VCP 0x60 的值（如 0x11=HDMI 1）。</summary>
        public int MonitorBlankInput = 0;
    }

    internal sealed class AppConfig
    {
        public int Version = 1;
        public List<DeviceModel> Devices = new List<DeviceModel>();
        public WatchConfig Watch = new WatchConfig();
        public EngineConfig Engine = new EngineConfig();
        public string SunshineUser = "";
        public string SunshineSecret = "";
        /// <summary>内置 Sunshine 控制台的界面语言：zh（默认）或 en。</summary>
        public string ConsoleLocale = "zh";

        public static AppConfig CreateDefault()
        {
            var cfg = new AppConfig();
            cfg.Version = 1;
            // 首次启动不预置任何设备，由用户在「设备」页自己添加。
            cfg.Devices = new List<DeviceModel>();
            cfg.Watch = new WatchConfig();
            cfg.Watch.ClientPorts.Add(48010);
            cfg.Engine = new EngineConfig();
            return cfg;
        }
    }

    internal sealed class ModeInfo
    {
        public string Text = "";
        public int Width;
        public int Height;
        public int Hz;

        public string Friendly
        {
            get
            {
                return Width.ToString(CultureInfo.InvariantCulture) + " × " + Height.ToString(CultureInfo.InvariantCulture) +
                       "  @" + Hz.ToString(CultureInfo.InvariantCulture) + " Hz";
            }
        }

        public bool SameResolution(int width, int height)
        {
            return Width == width && Height == height;
        }

        public static ModeInfo Parse(JValue node)
        {
            if (node == null) return null;
            var info = new ModeInfo();
            info.Text = node.Get("text").AsString("");
            info.Width = node.Get("width").AsInt(0);
            info.Height = node.Get("height").AsInt(0);
            info.Hz = node.Get("hz").AsInt(0);
            if (info.Width <= 0 || info.Height <= 0)
            {
                var match = Regex.Match(info.Text, @"(\d+)\s*[xX×]\s*(\d+)(?:\s*@\s*(\d+))?");
                if (match.Success)
                {
                    int.TryParse(match.Groups[1].Value, out info.Width);
                    int.TryParse(match.Groups[2].Value, out info.Height);
                    if (match.Groups[3].Success) int.TryParse(match.Groups[3].Value, out info.Hz);
                }
            }
            if (info.Width <= 0 || info.Height <= 0) return null;
            if (string.IsNullOrEmpty(info.Text))
            {
                info.Text = info.Width.ToString(CultureInfo.InvariantCulture) + "x" + info.Height.ToString(CultureInfo.InvariantCulture) +
                            "@" + info.Hz.ToString(CultureInfo.InvariantCulture);
            }
            return info;
        }
    }

    // ------------------------------------------------------------------------
    //  配置服务（400ms 防抖 + 原子写）
    // ------------------------------------------------------------------------
    internal sealed class ConfigService
    {
        private readonly DispatcherTimer _debounce;
        private bool _dirty;

        public AppConfig Config { get; private set; }
        public string LoadError { get; private set; }

        public ConfigService()
        {
            _debounce = new DispatcherTimer();
            _debounce.Interval = TimeSpan.FromMilliseconds(400);
            _debounce.Tick += OnDebounceTick;
            Config = Load();
        }

        private AppConfig Load()
        {
            try
            {
                if (!File.Exists(Paths.ConfigPath))
                {
                    var defaults = AppConfig.CreateDefault();
                    if (!Program.SelfTest)
                    {
                        try
                        {
                            SaveConfig(defaults);
                        }
                        catch (Exception ex)
                        {
                            Log.Error("首次写入默认配置失败", ex);
                        }
                    }
                    return defaults;
                }
                string text = File.ReadAllText(Paths.ConfigPath, Encoding.UTF8);
                JValue root;
                if (!Json.TryParse(text, out root) || root.Kind != JKind.Object)
                {
                    LoadError = "配置文件格式无法解析，已回退到默认值";
                    Log.Warn(LoadError);
                    return AppConfig.CreateDefault();
                }
                return ParseConfig(root);
            }
            catch (Exception ex)
            {
                LoadError = "读取配置失败：" + ex.Message;
                Log.Error("读取配置失败", ex);
                return AppConfig.CreateDefault();
            }
        }

        private static AppConfig ParseConfig(JValue root)
        {
            var cfg = new AppConfig();
            cfg.Version = root.Get("version").AsInt(1);
            cfg.Devices = new List<DeviceModel>();
            var devicesNode = root.Get("devices");
            foreach (var node in devicesNode.AsList())
            {
                if (node == null || node.Kind != JKind.Object) continue;
                var d = new DeviceModel();
                d.Id = node.Get("id").AsString("");
                if (string.IsNullOrEmpty(d.Id)) d.Id = DeviceModel.NewId();
                d.Name = node.Get("name").AsString("未命名设备");
                d.Enabled = node.Get("enabled").AsBool(true);
                d.PhoneWidth = node.Get("phoneWidth").AsInt(1080);
                d.PhoneHeight = node.Get("phoneHeight").AsInt(2400);
                int shortPhoneSide = Math.Min(d.PhoneWidth, d.PhoneHeight);
                int longPhoneSide = Math.Max(d.PhoneWidth, d.PhoneHeight);
                d.HostWidth = node.Get("hostWidth").AsInt(longPhoneSide);
                d.HostHeight = node.Get("hostHeight").AsInt(shortPhoneSide);
                d.RefreshHz = node.Get("refreshHz").AsInt(60);
                d.TextScalePercent = node.Get("textScalePercent").AsInt(150);
                d.ShowTaskbar = node.Get("showTaskbar").AsBool(true);
                d.MatchColorSpace = node.Get("matchColorSpace").AsBool(true);
                d.RestoreIcons = node.Get("restoreIcons").AsBool(true);
                d.HostManual = node.Get("hostManual").AsBool(false);
                d.MatchIps = new List<string>();
                foreach (var ip in node.Get("matchIps").AsList())
                {
                    string s = ip.AsString("");
                    if (!string.IsNullOrEmpty(s)) d.MatchIps.Add(s);
                }
                d.CreatedAt = StatusSnapshot.ParseTime(node.Get("createdAt").AsString("")) ?? DateTimeOffset.Now;
                cfg.Devices.Add(d);
            }

            var watch = root.Get("watch");
            var global = root.Get("global");
            if (global != null) watch = global.Get("watch");
            if (watch != null)
            {
                cfg.Watch.LogPath = watch.Get("logPath").AsString("auto");
                if (string.IsNullOrEmpty(cfg.Watch.LogPath)) cfg.Watch.LogPath = "auto";
                cfg.Watch.PollMs = watch.Get("pollMs").AsInt(600);
                cfg.Watch.StartDebounceMs = watch.Get("startDebounceMs").AsInt(1000);
                cfg.Watch.StopDebounceMs = watch.Get("stopDebounceMs").AsInt(2000);
                cfg.Watch.ProcessName = watch.Get("processName").AsString("sunshine");
                cfg.Watch.ClientPorts = new List<int>();
                foreach (var port in watch.Get("clientPorts").AsList())
                {
                    int p = port.AsInt(0);
                    // 47984/47989 are the GameStream control channel: pairing and
                    // serverinfo use them too, so they never mean "streaming".
                    if (p > 0 && p != 47984 && p != 47989) cfg.Watch.ClientPorts.Add(p);
                }
                if (cfg.Watch.ClientPorts.Count == 0) cfg.Watch.ClientPorts.Add(48010);
            }
            var engine = global == null ? null : global.Get("engine");
            if (engine != null)
            {
                cfg.Engine.AutoStart = engine.Get("autoStart").AsBool(true);
                cfg.Engine.BridgeEnabled = engine.Get("bridgeEnabled").AsBool(true);
                cfg.Engine.FallbackToClosestMode = engine.Get("fallbackToClosestMode").AsBool(true);
                cfg.Engine.AutoResolution = engine.Get("autoResolution").AsBool(true);
                cfg.Engine.MonitorOff = engine.Get("monitorOff").AsBool(false);
                cfg.Engine.MonitorBlankInput = engine.Get("monitorBlankInput").AsInt(0);
            }
            var sunshine = global == null ? null : global.Get("sunshine");
            if (sunshine != null)
            {
                cfg.SunshineUser = sunshine.Get("user").AsString("");
                cfg.SunshineSecret = sunshine.Get("secret").AsString("");
                cfg.ConsoleLocale = SunshineApi.NormalizeLocale(sunshine.Get("locale").AsString("zh"));
            }
            return cfg;
        }

        public void Touch()
        {
            _dirty = true;
            _debounce.Stop();
            _debounce.Start();
        }

        public void SaveNow()
        {
            _debounce.Stop();
            if (!_dirty) return;
            try
            {
                SaveConfig(Config);
                _dirty = false;
            }
            catch (Exception ex)
            {
                Log.Error("保存配置失败", ex);
            }
        }

        /// <summary>立即写盘（设备页「应用更改」用），绕过防抖。</summary>
        public bool SaveImmediately()
        {
            _debounce.Stop();
            try
            {
                SaveConfig(Config);
                _dirty = false;
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("立即保存配置失败", ex);
                return false;
            }
        }

        private void OnDebounceTick(object sender, EventArgs e)
        {
            _debounce.Stop();
            SaveNow();
        }

        public static void SaveConfig(AppConfig cfg)
        {
            var root = ToJson(cfg);
            string text = Json.Serialize(root);
            Directory.CreateDirectory(Paths.DataRoot);
            string tmp = Paths.ConfigPath + ".tmp";
            File.WriteAllText(tmp, text, new UTF8Encoding(false));
            if (File.Exists(Paths.ConfigPath))
            {
                try
                {
                    File.Replace(tmp, Paths.ConfigPath, null);
                }
                catch
                {
                    File.Copy(tmp, Paths.ConfigPath, true);
                    try
                    {
                        File.Delete(tmp);
                    }
                    catch
                    {
                    }
                }
            }
            else
            {
                File.Move(tmp, Paths.ConfigPath);
            }
        }

        public bool TryLoadSunshineCredentials(out string user, out string password)
        {
            user = "";
            password = "";
            try
            {
                if (string.IsNullOrEmpty(Config.SunshineSecret)) return false;
                byte[] cipher = Convert.FromBase64String(Config.SunshineSecret);
                byte[] plain = ProtectedData.Unprotect(cipher, null, DataProtectionScope.CurrentUser);
                string text = Encoding.UTF8.GetString(plain);
                int index = text.IndexOf('\n');
                if (index < 0) return false;
                user = text.Substring(0, index);
                password = text.Substring(index + 1);
                return user.Length > 0;
            }
            catch (Exception ex)
            {
                Log.Warn("解析已保存的 Sunshine 凭据失败：" + ex.Message);
                return false;
            }
        }

        public void SaveSunshineCredentials(string user, string password, bool remember)
        {
            try
            {
                if (remember)
                {
                    byte[] plain = Encoding.UTF8.GetBytes(user + "\n" + password);
                    byte[] cipher = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
                    Config.SunshineUser = user;
                    Config.SunshineSecret = Convert.ToBase64String(cipher);
                }
                else
                {
                    Config.SunshineUser = "";
                    Config.SunshineSecret = "";
                }
                SaveImmediately();
            }
            catch (Exception ex)
            {
                Log.Error("保存 Sunshine 凭据失败", ex);
            }
        }

        private static JValue ToJson(AppConfig cfg)
        {
            var root = JValue.NewObject();
            root.Add("version", JValue.FromInt(cfg.Version));
            var devices = JValue.NewArray();
            foreach (var d in cfg.Devices)
            {
                var node = JValue.NewObject();
                node.Add("id", JValue.FromString(d.Id));
                node.Add("name", JValue.FromString(d.Name));
                node.Add("enabled", JValue.FromBool(d.Enabled));
                node.Add("phoneWidth", JValue.FromInt(d.PhoneWidth));
                node.Add("phoneHeight", JValue.FromInt(d.PhoneHeight));
                node.Add("hostWidth", JValue.FromInt(d.HostWidth));
                node.Add("hostHeight", JValue.FromInt(d.HostHeight));
                node.Add("refreshHz", JValue.FromInt(d.RefreshHz));
                node.Add("textScalePercent", JValue.FromInt(d.TextScalePercent));
                node.Add("showTaskbar", JValue.FromBool(d.ShowTaskbar));
                node.Add("matchColorSpace", JValue.FromBool(d.MatchColorSpace));
                node.Add("restoreIcons", JValue.FromBool(d.RestoreIcons));
                node.Add("hostManual", JValue.FromBool(d.HostManual));
                node.Add("createdAt", JValue.FromString(d.CreatedAt.ToString("o", CultureInfo.InvariantCulture)));
                var ips = JValue.NewArray();
                foreach (var ip in d.MatchIps) ips.Add(JValue.FromString(ip));
                node.Add("matchIps", ips);
                devices.Add(node);
            }
            root.Add("devices", devices);

            var global = JValue.NewObject();
            var watch = JValue.NewObject();
            watch.Add("logPath", JValue.FromString(cfg.Watch.LogPath));
            watch.Add("pollMs", JValue.FromInt(cfg.Watch.PollMs));
            watch.Add("startDebounceMs", JValue.FromInt(cfg.Watch.StartDebounceMs));
            watch.Add("stopDebounceMs", JValue.FromInt(cfg.Watch.StopDebounceMs));
            watch.Add("processName", JValue.FromString(cfg.Watch.ProcessName));
            var ports = JValue.NewArray();
            foreach (var port in cfg.Watch.ClientPorts) ports.Add(JValue.FromInt(port));
            watch.Add("clientPorts", ports);
            global.Add("watch", watch);

            var engine = JValue.NewObject();
            engine.Add("autoStart", JValue.FromBool(cfg.Engine.AutoStart));
            engine.Add("bridgeEnabled", JValue.FromBool(cfg.Engine.BridgeEnabled));
            engine.Add("fallbackToClosestMode", JValue.FromBool(cfg.Engine.FallbackToClosestMode));
            engine.Add("autoResolution", JValue.FromBool(cfg.Engine.AutoResolution));
            engine.Add("monitorOff", JValue.FromBool(cfg.Engine.MonitorOff));
            engine.Add("monitorBlankInput", JValue.FromInt(cfg.Engine.MonitorBlankInput));
            global.Add("engine", engine);
            var sunshine = JValue.NewObject();
            sunshine.Add("user", JValue.FromString(cfg.SunshineUser));
            sunshine.Add("secret", JValue.FromString(cfg.SunshineSecret));
            sunshine.Add("locale", JValue.FromString(SunshineApi.NormalizeLocale(cfg.ConsoleLocale)));
            global.Add("sunshine", sunshine);
            root.Add("global", global);
            return root;
        }
    }

    // ------------------------------------------------------------------------
    //  状态快照
    // ------------------------------------------------------------------------
    internal sealed class StatusSnapshot
    {
        public bool Exists;
        public bool ParseOk;
        public DateTimeOffset? UpdatedAt;
        public bool EngineRunning;
        public bool Inflight;
        public bool Locked;
        public bool BridgeAlive;
        public bool BridgeInstalled;
        public bool SunshineFound;
        public bool TaskbarAutoHide;
        public string DeviceName = "";
        public string Mode = "";
        public string SunshinePath = "";
        public string Version = "";
        public string LastEventText = "";
        public DateTimeOffset? LastEventAt;
        public int TextScale = 100;
        public DateTime ReadAt = DateTime.Now;

        public bool IsFresh
        {
            get
            {
                if (!UpdatedAt.HasValue) return false;
                double age = (DateTimeOffset.Now - UpdatedAt.Value).TotalSeconds;
                return age <= 15 && age > -120;
            }
        }

        public static StatusSnapshot Read()
        {
            var snapshot = new StatusSnapshot();
            try
            {
                if (!File.Exists(Paths.StatusPath))
                {
                    return snapshot;
                }
                snapshot.Exists = true;
                string text = File.ReadAllText(Paths.StatusPath, Encoding.UTF8);
                JValue root;
                if (!Json.TryParse(text, out root) || root.Kind != JKind.Object)
                {
                    return snapshot;
                }
                snapshot.ParseOk = true;
                string updated = root.Get("updatedAt").AsString("");
                snapshot.UpdatedAt = ParseTime(updated);
                snapshot.EngineRunning = root.Get("engineRunning").AsBool(false);
                snapshot.Inflight = root.Get("inflight").AsBool(false);
                snapshot.DeviceName = root.Get("deviceName").AsString("");
                snapshot.Mode = root.Get("mode").AsString("");
                snapshot.TextScale = root.Get("textScale").AsInt(100);
                snapshot.TaskbarAutoHide = root.Get("taskbarAutoHide").AsBool(false);
                snapshot.Locked = root.Get("locked").AsBool(false);
                snapshot.BridgeAlive = root.Get("bridgeAlive").AsBool(false);
                snapshot.BridgeInstalled = root.Get("bridgeInstalled").AsBool(false);
                snapshot.SunshinePath = root.Get("sunshinePath").AsString("");
                snapshot.SunshineFound = root.Get("sunshineFound").AsBool(false);
                snapshot.Version = root.Get("version").AsString("");
                var lastEvent = root.Get("lastEvent");
                if (lastEvent != null)
                {
                    snapshot.LastEventText = lastEvent.Get("text").AsString("");
                    snapshot.LastEventAt = ParseTime(lastEvent.Get("at").AsString(""));
                }
            }
            catch (Exception ex)
            {
                Log.Error("读取 status.json 失败", ex);
            }
            return snapshot;
        }

        public static DateTimeOffset? ParseTime(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            try
            {
                DateTimeOffset dto;
                if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out dto))
                {
                    return dto;
                }
                DateTime dt;
                if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                {
                    return new DateTimeOffset(dt);
                }
            }
            catch
            {
            }
            return null;
        }
    }

    // ------------------------------------------------------------------------
    //  引擎进程调用
    // ------------------------------------------------------------------------
    internal sealed class EngineResult
    {
        public bool Started;
        public bool TimedOut;
        public int ExitCode = -1;
        public string StdOut = "";
        public string StdErr = "";
        public string Error = "";
    }

    internal sealed class EngineService
    {
        public string ScriptPath
        {
            get { return Paths.FindEngineScript(); }
        }

        public bool IsInstalled
        {
            get { return Paths.FindEngineScript() != null; }
        }

        public void Run(string actionArgs, Action<EngineResult> callback)
        {
            ThreadPool.QueueUserWorkItem(delegate(object state)
            {
                var result = RunSync(actionArgs);
                Dispatch(delegate
                {
                    try
                    {
                        callback(result);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("引擎回调异常", ex);
                    }
                });
            });
        }

        public void ReadStatus(Action<StatusSnapshot> callback)
        {
            ThreadPool.QueueUserWorkItem(delegate(object state)
            {
                var snapshot = StatusSnapshot.Read();
                Dispatch(delegate
                {
                    try
                    {
                        callback(snapshot);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("状态回调异常", ex);
                    }
                });
            });
        }

        public void FetchModes(Action<List<ModeInfo>, string> callback)
        {
            Run("Modes -Json", delegate(EngineResult r)
            {
                var list = new List<ModeInfo>();
                string error = null;
                if (!r.Started)
                {
                    error = string.IsNullOrEmpty(r.Error) ? "引擎未安装" : "无法启动引擎：" + r.Error;
                }
                else if (r.TimedOut)
                {
                    error = "读取显卡模式超时";
                }
                else if (r.ExitCode != 0 && string.IsNullOrEmpty(r.StdOut))
                {
                    error = "引擎返回错误（退出码 " + r.ExitCode.ToString(CultureInfo.InvariantCulture) + "）";
                }
                else
                {
                    JValue node;
                    if (Json.TryParse(r.StdOut, out node) && node.Kind == JKind.Array)
                    {
                        var seen = new HashSet<string>();
                        foreach (var item in node.Items)
                        {
                            var mode = ModeInfo.Parse(item);
                            if (mode == null) continue;
                            string key = mode.Width.ToString(CultureInfo.InvariantCulture) + "x" +
                                         mode.Height.ToString(CultureInfo.InvariantCulture) + "@" +
                                         mode.Hz.ToString(CultureInfo.InvariantCulture);
                            if (!seen.Add(key)) continue;
                            list.Add(mode);
                        }
                        list.Sort(delegate(ModeInfo a, ModeInfo b)
                        {
                            long pa = (long)a.Width * a.Height;
                            long pb = (long)b.Width * b.Height;
                            if (pa != pb) return pb.CompareTo(pa);
                            if (a.Width != b.Width) return b.Width.CompareTo(a.Width);
                            return b.Hz.CompareTo(a.Hz);
                        });
                    }
                    else if (r.ExitCode != 0)
                    {
                        error = "引擎返回错误（退出码 " + r.ExitCode.ToString(CultureInfo.InvariantCulture) + "）";
                    }
                }
                if (error == null && list.Count == 0) error = "当前显示器没有可用模式";
                try
                {
                    callback(list, error);
                }
                catch (Exception ex)
                {
                    Log.Error("模式列表回调异常", ex);
                }
            });
        }

        private static EngineResult RunSync(string actionArgs)
        {
            var result = new EngineResult();
            string script = Paths.FindEngineScript();
            if (script == null)
            {
                result.Error = "engine-missing";
                return result;
            }
            try
            {
                var psi = new ProcessStartInfo();
                psi.FileName = "powershell.exe";
                psi.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\" -Action " + actionArgs;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.WorkingDirectory = Paths.AppDir;

                Process process;
                using (process = Process.Start(psi))
                {
                    if (process == null)
                    {
                        result.Error = "无法启动 powershell.exe";
                        return result;
                    }
                    result.Started = true;
                    var outBuilder = new StringBuilder();
                    var errBuilder = new StringBuilder();
                    process.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
                    {
                        if (e.Data != null) outBuilder.AppendLine(e.Data);
                    };
                    process.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
                    {
                        if (e.Data != null) errBuilder.AppendLine(e.Data);
                    };
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    if (!process.WaitForExit(30000))
                    {
                        result.TimedOut = true;
                        try
                        {
                            process.Kill();
                        }
                        catch
                        {
                        }
                    }
                    try
                    {
                        process.WaitForExit();
                    }
                    catch
                    {
                    }
                    try
                    {
                        result.ExitCode = process.HasExited ? process.ExitCode : -1;
                    }
                    catch
                    {
                        result.ExitCode = -1;
                    }
                    result.StdOut = outBuilder.ToString();
                    result.StdErr = errBuilder.ToString();
                }
            }
            catch (Exception ex)
            {
                result.Error = ex.Message;
                Log.Error("调用引擎失败：" + actionArgs, ex);
            }
            return result;
        }

        public static void Dispatch(Action action)
        {
            try
            {
                var app = Application.Current;
                if (app != null && app.Dispatcher != null)
                {
                    app.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate
                    {
                        try
                        {
                            action();
                        }
                        catch (Exception ex)
                        {
                            Log.Error("UI 调度异常", ex);
                        }
                    }));
                }
                else
                {
                    action();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Dispatch 失败", ex);
            }
        }
    }

    // ------------------------------------------------------------------------
    //  最近事件（status.lastEvent + engine.log 尾部）
    // ------------------------------------------------------------------------
    internal sealed class EventItem
    {
        public DateTimeOffset At;
        public string Text = "";
        public string TimeLabel = "";

        public static EventItem Create(DateTimeOffset at, string text)
        {
            var item = new EventItem();
            item.At = at;
            item.Text = text;
            try
            {
                if (at.LocalDateTime.Date == DateTime.Today)
                {
                    item.TimeLabel = at.LocalDateTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                }
                else
                {
                    item.TimeLabel = at.LocalDateTime.ToString("MM-dd HH:mm", CultureInfo.InvariantCulture);
                }
            }
            catch
            {
                item.TimeLabel = "--:--";
            }
            return item;
        }
    }

    internal static class EventFeed
    {
        private static readonly Regex StampRegex = new Regex(
            @"^\s*\[?(\d{4}-\d{2}-\d{2}[ T]\d{2}:\d{2}:\d{2}(?:[.,]\d+)?(?:Z|[+-]\d{2}:?\d{2})?)\]?[\s\-\|:]+(?<txt>\S.*)$",
            RegexOptions.Compiled);

        private static readonly Regex TimeRegex = new Regex(
            @"^\s*\[(\d{2}:\d{2}:\d{2})\]\s*(?<txt>\S.*)$",
            RegexOptions.Compiled);

        public static List<EventItem> Read(StatusSnapshot status)
        {
            var list = new List<EventItem>();
            var seen = new HashSet<string>();
            try
            {
                if (status != null && !string.IsNullOrEmpty(status.LastEventText) && IsRelevantEvent(status.LastEventText))
                {
                    DateTimeOffset at = status.LastEventAt.HasValue ? status.LastEventAt.Value : DateTimeOffset.Now;
                    var item = EventItem.Create(at, status.LastEventText.Trim());
                    list.Add(item);
                    seen.Add(item.Text);
                }
            }
            catch
            {
            }

            try
            {
                if (File.Exists(Paths.EngineLogPath))
                {
                    string content = ReadTail(Paths.EngineLogPath, 96 * 1024);
                    if (!string.IsNullOrEmpty(content))
                    {
                        var lines = content.Split('\n');
                        for (int i = lines.Length - 1; i >= 0 && list.Count < 30; i--)
                        {
                            string line = lines[i].TrimEnd('\r');
                            if (line.Length == 0) continue;
                            var match = StampRegex.Match(line);
                            DateTimeOffset at = DateTimeOffset.Now;
                            string text = null;
                            if (match.Success && TryParseStamp(match.Groups[1].Value, out at))
                            {
                                text = match.Groups["txt"].Value.Trim();
                            }
                            else
                            {
                                var timeMatch = TimeRegex.Match(line);
                                if (timeMatch.Success)
                                {
                                    DateTime today = DateTime.Today;
                                    DateTime parsed;
                                    if (DateTime.TryParseExact(timeMatch.Groups[1].Value, "HH:mm:ss", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out parsed))
                                    {
                                        at = new DateTimeOffset(today.AddHours(parsed.Hour).AddMinutes(parsed.Minute).AddSeconds(parsed.Second));
                                        text = timeMatch.Groups["txt"].Value.Trim();
                                    }
                                }
                            }
                            if (text == null || text.Length == 0) continue;
                            if (!IsRelevantEvent(text)) continue;
                            if (text.Length > 160) text = text.Substring(0, 160) + "…";
                            if (!seen.Add(text)) continue;
                            list.Add(EventItem.Create(at, text));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("读取引擎日志失败", ex);
            }

            list.Sort(delegate(EventItem a, EventItem b) { return b.At.CompareTo(a.At); });
            var result = new List<EventItem>();
            for (int i = 0; i < list.Count && result.Count < 6; i++) result.Add(list[i]);
            return result;
        }

        /// <summary>“最近事件”只展示与串流相关的行，过滤掉 StartEngine/内部调试噪音。</summary>
        private static bool IsRelevantEvent(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            if (text.IndexOf("串流", StringComparison.Ordinal) >= 0) return true;
            if (text.IndexOf("BEGIN", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (text.IndexOf("END", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (text.IndexOf("FixIcons", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (text.IndexOf("没有配置设备", StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        private static bool TryParseStamp(string raw, out DateTimeOffset at)
        {
            at = DateTimeOffset.MinValue;
            var parsed = StatusSnapshot.ParseTime(raw);
            if (!parsed.HasValue) return false;
            at = parsed.Value;
            return true;
        }

        private static string ReadTail(string path, int maxBytes)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                long length = stream.Length;
                long start = Math.Max(0, length - maxBytes);
                stream.Seek(start, SeekOrigin.Begin);
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string content = reader.ReadToEnd();
                    if (start > 0)
                    {
                        int newline = content.IndexOf('\n');
                        if (newline >= 0) content = content.Substring(newline + 1);
                    }
                    return content;
                }
            }
        }
    }

    // ------------------------------------------------------------------------
    //  图标
    // ------------------------------------------------------------------------
    internal static class IconHelper
    {
        private static bool _exeTried;
        private static BitmapSource _exeIcon;
        private static bool _appIconTried;
        private static BitmapSource _appIcon;
        private static bool _heroTried;
        private static BitmapSource _hero;

        public static BitmapSource ExeIcon
        {
            get
            {
                if (!_exeTried)
                {
                    _exeTried = true;
                    try
                    {
                        using (var icon = Drawing.Icon.ExtractAssociatedIcon(Paths.ExePath))
                        {
                            if (icon != null) _exeIcon = FromHIcon(icon);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("提取 exe 图标失败", ex);
                    }
                }
                return _exeIcon;
            }
        }

        public static BitmapSource AppIcon
        {
            get
            {
                if (!_appIconTried)
                {
                    _appIconTried = true;
                    try
                    {
                        string ico = Paths.FindAsset("gwen.ico");
                        if (ico != null)
                        {
                            using (var icon = new Drawing.Icon(ico, 48, 48))
                            {
                                _appIcon = FromHIcon(icon);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("读取 gwen.ico 失败：" + ex.Message);
                    }
                    if (_appIcon == null) _appIcon = ExeIcon;
                }
                return _appIcon;
            }
        }

        public static BitmapSource Hero
        {
            get
            {
                if (!_heroTried)
                {
                    _heroTried = true;
                    try
                    {
                        string png = Paths.FindAsset("gwen-512.png");
                        if (png != null)
                        {
                            var image = new BitmapImage();
                            image.BeginInit();
                            image.UriSource = new Uri(png, UriKind.Absolute);
                            image.CacheOption = BitmapCacheOption.OnLoad;
                            image.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                            image.EndInit();
                            image.Freeze();
                            _hero = image;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("读取 gwen-512.png 失败：" + ex.Message);
                    }
                }
                return _hero;
            }
        }

        public static Drawing.Icon TrayIcon()
        {
            try
            {
                string ico = Paths.FindAsset("gwen.ico");
                if (ico != null) return new Drawing.Icon(ico, 32, 32);
            }
            catch
            {
            }
            try
            {
                return Drawing.Icon.ExtractAssociatedIcon(Paths.ExePath);
            }
            catch
            {
            }
            return null;
        }

        private static BitmapSource FromHIcon(Drawing.Icon icon)
        {
            var source = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            source.Freeze();
            return source;
        }
    }

    // ------------------------------------------------------------------------
    //  Sunshine 服务 / 配对 API
    // ------------------------------------------------------------------------
    internal static class SunshineApi
    {
        public const string DefaultConsoleUrl = "https://localhost:47990/";

        static SunshineApi()
        {
            try
            {
                // 只为本机自签名证书放行；软件只访问 localhost。
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                try { ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11; } catch { }
                // 新版 Sunshine 可能只开 TLS 1.3（数值 12288，.NET 4.8.1 才认识，老系统上会抛异常）。
                try { ServicePointManager.SecurityProtocol |= (SecurityProtocolType)12288; } catch { }
            }
            catch
            {
            }
        }

        public static string ConsoleUrl
        {
            get
            {
                string env = Environment.GetEnvironmentVariable("GWEN_CONSOLE_URL");
                return string.IsNullOrEmpty(env) ? DefaultConsoleUrl : env.Trim();
            }
        }

        public static string Origin
        {
            get
            {
                try
                {
                    var uri = new Uri(ConsoleUrl);
                    return uri.Scheme + "://" + uri.Host + (uri.IsDefaultPort ? "" : ":" + uri.Port.ToString(CultureInfo.InvariantCulture));
                }
                catch
                {
                    return "https://localhost:47990";
                }
            }
        }

        public static string BuildBasicHeader(string user, string password)
        {
            return "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(user + ":" + password));
        }

        public static string GetClientsList(string authHeader)
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(Origin + "/api/clients/list");
                request.Method = "GET";
                request.Timeout = 8000;
                if (!string.IsNullOrEmpty(authHeader)) request.Headers["Authorization"] = authHeader;
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    return "HTTP " + ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + "\n" + reader.ReadToEnd();
                }
            }
            catch (WebException webEx)
            {
                var response = webEx.Response as HttpWebResponse;
                if (response != null)
                {
                    try
                    {
                        using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8)) return "HTTP " + ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + "\n" + reader.ReadToEnd();
                    }
                    catch { }
                }
                return "请求失败：" + webEx.Message;
            }
            catch (Exception ex)
            {
                return "请求失败：" + ex.Message;
            }
        }

        /// <summary>已配对客户端数量（控制台网页里配对成功时数量会增加）。</summary>
        public static bool TryGetClientCount(string authHeader, out int count)
        {
            count = -1;
            try
            {
                string raw = GetClientsList(authHeader);
                int nl = raw.IndexOf('\n');
                string body = nl >= 0 ? raw.Substring(nl + 1) : "";
                JValue node;
                if (!Json.TryParse(body, out node) || node.Kind != JKind.Object) return false;
                var certs = node.Get("named_certs");
                if (certs == null || certs.Kind != JKind.Array) return false;
                count = certs.AsList().Count;
                return true;
            }
            catch (Exception ex)
            {
                Log.Warn("读取 Sunshine 客户端数量失败：" + ex.Message);
                return false;
            }
        }

        // ------------------------------ 配置 / 重启 / 就绪等待 ------------------------------

        /// <summary>把界面语言归一化成 Sunshine 认识的两个值：zh / en。</summary>
        public static string NormalizeLocale(string value)
        {
            if (string.IsNullOrEmpty(value)) return "zh";
            string v = value.Trim().ToLowerInvariant();
            if (v.StartsWith("zh", StringComparison.Ordinal)) return "zh";
            if (v.StartsWith("en", StringComparison.Ordinal)) return "en";
            return "zh";
        }

        private static HttpWebRequest CreateRequest(string path, string method, string authHeader, int timeoutMs)
        {
            var request = (HttpWebRequest)WebRequest.Create(Origin + path);
            request.Method = method;
            request.Timeout = timeoutMs;
            request.ReadWriteTimeout = timeoutMs;
            request.KeepAlive = false;
            request.Proxy = null;
            if (!string.IsNullOrEmpty(authHeader))
            {
                request.Headers["Authorization"] = authHeader;
            }
            return request;
        }

        /// <summary>GET 一个 JSON 接口。返回 false 表示网络层失败（此时 status 可能是 0，或 401 等 HTTP 状态）。</summary>
        public static bool TryGetJson(string authHeader, string path, out JValue node, out int status, out string error)
        {
            node = null;
            status = 0;
            error = "";
            try
            {
                var request = CreateRequest(path, "GET", authHeader, 8000);
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    status = (int)response.StatusCode;
                    using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    {
                        string text = reader.ReadToEnd();
                        if (Json.TryParse(text, out node)) return true;
                        error = "响应不是 JSON";
                        return false;
                    }
                }
            }
            catch (WebException webEx)
            {
                var response = webEx.Response as HttpWebResponse;
                if (response != null)
                {
                    status = (int)response.StatusCode;
                    try
                    {
                        using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8)) error = reader.ReadToEnd();
                    }
                    catch
                    {
                    }
                    return false;
                }
                error = webEx.Message;
                return false;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static bool PostJson(string authHeader, string path, string bodyJson, out int status, out string error)
        {
            status = 0;
            error = "";
            try
            {
                var request = CreateRequest(path, "POST", authHeader, 10000);
                request.ContentType = "application/json";
                byte[] body = Encoding.UTF8.GetBytes(bodyJson == null ? "{}" : bodyJson);
                request.ContentLength = body.Length;
                using (var stream = request.GetRequestStream())
                {
                    stream.Write(body, 0, body.Length);
                }
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    status = (int)response.StatusCode;
                    return status >= 200 && status < 300;
                }
            }
            catch (WebException webEx)
            {
                var response = webEx.Response as HttpWebResponse;
                if (response != null)
                {
                    status = (int)response.StatusCode;
                    try
                    {
                        using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8)) error = reader.ReadToEnd();
                    }
                    catch
                    {
                    }
                    return false;
                }
                error = webEx.Message;
                return false;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 读 Sunshine 当前界面语言。这个接口不需要登录，所以也用来判断
        /// Sunshine 网页服务是否已经启动完成。
        /// </summary>
        public static bool TryGetConfigLocale(out string locale)
        {
            locale = "";
            try
            {
                var request = CreateRequest("/api/configLocale", "GET", "", 3000);
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    string text = reader.ReadToEnd();
                    JValue node;
                    if (!Json.TryParse(text, out node)) return false;
                    locale = node.Get("locale").AsString("");
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>阻塞等待 Sunshine 网页接口就绪（首次启动通常需要 20–30 秒）。</summary>
        public static bool WaitForReady(int timeoutMs)
        {
            var deadline = DateTime.UtcNow.AddMilliseconds(Math.Max(1500, timeoutMs));
            while (DateTime.UtcNow < deadline)
            {
                string locale;
                if (TryGetConfigLocale(out locale)) return true;
                Thread.Sleep(400);
            }
            return false;
        }

        public static bool TryGetConfig(string authHeader, out JValue config, out int status)
        {
            JValue node;
            string error;
            bool ok = TryGetJson(authHeader, "/api/config", out node, out status, out error);
            config = node;
            return ok && node != null && node.Kind == JKind.Object && status == 200;
        }

        /// <summary>
        /// POST /api/config。注意：Sunshine 会用提交的 JSON 整体覆盖配置文件，
        /// 所以必须提交完整配置（BuildConfigBody 负责去掉只读字段再补上要改的项）。
        /// </summary>
        public static bool PostConfig(string authHeader, string bodyJson, out int status, out string error)
        {
            return PostJson(authHeader, "/api/config", bodyJson, out status, out error);
        }

        public static bool RestartSunshine(string authHeader, out int status, out string error)
        {
            return PostJson(authHeader, "/api/restart", "{}", out status, out error);
        }

        /// <summary>
        /// 由 /api/config 的完整结果生成回写用的 JSON：
        /// 去掉 platform/status/version 等只读字段；强制写入界面语言；
        /// disableTray 为 true 时强制 system_tray=disabled（只保留串流助手一个托盘图标）。
        /// </summary>
        public static string BuildConfigBody(JValue config, string locale, bool disableTray)
        {
            var root = JValue.NewObject();
            if (config != null && config.Kind == JKind.Object && config.Props != null)
            {
                foreach (var pair in config.Props)
                {
                    if (pair.Key == "platform" || pair.Key == "status" || pair.Key == "version") continue;
                    if (pair.Key == "locale" || pair.Key == "system_tray") continue;
                    root.Add(pair.Key, pair.Value);
                }
            }
            root.Add("locale", JValue.FromString(NormalizeLocale(locale)));
            if (disableTray) root.Add("system_tray", JValue.FromString("disabled"));
            return Json.Serialize(root);
        }

        /// <summary>取最近一次配对的客户端名字（控制台配对页里填的手机名），用作保存设备时的默认名称。</summary>
        public static bool TryGetNewestClientName(string authHeader, out string name)
        {
            name = "";
            try
            {
                JValue node;
                int status;
                string error;
                if (!TryGetJson(authHeader, "/api/clients/list", out node, out status, out error)) return false;
                var certs = node.Get("named_certs").AsList();
                for (int i = certs.Count - 1; i >= 0; i--)
                {
                    string candidate = certs[i].Get("name").AsString("");
                    if (!string.IsNullOrEmpty(candidate))
                    {
                        name = candidate.Trim();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Log.Warn("读取 Sunshine 客户端名称失败：" + ex.Message);
                return false;
            }
        }

        /// <summary>Sunshine 里一个“等待输入 PIN”的配对请求。</summary>
        internal sealed class PendingPairing
        {
            public string Id = "";
            public string Name = "";
            public string Address = "";
        }

        /// <summary>GET /api/pin：当前正在等待 PIN 的配对请求（手机点了电脑之后会出现在这里）。</summary>
        public static bool TryGetPendingPairings(string authHeader, out List<PendingPairing> list)
        {
            list = new List<PendingPairing>();
            try
            {
                JValue node;
                int status;
                string error;
                if (!TryGetJson(authHeader, "/api/pin", out node, out status, out error)) return false;
                foreach (var item in node.Get("pairings").AsList())
                {
                    var pending = new PendingPairing();
                    pending.Id = item.Get("id").AsString("");
                    pending.Name = item.Get("name").AsString("");
                    pending.Address = item.Get("address").AsString("");
                    list.Add(pending);
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Warn("读取 Sunshine 待配对请求失败：" + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 首次使用：在浏览器里注册 Sunshine 后台账号（无账号时 /api/password 直接创建）。
        /// </summary>
        public static bool RegisterAccount(string user, string password, out int status, out string error)
        {
            string body = "{\"newUsername\":\"" + JsonEscape(user) + "\",\"newPassword\":\"" + JsonEscape(password) +
                          "\",\"confirmNewPassword\":\"" + JsonEscape(password) + "\"}";
            return PostJson("", "/api/password", body, out status, out error);
        }

        internal static string JsonEscape(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            var sb = new StringBuilder(value.Length + 8);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }
        /// <summary>POST /api/pin。返回 false 表示需要重新登录（401）；error 为其它错误描述。</summary>
        public static bool PostPin(string authHeader, string pin, string name, out bool paired, out int httpStatus, out string responseBody, out string error)
        {
            paired = false;
            httpStatus = 0;
            responseBody = "";
            error = "";
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(Origin + "/api/pin");
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Timeout = 8000;
                request.ReadWriteTimeout = 8000;
                if (!string.IsNullOrEmpty(authHeader))
                {
                    request.Headers["Authorization"] = authHeader;
                }
                // Sunshine requires a non-empty device name: /api/pin {"pin":"1234","name":"iPhone"}
                byte[] body = Encoding.UTF8.GetBytes("{\"pin\":\"" + JsonEscape(pin) + "\",\"name\":\"" + JsonEscape(name) + "\"}");
                request.ContentLength = body.Length;
                using (var stream = request.GetRequestStream())
                {
                    stream.Write(body, 0, body.Length);
                }
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    string text = reader.ReadToEnd();
                    httpStatus = (int)response.StatusCode;
                    responseBody = text;
                    JValue node;
                    if (Json.TryParse(text, out node))
                    {
                        paired = node.Get("status").AsBool(false);
                    }
                    return true;
                }
            }
            catch (WebException webEx)
            {
                var response = webEx.Response as HttpWebResponse;
                if (response != null)
                {
                    httpStatus = (int)response.StatusCode;
                    try
                    {
                        using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8)) responseBody = reader.ReadToEnd();
                    }
                    catch { }
                }
                if (response != null && response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    error = "auth";
                    return false;
                }
                error = webEx.Message;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return true;
            }
        }
    }
    // ------------------------------------------------------------------------
    //  开机自启
    // ------------------------------------------------------------------------
    internal static class AutoRun
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "Gwen Stream Assistant";
        private const string LegacyValueName = "Gwen Picture Assistant";

        public static bool IsEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKey))
                {
                    if (key == null) return false;
                    return !string.IsNullOrEmpty(key.GetValue(ValueName) as string) ||
                           !string.IsNullOrEmpty(key.GetValue(LegacyValueName) as string);
                }
            }
            catch (Exception ex)
            {
                Log.Error("读取开机自启失败", ex);
                return false;
            }
        }

        public static void SetEnabled(bool enabled)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;
                    if (enabled)
                    {
                        key.DeleteValue(LegacyValueName, false);
                        key.SetValue(ValueName, "\"" + Paths.ExePath + "\"", RegistryValueKind.String);
                    }
                    else
                    {
                        key.DeleteValue(ValueName, false);
                        key.DeleteValue(LegacyValueName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("写入开机自启失败", ex);
            }
        }
    }

    // ------------------------------------------------------------------------
    //  安装 / 卸载入口（找不到安装包时优雅提示）
    // ------------------------------------------------------------------------
    internal static class SetupHelper
    {
        public static string FindInstaller()
        {
            return FindCandidate(new string[]
            {
                Path.Combine(Paths.InstallRoot, "GwenSetup.exe"),
                Path.Combine(Paths.InstallRoot, "setup.exe"),
                Path.Combine(Paths.InstallRoot, "install.ps1"),
                Path.Combine(Paths.AppDir, "GwenSetup.exe"),
                Path.Combine(Paths.AppDir, "install.ps1")
            }, new string[] { "dist", "installer", "build" }, new string[] { "GwenSetup.exe", "setup.exe", "install.ps1", "Install-Gwen.ps1" });
        }

        public static string FindUninstaller()
        {
            return FindCandidate(new string[]
            {
                Path.Combine(Paths.InstallRoot, "Uninstall.exe"),
                Path.Combine(Paths.InstallRoot, "uninstall.ps1"),
                Path.Combine(Paths.AppDir, "uninstall.ps1")
            }, new string[] { "dist", "installer", "build" }, new string[] { "Uninstall.exe", "uninstall.ps1", "Uninstall-Gwen.exe" });
        }

        private static string FindCandidate(string[] direct, string[] folders, string[] names)
        {
            try
            {
                for (int i = 0; i < direct.Length; i++)
                {
                    if (File.Exists(direct[i])) return direct[i];
                }
                var dir = new DirectoryInfo(Paths.AppDir);
                for (int level = 0; level < 5 && dir != null; level++)
                {
                    for (int f = 0; f < folders.Length; f++)
                    {
                        for (int n = 0; n < names.Length; n++)
                        {
                            string candidate = Path.Combine(Path.Combine(dir.FullName, folders[f]), names[n]);
                            if (File.Exists(candidate)) return candidate;
                        }
                    }
                    dir = dir.Parent;
                }
            }
            catch
            {
            }
            return null;
        }

        /// <summary>启动安装包；返回空字符串表示成功，否则为错误提示。</summary>
        public static string LaunchInstaller()
        {
            string installer = FindInstaller();
            if (installer == null) return "未找到安装包（GwenSetup.exe / install.ps1）";
            return LaunchElevated(installer);
        }

        public static string LaunchUninstaller()
        {
            string uninstaller = FindUninstaller();
            if (uninstaller == null) return "未找到卸载程序（Uninstall.exe / uninstall.ps1）";
            return LaunchElevated(uninstaller);
        }

        private static string LaunchElevated(string path)
        {
            try
            {
                var info = new ProcessStartInfo();
                if (path.EndsWith(".ps1", StringComparison.OrdinalIgnoreCase))
                {
                    info.FileName = "powershell.exe";
                    info.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + path + "\"";
                }
                else
                {
                    info.FileName = path;
                }
                info.UseShellExecute = true;
                info.Verb = "runas";
                Process.Start(info);
                return "";
            }
            catch (Exception ex)
            {
                Log.Error("启动安装程序失败", ex);
                return "启动失败：" + ex.Message;
            }
        }
    }

    // ------------------------------------------------------------------------
    //  页面接口
    // ------------------------------------------------------------------------
    internal interface IAppPage
    {
        UIElement View { get; }
        void OnStatus(StatusSnapshot status);
        void OnActivated();
        /// <summary>离开页面前调用；返回 false 表示取消本次导航。</summary>
        bool OnLeaving();
    }

    // ------------------------------------------------------------------------
    //  概览页
    // ------------------------------------------------------------------------
    internal sealed class OverviewPage : IAppPage
    {
        private readonly MainWindow _host;
        private readonly AppConfig _config;
        private readonly ConfigService _configService;
        private readonly EngineService _engine;

        private readonly MetricPill _enginePill;
        private readonly MetricPill _resolutionPill;
        private readonly MetricPill _scalePill;
        private readonly MetricPill _bridgePill;
        private readonly StackPanel _eventsPanel;
        private readonly TextBlock _versionValue;
        private readonly TextBlock _deviceValue;
        private readonly TextBlock _updatedValue;

        private readonly Button _simulateButton;
        private readonly Button _endRestoreButton;
        private readonly Button _headerGuideButton;
        private readonly Button _installButton;
        private readonly Border _emptyDeviceHint;
        private readonly MetricPill _sunshinePill;
        private readonly Border _sunshineWarnBar;
        private Border _accountBanner;
        private TextBlock _sunshineWarnText;
        private StackPanel _sunshineRetryButtons;
        private TextBlock _modeLine;
        private GwenToggle _autoResolutionToggle;
        private GwenToggle _monitorOffToggle;
        private Button _pairPageButton;
        private Button _pairLoginButton;
        private TextBlock _pairResult;
        private TextBlock _pairStatusText;

        private readonly Grid _root;
        private string _eventSignature = "";
        private bool _busy;

        public OverviewPage(MainWindow host, AppConfig config, ConfigService configService, EngineService engine)
        {
            _host = host;
            _config = config;
            _configService = configService;
            _engine = engine;
            _host.SunshineChanged += OnSunshineChanged;

            _enginePill = new MetricPill("引擎");
            _resolutionPill = new MetricPill("当前分辨率");
            _scalePill = new MetricPill("文本缩放");
            _bridgePill = new MetricPill("桥接");
            _sunshinePill = new MetricPill("Sunshine");

            _eventsPanel = new StackPanel();
            _versionValue = Ui.T("—", 11.5, Palette.SubBrush, FontWeights.Normal);
            _deviceValue = Ui.T("—", 11.5, Palette.SubBrush, FontWeights.Normal);
            _updatedValue = Ui.T("—", 11.5, Palette.SubBrush, FontWeights.Normal);

            _simulateButton = Theme.SecondaryButton("手动切换一次（测试）");
            _simulateButton.MinWidth = 150;
            _simulateButton.Click += delegate { DoApply(); };

            _endRestoreButton = Theme.DangerButton("结束并还原");
            _endRestoreButton.MinWidth = 112;
            _endRestoreButton.IsEnabled = false;
            _endRestoreButton.Click += delegate { DoRestore(); };

            _headerGuideButton = Theme.PrimaryButton("打开使用指南");
            _headerGuideButton.MinWidth = 112;
            _headerGuideButton.Click += delegate { _host.NavigateToGuide(); };

            _installButton = MakeActionButton(Glyph.Download, "安装或修复", delegate
            {
                string error = SetupHelper.LaunchInstaller();
                if (string.IsNullOrEmpty(error)) _host.ShowToast("已启动安装程序", false);
                else _host.ShowToast(error, true);
            });
            var hero = BuildHero();
            var statusCard = BuildStatusCard();
            var pairingCard = BuildPairingCard();
            var eventsCard = BuildEventsCard();
            _accountBanner = BuildAccountBanner();
            _sunshineWarnBar = BuildSunshineWarnBar();
            var leftColumn = Ui.V(14, statusCard, pairingCard, eventsCard);

            var infoCard = BuildInfoCard();
            var rightColumn = Ui.V(14, infoCard);

            var columns = new Grid();
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(336) });
            columns.Children.Add(leftColumn);
            Grid.SetColumn(rightColumn, 2);
            rightColumn.VerticalAlignment = VerticalAlignment.Top;
            columns.Children.Add(rightColumn);

            var content = new StackPanel();
            content.Margin = new Thickness(0, 4, 0, 24);
            content.Children.Add(hero);
            content.Children.Add(_accountBanner);
            content.Children.Add(_sunshineWarnBar);
            _emptyDeviceHint = BuildEmptyDeviceHint();
            content.Children.Add(_emptyDeviceHint);
            var spacer = new Border { Height = 14 };
            content.Children.Add(spacer);
            content.Children.Add(columns);

            _root = new Grid();
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _root.Margin = new Thickness(24, 0, 24, 0);
            var header = Ui.PageHeader("概览", "实时状态", _headerGuideButton);
            _root.Children.Add(header);
            var scroll = Ui.Scroll(content);
            Grid.SetRow(scroll, 1);
            _root.Children.Add(scroll);
            UpdateSunshineUi();
        }

        public UIElement View
        {
            get { return _root; }
        }

        // ------------------------------ 构建界面 ------------------------------

        private Border BuildHero()
        {
            var outer = new Border();
            outer.CornerRadius = new CornerRadius(14);
            outer.Padding = new Thickness(1);
            outer.Background = Palette.MakeGradient(
                Color.FromArgb(0xB4, 0x4A, 0x8F, 0xE7),
                Color.FromArgb(0x66, 0x7A, 0x6B, 0xE8));

            var inner = new Border();
            inner.CornerRadius = new CornerRadius(13);
            inner.Background = Palette.HeroFill;
            inner.Padding = new Thickness(24, 22, 24, 22);

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var left = new StackPanel();
            left.VerticalAlignment = VerticalAlignment.Center;

            var eyebrow = new StackPanel();
            eyebrow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            var eyebrowDot = new Border { Width = 5, Height = 5, CornerRadius = new CornerRadius(2.5), Background = Palette.AccentBrush, VerticalAlignment = VerticalAlignment.Center };
            eyebrow.Children.Add(eyebrowDot);
            var eyebrowText = Ui.T("GWEN · 桌面串流", 10.5, Palette.SubBrush, FontWeights.SemiBold);
            eyebrowText.Margin = new Thickness(7, 0, 0, 0);
            eyebrow.Children.Add(eyebrowText);
            left.Children.Add(eyebrow);

            var title = Ui.T("串流模式", 22, Palette.TextBrush, FontWeights.SemiBold);
            title.Margin = new Thickness(0, 10, 0, 0);
            left.Children.Add(title);

            var desc = Ui.Wrap(Ui.T("手机开始串流时，自动把电脑切到这台手机的分辨率、放大文字；断开后原样还原（包括桌面图标位置）。", 12.5, Palette.SubBrush, FontWeights.Normal));
            desc.Margin = new Thickness(0, 8, 0, 0);
            desc.MaxWidth = 560;
            desc.HorizontalAlignment = HorizontalAlignment.Left;
            left.Children.Add(desc);

            _modeLine = Ui.Wrap(Ui.T("正在读取状态…", 11.5, Palette.WeakBrush, FontWeights.Normal));
            _modeLine.Margin = new Thickness(0, 10, 0, 0);
            _modeLine.MaxWidth = 560;
            _modeLine.HorizontalAlignment = HorizontalAlignment.Left;
            left.Children.Add(_modeLine);

            var autoRow = new StackPanel();
            autoRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            autoRow.Margin = new Thickness(0, 12, 0, 0);
            var autoLabel = Ui.T("自适应分辨率", 11.5, Palette.TextBrush, FontWeights.Medium);
            autoLabel.VerticalAlignment = VerticalAlignment.Center;
            autoRow.Children.Add(autoLabel);
            _autoResolutionToggle = new GwenToggle();
            _autoResolutionToggle.IsChecked = _config.Engine.AutoResolution;
            _autoResolutionToggle.Margin = new Thickness(10, 0, 0, 0);
            _autoResolutionToggle.VerticalAlignment = VerticalAlignment.Center;
            _autoResolutionToggle.Checked += delegate { SetAutoResolution(true); };
            _autoResolutionToggle.Unchecked += delegate { SetAutoResolution(false); };
            autoRow.Children.Add(_autoResolutionToggle);
            var autoHint = Ui.T("开启：串流时自动切到手机分辨率；关闭：保持电脑当前分辨率（不改字号/任务栏/图标）", 10.5, Palette.WeakBrush, FontWeights.Normal);
            autoHint.Margin = new Thickness(10, 0, 0, 0);
            autoHint.VerticalAlignment = VerticalAlignment.Center;
            autoHint.TextTrimming = TextTrimming.CharacterEllipsis;
            autoHint.MaxWidth = 470;
            autoRow.Children.Add(autoHint);
            left.Children.Add(autoRow);

            var monitorRow = new StackPanel();
            monitorRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            monitorRow.Margin = new Thickness(0, 8, 0, 0);
            var monitorLabel = Ui.T("串流时关闭电脑显示器", 11.5, Palette.TextBrush, FontWeights.Medium);
            monitorLabel.VerticalAlignment = VerticalAlignment.Center;
            monitorRow.Children.Add(monitorLabel);
            _monitorOffToggle = new GwenToggle();
            _monitorOffToggle.IsChecked = _config.Engine.MonitorOff;
            _monitorOffToggle.Margin = new Thickness(10, 0, 0, 0);
            _monitorOffToggle.VerticalAlignment = VerticalAlignment.Center;
            _monitorOffToggle.Checked += delegate { SetMonitorOff(true); };
            _monitorOffToggle.Unchecked += delegate { SetMonitorOff(false); };
            monitorRow.Children.Add(_monitorOffToggle);
            var monitorHint = Ui.T("开启：串流期间把显示器切到空闲输入口（屏幕变黑，串流和手机操作都不受影响）；关闭：屏幕保持常亮", 10.5, Palette.WeakBrush, FontWeights.Normal);
            monitorHint.Margin = new Thickness(10, 0, 0, 0);
            monitorHint.VerticalAlignment = VerticalAlignment.Center;
            monitorHint.TextTrimming = TextTrimming.CharacterEllipsis;
            monitorHint.MaxWidth = 470;
            monitorRow.Children.Add(monitorHint);
            left.Children.Add(monitorRow);

            grid.Children.Add(left);

            var icon = BuildHeroIcon();
            icon.HorizontalAlignment = HorizontalAlignment.Right;
            icon.VerticalAlignment = VerticalAlignment.Center;
            icon.Margin = new Thickness(20, 0, 0, 0);
            Grid.SetColumn(icon, 1);
            grid.Children.Add(icon);

            inner.Child = grid;
            outer.Child = inner;
            return outer;
        }

        private FrameworkElement BuildHeroIcon()
        {
            var holder = new Border();
            holder.Width = 120;
            holder.Height = 120;
            holder.CornerRadius = new CornerRadius(24);
            holder.Background = Palette.TransparentBrush;
            holder.Effect = Ui.Shadow(38, 0, 0.55, Palette.Accent);
            holder.Clip = new RectangleGeometry(new Rect(0, 0, 120, 120), 24, 24);

            var source = IconHelper.Hero;
            if (source != null)
            {
                var image = new Image();
                image.Source = source;
                image.Stretch = Stretch.UniformToFill;
                image.Width = 120;
                image.Height = 120;
                holder.Child = image;
                return holder;
            }
            var fallback = new Border();
            fallback.Width = 120;
            fallback.Height = 120;
            fallback.CornerRadius = new CornerRadius(24);
            fallback.Background = Palette.MakeGradient(Palette.Accent, Palette.Accent2);
            var letter = Ui.T("G", 44, Palette.WhiteBrush, FontWeights.SemiBold);
            letter.HorizontalAlignment = HorizontalAlignment.Center;
            letter.VerticalAlignment = VerticalAlignment.Center;
            fallback.Child = letter;
            return fallback;
        }

        private Border BuildEmptyDeviceHint()
        {
            var card = new Border();
            card.CornerRadius = new CornerRadius(12);
            card.Background = Palette.MakeBrush(0x12, 0x4A, 0x8F, 0xE7);
            card.BorderBrush = Palette.MakeBrush(0x3D, 0x4A, 0x8F, 0xE7);
            card.BorderThickness = new Thickness(1);
            card.Padding = new Thickness(16, 12, 16, 12);
            card.Margin = new Thickness(0, 14, 0, 0);
            card.Visibility = Visibility.Collapsed;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var text = Ui.Wrap(Ui.T("还没有设备：手机配对成功后，软件会弹窗让你把当前手机保存成一台设备（填一次参数即可）。", 12, Palette.SubBrush, FontWeights.Normal));
            text.VerticalAlignment = VerticalAlignment.Center;
            text.MaxWidth = 540;
            grid.Children.Add(text);
            card.Child = grid;
            return card;
        }

        private void UpdateDeviceHint()
        {
            if (_emptyDeviceHint == null) return;
            _emptyDeviceHint.Visibility = _config.Devices.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private Border BuildStatusCard()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var row1 = new Grid();
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row1.Children.Add(_enginePill);
            Grid.SetColumn(_resolutionPill, 2);
            row1.Children.Add(_resolutionPill);
            Grid.SetColumn(_scalePill, 4);
            row1.Children.Add(_scalePill);
            grid.Children.Add(row1);

            var row2 = new Grid();
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row2.Children.Add(_bridgePill);
            Grid.SetColumn(_sunshinePill, 2);
            row2.Children.Add(_sunshinePill);
            Grid.SetRow(row2, 2);
            grid.Children.Add(row2);

            return Ui.Card("当前状态", "实时状态", grid);
        }

        private Border BuildSunshineWarnBar()
        {
            var bar = new Border();
            bar.CornerRadius = new CornerRadius(12);
            bar.Background = Palette.WarnBgBrush;
            bar.BorderBrush = Palette.WarnBorderBrush;
            bar.BorderThickness = new Thickness(1);
            bar.Padding = new Thickness(16, 12, 16, 12);
            bar.Margin = new Thickness(0, 14, 0, 0);
            bar.Visibility = Visibility.Collapsed;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var texts = new StackPanel();
            texts.Orientation = System.Windows.Controls.Orientation.Horizontal;
            var icon = Ui.Glyph(Glyph.Warning, 13, Palette.WarningBrush);
            icon.Margin = new Thickness(0, 1, 8, 0);
            texts.Children.Add(icon);
            _sunshineWarnText = Ui.T("Sunshine 没在运行", 12, Palette.WarningBrush, FontWeights.SemiBold);
            texts.Children.Add(_sunshineWarnText);
            grid.Children.Add(texts);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            var retry = Theme.SmallPrimaryButton("重试");
            retry.MinWidth = 72;
            retry.Click += delegate
            {
                Ui.Busy(retry, "启动中…");
                _host.RetrySunshine(delegate(bool running)
                {
                    Ui.Unbusy(retry);
                    if (running) _host.ShowToast("Sunshine 已启动", false);
                    else _host.ShowToast("Sunshine 启动失败，请尝试以管理员身份启动", true);
                });
            };
            var elevate = Theme.SmallButton("以管理员身份启动");
            elevate.Margin = new Thickness(8, 0, 0, 0);
            elevate.Click += delegate { _host.StartSunshineElevated(); };
            buttons.Children.Add(retry);
            buttons.Children.Add(elevate);
            _sunshineRetryButtons = buttons;
            Grid.SetColumn(buttons, 1);
            grid.Children.Add(buttons);
            bar.Child = grid;
            return bar;
        }

        private Border BuildAccountBanner()
        {
            var bar = new Border();
            bar.CornerRadius = new CornerRadius(12);
            bar.Background = Palette.MakeBrush(0x18, 0x4A, 0x8F, 0xE7);
            bar.BorderBrush = Palette.MakeBrush(0x55, 0x4A, 0x8F, 0xE7);
            bar.BorderThickness = new Thickness(1);
            bar.Padding = new Thickness(16, 12, 16, 12);
            bar.Margin = new Thickness(0, 14, 0, 0);
            bar.Visibility = Visibility.Collapsed;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var texts = new StackPanel();
            texts.Children.Add(Ui.T("还没有注册 Sunshine 后台账号", 12, Palette.TextBrush, FontWeights.SemiBold));
            var sub = Ui.Wrap(Ui.T("配对手机和修改串流设置都需要它，只在本机注册一次；已经注册过就点「登录」。", 11, Palette.SubBrush, FontWeights.Normal));
            sub.Margin = new Thickness(0, 4, 0, 0);
            sub.MaxWidth = 520;
            texts.Children.Add(sub);
            grid.Children.Add(texts);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.VerticalAlignment = VerticalAlignment.Center;
            var register = Theme.SmallPrimaryButton("注册账号");
            register.MinWidth = 92;
            register.Click += delegate { _host.ShowSunshineRegister(); };
            var login = Theme.SmallButton("登录");
            login.MinWidth = 72;
            login.Margin = new Thickness(8, 0, 0, 0);
            login.Click += delegate
            {
                _host.ShowSunshineLogin(delegate(bool ok)
                {
                    UpdateSunshineUi();
                    if (ok) _host.RefreshConsoleIfReady();
                });
            };
            buttons.Children.Add(register);
            buttons.Children.Add(login);
            Grid.SetColumn(buttons, 1);
            grid.Children.Add(buttons);
            bar.Child = grid;
            return bar;
        }

        private void UpdateSunshineUi()
        {
            try
            {
                bool running = _host.SunshineRunning;
                bool starting = _host.SunshineStarting;
                if (_sunshinePill != null)
                {
                    if (running) _sunshinePill.Set("运行中", Palette.Success);
                    else if (starting) _sunshinePill.Set("启动中", Palette.Accent);
                    else _sunshinePill.Set("已停止", Palette.TextWeak);
                }
                if (_sunshineWarnBar != null) _sunshineWarnBar.Visibility = running ? Visibility.Collapsed : Visibility.Visible;
                if (_accountBanner != null) _accountBanner.Visibility = string.IsNullOrEmpty(_host.GetSunshineAuthHeader()) ? Visibility.Visible : Visibility.Collapsed;
                if (_sunshineWarnText != null) _sunshineWarnText.Text = starting ? "Sunshine 正在启动（首次约 20–30 秒）…" : "Sunshine 没在运行";
                if (_sunshineRetryButtons != null) _sunshineRetryButtons.Visibility = starting ? Visibility.Collapsed : Visibility.Visible;
                if (_pairLoginButton != null) _pairLoginButton.Visibility = string.IsNullOrEmpty(_host.GetSunshineAuthHeader()) ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                Log.Error("刷新 Sunshine 状态失败", ex);
            }
        }

        /// <summary>主窗口切换 “启动中/运行中/已停止” 时刷新概览上关于 Sunshine 的显示。</summary>
        internal void RefreshSunshineRunningUi()
        {
            UpdateSunshineUi();
        }

                private Border BuildPairingCard()
        {
            var stack = new StackPanel();
            var step = Ui.Wrap(Ui.T("① 手机（Moonlight / VoidLink）里点这台电脑，手机屏幕会显示 4 位 PIN  →  ② 点下面的「打开配对页」  →  ③ 在配对页里选中你的手机、输入这 4 位 PIN，点发送。配对成功后软件会自动弹窗，让你把当前手机保存成设备。", 11.5, Palette.SubBrush, FontWeights.Normal));
            step.Margin = new Thickness(0, 0, 0, 14);
            step.MaxWidth = 580;
            stack.Children.Add(step);

            var buttonsRow = new StackPanel();
            buttonsRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            _pairPageButton = Theme.PrimaryButton("打开配对页");
            _pairPageButton.MinWidth = 128;
            _pairPageButton.Height = 40;
            _pairPageButton.Click += delegate { _host.NavigateToConsolePin(); };
            buttonsRow.Children.Add(_pairPageButton);

            _pairLoginButton = Theme.LinkButton("登录 Sunshine 后台");
            _pairLoginButton.Margin = new Thickness(14, 0, 0, 0);
            _pairLoginButton.VerticalAlignment = VerticalAlignment.Center;
            _pairLoginButton.Click += delegate
            {
                _host.ShowSunshineLogin(delegate(bool ok)
                {
                    if (!ok) return;
                    UpdateSunshineUi();
                    _host.RefreshConsoleIfReady();
                });
            };
            buttonsRow.Children.Add(_pairLoginButton);
            stack.Children.Add(buttonsRow);

            var hint = Ui.Wrap(Ui.T("配对页就是内置的 Sunshine 后台 PIN 页面。手机点完电脑后 60 秒内完成；窗口关了就让手机重新点一次。", 11, Palette.WeakBrush, FontWeights.Normal));
            hint.Margin = new Thickness(0, 10, 0, 0);
            hint.MaxWidth = 560;
            stack.Children.Add(hint);

            _pairResult = Ui.Wrap(Ui.T("", 11.5, Palette.DangerBrush, FontWeights.Normal));
            _pairResult.Margin = new Thickness(0, 10, 0, 0);
            _pairResult.Visibility = Visibility.Collapsed;
            stack.Children.Add(_pairResult);

            _pairStatusText = Ui.Wrap(Ui.T("", 11.5, Palette.SuccessBrush, FontWeights.Normal));
            _pairStatusText.Margin = new Thickness(0, 10, 0, 0);
            _pairStatusText.Visibility = Visibility.Collapsed;
            stack.Children.Add(_pairStatusText);

            UpdateSunshineUi();
            return Ui.Card("配对手机", "在配对页输入手机屏幕上显示的 4 位 PIN；配对成功后自动弹窗保存设备", stack);
        }

        /// <summary>配对卡片下方的一行反馈（成功=绿色，错误=红色）。</summary>
internal void ShowPairStatus(string text, bool error)
        {
            try
            {
                var target = error ? _pairResult : _pairStatusText;
                var other = error ? _pairStatusText : _pairResult;
                if (other != null) other.Visibility = Visibility.Collapsed;
                if (target == null) return;
                target.Text = text ?? "";
                target.Visibility = Visibility.Visible;
            }
            catch
            {
            }
        }

        internal void RefreshConfigDependentUi()
        {
            try
            {
                UpdateDeviceHint();
                UpdateModeLine(_host.CurrentStatus);
            }
            catch (Exception ex)
            {
                Log.Warn("刷新概览设备文案失败：" + ex.Message);
            }
        }
        private void SetAutoResolution(bool enabled)
        {
            try
            {
                if (_config.Engine.AutoResolution == enabled) return;
                _config.Engine.AutoResolution = enabled;
                _configService.Touch();
                _host.ShowToast(enabled
                    ? "已开启自适应分辨率：串流时自动切换到手机分辨率"
                    : "已关闭自适应分辨率：串流时保持电脑当前分辨率", false);
                UpdateModeLine(_host.CurrentStatus);
            }
            catch (Exception ex)
            {
                Log.Warn("切换自适应分辨率失败：" + ex.Message);
            }
        }

        private void SetMonitorOff(bool enabled)
        {
            try
            {
                if (_config.Engine.MonitorOff == enabled) return;
                _config.Engine.MonitorOff = enabled;
                _configService.Touch();
                _host.ShowToast(enabled
                    ? "已开启：串流期间电脑屏幕会变黑（串流和手机操作不受影响）"
                    : "已关闭：串流期间电脑显示器保持常亮", false);
                // 正在串流时立即生效，不用等下一次串流。
                _host.SyncMonitorNow();
            }
            catch (Exception ex)
            {
                Log.Warn("切换串流关屏失败：" + ex.Message);
            }
        }

        private Border BuildEventsCard()
        {
            var body = new StackPanel();
            body.Children.Add(_eventsPanel);
            return Ui.Card("最近事件", "", body);
        }

        private Border BuildQuickActionsCard(Button logButton)
        {
            var panel = new StackPanel();
            AddQuickButton(panel, _simulateButton);
            AddQuickButton(panel, _endRestoreButton);
            AddQuickButton(panel, logButton);
            AddQuickButton(panel, _installButton);
            return Ui.Card("快捷操作", "", panel);
        }

        private void AddQuickButton(StackPanel panel, Button button)
        {
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.Height = 38;
            button.HorizontalContentAlignment = HorizontalAlignment.Center;
            button.Margin = new Thickness(0, 0, 0, 10);
            panel.Children.Add(button);
        }

        private Border BuildInfoCard()
        {
            var rows = new StackPanel();
            AddInfoRow(rows, "引擎版本", _versionValue);
            AddInfoRow(rows, "当前设备", _deviceValue);
            AddInfoRow(rows, "状态更新时间", _updatedValue);
            var body = new StackPanel();
            body.Children.Add(rows);
            var card = Ui.Card("运行信息", null, body);
            card.Padding = new Thickness(18, 16, 18, 16);
            return card;
        }

        private void AddInfoRow(StackPanel rows, string label, TextBlock value)
        {
            var grid = new Grid();
            grid.Margin = new Thickness(0, 0, 0, 9);
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var left = Ui.T(label, 11.5, Palette.WeakBrush, FontWeights.Normal);
            grid.Children.Add(left);
            value.TextTrimming = TextTrimming.CharacterEllipsis;
            value.HorizontalAlignment = HorizontalAlignment.Right;
            value.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(value, 1);
            grid.Children.Add(value);
            rows.Children.Add(grid);
        }

        private Button MakeActionButton(string glyph, string text, RoutedEventHandler click)
        {
            var content = new StackPanel();
            content.Orientation = System.Windows.Controls.Orientation.Horizontal;
            content.VerticalAlignment = VerticalAlignment.Center;
            var icon = Ui.Glyph(glyph, 12, Palette.SubBrush);
            icon.Margin = new Thickness(0, 0, 8, 0);
            content.Children.Add(icon);
            content.Children.Add(Ui.T(text, 12, Palette.TextBrush, FontWeights.Medium));
            var button = Theme.SecondaryButton("");
            button.Content = content;
            button.Click += click;
            return button;
        }

        // ------------------------------ 行为 ------------------------------

        public void OnActivated()
        {
            Refresh(null);
        }

        public void OnStatus(StatusSnapshot status)
        {
            Refresh(status);
        }

        public bool OnLeaving()
        {
            return true;
        }

        private void OnSunshineChanged()
        {
            UpdateSunshineUi();
        }

        private void Refresh(StatusSnapshot status)
        {
            try
            {
                bool installed = _engine.IsInstalled;
                UpdateModeLine(status);
                if (status == null)
                {
                    _enginePill.Set(installed ? "已停止" : "未安装", installed ? Palette.TextWeak : Palette.Danger);
                    _resolutionPill.Set("—", Palette.TextWeak);
                    _scalePill.Set("—", Palette.TextWeak);
                    _bridgePill.Set("—", Palette.TextWeak);
                    _versionValue.Text = "—";
                    _deviceValue.Text = "—";
                    _updatedValue.Text = "—";
                    UpdateDeviceHint();
                    if (_endRestoreButton != null) _endRestoreButton.IsEnabled = false;
                    return;
                }

                if (!installed)
                {
                    _enginePill.Set("未安装", Palette.Danger);
                }
                else if (status.IsFresh && status.EngineRunning)
                {
                    _enginePill.Set("运行中", Palette.Success);
                }
                else if (status.IsFresh)
                {
                    _enginePill.Set("已停止", Palette.TextWeak);
                }
                else
                {
                    _enginePill.Set("已停止", Palette.TextWeak);
                }

                string mode = status.Mode == null ? "" : status.Mode.Trim();
                if (mode.Length == 0)
                {
                    _resolutionPill.Set("—", Palette.TextWeak);
                    _resolutionPill.ToolTip = null;
                }
                else
                {
                    int at = mode.IndexOf('@');
                    string display = at > 0 ? mode.Substring(0, at) : mode;
                    display = display.Replace("x", "×");
                    _resolutionPill.Set(display, status.Inflight ? Palette.Accent : Palette.TextSub);
                    _resolutionPill.ToolTip = mode;
                }

                if (status.IsFresh && status.TextScale > 0)
                {
                    _scalePill.Set(status.TextScale.ToString(CultureInfo.InvariantCulture) + "%", Palette.TextSub);
                }
                else
                {
                    _scalePill.Set("—", Palette.TextWeak);
                }

                if (!status.IsFresh)
                {
                    _bridgePill.Set("未连接", Palette.TextWeak);
                }
                else if (status.BridgeInstalled && status.BridgeAlive)
                {
                    _bridgePill.Set("正常", Palette.Success);
                }
                else if (status.BridgeInstalled)
                {
                    _bridgePill.Set("未运行", Palette.Warning);
                }
                else
                {
                    _bridgePill.Set("未安装", Palette.TextWeak);
                }

                UpdateDeviceHint();
                if (_endRestoreButton != null) _endRestoreButton.IsEnabled = status.IsFresh && status.Inflight;
                _versionValue.Text = string.IsNullOrEmpty(status.Version) ? "—" : status.Version;
                _deviceValue.Text = string.IsNullOrEmpty(status.DeviceName) ? "—" : status.DeviceName;
                _updatedValue.Text = status.UpdatedAt.HasValue
                    ? status.UpdatedAt.Value.LocalDateTime.ToString("MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                    : "—";

                UpdateSunshineUi();
                string signature = ComputeEventSignature(status);
                if (signature != _eventSignature)
                {
                    _eventSignature = signature;
                    RebuildEvents(status);
                }
            }
            catch (Exception ex)
            {
                Log.Error("刷新概览页失败", ex);
            }
        }

        private string ComputeEventSignature(StatusSnapshot status)
        {
            var sb = new StringBuilder();
            try
            {
                if (status != null)
                {
                    sb.Append(status.UpdatedAt.HasValue ? status.UpdatedAt.Value.Ticks.ToString(CultureInfo.InvariantCulture) : "0");
                    sb.Append('|').Append(status.LastEventText);
                }
                if (File.Exists(Paths.EngineLogPath))
                {
                    var info = new FileInfo(Paths.EngineLogPath);
                    sb.Append('|').Append(info.Length.ToString(CultureInfo.InvariantCulture));
                    sb.Append('|').Append(info.LastWriteTimeUtc.Ticks.ToString(CultureInfo.InvariantCulture));
                }
            }
            catch
            {
            }
            return sb.ToString();
        }

        private void RebuildEvents(StatusSnapshot status)
        {
            _eventsPanel.Children.Clear();
            List<EventItem> events;
            try
            {
                events = EventFeed.Read(status);
            }
            catch
            {
                events = new List<EventItem>();
            }
            if (events.Count == 0)
            {
                var empty = Ui.T("暂无事件记录。开始一次串流后，这里会显示最近动作。", 11.5, Palette.WeakBrush, FontWeights.Normal);
                empty.TextWrapping = TextWrapping.Wrap;
                empty.TextTrimming = TextTrimming.None;
                _eventsPanel.Children.Add(empty);
                return;
            }

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(62) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int i = 0; i < events.Count; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }
            var line = new Border();
            line.Width = 1;
            line.Background = Palette.DividerBrush;
            line.HorizontalAlignment = HorizontalAlignment.Left;
            line.Margin = new Thickness(2, 12, 0, 12);
            line.VerticalAlignment = VerticalAlignment.Stretch;
            Grid.SetColumn(line, 0);
            Grid.SetRowSpan(line, events.Count);
            grid.Children.Add(line);

            for (int i = 0; i < events.Count; i++)
            {
                var item = events[i];
                var dot = new Border();
                dot.Width = 6;
                dot.Height = 6;
                dot.CornerRadius = new CornerRadius(3);
                dot.Background = i == 0 ? Palette.AccentBrush : Palette.MakeBrush(0x3A, 0x44, 0x59);
                dot.HorizontalAlignment = HorizontalAlignment.Left;
                dot.VerticalAlignment = VerticalAlignment.Center;
                dot.Margin = new Thickness(1, 0, 0, 0);
                Grid.SetColumn(dot, 0);
                Grid.SetRow(dot, i);
                grid.Children.Add(dot);

                var time = Ui.T(item.TimeLabel, 10.5, Palette.WeakBrush, FontWeights.Normal);
                time.VerticalAlignment = VerticalAlignment.Center;
                time.Margin = new Thickness(0, 7, 0, 7);
                Grid.SetColumn(time, 1);
                Grid.SetRow(time, i);
                grid.Children.Add(time);

                var text = Ui.T(item.Text, 12, i == 0 ? Palette.TextBrush : Palette.SubBrush, FontWeights.Normal);
                text.TextWrapping = TextWrapping.Wrap;
                text.TextTrimming = TextTrimming.CharacterEllipsis;
                text.VerticalAlignment = VerticalAlignment.Center;
                text.Margin = new Thickness(4, 7, 0, 7);
                Grid.SetColumn(text, 2);
                Grid.SetRow(text, i);
                grid.Children.Add(text);
            }
            _eventsPanel.Children.Add(grid);
        }

        private void DoApply()
        {
            if (_busy) return;
            if (!_engine.IsInstalled)
            {
                _host.ShowToast("引擎未安装，请先完成安装", true);
                return;
            }
            _busy = true;
            Ui.Busy(_simulateButton, "模拟中…");
            _host.RunEngineAction(_simulateButton, "Begin", "模拟中…", "已模拟一次串流（测试）", delegate
            {
                _busy = false;
                Ui.Unbusy(_simulateButton);
                _host.RefreshStatusNow();
            });
        }

        private void DoRestore()
        {
            if (_busy) return;
            if (!_engine.IsInstalled)
            {
                _host.ShowToast("引擎未安装，请先完成安装", true);
                return;
            }
            _busy = true;
            Ui.Busy(_endRestoreButton, "还原中…");
            _host.RunEngineAction(_endRestoreButton, "End", "还原中…", "已结束串流并还原桌面", delegate
            {
                _busy = false;
                Ui.Unbusy(_endRestoreButton);
                _host.RefreshStatusNow();
            });
        }

        // ------------------------------ 串流状态行 ------------------------------

        private DeviceModel DefaultDetectionDevice()
        {
            if (_config.Devices == null || _config.Devices.Count == 0) return null;
            for (int i = 0; i < _config.Devices.Count; i++)
            {
                if (_config.Devices[i] != null && _config.Devices[i].Enabled) return _config.Devices[i];
            }
            return _config.Devices[0];
        }

        private string DeviceTargetText(DeviceModel device)
        {
            if (device == null) return "";
            return device.HostWidth.ToString(CultureInfo.InvariantCulture) + "×" +
                   device.HostHeight.ToString(CultureInfo.InvariantCulture) + "@" +
                   device.RefreshHz.ToString(CultureInfo.InvariantCulture) + "Hz · 文本 " +
                   device.TextScalePercent.ToString(CultureInfo.InvariantCulture) + "%";
        }

        private void UpdateModeLine(StatusSnapshot status)
        {
            if (_modeLine == null) return;
            var device = DefaultDetectionDevice();
            string target = device == null ? "" : ("「" + device.Name + "」→ " + DeviceTargetText(device));
            bool fresh = status != null && status.IsFresh;
            if (device == null)
            {
                _modeLine.Text = "还没有设备 · 手机配对成功后会自动提示保存";
                _modeLine.Foreground = Palette.WarningBrush;
                return;
            }
            if (!_config.Engine.AutoResolution)
            {
                if (status != null && status.Inflight && fresh)
                {
                    _modeLine.Text = "正在串流（未切换分辨率）· 「" + device.Name + "」已连接，电脑保持当前分辨率";
                    _modeLine.Foreground = Palette.SuccessBrush;
                }
                else
                {
                    _modeLine.Text = "自适应分辨率已关闭 · 串流时保持电脑当前分辨率（不改字号/任务栏/图标），断开后无需还原";
                    _modeLine.Foreground = Palette.SubBrush;
                }
                return;
            }
            if (status != null && status.Inflight && fresh)
            {
                _modeLine.Text = "正在串流 · 正在使用 " + target + "，断开后自动还原";
                _modeLine.Foreground = Palette.SuccessBrush;
            }
            else if (!fresh)
            {
                _modeLine.Text = "待机中 · 后台正在恢复…（串流开始时自动切到 " + target + "）";
                _modeLine.Foreground = Palette.WarningBrush;
            }
            else
            {
                _modeLine.Text = "待机中 · 手机开始串流时自动切到 " + target + "，断开后原样还原";
                _modeLine.Foreground = Palette.SubBrush;
            }
        }
    }

    // ------------------------------------------------------------------------
    //  内置型号选择器（iPhone / iPad / 双屏折叠的内屏；可搜索）
    // ------------------------------------------------------------------------
    internal sealed class PhonePickerDialog : Window
    {
        private readonly TextBox _search;
        private readonly ListBox _list;
        private readonly List<PhonePreset> _all;
        private PhonePreset _result;

        private PhonePickerDialog()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            SizeToContent = SizeToContent.Height;
            Width = 560;
            ResizeMode = ResizeMode.NoResize;
            FontFamily = Ui.FontFamily;
            FontSize = 12.5;
            Foreground = Palette.TextBrush;

            _all = PhonePresets.All;

            var border = new Border();
            border.CornerRadius = new CornerRadius(14);
            border.Background = Palette.CardBrush;
            border.BorderBrush = Palette.CardBorderBrush;
            border.BorderThickness = new Thickness(1);
            border.Padding = new Thickness(22, 20, 22, 18);
            border.Margin = new Thickness(20);
            border.Effect = Ui.Shadow(30, 8, 0.55, Colors.Black);

            var panel = new StackPanel();
            panel.Children.Add(Ui.T("选择手机型号", 15, Palette.TextBrush, FontWeights.SemiBold));
            var hint = Ui.Wrap(Ui.T("选好后会自动填好手机分辨率和刷新率；双屏 / 折叠设备请选带「内屏」的那一项。也可以关掉本窗口继续手动填数字。", 11.5, Palette.SubBrush, FontWeights.Normal));
            hint.Margin = new Thickness(0, 8, 0, 0);
            panel.Children.Add(hint);

            _search = Theme.TextField("搜索型号，例如 16 Pro、iPad Air、Duo");
            _search.Margin = new Thickness(0, 14, 0, 0);
            _search.TextChanged += delegate { Filter(); };
            panel.Children.Add(_search);

            _list = new ListBox();
            _list.Background = Palette.OverlayBrush;
            _list.BorderThickness = new Thickness(0);
            _list.MaxHeight = 400;
            _list.Margin = new Thickness(0, 12, 0, 0);
            var style = new Style(typeof(ListBoxItem));
            style.Setters.Add(new Setter(ListBoxItem.BackgroundProperty, Palette.TransparentBrush));
            style.Setters.Add(new Setter(ListBoxItem.ForegroundProperty, Palette.TextBrush));
            style.Setters.Add(new Setter(ListBoxItem.PaddingProperty, new Thickness(10, 7, 10, 7)));
            style.Setters.Add(new Setter(ListBoxItem.MarginProperty, new Thickness(0, 1, 0, 1)));
            var selected = new Trigger();
            selected.Property = ListBoxItem.IsSelectedProperty;
            selected.Value = true;
            selected.Setters.Add(new Setter(ListBoxItem.BackgroundProperty, Palette.NavSelectedBrush));
            style.Triggers.Add(selected);
            _list.ItemContainerStyle = style;
            var template = new DataTemplate(typeof(PhonePreset));
            var itemText = new FrameworkElementFactory(typeof(TextBlock));
            itemText.SetBinding(TextBlock.TextProperty, new Binding("Display"));
            itemText.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            template.VisualTree = itemText;
            _list.ItemTemplate = template;
            _list.MouseDoubleClick += delegate { Accept(); };
            panel.Children.Add(_list);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(0, 16, 0, 0);
            var cancel = Theme.SecondaryButton("取消");
            cancel.MinWidth = 84;
            cancel.Margin = new Thickness(0, 0, 10, 0);
            cancel.Click += delegate { Close(); };
            var ok = Theme.PrimaryButton("使用这个型号");
            ok.MinWidth = 128;
            ok.Click += delegate { Accept(); };
            buttons.Children.Add(cancel);
            buttons.Children.Add(ok);
            panel.Children.Add(buttons);

            border.Child = panel;
            var host = new Grid();
            host.Background = Brushes.Transparent;
            host.Children.Add(border);
            Content = host;

            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) Close();
                else if (e.Key == Key.Enter) Accept();
            };
            ContentRendered += delegate
            {
                try
                {
                    _search.Focus();
                }
                catch
                {
                }
            };
            Filter();
        }

        private void Filter()
        {
            string query = _search.Text == null ? "" : _search.Text.Trim();
            var items = new List<PhonePreset>();
            for (int i = 0; i < _all.Count; i++)
            {
                if (string.IsNullOrEmpty(query) || _all[i].Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) items.Add(_all[i]);
            }
            _list.ItemsSource = items;
            if (items.Count > 0) _list.SelectedIndex = 0;
        }

        private void Accept()
        {
            var preset = _list.SelectedItem as PhonePreset;
            if (preset == null) return;
            _result = preset;
            Close();
        }

        public static PhonePreset Show(Window owner)
        {
            var window = new PhonePickerDialog();
            if (owner != null && owner.IsVisible) window.Owner = owner;
            window.ShowDialog();
            return window._result;
        }
    }

    // ------------------------------------------------------------------------
    //  4 位 PIN 输入框：4 个独立数字格子，自动跳格，支持粘贴
    // ------------------------------------------------------------------------
    internal sealed class DeviceAssignDialog : Window
    {
        private readonly AppConfig _config;
        private readonly ConfigService _configService;
        private readonly string _ip;
        private bool _saved;
        private bool _newMode = true;

        private Border _newOption;
        private Border _oldOption;
        private StackPanel _newPanel;
        private StackPanel _oldPanel;
        private TextBox _nameBox;
        private TextBox _wBox;
        private TextBox _hBox;
        private TextBox _hzBox;
        private TextBox _scaleBox;
        private TextBox _ipBox;
        private GwenToggle _taskbarToggle;
        private TextBlock _modelText;
        private List<DeviceModel> _devices = new List<DeviceModel>();
        private int _selectedDevice = -1;
        private readonly List<Border> _deviceRows = new List<Border>();
        private TextBlock _errorText;
        private TextBlock _oldEmptyText;

        private DeviceAssignDialog(AppConfig config, ConfigService configService, string ip, string defaultName)
        {
            _config = config;
            _configService = configService;
            _ip = ip == null ? "" : ip;

            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Title = "保存设备";
            SizeToContent = SizeToContent.Height;
            Width = 680;
            FontFamily = Ui.FontFamily;
            FontSize = 12.5;
            Foreground = Palette.TextBrush;

            var shell = new Border();
            shell.CornerRadius = new CornerRadius(18);
            shell.Background = Palette.CardBrush;
            shell.BorderBrush = Palette.CardBorderBrush;
            shell.BorderThickness = new Thickness(1);
            shell.Effect = Ui.Shadow(34, 10, 0.55, Colors.Black);
            shell.Margin = new Thickness(24);
            shell.Padding = new Thickness(26, 22, 26, 20);

            var root = new StackPanel();

            var title = Ui.T("手机已配对", 19, Palette.TextBrush, FontWeights.SemiBold);
            root.Children.Add(title);
            var sub = Ui.Wrap(Ui.T(string.IsNullOrEmpty(_ip)
                ? "没有读到这台手机的 IP（可以让手机再连一次，或在下面直接填）。"
                : "检测到新手机，IP：" + _ip, 11.5, Palette.SubBrush, FontWeights.Normal));
            sub.Margin = new Thickness(0, 6, 0, 16);
            root.Children.Add(sub);

            _newOption = BuildOptionCard("保存为新设备", "第一次连接这台手机：填一次参数，以后自动使用", true);
            _newOption.MouseLeftButtonUp += delegate { SetMode(true); };
            root.Children.Add(_newOption);

            _oldOption = BuildOptionCard("加入已有设备", "之前保存过这台手机（或想沿用旧配置）：把当前 IP 写进选中的设备", false);
            _oldOption.MouseLeftButtonUp += delegate { SetMode(false); };
            _oldOption.Margin = new Thickness(0, 8, 0, 0);
            root.Children.Add(_oldOption);

            _newPanel = BuildNewPanel(defaultName);
            _newPanel.Margin = new Thickness(4, 14, 0, 0);
            root.Children.Add(_newPanel);

            _oldPanel = BuildOldPanel();
            _oldPanel.Margin = new Thickness(4, 14, 0, 0);
            _oldPanel.Visibility = Visibility.Collapsed;
            root.Children.Add(_oldPanel);

            _errorText = Ui.Wrap(Ui.T("", 11.5, Palette.DangerBrush, FontWeights.Normal));
            _errorText.Margin = new Thickness(0, 12, 0, 0);
            _errorText.Visibility = Visibility.Collapsed;
            root.Children.Add(_errorText);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(0, 18, 0, 0);
            var cancel = Theme.SecondaryButton("稍后再说");
            cancel.MinWidth = 96;
            cancel.Margin = new Thickness(0, 0, 10, 0);
            cancel.Click += delegate { Close(); };
            var save = Theme.PrimaryButton("保存");
            save.MinWidth = 96;
            save.Click += delegate { Save(); };
            buttons.Children.Add(cancel);
            buttons.Children.Add(save);
            root.Children.Add(buttons);

            SetMode(true);

            var scroll = new ScrollViewer();
            scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            scroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            scroll.MaxHeight = 700;
            scroll.Content = root;
            shell.Child = scroll;

            var host = new Grid();
            host.Background = Brushes.Transparent;
            host.Children.Add(shell);
            Content = host;
            KeyDown += delegate(object sender, KeyEventArgs e) { if (e.Key == Key.Escape) Close(); };
        }

        public static bool Show(Window owner, AppConfig config, ConfigService configService, string ip, string defaultName)
        {
            var dialog = new DeviceAssignDialog(config, configService, ip, string.IsNullOrEmpty(defaultName) ? "我的手机" : defaultName);
            if (owner != null && owner.IsVisible) dialog.Owner = owner;
            dialog.ShowDialog();
            return dialog._saved;
        }

        private Border BuildOptionCard(string title, string desc, bool selected)
        {
            var stack = new StackPanel();
            stack.Orientation = System.Windows.Controls.Orientation.Horizontal;
            var dot = new Border();
            dot.Width = 18;
            dot.Height = 18;
            dot.CornerRadius = new CornerRadius(9);
            dot.BorderThickness = new Thickness(2);
            dot.BorderBrush = Palette.CardBorderBrush;
            dot.Background = Palette.TransparentBrush;
            dot.VerticalAlignment = VerticalAlignment.Center;
            dot.Margin = new Thickness(0, 0, 12, 0);
            dot.Tag = "dot";
            stack.Children.Add(dot);
            var texts = new StackPanel();
            texts.Children.Add(Ui.T(title, 13, Palette.TextBrush, FontWeights.SemiBold));
            var d = Ui.Wrap(Ui.T(desc, 11, Palette.WeakBrush, FontWeights.Normal));
            d.Margin = new Thickness(0, 3, 0, 0);
            d.MaxWidth = 470;
            texts.Children.Add(d);
            stack.Children.Add(texts);

            var card = new Border();
            card.CornerRadius = new CornerRadius(12);
            card.BorderThickness = new Thickness(1);
            card.Padding = new Thickness(14, 11, 14, 11);
            card.Child = stack;
            card.Cursor = Cursors.Hand;
            card.Tag = selected;
            return card;
        }

        private void SetMode(bool newMode)
        {
            _newMode = newMode;
            StyleOption(_newOption, newMode);
            StyleOption(_oldOption, !newMode);
            _newPanel.Visibility = newMode ? Visibility.Visible : Visibility.Collapsed;
            _oldPanel.Visibility = newMode ? Visibility.Collapsed : Visibility.Visible;
            if (_errorText != null) _errorText.Visibility = Visibility.Collapsed;
        }

        private static void StyleOption(Border card, bool selected)
        {
            card.Background = selected ? Palette.NavSelectedBrush : Palette.TransparentBrush;
            card.BorderBrush = selected ? Palette.AccentBrush : Palette.CardBorderBrush;
            card.Tag = selected;
            var stack = card.Child as StackPanel;
            if (stack == null) return;
            foreach (var child in stack.Children)
            {
                var dot = child as Border;
                if (dot != null && (dot.Tag as string) == "dot")
                {
                    dot.BorderBrush = selected ? Palette.AccentBrush : Palette.CardBorderBrush;
                    dot.Background = selected ? Palette.AccentBrush : Palette.TransparentBrush;
                }
            }
        }

        private StackPanel BuildNewPanel(string defaultName)
        {
            var stack = new StackPanel();
            var device = (_config.Devices != null && _config.Devices.Count > 0) ? _config.Devices[_config.Devices.Count - 1] : null;
            int phoneW = 0;   // 不再继承上一台设备的分辨率：统一留空，由型号库或手动填写
            int phoneH = 0;
            int hz = device == null ? 120 : device.RefreshHz;
            int scale = device == null ? 150 : device.TextScalePercent;
            bool show = device == null || device.ShowTaskbar;

            stack.Children.Add(FieldLabel("设备名称"));
            _nameBox = Theme.TextField("例如 iPhone 15");
            _nameBox.Text = string.IsNullOrEmpty(defaultName) ? "我的手机" : defaultName;
            _nameBox.Margin = new Thickness(0, 6, 0, 0);
            stack.Children.Add(_nameBox);

            stack.Children.Add(FieldLabel2("手机型号（可选，选完自动填分辨率）", 14));
            _modelText = Ui.T("还没有选择型号：可以点右边按钮从内置型号库选，也可以直接手动填。", 11.5, Palette.SubBrush, FontWeights.Normal);
            _modelText.TextTrimming = TextTrimming.CharacterEllipsis;
            _modelText.MaxWidth = 360;
            _modelText.VerticalAlignment = VerticalAlignment.Center;
            var modelRow = new StackPanel();
            modelRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            modelRow.Margin = new Thickness(0, 8, 0, 0);
            modelRow.Children.Add(_modelText);
            var pickModel = Theme.SmallButton("选择型号…");
            pickModel.MinWidth = 104;
            pickModel.Margin = new Thickness(12, 0, 0, 0);
            pickModel.Click += delegate
            {
                var preset = PhonePickerDialog.Show(this);
                if (preset == null) return;
                ApplyPresetToResolution(preset);
                _modelText.Text = preset.Name + "  ·  " + preset.Width.ToString(CultureInfo.InvariantCulture) + "×" +
                                  preset.Height.ToString(CultureInfo.InvariantCulture) + " @" + preset.Hz.ToString(CultureInfo.InvariantCulture) + "Hz";
            };
            modelRow.Children.Add(pickModel);
            stack.Children.Add(modelRow);

            stack.Children.Add(FieldLabel2("手机分辨率（宽 × 高）", 14));
            var resRow = new StackPanel();
            resRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            resRow.Margin = new Thickness(0, 6, 0, 0);
            _wBox = Theme.NumberField(phoneW, 96);
            _hBox = Theme.NumberField(phoneH, 96);
            // 不预填任何分辨率：每台手机不一样，让用户自己填一次（以免把上一台设备的值带进来）。
            if (phoneW <= 0) _wBox.Text = "";
            if (phoneH <= 0) _hBox.Text = "";
            resRow.Children.Add(_wBox);
            var times = Ui.T("×", 14, Palette.WeakBrush, FontWeights.Normal);
            times.Margin = new Thickness(10, 0, 10, 0);
            times.VerticalAlignment = VerticalAlignment.Center;
            resRow.Children.Add(times);
            resRow.Children.Add(_hBox);
            var resHint = Ui.T("按手机竖屏填，例如 1080 × 2400", 10.5, Palette.WeakBrush, FontWeights.Normal);
            resHint.Margin = new Thickness(14, 0, 0, 0);
            resHint.VerticalAlignment = VerticalAlignment.Center;
            resRow.Children.Add(resHint);
            stack.Children.Add(resRow);

            var nums = new StackPanel();
            nums.Orientation = System.Windows.Controls.Orientation.Horizontal;
            nums.Margin = new Thickness(0, 14, 0, 0);
            var hzCol = new StackPanel();
            hzCol.Children.Add(FieldLabel("刷新率（Hz）"));
            _hzBox = Theme.NumberField(hz, 96);
            _hzBox.Margin = new Thickness(0, 6, 0, 0);
            hzCol.Children.Add(_hzBox);
            nums.Children.Add(hzCol);
            var scaleCol = new StackPanel();
            scaleCol.Margin = new Thickness(20, 0, 0, 0);
            scaleCol.Children.Add(FieldLabel("文本缩放（%）"));
            _scaleBox = Theme.NumberField(scale, 96);
            _scaleBox.Margin = new Thickness(0, 6, 0, 0);
            scaleCol.Children.Add(_scaleBox);
            nums.Children.Add(scaleCol);
            stack.Children.Add(nums);

            var hideRow = new StackPanel();
            hideRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            hideRow.Margin = new Thickness(0, 16, 0, 0);
            _taskbarToggle = new GwenToggle();
            _taskbarToggle.IsChecked = show;
            hideRow.Children.Add(_taskbarToggle);
            var hideLabel = Ui.T("串流时开启任务栏（关闭则自动隐藏）", 11.5, Palette.SubBrush, FontWeights.Normal);
            hideLabel.Margin = new Thickness(12, 0, 0, 0);
            hideLabel.VerticalAlignment = VerticalAlignment.Center;
            hideRow.Children.Add(hideLabel);
            stack.Children.Add(hideRow);

            stack.Children.Add(FieldLabel2("手机 IP（可修改；留空则之后在设备页手动绑定）", 16));
            _ipBox = Theme.TextField("例如 192.168.1.23");
            _ipBox.Text = _ip;
            _ipBox.Margin = new Thickness(0, 6, 0, 0);
            stack.Children.Add(_ipBox);

            var note = Ui.Wrap(Ui.T("保存后：手机开始串流时自动切到「宽×高」对应的电脑分辨率，断开后自动还原。", 10.5, Palette.WeakBrush, FontWeights.Normal));
            note.Margin = new Thickness(0, 12, 0, 0);
            note.MaxWidth = 520;
            stack.Children.Add(note);
            return stack;
        }

        private StackPanel BuildOldPanel()
        {
            var stack = new StackPanel();
            _devices = new List<DeviceModel>();
            var wrap = new StackPanel();
            if (_config.Devices != null)
            {
                foreach (var d in _config.Devices)
                {
                    if (d == null) continue;
                    int index = _devices.Count;
                    _devices.Add(d);
                    var row = BuildDeviceRow(d, index);
                    _deviceRows.Add(row);
                    wrap.Children.Add(row);
                }
            }
            stack.Children.Add(wrap);
            _oldEmptyText = Ui.Wrap(Ui.T("还没有已有设备：请选择「保存为新设备」。", 11.5, Palette.WarningBrush, FontWeights.Normal));
            _oldEmptyText.Margin = new Thickness(0, 8, 0, 0);
            _oldEmptyText.Visibility = _devices.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            stack.Children.Add(_oldEmptyText);
            var hint = Ui.Wrap(Ui.T("把当前手机的 IP 写进选中的设备，不改它的分辨率/字号等参数。", 10.5, Palette.WeakBrush, FontWeights.Normal));
            hint.Margin = new Thickness(0, 10, 0, 0);
            stack.Children.Add(hint);
            if (_devices.Count > 0) SelectDeviceRow(0);
            return stack;
        }

        private void ApplyPresetToResolution(PhonePreset preset)
        {
            if (preset == null) return;
            if (_wBox != null) _wBox.Text = preset.Width.ToString(CultureInfo.InvariantCulture);
            if (_hBox != null) _hBox.Text = preset.Height.ToString(CultureInfo.InvariantCulture);
            if (_hzBox != null) _hzBox.Text = preset.Hz.ToString(CultureInfo.InvariantCulture);
        }

        private Border BuildDeviceRow(DeviceModel device, int index)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var name = Ui.T(device.Name, 12.5, Palette.TextBrush, FontWeights.Medium);
            string ips = device.MatchIps == null || device.MatchIps.Count == 0 ? "未绑定 IP" : string.Join("、", device.MatchIps.ToArray());
            var sub = Ui.T(device.HostWidth.ToString(CultureInfo.InvariantCulture) + "×" + device.HostHeight.ToString(CultureInfo.InvariantCulture) +
                "@" + device.RefreshHz.ToString(CultureInfo.InvariantCulture) + "Hz · " + ips, 10.5, Palette.WeakBrush, FontWeights.Normal);
            sub.Margin = new Thickness(0, 3, 0, 0);
            var texts = new StackPanel();
            texts.Children.Add(name);
            texts.Children.Add(sub);
            grid.Children.Add(texts);

            var row = new Border();
            row.CornerRadius = new CornerRadius(10);
            row.BorderThickness = new Thickness(1);
            row.BorderBrush = Palette.CardBorderBrush;
            row.Background = Palette.TransparentBrush;
            row.Padding = new Thickness(12, 9, 12, 9);
            row.Margin = new Thickness(0, 0, 0, 6);
            row.Cursor = Cursors.Hand;
            row.Child = grid;
            row.MouseLeftButtonUp += delegate { SelectDeviceRow(index); };
            return row;
        }

        private void SelectDeviceRow(int index)
        {
            _selectedDevice = index;
            for (int i = 0; i < _deviceRows.Count; i++)
            {
                bool sel = i == index;
                _deviceRows[i].Background = sel ? Palette.NavSelectedBrush : Palette.TransparentBrush;
                _deviceRows[i].BorderBrush = sel ? Palette.AccentBrush : Palette.CardBorderBrush;
            }
        }

        private static TextBlock FieldLabel(string text)
        {
            return Ui.T(text, 11, Palette.WeakBrush, FontWeights.Normal);
        }

        private static TextBlock FieldLabel2(string text, double topMargin)
        {
            var label = FieldLabel(text);
            label.Margin = new Thickness(0, topMargin, 0, 0);
            return label;
        }

        private void ShowError(string text)
        {
            if (_errorText == null) return;
            _errorText.Text = text;
            _errorText.Visibility = Visibility.Visible;
        }

        private bool ParseField(TextBox box, int min, int max, out int value)
        {
            value = 0;
            return box != null && int.TryParse(box.Text.Trim(), out value) && value >= min && value <= max;
        }

        private void Save()
        {
            try
            {
                string ip = _ipBox == null ? "" : (_ipBox.Text ?? "").Trim();
                if (_newMode)
                {
                    string name = _nameBox == null ? "" : (_nameBox.Text ?? "").Trim();
                    int w, h, hz, scale;
                    if (string.IsNullOrEmpty(name))
                    {
                        ShowError("请给这台设备起个名字。");
                        return;
                    }
                    if (!ParseField(_wBox, 320, 16384, out w) || !ParseField(_hBox, 320, 16384, out h))
                    {
                        ShowError("请填手机分辨率（按手机竖屏的宽 × 高，例如 1080 × 2400），范围 320 ~ 16384。");
                        return;
                    }
                    if (!ParseField(_hzBox, 24, 500, out hz))
                    {
                        ShowError("刷新率要填 24 ~ 500 之间的数字。");
                        return;
                    }
                    if (!ParseField(_scaleBox, 100, 200, out scale))
                    {
                        ShowError("文本缩放要填 100 ~ 200 之间的数字。");
                        return;
                    }
                    var device = DeviceModel.CreateDefault(name);
                    device.PhoneWidth = Math.Min(w, h);
                    device.PhoneHeight = Math.Max(w, h);
                    device.HostWidth = Math.Max(w, h);
                    device.HostHeight = Math.Min(w, h);
                    device.RefreshHz = hz;
                    device.TextScalePercent = scale;
                    device.ShowTaskbar = _taskbarToggle == null || _taskbarToggle.IsChecked == true;
                    device.MatchColorSpace = false;
                    device.RestoreIcons = true;
                    device.HostManual = false;
                    device.CreatedAt = DateTimeOffset.Now;
                    device.MatchIps = new List<string>();
                    if (!string.IsNullOrEmpty(ip)) device.MatchIps.Add(ip);
                    _config.Devices.Add(device);
                }
                else
                {
                    if (_selectedDevice < 0 || _selectedDevice >= _devices.Count)
                    {
                        ShowError("先选一台已有的设备。");
                        return;
                    }
                    var device = _devices[_selectedDevice];
                    if (!string.IsNullOrEmpty(ip))
                    {
                        if (device.MatchIps == null) device.MatchIps = new List<string>();
                        if (!device.MatchIps.Contains(ip)) device.MatchIps.Add(ip);
                    }
                }
                if (!_configService.SaveImmediately())
                {
                    ShowError("保存失败：检查一下 C:\\ProgramData\\Gwen 的写入权限。");
                    return;
                }
                _saved = true;
                Close();
            }
            catch (Exception ex)
            {
                Log.Error("保存配对设备失败", ex);
                ShowError("保存失败：" + ex.Message);
            }
        }
    }
    // ------------------------------------------------------------------------
    //  未保存更改确认框（保存 / 放弃 / 取消）
    // ------------------------------------------------------------------------
    internal sealed class SaveChangesDialog : Window
    {
        private int _result = -1;

        private SaveChangesDialog(string message)
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            SizeToContent = SizeToContent.Height;
            Width = 440;
            ResizeMode = ResizeMode.NoResize;
            FontFamily = Ui.FontFamily;
            FontSize = 12.5;

            var border = new Border();
            border.CornerRadius = new CornerRadius(14);
            border.Background = Palette.CardBrush;
            border.BorderBrush = Palette.CardBorderBrush;
            border.BorderThickness = new Thickness(1);
            border.Padding = new Thickness(24, 22, 24, 20);
            border.Margin = new Thickness(20);
            border.Effect = Ui.Shadow(30, 8, 0.55, Colors.Black);

            var panel = new StackPanel();
            panel.Children.Add(Ui.T("有未保存的更改", 15, Palette.TextBrush, FontWeights.SemiBold));
            var desc = Ui.Wrap(Ui.T(message, 12, Palette.SubBrush, FontWeights.Normal));
            desc.Margin = new Thickness(0, 8, 0, 0);
            panel.Children.Add(desc);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(0, 20, 0, 0);
            var cancel = Theme.SecondaryButton("取消");
            cancel.MinWidth = 76;
            cancel.Margin = new Thickness(0, 0, 8, 0);
            cancel.Click += delegate { _result = -1; Close(); };
            var discard = Theme.SecondaryButton("放弃更改");
            discard.MinWidth = 92;
            discard.Margin = new Thickness(0, 0, 8, 0);
            discard.Click += delegate { _result = 0; Close(); };
            var save = Theme.PrimaryButton("保存");
            save.MinWidth = 76;
            save.Click += delegate { _result = 1; Close(); };
            buttons.Children.Add(cancel);
            buttons.Children.Add(discard);
            buttons.Children.Add(save);
            panel.Children.Add(buttons);

            border.Child = panel;
            var host = new Grid();
            host.Background = Brushes.Transparent;
            host.Children.Add(border);
            Content = host;
            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) Close();
            };
        }

        /// <summary>1=保存，0=放弃，-1=取消。</summary>
        public static int Show(Window owner, string message)
        {
            var window = new SaveChangesDialog(message);
            if (owner != null && owner.IsVisible) window.Owner = owner;
            window.ShowDialog();
            return window._result;
        }
    }

    // ------------------------------------------------------------------------
    //  Sunshine 后台登录（HTTP 基本认证，由用户自己输入账号密码）
    // ------------------------------------------------------------------------
    internal sealed class SunshineCredentials
    {
        public string UserName = "";
        public string Password = "";
        public bool Remember = true;
    }

    internal sealed class SunshineLoginDialog : Window
    {
        private readonly TextBox _userBox;
        private readonly PasswordBox _passwordBox;
        private readonly TextBlock _errorText;
        private readonly GwenToggle _rememberToggle;
        private SunshineCredentials _result;

        private SunshineLoginDialog(string uri)
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            SizeToContent = SizeToContent.Height;
            Width = 460;
            ResizeMode = ResizeMode.NoResize;
            FontFamily = Ui.FontFamily;
            FontSize = 12.5;

            var border = new Border();
            border.CornerRadius = new CornerRadius(14);
            border.Background = Palette.CardBrush;
            border.BorderBrush = Palette.CardBorderBrush;
            border.BorderThickness = new Thickness(1);
            border.Padding = new Thickness(24, 22, 24, 20);
            border.Margin = new Thickness(20);
            border.Effect = Ui.Shadow(30, 8, 0.55, Colors.Black);

            var panel = new StackPanel();
            panel.Children.Add(Ui.T("Sunshine 后台登录", 15, Palette.TextBrush, FontWeights.SemiBold));
            var desc = Ui.Wrap(Ui.T("Sunshine 网页使用浏览器级基本认证，请输入你第一次运行 Sunshine 时设置的后台用户名和密码（不是 Moonlight 的配对 PIN）。", 11.5, Palette.SubBrush, FontWeights.Normal));
            desc.Margin = new Thickness(0, 8, 0, 0);
            panel.Children.Add(desc);
            if (!string.IsNullOrEmpty(uri))
            {
                var address = Ui.T(uri, 10.5, Palette.WeakBrush, FontWeights.Normal);
                address.Margin = new Thickness(0, 6, 0, 0);
                panel.Children.Add(address);
            }

            var userLabel = Ui.T("用户名", 11, Palette.WeakBrush, FontWeights.Normal);
            userLabel.Margin = new Thickness(0, 14, 0, 0);
            panel.Children.Add(userLabel);
            _userBox = Theme.TextField("Sunshine 后台用户名");
            _userBox.Margin = new Thickness(0, 6, 0, 0);
            panel.Children.Add(_userBox);

            var passwordLabel = Ui.T("密码", 11, Palette.WeakBrush, FontWeights.Normal);
            passwordLabel.Margin = new Thickness(0, 14, 0, 0);
            panel.Children.Add(passwordLabel);
            _passwordBox = new PasswordBox();
            _passwordBox.Background = Palette.InputBrush;
            _passwordBox.Foreground = Palette.TextBrush;
            _passwordBox.BorderBrush = Palette.CardBorderBrush;
            _passwordBox.BorderThickness = new Thickness(1);
            _passwordBox.Padding = new Thickness(12, 10, 12, 10);
            _passwordBox.FontSize = 12.5;
            _passwordBox.Margin = new Thickness(0, 6, 0, 0);
            panel.Children.Add(_passwordBox);

            var rememberRow = new StackPanel();
            rememberRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            rememberRow.Margin = new Thickness(0, 12, 0, 0);
            _rememberToggle = new GwenToggle();
            _rememberToggle.IsChecked = true;
            _rememberToggle.VerticalAlignment = VerticalAlignment.Center;
            rememberRow.Children.Add(_rememberToggle);
            var rememberLabel = Ui.T("记住账号（加密保存）", 11.5, Palette.SubBrush, FontWeights.Normal);
            rememberLabel.Margin = new Thickness(10, 0, 0, 0);
            rememberLabel.VerticalAlignment = VerticalAlignment.Center;
            rememberRow.Children.Add(rememberLabel);
            panel.Children.Add(rememberRow);

            _errorText = Ui.T("", 11, Palette.DangerBrush, FontWeights.Normal);
            _errorText.Margin = new Thickness(0, 10, 0, 0);
            _errorText.Visibility = Visibility.Collapsed;
            panel.Children.Add(_errorText);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(0, 18, 0, 0);
            var cancel = Theme.SecondaryButton("取消");
            cancel.MinWidth = 84;
            cancel.Margin = new Thickness(0, 0, 10, 0);
            cancel.Click += delegate { Close(); };
            var login = Theme.PrimaryButton("登录");
            login.MinWidth = 84;
            login.Click += delegate { AttemptLogin(); };
            buttons.Children.Add(cancel);
            buttons.Children.Add(login);
            panel.Children.Add(buttons);

            border.Child = panel;
            var host = new Grid();
            host.Background = Brushes.Transparent;
            host.Children.Add(border);
            Content = host;

            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) Close();
                else if (e.Key == Key.Enter) AttemptLogin();
            };
            ContentRendered += delegate
            {
                try
                {
                    _userBox.Focus();
                }
                catch
                {
                }
            };
        }

        public static SunshineCredentials Show(Window owner, string uri)
        {
            var window = new SunshineLoginDialog(uri);
            if (owner != null && owner.IsVisible) window.Owner = owner;
            window.ShowDialog();
            return window._result;
        }

        private void AttemptLogin()
        {
            string userName = _userBox.Text == null ? "" : _userBox.Text.Trim();
            string password = _passwordBox.Password == null ? "" : _passwordBox.Password;
            if (userName.Length == 0 || password.Length == 0)
            {
                _errorText.Text = "请输入 Sunshine 后台的用户名和密码。";
                _errorText.Visibility = Visibility.Visible;
                return;
            }
            _result = new SunshineCredentials();
            _result.UserName = userName;
            _result.Password = password;
            _result.Remember = _rememberToggle != null && _rememberToggle.IsChecked == true;
            Close();
        }
    }

    // ------------------------------------------------------------------------
    //  首次注册 Sunshine 后台账号（把内置欢迎页的注册做成一个小弹窗）
    // ------------------------------------------------------------------------
    internal sealed class SunshineRegisterDialog : Window
    {
        private readonly TextBox _userBox;
        private readonly PasswordBox _passwordBox;
        private readonly PasswordBox _confirmBox;
        private readonly TextBlock _errorText;
        private readonly Button _registerButton;
        private SunshineCredentials _result;

        private SunshineRegisterDialog()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            SizeToContent = SizeToContent.Height;
            Width = 460;
            ResizeMode = ResizeMode.NoResize;
            FontFamily = Ui.FontFamily;
            FontSize = 12.5;

            var border = new Border();
            border.CornerRadius = new CornerRadius(14);
            border.Background = Palette.CardBrush;
            border.BorderBrush = Palette.CardBorderBrush;
            border.BorderThickness = new Thickness(1);
            border.Padding = new Thickness(24, 22, 24, 20);
            border.Margin = new Thickness(20);
            border.Effect = Ui.Shadow(30, 8, 0.55, Colors.Black);

            var panel = new StackPanel();
            panel.Children.Add(Ui.T("注册 Sunshine 后台账号", 15, Palette.TextBrush, FontWeights.SemiBold));
            var desc = Ui.Wrap(Ui.T("配对手机、修改串流设置都需要一个 Sunshine 后台账号；这里注册一次即可，账号只保存在本机。已经注册过的话点「登录 Sunshine 后台」。", 11.5, Palette.SubBrush, FontWeights.Normal));
            desc.Margin = new Thickness(0, 8, 0, 0);
            panel.Children.Add(desc);

            var userLabel = Ui.T("用户名", 11, Palette.WeakBrush, FontWeights.Normal);
            userLabel.Margin = new Thickness(0, 14, 0, 0);
            panel.Children.Add(userLabel);
            _userBox = Theme.TextField("例如 sunshine");
            _userBox.Margin = new Thickness(0, 6, 0, 0);
            panel.Children.Add(_userBox);

            var passwordLabel = Ui.T("密码（至少 4 位）", 11, Palette.WeakBrush, FontWeights.Normal);
            passwordLabel.Margin = new Thickness(0, 14, 0, 0);
            panel.Children.Add(passwordLabel);
            _passwordBox = MakePasswordBox();
            panel.Children.Add(_passwordBox);

            var confirmLabel = Ui.T("再输一遍密码", 11, Palette.WeakBrush, FontWeights.Normal);
            confirmLabel.Margin = new Thickness(0, 14, 0, 0);
            panel.Children.Add(confirmLabel);
            _confirmBox = MakePasswordBox();
            panel.Children.Add(_confirmBox);

            _errorText = Ui.T("", 11, Palette.DangerBrush, FontWeights.Normal);
            _errorText.Margin = new Thickness(0, 10, 0, 0);
            _errorText.Visibility = Visibility.Collapsed;
            _errorText.TextWrapping = TextWrapping.Wrap;
            panel.Children.Add(_errorText);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(0, 18, 0, 0);
            var cancel = Theme.SecondaryButton("取消");
            cancel.MinWidth = 84;
            cancel.Margin = new Thickness(0, 0, 10, 0);
            cancel.Click += delegate { Close(); };
            _registerButton = Theme.PrimaryButton("注册");
            _registerButton.MinWidth = 84;
            _registerButton.Click += delegate { Attempt(); };
            buttons.Children.Add(cancel);
            buttons.Children.Add(_registerButton);
            panel.Children.Add(buttons);

            border.Child = panel;
            var host = new Grid();
            host.Background = Brushes.Transparent;
            host.Children.Add(border);
            Content = host;

            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) Close();
                else if (e.Key == Key.Enter) Attempt();
            };
            ContentRendered += delegate
            {
                try
                {
                    _userBox.Focus();
                }
                catch
                {
                }
            };
        }

        private static PasswordBox MakePasswordBox()
        {
            var box = new PasswordBox();
            box.Background = Palette.InputBrush;
            box.Foreground = Palette.TextBrush;
            box.BorderBrush = Palette.CardBorderBrush;
            box.BorderThickness = new Thickness(1);
            box.Padding = new Thickness(12, 10, 12, 10);
            box.FontSize = 12.5;
            box.Margin = new Thickness(0, 6, 0, 0);
            return box;
        }

        public static SunshineCredentials Show(Window owner)
        {
            var window = new SunshineRegisterDialog();
            if (owner != null && owner.IsVisible) window.Owner = owner;
            window.ShowDialog();
            return window._result;
        }

        private void ShowError(string message)
        {
            _errorText.Text = message;
            _errorText.Visibility = Visibility.Visible;
        }

        private void Attempt()
        {
            string userName = _userBox.Text == null ? "" : _userBox.Text.Trim();
            string password = _passwordBox.Password == null ? "" : _passwordBox.Password;
            string confirm = _confirmBox.Password == null ? "" : _confirmBox.Password;
            if (userName.Length == 0)
            {
                ShowError("请填一个用户名（例如 sunshine）。");
                _userBox.Focus();
                return;
            }
            if (password.Length < 4)
            {
                ShowError("密码至少 4 位。");
                _passwordBox.Focus();
                return;
            }
            if (password != confirm)
            {
                ShowError("两次输入的密码不一致。");
                _confirmBox.Focus();
                return;
            }
            _errorText.Visibility = Visibility.Collapsed;
            Ui.Busy(_registerButton, "注册中…");
            bool ok;
            int status;
            string error;
            try
            {
                ok = SunshineApi.RegisterAccount(userName, password, out status, out error);
            }
            catch (Exception ex)
            {
                ok = false;
                status = 0;
                error = ex.Message;
            }
            Ui.Unbusy(_registerButton);
            if (ok && status == 200)
            {
                _result = new SunshineCredentials();
                _result.UserName = userName;
                _result.Password = password;
                _result.Remember = true;
                Close();
                return;
            }
            if (status == 401 || status == 403)
            {
                ShowError("这台 Sunshine 已经有账号了：请关掉这里，点「登录 Sunshine 后台」用原来的账号密码登录。");
            }
            else
            {
                ShowError("注册没成功（HTTP " + status.ToString(CultureInfo.InvariantCulture) + "）" +
                          (string.IsNullOrEmpty(error) ? "" : "：" + error));
            }
        }
    }

    // ------------------------------------------------------------------------
    //  串流控制台（内嵌 Sunshine 后台，懒加载 WebView2）
    // ------------------------------------------------------------------------
    internal sealed class ConsolePage : IAppPage
    {
        private const string DefaultConsoleUrl = "https://localhost:47990/";
        private const string RuntimeDownloadUrl = "https://go.microsoft.com/fwlink/p/?LinkId=2124703";

        private readonly MainWindow _host;
        private readonly string _consoleUrl;
        private readonly string _originPrefix;
        private readonly Grid _root;
        private readonly Grid _webHost;
        private readonly Border _overlay;
        private readonly TextBlock _overlayTitle;
        private readonly TextBlock _overlaySub;
        private readonly Button _retryButton;
        private readonly Button _logButton;
        private readonly Button _runtimeButton;
        private readonly Button _reloadButton;
        private readonly Button _browserButton;

        private WebView2 _webView;
        private bool _initStarted;
        private string _savedUserName = "";
        private string _savedPassword = "";
        private bool _authCancelled;
        private string _authHeader = "";
        private bool _loginDialogOpen;
        private bool _pendingLoginAttempt;
        private bool _loginFailureShown;
        private DispatcherTimer _loginTimeoutTimer;
        private int _loginPromptCount;
        private bool _pendingPin;
        private TextBlock _diagnosticText;
        private Button _pinButton;
        private DispatcherTimer _autoRetryTimer;
        private int _autoRetryCount;
        private DispatcherTimer _healthTimer;
        private int _healthReloads;
        private bool _recreating;
        private bool _consoleRecovering;
        private DateTime _sunshineRestartingUntil = DateTime.MinValue;
        private DateTime _navStartedUtc = DateTime.MinValue;
        private int _lastNetFailCount;
        private bool _inlinePageShown;
        private string _assetCacheDir;
        private bool _assetCacheEnabled;
        private int _assetCacheHits;
        private int _assetCacheStores;
        private bool _hadConnected;

        public ConsolePage(MainWindow host)
        {
            _host = host;

            string envConsoleUrl = Environment.GetEnvironmentVariable("GWEN_CONSOLE_URL");
            _consoleUrl = string.IsNullOrEmpty(envConsoleUrl) ? DefaultConsoleUrl : envConsoleUrl.Trim();
            _originPrefix = BuildOriginPrefix(_consoleUrl);

            _webHost = new Grid();
            _webHost.Background = Palette.BgBrush;
            _webHost.Margin = new Thickness(0, 0, 0, 6);

            _reloadButton = Theme.SecondaryButton("刷新");
            _reloadButton.Height = 32;
            _reloadButton.Padding = new Thickness(14, 0, 14, 0);
            _reloadButton.FontSize = 11.5;
            _reloadButton.Click += delegate { ReloadConsole(); };

            _browserButton = Theme.SecondaryButton("在浏览器打开");
            _browserButton.Height = 32;
            _browserButton.Padding = new Thickness(14, 0, 14, 0);
            _browserButton.FontSize = 11.5;
            _browserButton.Margin = new Thickness(8, 0, 0, 0);
            _browserButton.Click += delegate { OpenInBrowser(); };

            _pinButton = Theme.SecondaryButton("去配对页");
            _pinButton.Height = 32;
            _pinButton.Padding = new Thickness(14, 0, 14, 0);
            _pinButton.FontSize = 11.5;
            _pinButton.Margin = new Thickness(0, 0, 8, 0);
            _pinButton.Click += delegate { NavigateToPin(); };

            var headerActions = new StackPanel();
            headerActions.Orientation = System.Windows.Controls.Orientation.Horizontal;
            headerActions.VerticalAlignment = VerticalAlignment.Center;
            headerActions.Children.Add(_pinButton);
            headerActions.Children.Add(_reloadButton);
            headerActions.Children.Add(_browserButton);

            _overlayTitle = Ui.T("正在连接 Sunshine…", 15, Palette.TextBrush, FontWeights.SemiBold);
            _overlayTitle.HorizontalAlignment = HorizontalAlignment.Center;
            _overlayTitle.TextAlignment = TextAlignment.Center;

            _overlaySub = Ui.Wrap(Ui.T("Sunshine 首次启动需要约 20–30 秒，正在自动等待，请稍候…", 11.5, Palette.SubBrush, FontWeights.Normal));
            _overlaySub.HorizontalAlignment = HorizontalAlignment.Center;
            _overlaySub.TextAlignment = TextAlignment.Center;
            _overlaySub.MaxWidth = 360;
            _overlaySub.Margin = new Thickness(0, 6, 0, 0);
            _overlaySub.Visibility = Visibility.Visible;

            _retryButton = Theme.PrimaryButton("重试");
            _retryButton.Height = 32;
            _retryButton.MinWidth = 84;
            _retryButton.FontSize = 11.5;
            _retryButton.Visibility = Visibility.Collapsed;
            _retryButton.Click += delegate { ReloadConsole(); };

            _logButton = Theme.SecondaryButton("打开日志文件夹");
            _logButton.Height = 32;
            _logButton.MinWidth = 116;
            _logButton.FontSize = 11.5;
            _logButton.Margin = new Thickness(8, 0, 0, 0);
            _logButton.Visibility = Visibility.Collapsed;
            _logButton.Click += delegate { Ui.OpenFolder(Paths.StateDir); };

            _runtimeButton = Theme.PrimaryButton("下载运行时");
            _runtimeButton.Height = 32;
            _runtimeButton.MinWidth = 104;
            _runtimeButton.FontSize = 11.5;
            _runtimeButton.Margin = new Thickness(8, 0, 0, 0);
            _runtimeButton.Visibility = Visibility.Collapsed;
            _runtimeButton.Click += delegate
            {
                try
                {
                    Process.Start(new ProcessStartInfo { FileName = RuntimeDownloadUrl, UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Log.Error("打开 WebView2 运行时下载页失败", ex);
                }
            };

            var actionRow = new StackPanel();
            actionRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            actionRow.HorizontalAlignment = HorizontalAlignment.Center;
            actionRow.Margin = new Thickness(0, 18, 0, 0);
            actionRow.Children.Add(_retryButton);
            actionRow.Children.Add(_logButton);
            actionRow.Children.Add(_runtimeButton);

            var cardStack = new StackPanel();
            cardStack.Children.Add(_overlayTitle);
            cardStack.Children.Add(_overlaySub);
            cardStack.Children.Add(actionRow);

            var card = new Border();
            card.CornerRadius = new CornerRadius(14);
            card.Background = Palette.CardBrush;
            card.BorderBrush = Palette.CardBorderBrush;
            card.BorderThickness = new Thickness(1);
            card.Padding = new Thickness(26, 22, 26, 22);
            card.MaxWidth = 460;
            card.HorizontalAlignment = HorizontalAlignment.Center;
            card.VerticalAlignment = VerticalAlignment.Center;
            card.Effect = Ui.Shadow(30, 8, 0.5, Colors.Black);
            card.Child = cardStack;

            _overlay = new Border();
            _overlay.Background = Palette.MakeBrush(0xCC, 0x0E, 0x10, 0x15);
            _overlay.Child = card;
            _overlay.Visibility = Visibility.Visible;
            _webHost.Children.Add(_overlay);

            _root = new Grid();
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _root.Margin = new Thickness(24, 0, 24, 0);
            _root.Children.Add(Ui.PageHeader("串流控制台", "内置 Sunshine 后台", headerActions));
            Grid.SetRow(_webHost, 1);
            _root.Children.Add(_webHost);

            _diagnosticText = Ui.T("", 11, Palette.WeakBrush, FontWeights.Normal);
            _diagnosticText.Margin = new Thickness(0, 0, 0, 8);
            _diagnosticText.TextTrimming = TextTrimming.CharacterEllipsis;
            Grid.SetRow(_diagnosticText, 2);
            _root.Children.Add(_diagnosticText);
            UpdateDiagnostic("URL: " + _consoleUrl + " | 状态: 待连接");
        }

        private static string BuildOriginPrefix(string url)
        {
            try
            {
                var uri = new Uri(url);
                return uri.Scheme + "://" + uri.Host + (uri.IsDefaultPort ? "" : ":" + uri.Port.ToString(CultureInfo.InvariantCulture));
            }
            catch
            {
                return "https://localhost:47990";
            }
        }

        // 内置控制台换肤：Sunshine 官方网页的 CSS 变量 + 组件样式，全部用 Gwen 自己的
        // 深色配色和图标替换，保留页面上所有控件与功能（只做视觉覆盖，不动 DOM 逻辑）。
        private const string ConsoleThemeCss = @"
:root,html[data-theme],html[data-bs-theme]{
  --color-primary:#4A8FE7!important;
  --color-primary-hover:#6AA6F0!important;
  --color-primary-light:#16243A!important;
  --color-accent:#7A6BE8!important;
  --color-accent-hover:#9586F1!important;
  --color-accent-light:#211D3A!important;
  --color-success:#3DBE7B!important;
  --color-success-hover:#4ED08D!important;
  --color-success-light:#10261C!important;
  --color-danger:#E5484D!important;
  --color-danger-hover:#F05A60!important;
  --color-danger-light:#2A1114!important;
  --color-warning:#E5A93D!important;
  --color-warning-hover:#F2B94F!important;
  --color-warning-light:#2A2110!important;
  --color-info:#4A8FE7!important;
  --color-info-hover:#6AA6F0!important;
  --color-info-light:#16243A!important;
  --color-on-primary:#FFFFFF!important;
  --color-bg-base:#0E1015!important;
  --color-bg-subtle:#12161F!important;
  --color-bg-muted:#181E2A!important;
  --color-surface:#151922!important;
  --color-surface-raised:#1A202C!important;
  --color-border:#222836!important;
  --color-border-strong:#2E3748!important;
  --color-text-base:#E9EDF5!important;
  --color-text-muted:#8B93A7!important;
  --color-text-subtle:#5E6678!important;
  --navbar-bg:linear-gradient(135deg,#0B0D12 0%,#111722 55%,#1A2036 100%)!important;
  --navbar-text:#E9EDF5!important;
  --navbar-text-muted:#8B93A7!important;
}
html,body{background:#0E1015!important;color:#E9EDF5!important;font-family:'Microsoft YaHei UI','Segoe UI',system-ui,-apple-system,sans-serif!important;}
#app,#content,.navbar,.container,.container-fluid{position:relative;z-index:1;}
.navbar,.navbar.navbar-sunshine{
  background:var(--navbar-bg)!important;
  border-bottom:1px solid #222836!important;
  box-shadow:0 10px 30px rgba(0,0,0,.45)!important;
  padding-top:.55rem!important;padding-bottom:.55rem!important;
}
.navbar-brand{display:flex!important;align-items:center!important;gap:10px!important;padding-top:0!important;}
.navbar-brand img{display:none!important;}
.navbar-brand::before{
  content:'';display:inline-block;width:32px;height:32px;border-radius:9px;
  background:url('__ICON96__') center/contain no-repeat;
  box-shadow:0 6px 18px rgba(74,143,231,.35),0 0 0 1px rgba(255,255,255,.06);
}
.navbar-brand::after{content:'Gwen 串流助手';font-size:1.02rem;font-weight:700;letter-spacing:.02em;color:#F2F5FA;}
.navbar .nav-link{color:#A9B4C7!important;border-radius:9px!important;padding:.45rem .8rem!important;margin:0 .1rem!important;font-weight:600!important;}
.navbar .nav-link:hover{color:#E9EDF5!important;background:rgba(255,255,255,.05)!important;}
.navbar .nav-link.router-link-active,.navbar .nav-link.active{color:#fff!important;background:linear-gradient(135deg,rgba(74,143,231,.28),rgba(122,107,232,.24))!important;box-shadow:inset 0 0 0 1px rgba(122,150,255,.35);}
.navbar-toggler{border-color:#2E3748!important;color:#E9EDF5!important;}
.navbar-collapse{background:rgba(17,22,32,.985)!important;border:1px solid #222836!important;border-radius:12px!important;padding:.5rem!important;margin-top:.5rem!important;box-shadow:0 18px 40px rgba(0,0,0,.5)!important;}
@media (min-width:1200px){.navbar-collapse{background:transparent!important;border:none!important;border-radius:0!important;padding:0!important;margin-top:0!important;box-shadow:none!important;}}
.dropdown-menu{background:#141A24!important;border:1px solid #222836!important;border-radius:12px!important;box-shadow:0 18px 40px rgba(0,0,0,.55)!important;}
.dropdown-item{color:#D7DEEA!important;border-radius:8px!important;}
.dropdown-item:hover{background:rgba(74,143,231,.16)!important;color:#fff!important;}
.container h1,.container h2,.container h3,.container h4{color:#E9EDF5!important;letter-spacing:-.01em;}
#content h1{font-weight:700;font-size:1.65rem;margin-bottom:.6rem;}
.card,.card-sunshine{
  background:linear-gradient(180deg,rgba(26,32,44,.94),rgba(19,24,33,.94))!important;
  border:1px solid rgba(46,55,72,.75)!important;
  border-radius:14px!important;
  box-shadow:0 14px 34px rgba(0,0,0,.28)!important;
}
.card-header,.card-footer{background:rgba(255,255,255,.02)!important;border-color:#222836!important;}
.card .card-body{padding:1.15rem 1.25rem!important;}
.btn{border-radius:10px!important;font-weight:600!important;border-width:1px!important;transition:transform .12s ease,box-shadow .12s ease!important;}
.btn:hover{transform:translateY(-1px)!important;box-shadow:0 8px 20px rgba(0,0,0,.32)!important;}
.btn-primary{background:linear-gradient(135deg,#3B7EDC,#6A5AE0)!important;border-color:transparent!important;color:#fff!important;text-shadow:0 1px 2px rgba(0,0,0,.25);}
.btn-primary:hover{background:linear-gradient(135deg,#4A8FE7,#7A6BE8)!important;color:#fff!important;}
.btn-success{background:linear-gradient(135deg,#2FA76A,#3DBE7B)!important;border-color:transparent!important;color:#fff!important;}
.btn-danger{background:linear-gradient(135deg,#C93A3F,#E5484D)!important;border-color:transparent!important;color:#fff!important;}
.btn-warning{background:linear-gradient(135deg,#D69A2F,#E5A93D)!important;border-color:transparent!important;color:#1A1204!important;}
.btn-info{background:linear-gradient(135deg,#3E7FD0,#4A8FE7)!important;border-color:transparent!important;color:#fff!important;}
.btn-secondary{background:#1B2230!important;border-color:#2A3345!important;color:#D7DEEA!important;}
.btn-outline-secondary{color:#A9B4C7!important;border-color:#2E3748!important;}
.btn-outline-secondary:hover{background:#1B2230!important;color:#fff!important;}
.form-control,.form-select,.input-group-text{background:#10141C!important;border:1px solid #222836!important;color:#E9EDF5!important;border-radius:10px!important;}
.form-control:focus,.form-select:focus{border-color:#4A8FE7!important;box-shadow:0 0 0 3px rgba(74,143,231,.22)!important;}
.form-control::placeholder{color:#5E6678!important;}
.form-label,.form-check-label{color:#C9D2E0!important;}
.table{color:#E9EDF5!important;border-color:#222836!important;}
.table>thead th{background:#12161F!important;border-bottom:1px solid #2E3748!important;color:#8B93A7!important;}
.table>tbody>tr{border-color:#1E2431!important;}
.table>tbody>tr:hover{background:rgba(74,143,231,.07)!important;}
.alert{border-radius:12px!important;border-width:1px!important;background:rgba(255,255,255,.03)!important;}
.nav-tabs{border-color:#222836!important;}
.nav-tabs .nav-link{color:#8B93A7!important;}
.nav-tabs .nav-link.active{color:#8FD0FF!important;background:transparent!important;border-bottom-color:#4A8FE7!important;}
.config-page,.toolbar{background:rgba(19,24,33,.92)!important;border:1px solid #222836!important;border-radius:14px!important;}
.config-nav-list .nav-link.active{background:linear-gradient(135deg,#3B7EDC,#6A5AE0)!important;color:#fff!important;box-shadow:0 8px 20px rgba(59,126,220,.28)!important;}
.config-nav-list .nav-link:hover{background:rgba(74,143,231,.12)!important;color:#E9EDF5!important;}
.nav-tabs .nav-link.active{color:#9FCBFF!important;background:rgba(74,143,231,.10)!important;border-bottom-color:#4A8FE7!important;}
.form-check-input:checked{background-color:#4A8FE7!important;border-color:#4A8FE7!important;}
.form-check-input:focus{box-shadow:0 0 0 3px rgba(74,143,231,.22)!important;}
.btn:focus-visible{box-shadow:0 0 0 3px rgba(74,143,231,.35)!important;}
.troubleshooting-logs{background:#0B0E13!important;border-color:#222836!important;}
a{color:#7FB4F5!important;}
a:hover{color:#A9CCFA!important;}
.text-muted{color:#8B93A7!important;}
hr{border-color:#222836!important;}
::-webkit-scrollbar{width:10px;height:10px;}
::-webkit-scrollbar-track{background:#0B0E13;}
::-webkit-scrollbar-thumb{background:#2C3444;border-radius:6px;border:2px solid #0B0E13;}
::-webkit-scrollbar-thumb:hover{background:#3A4459;}
img[src*='logo-sunshine'],img[src*='sunshine.ico']{display:none!important;}
";

        /// <summary>把 assets/gwen-512.png 缩成指定尺寸，返回 PNG 的 base64（失败返回空）。</summary>
        private static string IconBase64(int size)
        {
            try
            {
                string path = Paths.FindAsset("gwen-512.png");
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return "";
                byte[] raw = File.ReadAllBytes(path);
                using (var ms = new MemoryStream(raw))
                using (var src = Drawing.Image.FromStream(ms))
                using (var bmp = new Drawing.Bitmap(size, size, Drawing.Imaging.PixelFormat.Format32bppArgb))
                using (var g = Drawing.Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.HighQuality;
                    g.InterpolationMode = Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    g.Clear(Drawing.Color.Transparent);
                    double scale = Math.Min((double)size / src.Width, (double)size / src.Height);
                    int w = Math.Max(1, (int)Math.Round(src.Width * scale));
                    int h = Math.Max(1, (int)Math.Round(src.Height * scale));
                    g.DrawImage(src, new Drawing.Rectangle((size - w) / 2, (size - h) / 2, w, h));
                    using (var outMs = new MemoryStream())
                    {
                        bmp.Save(outMs, Drawing.Imaging.ImageFormat.Png);
                        return Convert.ToBase64String(outMs.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn("生成控制台图标数据失败：" + ex.Message);
                return "";
            }
        }

        /// <summary>注入到内置控制台每个页面的换肤脚本（只加样式/标题/图标，不动功能）。</summary>
        private static string BuildConsoleThemeScript()
        {
            string icon96 = IconBase64(96);
            if (string.IsNullOrEmpty(icon96))
            {
                icon96 = "R0lGODlhAQABAIAAAAAAAP///ywAAAAAAQABAAACAUwAOw==";
            }
            string css = ConsoleThemeCss.Replace("__ICON96__", "data:image/png;base64," + icon96);
            var js = new StringBuilder();
            js.Append("(function(){\n");
            js.Append("var GWEN_CSS=\"").Append(SunshineApi.JsonEscape(css)).Append("\";\n");
            js.Append("function gwenPost(o){try{if(window.chrome&&window.chrome.webview){window.chrome.webview.postMessage(o);}}catch(e){}}\n");
            js.Append("function gwenApply(){\n");
            js.Append("  try{\n");
            js.Append("    if(!document.head){setTimeout(gwenApply,15);return;}\n");
            js.Append("    var early=document.getElementById('gwen-console-theme');\n");
            js.Append("    if(!early){early=document.createElement('style');early.id='gwen-console-theme';}\n");
            js.Append("    early.textContent=GWEN_CSS;\n");
            js.Append("    if(!early.parentNode){document.head.appendChild(early);}\n");
            js.Append("    document.title='Gwen 串流助手 · 控制台';\n");
            js.Append("    var icon=document.querySelector('link[rel~=\\'icon\\']');\n");
            js.Append("    if(icon){icon.href='data:image/png;base64,").Append(icon96).Append("';}\n");
            js.Append("    var tries=0;\n");
            js.Append("    var timer=setInterval(function(){\n");
            js.Append("      var brand=document.querySelector('.navbar-brand');\n");
            js.Append("      if(brand){brand.setAttribute('title','Gwen 串流助手');var im=brand.querySelector('img');if(im){im.setAttribute('alt','Gwen');}clearInterval(timer);}\n");
            js.Append("      else if(++tries>150){clearInterval(timer);}\n");
            js.Append("    },100);\n");
            js.Append("  }catch(e){}\n");
            js.Append("}\n");
            js.Append("gwenApply();\n");
            js.Append("document.addEventListener('DOMContentLoaded',function(){\n");
            js.Append("  try{var s=document.getElementById('gwen-console-theme');if(s&&s.parentNode){document.head.appendChild(s);}}catch(e){}\n");
            js.Append("});\n");
            // 连接失败上报：Sunshine 重启/服务忙时页面里的 fetch 会失败，宿主侧据此自动恢复。
            js.Append("var gwenFails=0;\n");
            js.Append("var GWEN_TIMEOUT=8000;\n");
            js.Append("try{var gwenFetch=window.fetch;if(gwenFetch){window.fetch=function(){\n");
            js.Append("  var a=arguments;var u='';try{u=(a[0]&&a[0].url)?a[0].url:(''+a[0]);}catch(e){}\n");
            js.Append("  try{if(u){u=new URL(u,location.href).href;}}catch(e){}\n");
            js.Append("  var req=gwenFetch.apply(this,a);\n");
            js.Append("  var guard=new Promise(function(_,rej){setTimeout(function(){var e=new Error('gwen-timeout');e.gwenTimeout=true;rej(e);},GWEN_TIMEOUT);});\n");
            js.Append("  return Promise.race([req,guard]).then(function(r){gwenFails=0;return r;},function(err){gwenFails++;gwenPost({gwen:'netfail',n:gwenFails,url:u,timeout:!!(err&&err.gwenTimeout)});throw err;});\n");
            js.Append("};}}catch(e){}\n");
            js.Append("try{window.addEventListener('error',function(e){try{gwenPost({gwen:'jserror',msg:''+(e.message||'')+' @'+(e.filename||'')+':'+(e.lineno||0)});}catch(x){}});}catch(e){}\n");
            js.Append("try{window.addEventListener('unhandledrejection',function(e){try{var r=e.reason;gwenPost({gwen:'jserror',msg:'promise: '+(r&&(r.message||r))});}catch(x){}});}catch(e){}\n");
            js.Append("try{if(window.XMLHttpRequest){var gwenSend=XMLHttpRequest.prototype.send;XMLHttpRequest.prototype.send=function(){\n");
            js.Append("  var self=this;try{if(self.timeout===0){self.timeout=8000;}}catch(x){}\n");
            js.Append("  if(self.addEventListener){self.addEventListener('error',function(){gwenFails++;gwenPost({gwen:'netfail',n:gwenFails,url:''});});}\n");
            js.Append("  return gwenSend.apply(self,arguments);};}}catch(e){}\n");
            // 页面卡顿遥测：把长任务耗时记到 ui.log，下次排查有据可查。
            js.Append("try{if(window.PerformanceObserver){var gwenLT=[];var gwenPO=new PerformanceObserver(function(list){\n");
            js.Append("  try{var es=list.getEntries();for(var i=0;i<es.length;i++){gwenLT.push(Math.round(es[i].duration));}\n");
            js.Append("  if(gwenLT.length>=6){gwenPost({gwen:'longtask',d:gwenLT.slice(0,6)});gwenLT=[];}}catch(e){}});\n");
            js.Append("  gwenPO.observe({entryTypes:['longtask']});}}catch(e){}\n");
            js.Append("})();");
            return js.ToString();
        }

        public UIElement View
        {
            get { return _root; }
        }

        public void OnActivated()
        {
            if (!_initStarted)
            {
                _initStarted = true;
                StartInit();
                return;
            }
            // 页面从隐藏切回来时 WebView2/HwndHost 偶尔会白屏，回来就先做一次渲染健康检查。
            if (!IsWebViewAlive())
            {
                RecreateWebView();
                return;
            }
            ScheduleConsoleHealthCheck(700);
        }

        public void OnStatus(StatusSnapshot status)
        {
        }

        public bool OnLeaving()
        {
            return true;
        }

        private async void StartInit()
        {
            UpdateDiagnostic("URL: " + _consoleUrl + " | 状态: 初始化中");
            ShowLoading("正在连接 Sunshine…", "第一次打开需要几秒钟准备内置浏览器。");
            try
            {
                if (_webView == null)
                {
                    _webView = new WebView2();
                    _webView.HorizontalAlignment = HorizontalAlignment.Stretch;
                    _webView.VerticalAlignment = VerticalAlignment.Stretch;
                    // 关键：HwndHost 不能用 Collapsed 创建/初始化，否则合成表面尺寸为 0，页面加载成功也全黑。
                    _webView.Visibility = Visibility.Visible;
                    _webHost.Children.Insert(0, _webView);
                }
                _webHost.UpdateLayout();
                await WaitForWebViewLayoutAsync();

                string userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Gwen", "WebView2");
                Directory.CreateDirectory(userDataFolder);
                // WPF 里的 WebView2 在窗口被遮挡/切到后台时会按“occluded”节流，表现为页面很卡、
                // 下拉框半天没反应甚至白屏；关掉这些节流特性（这是 WebView2 + WPF 的已知问题）。
                // --no-proxy-server: 内嵌控制台主要是访问 localhost；走系统代理（用户机器上
                // 有 Clash 之类的本地代理）时，外部请求（GitHub 版本检查 / 精选应用页）
                // 经常挂在代理里导致页面一直转圈，表现为"点了就卡死"。直连即可。
                var webViewOptions = new CoreWebView2EnvironmentOptions(
                    "--no-proxy-server " +
                    "--disable-features=CalculateNativeWinOcclusion " +
                    "--disable-background-timer-throttling " +
                    "--disable-backgrounding-occluded-windows " +
                    "--disable-renderer-backgrounding");
                var initWatch = Stopwatch.StartNew();
                var environment = await CoreWebView2Environment.CreateAsync(null, userDataFolder, webViewOptions);
                long envMs = initWatch.ElapsedMilliseconds;
                await _webView.EnsureCoreWebView2Async(environment);
                Log.Info("控制台初始化：环境 " + envMs + " ms，浏览器控件 " + (initWatch.ElapsedMilliseconds - envMs) + " ms");

                var core = _webView.CoreWebView2;
                if (core == null)
                {
                    ShowRuntimeMissing();
                    return;
                }

                core.ServerCertificateErrorDetected += delegate(object sender, CoreWebView2ServerCertificateErrorDetectedEventArgs e)
                {
                    // Sunshine 用的是自签名证书，不忽略会白屏。
                    e.Action = CoreWebView2ServerCertificateErrorAction.AlwaysAllow;
                };
                // 渲染进程崩溃时 WebView2 会留下一个纯白/纯黑的空窗口，自动恢复。
                core.ProcessFailed += OnWebViewProcessFailed;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.IsStatusBarEnabled = false;
                // 页面里的连接失败 / 长任务遥测通过 postMessage 回到宿主，用于自动恢复。
                core.Settings.IsWebMessageEnabled = true;
                core.WebMessageReceived += OnConsoleWebMessage;
                try
                {
                    // 内嵌控制台主要用鼠标滚轮操作：关掉捏合缩放/滑动导航/自动填充等用不到的
                    // 浏览器特性，减少输入路径上的额外工作。
                    core.Settings.IsPinchZoomEnabled = false;
                    core.Settings.IsSwipeNavigationEnabled = false;
                    core.Settings.IsZoomControlEnabled = false;
                    core.Settings.IsGeneralAutofillEnabled = false;
                    core.Settings.IsPasswordAutosaveEnabled = false;
                }
                catch (Exception settingsEx)
                {
                    Log.Warn("设置内置浏览器交互选项失败：" + settingsEx.Message);
                }
                // Sunshine 的静态资源（Vite 带 hash 文件名）没有 Cache-Control，每次页面切换都会
                // 重新下载 1MB 左右，响应自然慢；这里自己做一份磁盘缓存，二次打开直接命中。
                EnableAssetCache();
                try
                {
                    // 用 Gwen 的深色主题替换 Sunshine 官方外观（隐藏官方图标/品牌、换配色和背景）。
                    await core.AddScriptToExecuteOnDocumentCreatedAsync(BuildConsoleThemeScript());
                }
                catch (Exception themeEx)
                {
                    Log.Warn("内置控制台换肤注入失败：" + themeEx.Message);
                }

                if (string.IsNullOrEmpty(_authHeader))
                {
                    _authHeader = _host.GetSunshineAuthHeader();
                    string cachedUser;
                    string cachedPassword;
                    if (_host.GetSunshineCredentials(out cachedUser, out cachedPassword))
                    {
                        _savedUserName = cachedUser;
                        _savedPassword = cachedPassword;
                    }
                }

                // 主方案：给发往 Sunshine 后台的所有请求注入 Authorization 头（SPA 的 XHR 也会带上）。
                core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
                core.WebResourceRequested += OnWebResourceRequested;

                // 兜底：如果 WebView2 仍然要求基本认证，有凭据就直接应答，没有就取消并弹登录框。
                core.BasicAuthenticationRequested += OnBasicAuthenticationRequested;
                core.WebResourceResponseReceived += OnWebResourceResponseReceived;

                core.NavigationStarting += delegate(object sender, CoreWebView2NavigationStartingEventArgs e)
                {
                    _navStartedUtc = DateTime.UtcNow;
                    UpdateDiagnostic("URL: " + (e.Uri == null ? _consoleUrl : e.Uri) + " | 状态: 连接中");
                    ShowLoading("正在连接 Sunshine…", "正在打开内置的 Sunshine 后台。");
                };
                core.NavigationCompleted += delegate(object sender, CoreWebView2NavigationCompletedEventArgs e)
                {
                    OnNavigationCompleted(e);
                };

                _webView.Visibility = Visibility.Visible;
                _webView.UpdateLayout();
                // Sunshine 首次启动（或刚安装完）要 20–30 秒才监听网页端口：
                // 先等待接口就绪再导航，避免一打开就显示“连不上/错误页”。
                string probedLocale;
                if (!SunshineApi.TryGetConfigLocale(out probedLocale))
                {
                    ShowInlineStatus("Sunshine 正在启动…", "首次启动大约需要 20–30 秒，正在自动等待，请稍候…", false, false);
                    UpdateDiagnostic("URL: " + _consoleUrl + " | 状态: 等待 Sunshine 启动");
                    bool ready = await Task.Run(delegate { return SunshineApi.WaitForReady(45000); });
                    if (!ready)
                    {
                        ShowInlineStatus("Sunshine 还在启动…", "已经等待 45 秒仍未就绪，正在继续自动重试；也可以点下面的按钮或查看日志。", true, true);
                        UpdateDiagnostic("URL: " + _consoleUrl + " | 状态: Sunshine 启动超时，自动重试中");
                        StartAutoRetry();
                        return;
                    }
                }
                UpdateDiagnostic("URL: " + _consoleUrl + " | 状态: Sunshine 已就绪，正在打开内置后台");
                if (_pendingPin)
                {
                    _pendingPin = false;
                    _webView.Source = new Uri(SunshineApi.Origin + "/pin");
                }
                else
                {
                    _webView.Source = new Uri(_consoleUrl);
                }
            }
            catch (Exception ex)
            {
                Log.Error("初始化 WebView2 失败", ex);
                ShowRuntimeMissing();
            }
        }

        private void OnWebResourceRequested(object sender, CoreWebView2WebResourceRequestedEventArgs e)
        {
            try
            {
                // 静态资源优先走本地磁盘缓存：Sunshine 的 Vite 资源名带内容 hash，可以直接当作
                // immutable 缓存，页面切换时不再逐个请求 localhost，也就不会卡在宿主的
                // WebResourceRequested 回调上。
                if (TryServeCachedAsset(e)) return;
                if (string.IsNullOrEmpty(_authHeader) || e.Request == null || e.Request.Uri == null) return;
                if (e.Request.Uri.StartsWith(_originPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    e.Request.Headers.SetHeader("Authorization", _authHeader);
                }
            }
            catch (Exception ex)
            {
                Log.Warn("注入 Sunshine Authorization 头失败：" + ex.Message);
            }
        }

        private void OnWebResourceResponseReceived(object sender, CoreWebView2WebResourceResponseReceivedEventArgs e)
        {
            try
            {
                if (e.Request == null || e.Request.Uri == null) return;
                if (!e.Request.Uri.StartsWith(_originPrefix, StringComparison.OrdinalIgnoreCase)) return;
                if (e.Response == null) return;
                if (e.Response.StatusCode == 200)
                {
                    StoreAssetInCache(e.Request.Uri, e.Response);
                    return;
                }
                if (e.Response.StatusCode != 401) return;
                if (string.IsNullOrEmpty(_authHeader)) return;
                // 带着 Authorization 头仍返回 401：用户名或密码不正确。
                _loginFailureShown = true;
                _authHeader = "";
                _savedUserName = "";
                _savedPassword = "";
                _pendingLoginAttempt = false;
                _authCancelled = false;
                UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 用户名或密码不正确");
                ShowLoginRequired();
                var app = Application.Current;
                if (app != null && !_loginDialogOpen)
                {
                    app.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(PromptLoginAndRetry));
                }
            }
            catch (Exception ex)
            {
                Log.Warn("处理 Sunshine 响应失败：" + ex.Message);
            }
        }

        // ------------------------------ 内置控制台资源缓存 ------------------------------

        private void EnableAssetCache()
        {
            try
            {
                _assetCacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Gwen", "console-cache");
                Directory.CreateDirectory(_assetCacheDir);
                _assetCacheEnabled = true;
                PruneAssetCache();
            }
            catch (Exception ex)
            {
                Log.Warn("初始化控制台资源缓存失败：" + ex.Message);
                _assetCacheEnabled = false;
            }
        }

        private static bool IsCacheableAssetPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            return path.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase) ||
                   path.StartsWith("/images/", StringComparison.OrdinalIgnoreCase);
        }

        private static string AssetCacheKey(string absolutePath)
        {
            using (var sha = SHA1.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(absolutePath));
                var sb = new StringBuilder(40);
                for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
                return sb.ToString() + ".bin";
            }
        }

        private static string MimeForAsset(string path)
        {
            string ext = "";
            try { ext = Path.GetExtension(path); } catch { }
            switch ((ext == null ? "" : ext).ToLowerInvariant())
            {
                case ".js":
                case ".mjs": return "text/javascript; charset=utf-8";
                case ".css": return "text/css; charset=utf-8";
                case ".json":
                case ".map": return "application/json; charset=utf-8";
                case ".html": return "text/html; charset=utf-8";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".gif": return "image/gif";
                case ".webp": return "image/webp";
                case ".svg": return "image/svg+xml";
                case ".ico": return "image/x-icon";
                case ".woff": return "font/woff";
                case ".woff2": return "font/woff2";
                case ".ttf": return "font/ttf";
                case ".wasm": return "application/wasm";
                default: return "application/octet-stream";
            }
        }

        private bool TryServeCachedAsset(CoreWebView2WebResourceRequestedEventArgs e)
        {
            if (!_assetCacheEnabled || e == null || e.Request == null || e.Request.Uri == null) return false;
            try
            {
                Uri uri;
                if (!Uri.TryCreate(e.Request.Uri, UriKind.Absolute, out uri)) return false;
                if (!string.Equals(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase)) return false;
                if (!uri.AbsoluteUri.StartsWith(_originPrefix, StringComparison.OrdinalIgnoreCase)) return false;
                if (!IsCacheableAssetPath(uri.AbsolutePath)) return false;
                string file = Path.Combine(_assetCacheDir, AssetCacheKey(uri.AbsolutePath));
                if (!File.Exists(file)) return false;
                byte[] bytes = File.ReadAllBytes(file);
                if (bytes.Length == 0) return false;
                string headers = "Content-Type: " + MimeForAsset(uri.AbsolutePath) +
                                 "\r\nCache-Control: public, max-age=31536000, immutable";
                var stream = new MemoryStream(bytes, false);
                e.Response = _webView.CoreWebView2.Environment.CreateWebResourceResponse(stream, 200, "OK", headers);
                _assetCacheHits++;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async void StoreAssetInCache(string url, CoreWebView2WebResourceResponseView response)
        {
            if (!_assetCacheEnabled || response == null) return;
            try
            {
                Uri uri;
                if (!Uri.TryCreate(url, UriKind.Absolute, out uri)) return;
                if (!IsCacheableAssetPath(uri.AbsolutePath)) return;
                string encoding = "";
                try { encoding = response.Headers.GetHeader("Content-Encoding"); } catch { }
                if (!string.IsNullOrEmpty(encoding)) return;
                using (var content = await response.GetContentAsync())
                {
                    if (content == null) return;
                    using (var ms = new MemoryStream())
                    {
                        await content.CopyToAsync(ms);
                        byte[] bytes = ms.ToArray();
                        if (bytes.Length == 0) return;
                        string file = Path.Combine(_assetCacheDir, AssetCacheKey(uri.AbsolutePath));
                        if (File.Exists(file)) return;
                        string tmp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
                        File.WriteAllBytes(tmp, bytes);
                        try { File.Move(tmp, file); }
                        catch
                        {
                            try { File.Copy(tmp, file, true); } catch { }
                            try { File.Delete(tmp); } catch { }
                        }
                        _assetCacheStores++;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn("缓存控制台资源失败：" + ex.Message);
            }
        }

        private void PruneAssetCache()
        {
            try
            {
                var dir = new DirectoryInfo(_assetCacheDir);
                var files = dir.GetFiles("*.bin");
                if (files.Length <= 1500) return;
                Array.Sort(files, delegate(FileInfo a, FileInfo b) { return a.LastWriteTimeUtc.CompareTo(b.LastWriteTimeUtc); });
                int remove = files.Length - 1200;
                for (int i = 0; i < remove; i++)
                {
                    try { files[i].Delete(); } catch { }
                }
            }
            catch { }
        }

        private void OnBasicAuthenticationRequested(object sender, CoreWebView2BasicAuthenticationRequestedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(_authHeader))
                {
                    // 已经带着凭据还被要求基本认证 => 用户名或密码不正确。
                    _host.ClearSunshineCredentials();
                    _authHeader = "";
                    _savedUserName = "";
                    _savedPassword = "";
                    _pendingLoginAttempt = false;
                    e.Cancel = true;
                    UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 用户名或密码不正确");
                    ShowLoginRequired();
                    var retryApp = Application.Current;
                    if (retryApp != null && !_loginDialogOpen)
                    {
                        retryApp.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(PromptLoginAndRetry));
                    }
                    return;
                }
                e.Cancel = true;
                var app = Application.Current;
                if (app != null) app.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(PromptLoginAndRetry));
            }
            catch (Exception ex)
            {
                Log.Error("处理 Sunshine 后台登录请求失败", ex);
                e.Cancel = true;
            }
        }

        private void StopLoginTimeout()
        {
            if (_loginTimeoutTimer != null)
            {
                _loginTimeoutTimer.Stop();
                _loginTimeoutTimer = null;
            }
        }

        private void StartLoginTimeout()
        {
            StopLoginTimeout();
            _loginTimeoutTimer = new DispatcherTimer();
            _loginTimeoutTimer.Interval = TimeSpan.FromSeconds(5);
            _loginTimeoutTimer.Tick += delegate
            {
                StopLoginTimeout();
                // 5 秒还没加载成功，按“用户名或密码不正确”处理并重新弹登录框。
                if (_overlay.Visibility == Visibility.Collapsed) return;
                if (string.IsNullOrEmpty(_authHeader) && !_pendingLoginAttempt) return;
                _authHeader = "";
                _savedUserName = "";
                _savedPassword = "";
                _pendingLoginAttempt = false;
                UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 用户名或密码不正确");
                ShowLoginRequired();
                var app = Application.Current;
                if (app != null && !_loginDialogOpen)
                {
                    app.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(PromptLoginAndRetry));
                }
            };
            _loginTimeoutTimer.Start();
        }

        private void PromptLoginAndRetry()
        {
            if (_loginDialogOpen) return;
            _loginDialogOpen = true;
            _loginPromptCount++;
            try
            {
                // 第二次及以后弹登录框 = 上一次账号密码没通过。
                if (_loginPromptCount > 1)
                {
                    UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 用户名或密码不正确");
                }
                // 弹登录框时先收起后面的“连不上/需要登录”错误卡片，避免闪烁。
                _overlay.Visibility = Visibility.Collapsed;
                bool loginOk = false;
                _host.ShowSunshineLogin(delegate(bool success) { loginOk = success; });
                if (!loginOk)
                {
                    ShowLoginRequired();
                    return;
                }
                _authHeader = _host.GetSunshineAuthHeader();
                string loginUser;
                string loginPassword;
                if (_host.GetSunshineCredentials(out loginUser, out loginPassword))
                {
                    _savedUserName = loginUser;
                    _savedPassword = loginPassword;
                }
                _pendingLoginAttempt = true;
                NavigateConsole("正在登录…", "已收到账号密码，正在重新加载 Sunshine 后台。");
                StartLoginTimeout();
            }
            catch (Exception ex)
            {
                Log.Error("登录 Sunshine 后台失败", ex);
                ShowNavigationError(CoreWebView2WebErrorStatus.Unknown);
            }
            finally
            {
                _loginDialogOpen = false;
            }
        }

        private void OnNavigationCompleted(CoreWebView2NavigationCompletedEventArgs e)
        {
            try
            {
                if (e.IsSuccess)
                {
                    // 我们自己插入的深色提示页（等待/错误）不算“控制台已连接”。
                    if (_inlinePageShown)
                    {
                        _inlinePageShown = false;
                        UpdateDiagnostic("URL: " + _consoleUrl + " | 状态: 正在等待 Sunshine…");
                        return;
                    }
                    _hadConnected = true;
                    StopAutoRetry();
                    _autoRetryCount = 0;
                    _healthReloads = 0;
                    _authCancelled = false;
                    _pendingLoginAttempt = false;
                    _loginPromptCount = 0;
                    _lastNetFailCount = 0;
                    _sunshineRestartingUntil = DateTime.MinValue;
                    StopLoginTimeout();
                    _overlay.Visibility = Visibility.Collapsed;
                    if (_webView != null)
                    {
                        _webView.Visibility = Visibility.Visible;
                        _webView.UpdateLayout();
                    }
                    UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 已连接");
                    if (_navStartedUtc != DateTime.MinValue)
                    {
                        Log.Info("控制台页面已加载（" + (int)(DateTime.UtcNow - _navStartedUtc).TotalMilliseconds + " ms，资源缓存命中 " + _assetCacheHits.ToString(CultureInfo.InvariantCulture) + " / 新增 " + _assetCacheStores.ToString(CultureInfo.InvariantCulture) + "）");
                        _navStartedUtc = DateTime.MinValue;
                    }
                    ScheduleConsoleHealthCheck(1600);
                }
                else
                {
                    // 被我们自己的新导航打断（例如用户连续点刷新/切页）不是错误：直接忽略，
                    // 否则会触发自动重试、再打断下一次导航，页面看起来就像"卡死"。
                    if (e.WebErrorStatus == CoreWebView2WebErrorStatus.ConnectionAborted)
                    {
                        return;
                    }
                    Log.Warn("控制台导航失败：" + e.WebErrorStatus.ToString() + " url=" + GetCurrentUrl());
                    if (_loginFailureShown)
                    {
                        // 401 响应已经显示过“用户名或密码不正确”，不要被随后的导航失败覆盖。
                        _loginFailureShown = false;
                        return;
                    }
                    bool wrongPassword = !_authCancelled &&
                        (e.WebErrorStatus == CoreWebView2WebErrorStatus.ValidAuthenticationCredentialsRequired ||
                         (_pendingLoginAttempt && e.WebErrorStatus == CoreWebView2WebErrorStatus.Unknown));
                    if (wrongPassword)
                    {
                        // 账号密码错误（Sunshine 401 在 WebView2 里可能映射成 Unknown）：清凭据并自动重新弹登录框。
                        _pendingLoginAttempt = false;
                        _authHeader = "";
                        _savedUserName = "";
                        _savedPassword = "";
                        UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 用户名或密码不正确");
                        ShowLoginRequired();
                        var app2 = Application.Current;
                        if (app2 != null && !_loginDialogOpen)
                        {
                            app2.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(PromptLoginAndRetry));
                        }
                    }
                    else if (_authCancelled)
                    {
                        _authCancelled = false;
                        _pendingLoginAttempt = false;
                        _authHeader = "";
                        _savedUserName = "";
                        _savedPassword = "";
                        UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 未登录");
                        ShowLoginRequired();
                    }
                    else
                    {
                        _pendingLoginAttempt = false;
                        // Sunshine 首次启动/刚重启时，WebView2 会先拿到“连接被拒绝”。
                        // 这里先自动重试一段时间，等 Sunshine 起来后会自动进入控制台，
                        // 只有重试用完才显示错误页。
                        bool appRestarting = DateTime.UtcNow < _sunshineRestartingUntil;
                        if ((appRestarting || IsRecoverableStartupError(e.WebErrorStatus)) && _autoRetryCount < 80)
                        {
                            UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: Sunshine 正在启动，自动重试中");
                            bool reconnecting = _hadConnected && !appRestarting;
                            ShowInlineStatus(
                                appRestarting ? "Sunshine 正在重启…" : (reconnecting ? "连接中断，正在自动重连…" : "Sunshine 正在启动…"),
                                appRestarting
                                    ? "正在应用设置并重启 Sunshine（约 30 秒）。\n恢复后会自动连接回来，不用管它。"
                                    : (reconnecting
                                        ? "Sunshine 刚才重启或短暂无响应，正在自动重连（第 " + (_autoRetryCount + 1).ToString(CultureInfo.InvariantCulture) + " 次）。\n连上以后会自动回到后台页面。"
                                        : "首次启动大约需要 20–30 秒（已自动重试 " + (_autoRetryCount + 1).ToString(CultureInfo.InvariantCulture) + " 次）。\n准备好以后会自动进入后台。"),
                                false, false);
                            StartAutoRetry();
                            return;
                        }
                        UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 加载失败（" + e.WebErrorStatus.ToString() + "）");
                        ShowInlineStatus(
                            "连不上 Sunshine 后台",
                            "Sunshine 没在运行，或者还在启动中。\n点「重新连接」再试一次；一直不行就打开日志文件夹，把日志发给我。",
                            true, true);
                        StartAutoRetry();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("处理 WebView2 导航结果失败", ex);
            }
        }

        private string GetCurrentUrl()
        {
            try
            {
                if (_webView != null && _webView.Source != null) return _webView.Source.ToString();
            }
            catch
            {
            }
            return _consoleUrl;
        }

        private async Task WaitForWebViewLayoutAsync()
        {
            for (int i = 0; i < 80; i++)
            {
                if (_webView == null) return;
                if (_webView.ActualWidth > 2 && _webView.ActualHeight > 2) return;
                await Task.Delay(25);
            }
        }

        private void UpdateDiagnostic(string text)
        {
            try
            {
                if (_diagnosticText != null) _diagnosticText.Text = text;
            }
            catch
            {
            }
        }

        public void NavigateToPin()
        {
            try
            {
                _pendingPin = true;
                if (_webView != null && _webView.CoreWebView2 != null)
                {
                    _webView.Visibility = Visibility.Visible;
                    _overlay.Visibility = Visibility.Collapsed;
                    _webView.Source = new Uri(SunshineApi.Origin + "/pin");
                }
                else
                {
                    if (!_initStarted)
                    {
                        _initStarted = true;
                        StartInit();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("打开 Sunshine 配对页失败", ex);
            }
        }

        private void NavigateConsole(string title, string sub)
        {
            try
            {
                ShowLoading(title, sub);
                if (_webView == null) return;
                _webView.Visibility = Visibility.Visible;
                string url = _consoleUrl;
                url += (url.IndexOf('?') >= 0 ? "&" : "?") + "gwent=" + DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture);
                _webView.Source = new Uri(url);
            }
            catch (Exception ex)
            {
                Log.Error("重新加载串流控制台失败", ex);
                ShowNavigationError(CoreWebView2WebErrorStatus.Unknown);
            }
        }

        private void ShowLoginRequired()
        {
            try
            {
                _overlayTitle.Text = "需要登录 Sunshine 后台";
                _overlaySub.Text = "Sunshine 网页需要用户名和密码。请点「重试」重新输入你第一次运行 Sunshine 时设置的后台账号（不是 Moonlight 的配对 PIN）；如果刚才是密码输错了，重新输入一次即可。";
                _overlaySub.Visibility = Visibility.Visible;
                _retryButton.Visibility = Visibility.Visible;
                _logButton.Visibility = Visibility.Visible;
                _runtimeButton.Visibility = Visibility.Collapsed;
                _overlay.Visibility = Visibility.Visible;
                if (_webView != null) _webView.Visibility = Visibility.Collapsed;
                UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 未登录");
            }
            catch (Exception ex)
            {
                Log.Error("显示 Sunshine 登录提示失败", ex);
            }
        }

        private void ShowLoading(string title, string sub)
        {
            try
            {
                _overlayTitle.Text = title;
                _overlaySub.Text = sub == null ? "" : sub;
                _overlaySub.Visibility = string.IsNullOrEmpty(sub) ? Visibility.Collapsed : Visibility.Visible;
                _retryButton.Visibility = Visibility.Collapsed;
                _logButton.Visibility = Visibility.Collapsed;
                _runtimeButton.Visibility = Visibility.Collapsed;
                _overlay.Visibility = Visibility.Visible;
                // 加载层可见时不要折叠 WebView2：导航中折叠/展开 HwndHost 会让合成表面失效（黑屏）。
            }
            catch (Exception ex)
            {
                Log.Error("显示串流控制台加载层失败", ex);
            }
        }

        private void ShowNavigationError(CoreWebView2WebErrorStatus status)
        {
            try
            {
                StopAutoRetry();
                _overlayTitle.Text = "连不上 Sunshine 后台";
                string detail = status == CoreWebView2WebErrorStatus.Unknown ? "" : "\n（" + status.ToString() + "）";
                _overlaySub.Text = "Sunshine 没在运行，或者还在启动中。请点「重试」；如果一直不行，点「打开日志文件夹」把日志发我。" + detail;
                _overlaySub.Visibility = Visibility.Visible;
                _retryButton.Visibility = Visibility.Visible;
                _logButton.Visibility = Visibility.Visible;
                _runtimeButton.Visibility = Visibility.Collapsed;
                _overlay.Visibility = Visibility.Visible;
                if (_webView != null) _webView.Visibility = Visibility.Collapsed;
                UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: 加载失败（" + status.ToString() + "）");
            }
            catch (Exception ex)
            {
                Log.Error("显示串流控制台错误层失败", ex);
            }
        }

        private static bool IsRecoverableStartupError(CoreWebView2WebErrorStatus status)
        {
            return status == CoreWebView2WebErrorStatus.CannotConnect ||
                   status == CoreWebView2WebErrorStatus.ConnectionAborted ||
                   status == CoreWebView2WebErrorStatus.ConnectionReset ||
                   status == CoreWebView2WebErrorStatus.Timeout ||
                   status == CoreWebView2WebErrorStatus.ServerUnreachable ||
                   status == CoreWebView2WebErrorStatus.Unknown;
        }

        private void StartAutoRetry()
        {
            try
            {
                _autoRetryCount++;
                if (_autoRetryTimer == null)
                {
                    _autoRetryTimer = new DispatcherTimer();
                    _autoRetryTimer.Interval = TimeSpan.FromMilliseconds(1500);
                    _autoRetryTimer.Tick += delegate
                    {
                        try
                        {
                            if (_webView == null || _webView.CoreWebView2 == null) return;
                            string target = _consoleUrl;
                            string url = target;
                            url += (url.IndexOf('?') >= 0 ? "&" : "?") + "gwent=" + DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture);
                            _webView.Source = new Uri(url);
                        }
                        catch (Exception ex)
                        {
                            Log.Warn("自动重试打开控制台失败：" + ex.Message);
                        }
                    };
                }
                _autoRetryTimer.Start();
            }
            catch (Exception ex)
            {
                Log.Warn("启动控制台自动重试失败：" + ex.Message);
            }
        }

        private void StopAutoRetry()
        {
            try
            {
                if (_autoRetryTimer != null) _autoRetryTimer.Stop();
            }
            catch
            {
            }
        }

        /// <summary>WebView2 崩溃后原控件已经不可用，必须丢弃并重建一个新的。</summary>
        private bool IsWebViewAlive()
        {
            try
            {
                return _webView != null && _webView.CoreWebView2 != null;
            }
            catch
            {
                return false;
            }
        }

        private void RecreateWebView()
        {
            if (_recreating) return;
            _recreating = true;
            try
            {
                Log.Warn("正在重建内置浏览器（旧控件已不可用）");
                try { if (_healthTimer != null) _healthTimer.Stop(); }
                catch { }
                try { if (_autoRetryTimer != null) _autoRetryTimer.Stop(); }
                catch { }
                if (_webView != null)
                {
                    try { _webHost.Children.Remove(_webView); }
                    catch { }
                    try { _webView.Dispose(); }
                    catch { }
                    _webView = null;
                }
                _initStarted = false;
                _healthReloads = 0;
                _consoleRecovering = false;
                _lastNetFailCount = 0;
                ShowLoading("控制台正在恢复…", "内置浏览器刚才异常了，正在自动重建。");
                Application.Current.Dispatcher.BeginInvoke(new Action(delegate
                {
                    _recreating = false;
                    try { StartInit(); }
                    catch (Exception ex) { Log.Error("重建内置浏览器失败", ex); ShowNavigationError(CoreWebView2WebErrorStatus.Unknown); }
                }), DispatcherPriority.Normal);
            }
            catch (Exception ex)
            {
                _recreating = false;
                Log.Warn("重建内置浏览器失败：" + ex.Message);
            }
        }

        private void OnWebViewProcessFailed(object sender, CoreWebView2ProcessFailedEventArgs e)
        {
            try
            {
                Log.Warn("内置浏览器进程异常：" + e.ProcessFailedKind.ToString());
                // 浏览器进程崩溃后旧控件无法再 Reload，只能丢弃重建。
                Application.Current.Dispatcher.BeginInvoke(new Action(RecreateWebView), DispatcherPriority.Normal);
            }
            catch (Exception ex)
            {
                Log.Warn("处理内置浏览器进程异常失败：" + ex.Message);
            }
        }

        /// <summary>控制台页面里 fetch/XHR 失败、长任务过多时发回宿主。</summary>
        private void OnConsoleWebMessage(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                if (e == null) return;
                JValue node;
                if (!Json.TryParse(e.WebMessageAsJson, out node) || node.Kind != JKind.Object) return;
                string kind = node.Get("gwen").AsString("");
                if (kind == "longtask")
                {
                    JValue d = node.Get("d");
                    if (d.Kind == JKind.Array && d.Items != null && d.Items.Count > 0)
                    {
                        var sb = new StringBuilder();
                        for (int i = 0; i < d.Items.Count; i++)
                        {
                            if (i > 0) sb.Append(",");
                            sb.Append(d.Items[i].AsInt(0).ToString(CultureInfo.InvariantCulture));
                        }
                        Log.Info("控制台页面长任务(ms)：" + sb.ToString());
                    }
                }
                else if (kind == "netfail")
                {
                    string url = node.Get("url").AsString("");
                    int n = node.Get("n").AsInt(0);
                    bool local = string.IsNullOrEmpty(url) || url.StartsWith(_originPrefix, StringComparison.OrdinalIgnoreCase);
                    if (!local)
                    {
                        // 外部请求失败（版本检查/精选应用）只记录；不要让宿主反复重载页面。
                        Log.Warn("控制台外部请求失败：" + url + "（连续 " + n.ToString(CultureInfo.InvariantCulture) + " 次）");
                        return;
                    }
                    if (n < 3 || n == _lastNetFailCount) return;
                    _lastNetFailCount = n;
                    Log.Warn("控制台页面连接失败（连续 " + n.ToString(CultureInfo.InvariantCulture) + " 次）：" + url);
                    TryRecoverConsoleConnection();
                }
                else if (kind == "jserror")
                {
                    string msg = node.Get("msg").AsString("");
                    if (!string.IsNullOrEmpty(msg)) Log.Warn("控制台页面脚本错误：" + msg);
                }
                else if (kind == "retry")
                {
                    StopAutoRetry();
                    ReloadConsole();
                }
                else if (kind == "logs")
                {
                    Ui.OpenFolder(Paths.StateDir);
                }
            }
            catch (Exception ex)
            {
                Log.Warn("处理控制台页面消息失败：" + ex.Message);
            }
        }

        /// <summary>
        /// WebView2 的 HwndHost 永远画在 WPF 元素之上（airspace），所以 WPF 的加载/错误层
        /// 盖不住浏览器自带的“无法访问此页面”。这里在 WebView2 内部显示一张自己的深色提示页，
        /// 彻底不再出现 Edge 的报错页。
        /// </summary>
        private void ShowInlineStatus(string title, string sub, bool showRetry, bool showLogs)
        {
            try
            {
                if (_webView == null || _webView.CoreWebView2 == null || _webView.Visibility != Visibility.Visible)
                {
                    ShowLoading(title, sub);
                    return;
                }
                string html = BuildInlineStatusHtml(title, sub, showRetry, showLogs);
                _inlinePageShown = true;
                StopAutoRetry();
                _webView.CoreWebView2.NavigateToString(html);
                _overlay.Visibility = Visibility.Collapsed;
                UpdateDiagnostic("URL: " + GetCurrentUrl() + " | 状态: " + title);
            }
            catch (Exception ex)
            {
                Log.Warn("显示内置提示页失败：" + ex.Message);
                ShowLoading(title, sub);
            }
        }

        private string BuildInlineStatusHtml(string title, string sub, bool showRetry, bool showLogs)
        {
            string icon = IconBase64(96);
            string iconUri = string.IsNullOrEmpty(icon) ? "" : "data:image/png;base64," + icon;
            var sb = new StringBuilder();
            sb.Append("<!doctype html><html><head><meta charset=\"utf-8\"><title>Gwen 串流助手</title><style>");
            sb.Append("html,body{margin:0;height:100%;background:#0E1015;color:#E9EDF5;font-family:'Microsoft YaHei UI','Segoe UI',sans-serif;}");
            sb.Append("body{display:flex;align-items:center;justify-content:center;}");
            sb.Append(".card{max-width:470px;text-align:center;padding:34px 30px;border-radius:16px;background:linear-gradient(180deg,#181D28,#12161F);border:1px solid #222836;box-shadow:0 18px 44px rgba(0,0,0,.45);}");
            if (iconUri.Length > 0)
            {
                sb.Append(".logo{width:64px;height:64px;border-radius:16px;background:url('").Append(iconUri).Append("') center/contain no-repeat;margin:0 auto 18px;box-shadow:0 8px 24px rgba(74,143,231,.35);}");
            }
            sb.Append("h1{font-size:19px;margin:0 0 10px;font-weight:700;}");
            sb.Append("p{font-size:13px;line-height:1.75;color:#8B93A7;margin:0 0 20px;white-space:pre-wrap;}");
            sb.Append(".spin{width:26px;height:26px;margin:0 auto 18px;border-radius:50%;border:3px solid rgba(74,143,231,.25);border-top-color:#4A8FE7;animation:gsp 1s linear infinite;}");
            sb.Append("@keyframes gsp{to{transform:rotate(360deg);}}");
            sb.Append(".row{display:flex;gap:10px;justify-content:center;}");
            sb.Append("button{cursor:pointer;font:inherit;font-weight:600;padding:9px 18px;border-radius:10px;border:1px solid transparent;background:linear-gradient(135deg,#3B7EDC,#6A5AE0);color:#fff;}");
            sb.Append("button.ghost{background:#1B2230;border-color:#2A3345;color:#D7DEEA;}");
            sb.Append("</style></head><body><div class=\"card\">");
            if (iconUri.Length > 0) sb.Append("<div class=\"logo\"></div>");
            if (!showRetry) sb.Append("<div class=\"spin\"></div>");
            sb.Append("<h1>").Append(HtmlEscape(title)).Append("</h1>");
            sb.Append("<p>").Append(HtmlEscape(sub)).Append("</p>");
            if (showRetry || showLogs)
            {
                sb.Append("<div class=\"row\">");
                if (showRetry) sb.Append("<button onclick=\"gwenPost('retry')\">重新连接</button>");
                if (showLogs) sb.Append("<button class=\"ghost\" onclick=\"gwenPost('logs')\">打开日志文件夹</button>");
                sb.Append("</div>");
            }
            sb.Append("<script>function gwenPost(a){try{window.chrome.webview.postMessage({gwen:a});}catch(e){}}</script>");
            sb.Append("</div></body></html>");
            return sb.ToString();
        }

        private static string HtmlEscape(string s)
        {
            if (s == null) return "";
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        /// <summary>Sunshine 短暂不可用（重启/服务忙）后自动恢复：等接口重新就绪，再重载当前页面。</summary>
        private void TryRecoverConsoleConnection()
        {
            if (_consoleRecovering) return;
            _consoleRecovering = true;
            Task.Run(delegate
            {
                bool ready = false;
                for (int i = 0; i < 12 && !ready; i++)
                {
                    try { ready = SunshineApi.WaitForReady(5000); }
                    catch { ready = false; }
                }
                try
                {
                    Application.Current.Dispatcher.BeginInvoke(new Action(delegate
                    {
                        try
                        {
                            _consoleRecovering = false;
                            if (!ready || !IsWebViewAlive()) return;
                            Log.Info("Sunshine 已恢复，自动重新加载控制台页面");
                            _lastNetFailCount = 0;
                            _webView.CoreWebView2.Reload();
                        }
                        catch (Exception ex)
                        {
                            Log.Warn("自动恢复控制台失败：" + ex.Message);
                        }
                    }), DispatcherPriority.Background);
                }
                catch
                {
                    _consoleRecovering = false;
                }
            });
        }

        /// <summary>本软件要重启 Sunshine 应用设置时，先让内置控制台进入“重启中”状态。</summary>
        public void NotifySunshineRestarting()
        {
            try
            {
                _sunshineRestartingUntil = DateTime.UtcNow.AddSeconds(120);
                if (_webView == null || !IsWebViewAlive()) return;
                StopAutoRetry();
                ShowLoading("Sunshine 正在重启…", "正在应用设置并重启 Sunshine（约 30 秒），恢复后会自动连接回来。");
                StartAutoRetry();
            }
            catch (Exception ex)
            {
                Log.Warn("提示控制台 Sunshine 重启失败：" + ex.Message);
            }
        }

        private void ScheduleConsoleHealthCheck(int delayMs)
        {
            try
            {
                if (_healthTimer != null) _healthTimer.Stop();
                _healthTimer = new DispatcherTimer();
                _healthTimer.Interval = TimeSpan.FromMilliseconds(Math.Max(200, delayMs));
                _healthTimer.Tick += delegate
                {
                    _healthTimer.Stop();
                    CheckConsoleHealth();
                };
                _healthTimer.Start();
            }
            catch
            {
            }
        }

        private async void CheckConsoleHealth()
        {
            try
            {
                if (!IsWebViewAlive())
                {
                    RecreateWebView();
                    return;
                }
                if (_overlay.Visibility == Visibility.Visible) return;
                string result = await _webView.CoreWebView2.ExecuteScriptAsync("(function(){try{var b=document.body;return (b&&b.children.length>0)?'ok':'blank';}catch(e){return 'err';}})()");
                result = result == null ? "" : result.Trim().Trim('"');
                if (result == "blank" && _healthReloads < 3)
                {
                    _healthReloads++;
                    Log.Warn("控制台页面空白，自动重新加载（第 " + _healthReloads.ToString(CultureInfo.InvariantCulture) + " 次）");
                    ShowLoading("控制台正在恢复显示…", "页面没有渲染出来，正在自动重新加载。");
                    _webView.CoreWebView2.Reload();
                }
            }
            catch (Exception ex)
            {
                Log.Warn("检查控制台渲染状态失败：" + ex.Message);
                if (!IsWebViewAlive()) RecreateWebView();
            }
        }

        private void ShowRuntimeMissing()
        {
            try
            {
                _overlayTitle.Text = "缺少 WebView2 运行时";
                _overlaySub.Text = "这台电脑没有安装 WebView2 运行时，内置浏览器无法启动。安装运行时后重新打开本页即可。";
                _overlaySub.Visibility = Visibility.Visible;
                _retryButton.Visibility = Visibility.Collapsed;
                _logButton.Visibility = Visibility.Collapsed;
                _runtimeButton.Visibility = Visibility.Visible;
                _overlay.Visibility = Visibility.Visible;
                if (_webView != null) _webView.Visibility = Visibility.Collapsed;
                UpdateDiagnostic("URL: " + _consoleUrl + " | 状态: 缺少 WebView2 运行时");
            }
            catch (Exception ex)
            {
                Log.Error("显示 WebView2 运行时缺失提示失败", ex);
            }
        }

        public void RefreshFromOutside()
        {
            ReloadConsole();
        }

        private void ReloadConsole()
        {
            try
            {
                if (!IsWebViewAlive())
                {
                    RecreateWebView();
                    return;
                }
                if (_webView != null && _webView.CoreWebView2 != null)
                {
                    // 直接 Reload 当前页面：既保留用户正在看的子页面，也比重新导航快得多
                    // （重新导航会走一次完整的 401/凭据/文档加载流程，实测会慢 2–3 秒）。
                    ShowLoading("正在刷新…", "正在重新加载 Sunshine 后台。");
                    try
                    {
                        _webView.CoreWebView2.Reload();
                    }
                    catch (Exception reloadEx)
                    {
                        Log.Warn("Reload 失败，改为重新导航：" + reloadEx.Message);
                        NavigateConsole("正在连接 Sunshine…", "正在带上凭据重新加载。");
                    }
                }
                else
                {
                    _initStarted = false;
                    OnActivated();
                }
            }
            catch (Exception ex)
            {
                Log.Error("刷新串流控制台失败", ex);
                ShowNavigationError(CoreWebView2WebErrorStatus.Unknown);
            }
        }

        private void OpenInBrowser()
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = _consoleUrl, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Log.Error("在浏览器打开 Sunshine 后台失败", ex);
                _host.ShowToast("打开浏览器失败", true);
            }
        }
    }

    // ------------------------------------------------------------------------
    //  使用指南
    // ------------------------------------------------------------------------
    internal sealed class GuidePage : IAppPage
    {
        private readonly MainWindow _host;
        private readonly Grid _root;

        public GuidePage(MainWindow host)
        {
            _host = host;

            var content = new StackPanel();
            content.Margin = new Thickness(0, 4, 0, 24);
            content.Children.Add(BuildStepsCard());
            content.Children.Add(new Border { Height = 14, Background = Palette.TransparentBrush });
            content.Children.Add(BuildFaqCard());

            _root = new Grid();
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _root.Margin = new Thickness(24, 0, 24, 0);
            var consoleButton = Theme.SecondaryButton("打开串流控制台");
            consoleButton.Click += delegate { _host.NavigateToConsole(); };
            _root.Children.Add(Ui.PageHeader("使用指南", "从安装到完成第一次串流，按顺序做就行", consoleButton));
            var scroll = Ui.Scroll(content);
            Grid.SetRow(scroll, 1);
            _root.Children.Add(scroll);
        }

        public UIElement View
        {
            get { return _root; }
        }

        public void OnActivated()
        {
        }

        public void OnStatus(StatusSnapshot status)
        {
        }

        private sealed class GuideStep
        {
            public string Title = "";
            public string Description = "";
            public string ButtonText = "";
            public Action Action;
        }

        public bool OnLeaving()
        {
            return true;
        }

        private Border BuildStepsCard()
        {
            var steps = new List<GuideStep>();

            var step1 = new GuideStep();
            step1.Title = "Sunshine 已随软件装好并自动启动";
            step1.Description = "打开软件会自动确保它在运行；状态在左侧栏底部和概览「Sunshine」胶囊里能看到。";
            steps.Add(step1);

            var step2 = new GuideStep();
            step2.Title = "手机装客户端";
            step2.Description = "安卓手机安装 Moonlight；iPhone / iPad 安装 Moonlight 或 VoidLink。手机和电脑要连同一个 Wi-Fi。";
            steps.Add(step2);

            var step3 = new GuideStep();
            step3.Title = "手机添加这台电脑";
            step3.Description = "手机 App 通常会自动发现这台电脑；如果没发现，就到「设置 → 连接信息」复制 IPv4 地址，在手机 App 里手动添加。";
            steps.Add(step3);

            var step4 = new GuideStep();
            step4.Title = "配对（只需一次）";
            step4.Description = "手机上点这台电脑 → 手机屏幕显示 4 位 PIN → 回到本软件「概览 → 配对手机」点「打开配对页」→ 在配对页里选中手机、输入这 4 位 PIN → 点发送。配对成功后软件会自动弹窗，让你把手机保存成设备。";
            step4.ButtonText = "去配对";
            step4.Action = delegate { _host.NavigateToConsolePin(); };
            steps.Add(step4);

            var step5 = new GuideStep();
            step5.Title = "保存设备参数（弹出窗口里填一次）";
            step5.Description = "配对成功后软件会弹窗：选「保存为新设备」，填一次手机分辨率、刷新率、文本缩放、串流时是否显示任务栏，保存即可；以后这台手机串流会自动用这套参数。也可以到「设备」页补改，记得点「应用更改」。";
            steps.Add(step5);

            var step6 = new GuideStep();
            step6.Title = "开始串流";
            step6.Description = "在手机上点 Desktop 或游戏；本软件会自动切换电脑分辨率、放大文字，并按设备设置显示或自动隐藏任务栏。";
            steps.Add(step6);

            var step7 = new GuideStep();
            step7.Title = "结束";
            step7.Description = "手机断开后约 2 秒自动还原，包括桌面图标逐颗归位。";
            steps.Add(step7);

            var step8 = new GuideStep();
            step8.Title = "外网连接";
            step8.Description = "使用「连接信息」里的公网 IPv6；路由器放行 47984 / 47989 / 48010 TCP，以及 47998–48000 UDP。";
            steps.Add(step8);

            var stack = new StackPanel();
            for (int i = 0; i < steps.Count; i++)
            {
                if (i > 0)
                {
                    var divider = Ui.Divider();
                    divider.Margin = new Thickness(44, 16, 0, 16);
                    stack.Children.Add(divider);
                }
                stack.Children.Add(BuildStepRow(steps[i], i + 1));
            }
            return Ui.Card("从安装到串流，8 步搞定", "第一次使用建议按顺序完成；之后日常只需要第 6 步。", stack);
        }

        private UIElement BuildStepRow(GuideStep step, int number)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var badge = new Border();
            badge.Width = 28;
            badge.Height = 28;
            badge.CornerRadius = new CornerRadius(14);
            badge.Background = Palette.AccentGradient;
            badge.VerticalAlignment = VerticalAlignment.Top;
            var numberText = Ui.T(number.ToString(CultureInfo.InvariantCulture), 12, Palette.WhiteBrush, FontWeights.SemiBold);
            numberText.HorizontalAlignment = HorizontalAlignment.Center;
            numberText.VerticalAlignment = VerticalAlignment.Center;
            badge.Child = numberText;
            grid.Children.Add(badge);

            var stack = new StackPanel();
            stack.Margin = new Thickness(12, 0, 0, 0);
            stack.Children.Add(Ui.T(step.Title, 13, Palette.TextBrush, FontWeights.SemiBold));
            var desc = Ui.Wrap(Ui.T(step.Description, 12, Palette.SubBrush, FontWeights.Normal));
            desc.Margin = new Thickness(0, 5, 0, 0);
            desc.MaxWidth = 760;
            stack.Children.Add(desc);
            if (!string.IsNullOrEmpty(step.ButtonText) && step.Action != null)
            {
                var button = Theme.SmallButton(step.ButtonText);
                button.Margin = new Thickness(0, 10, 0, 0);
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.Click += delegate
                {
                    try
                    {
                        step.Action();
                    }
                    catch (Exception ex)
                    {
                        Log.Error("使用指南按钮执行失败", ex);
                    }
                };
                stack.Children.Add(button);
            }
            Grid.SetColumn(stack, 1);
            grid.Children.Add(stack);
            return grid;
        }

        private Border BuildFaqCard()
        {
            var stack = new StackPanel();
            AddFaqItem(stack, "手机搜不到电脑", "确认手机和电脑在同一个 Wi-Fi、同一网段；检查 Windows 防火墙是否放行了 Sunshine 的专用网络访问。");
            AddFaqItem(stack, "画面黑屏或花屏", "先更新显卡驱动；再在 Sunshine 配置里切换编码器（NVENC / AMF / Intel QuickSync / x264 软件编码）。");
            AddFaqItem(stack, "没有声音", "在 Sunshine 配置的音频设备里选择正确的播放设备，并确认电脑没有静音、音量不是 0。");
            AddFaqItem(stack, "忘记 Sunshine 后台密码怎么办", "删掉 C:\\Program Files\\Sunshine\\config\\sunshine_state.json 里的 username / salt / password 三行，重启 Sunshine 服务，再打开「串流控制台」就会回到注册页，重新注册即可。");
            return Ui.Card("常见问题", "遇到问题先看这三条", stack);
        }

        private void AddFaqItem(StackPanel stack, string question, string answer)
        {
            var item = new StackPanel();
            item.Margin = new Thickness(0, 0, 0, 12);
            item.Children.Add(Ui.T(question, 12.5, Palette.TextBrush, FontWeights.Medium));
            var answerText = Ui.Wrap(Ui.T(answer, 11.5, Palette.SubBrush, FontWeights.Normal));
            answerText.Margin = new Thickness(0, 4, 0, 0);
            answerText.MaxWidth = 760;
            item.Children.Add(answerText);
            stack.Children.Add(item);
        }
    }

    // ------------------------------------------------------------------------
    //  设备页
    // ------------------------------------------------------------------------
    internal sealed class DeviceListEntry
    {
        public Border Root;
        public Border Accent;
        public TextBlock Name;
        public TextBlock Sub;
    }

    internal sealed class DevicesPage : IAppPage
    {
        private readonly MainWindow _host;
        private readonly AppConfig _config;
        private readonly ConfigService _configService;
        private readonly EngineService _engine;

        private readonly Grid _root;
        private readonly StackPanel _deviceListPanel;
        private readonly List<DeviceListEntry> _entries = new List<DeviceListEntry>();
        private readonly StackPanel _editorPanel;
        private readonly ScrollHost _editorScroll;

        private int _selectedIndex;
        private bool _loading;
        private bool _busyModes;
        private bool _modesRequested;
        private List<ModeInfo> _modes = new List<ModeInfo>();
        private string _modesError;

        private TextBox _nameBox;
        private TextBox _phoneWBox;
        private TextBox _phoneHBox;
        private TextBlock _modelText;
        private TextBlock _hostSummary;
        private Button _restoreAutoButton;
        private TextBox _hzBox;
        private GwenSlider _scaleSlider;
        private TextBlock _scaleValue;
        private GwenToggle _taskbarToggle;
        private GwenToggle _iconsToggle;
        private DropdownField _modeField;
        private Border _modeWarning;
        private TextBlock _modeHint;
        private Button _modeRefreshButton;

        private DeviceModel _baseline;
        private Button _applyChangesButton;
        private Button _discardChangesButton;
        private TextBlock _dirtyLabel;
        private Border _actionBar;

        public DevicesPage(MainWindow host, AppConfig config, ConfigService configService, EngineService engine)
        {
            _host = host;
            _config = config;
            _configService = configService;
            _engine = engine;
            _selectedIndex = 0;

            _deviceListPanel = new StackPanel();
            _editorPanel = new StackPanel();
            _editorScroll = Ui.Scroll(_editorPanel);
            _editorScroll.Viewer.Padding = new Thickness(0, 0, 14, 20);

            var listCard = BuildDeviceListCard();
            var editorCard = new Border();
            editorCard.Background = Palette.TransparentBrush;
            var editorShell = new Grid();
            editorShell.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            editorShell.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            editorShell.Children.Add(_editorScroll);
            _actionBar = BuildActionBar();
            Grid.SetRow(_actionBar, 1);
            editorShell.Children.Add(_actionBar);
            editorCard.Child = editorShell;

            var columns = new Grid();
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(260) });
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            columns.Children.Add(listCard);
            Grid.SetColumn(editorCard, 2);
            columns.Children.Add(editorCard);

            _root = new Grid();
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _root.Margin = new Thickness(24, 0, 24, 0);
            var addHeaderButton = Theme.PrimaryButton("+ 添加设备");
            addHeaderButton.Click += delegate { AddDevice(); };
            _root.Children.Add(Ui.PageHeader("设备", "手机串流参数", addHeaderButton));
            Grid.SetRow(columns, 1);
            _root.Children.Add(columns);

            RebuildDeviceList();
            RebuildEditor();
        }

        public UIElement View
        {
            get { return _root; }
        }

        private DeviceModel CurrentDevice
        {
            get
            {
                if (_selectedIndex < 0 || _selectedIndex >= _config.Devices.Count) return null;
                return _config.Devices[_selectedIndex];
            }
        }

        // ------------------------------ 设备列表 ------------------------------

        private Border BuildDeviceListCard()
        {
            // 新增设备按钮只保留页头右上角那一个，列表底部不再重复。
            var scroll = Ui.Scroll(_deviceListPanel);
            scroll.Viewer.Padding = new Thickness(0, 0, 12, 0);

            var card = new Border();
            card.Background = Palette.CardBrush;
            card.BorderBrush = Palette.CardBorderBrush;
            card.BorderThickness = new Thickness(1);
            card.CornerRadius = new CornerRadius(14);
            card.Padding = new Thickness(12);
            card.Child = scroll;
            card.VerticalAlignment = VerticalAlignment.Stretch;
            return card;
        }

        private void RebuildDeviceList()
        {
            _entries.Clear();
            _deviceListPanel.Children.Clear();
            for (int i = 0; i < _config.Devices.Count; i++)
            {
                var entry = BuildDeviceEntry(i);
                _entries.Add(entry);
                _deviceListPanel.Children.Add(entry.Root);
            }
            ApplySelectionVisuals();
        }

        private DeviceListEntry BuildDeviceEntry(int index)
        {
            var device = _config.Devices[index];
            var entry = new DeviceListEntry();

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            entry.Accent = new Border();
            entry.Accent.Width = 3;
            entry.Accent.CornerRadius = new CornerRadius(2);
            entry.Accent.Background = Palette.AccentGradientHorizontal;
            entry.Accent.HorizontalAlignment = HorizontalAlignment.Left;
            entry.Accent.VerticalAlignment = VerticalAlignment.Center;
            entry.Accent.Height = 26;
            entry.Accent.Visibility = Visibility.Hidden;
            grid.Children.Add(entry.Accent);

            var texts = new StackPanel();
            texts.Margin = new Thickness(9, 0, 9, 0);
            texts.VerticalAlignment = VerticalAlignment.Center;
            entry.Name = Ui.T(device.Name, 12.5, Palette.TextBrush, FontWeights.Medium);
            entry.Sub = Ui.T(device.Subtitle + "  ·  " + device.PhoneLabel, 10.5, Palette.WeakBrush, FontWeights.Normal);
            entry.Sub.Margin = new Thickness(0, 2, 0, 0);
            texts.Children.Add(entry.Name);
            texts.Children.Add(entry.Sub);
            Grid.SetColumn(texts, 1);
            grid.Children.Add(texts);

            var root = new Border();
            root.CornerRadius = new CornerRadius(10);
            root.Background = Palette.TransparentBrush;
            root.Padding = new Thickness(3, 9, 8, 9);
            root.Margin = new Thickness(0, 0, 0, 2);
            root.Cursor = Cursors.Hand;
            root.Child = grid;
            root.MouseLeftButtonUp += delegate
            {
                SelectDevice(index, true);
            };
            root.MouseEnter += delegate
            {
                if (index != _selectedIndex) root.Background = Palette.NavHoverBrush;
            };
            root.MouseLeave += delegate
            {
                if (index != _selectedIndex) root.Background = Palette.TransparentBrush;
            };
            entry.Root = root;
            return entry;
        }

        private void ApplySelectionVisuals()
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                var entry = _entries[i];
                bool selected = i == _selectedIndex;
                entry.Root.Background = selected ? Palette.NavSelectedBrush : Palette.TransparentBrush;
                entry.Accent.Visibility = selected ? Visibility.Visible : Visibility.Hidden;
                entry.Name.Foreground = selected ? Palette.TextBrush : Palette.SubBrush;
                entry.Name.FontWeight = selected ? FontWeights.SemiBold : FontWeights.Medium;
            }
        }

        private void SelectDevice(int index, bool rebuild)
        {
            if (_config.Devices.Count == 0)
            {
                _selectedIndex = -1;
                ApplySelectionVisuals();
                if (rebuild) RebuildEditor();
                return;
            }
            if (index < 0 || index >= _config.Devices.Count) index = 0;
            if (rebuild && index != _selectedIndex && CurrentDevice != null && !ConfirmLeaveCurrentDevice()) return;
            _selectedIndex = index;
            ApplySelectionVisuals();
            if (rebuild) RebuildEditor();
        }

        // ------------------------------ 编辑区 ------------------------------

        private void BuildEmptyEditorState()
        {
            var card = new Border();
            card.Background = Palette.CardBrush;
            card.BorderBrush = Palette.CardBorderBrush;
            card.BorderThickness = new Thickness(1);
            card.CornerRadius = new CornerRadius(14);
            card.Padding = new Thickness(32, 36, 32, 36);
            card.Margin = new Thickness(0, 30, 0, 30);

            var stack = new StackPanel();
            stack.HorizontalAlignment = HorizontalAlignment.Center;
            var icon = Ui.Glyph(Glyph.Display, 28, Palette.WeakBrush);
            icon.HorizontalAlignment = HorizontalAlignment.Center;
            stack.Children.Add(icon);
            var title = Ui.T("还没有设备", 16, Palette.TextBrush, FontWeights.SemiBold);
            title.HorizontalAlignment = HorizontalAlignment.Center;
            title.Margin = new Thickness(0, 14, 0, 0);
            stack.Children.Add(title);
            var desc = Ui.Wrap(Ui.T("添加一台手机后，就能在这里配置它的串流分辨率、刷新率和文本缩放。", 11.5, Palette.SubBrush, FontWeights.Normal));
            desc.HorizontalAlignment = HorizontalAlignment.Center;
            desc.TextAlignment = TextAlignment.Center;
            desc.MaxWidth = 420;
            desc.Margin = new Thickness(0, 8, 0, 0);
            stack.Children.Add(desc);
            var add = Theme.PrimaryButton("添加你的第一台手机");
            add.HorizontalAlignment = HorizontalAlignment.Center;
            add.Margin = new Thickness(0, 20, 0, 0);
            add.Click += delegate { AddDevice(); };
            stack.Children.Add(add);

            card.Child = stack;
            _editorPanel.Children.Add(card);
        }
        private void RebuildEditor()
        {
            var device = CurrentDevice;
            _loading = true;
            try
            {
                _editorPanel.Children.Clear();
                _editorPanel.Margin = new Thickness(0, 0, 0, 0);
                if (device == null)
                {
                    _baseline = null;
                    BuildEmptyEditorState();
                    UpdateDirtyUi();
                    return;
                }
                if (_baseline == null || _baseline.Id != device.Id)
                {
                    _baseline = device.Clone();
                }
                var basic = BuildBasicCard(device);
                var display = BuildDisplayCard(device);
                var modes = BuildModesCard(device);
                var ips = BuildIpCard(device);
                var footer = BuildFooterCard(device);
                AddEditorCard(basic);
                AddEditorCard(display);
                AddEditorCard(modes);
                AddEditorCard(ips);
                AddEditorCard(footer);
                UpdateModeUi();
            }
            catch (Exception ex)
            {
                Log.Error("构建设备编辑区失败", ex);
            }
            finally
            {
                _loading = false;
            }
            _editorScroll.ScrollToTop();
            UpdateDirtyUi();
        }

        private void AddEditorCard(Border card)
        {
            card.Margin = new Thickness(0, 0, 0, 14);
            _editorPanel.Children.Add(card);
        }

        private Border BuildBasicCard(DeviceModel device)
        {
            var stack = new StackPanel();

            stack.Children.Add(FieldLabel("名称"));
            _nameBox = Theme.TextField("给这台设备起个名字");
            _nameBox.Text = device.Name;
            _nameBox.Margin = new Thickness(0, 6, 0, 0);
            _nameBox.TextChanged += delegate
            {
                if (_loading) return;
                device.Name = _nameBox.Text;
                UpdateListEntry(_selectedIndex);
                UpdateDirtyUi();
            };
            stack.Children.Add(_nameBox);

            stack.Children.Add(FieldLabel("手机型号"));
            string matched = PhonePresets.MatchName(device.PhoneWidth, device.PhoneHeight);
            _modelText = Ui.T(string.IsNullOrEmpty(matched) ? "自定义（手动填写）" : matched, 11.5, Palette.SubBrush, FontWeights.Normal);
            _modelText.TextTrimming = TextTrimming.CharacterEllipsis;
            _modelText.MaxWidth = 280;
            _modelText.VerticalAlignment = VerticalAlignment.Center;
            var modelRow = new StackPanel();
            modelRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            modelRow.Margin = new Thickness(0, 6, 0, 0);
            modelRow.Children.Add(_modelText);
            var pickModel = Theme.SmallButton("选择型号…");
            pickModel.MinWidth = 104;
            pickModel.Margin = new Thickness(12, 0, 0, 0);
            pickModel.Click += delegate
            {
                var preset = PhonePickerDialog.Show(_host);
                if (preset == null) return;
                if (_phoneWBox != null) _phoneWBox.Text = preset.Width.ToString(CultureInfo.InvariantCulture);
                if (_phoneHBox != null) _phoneHBox.Text = preset.Height.ToString(CultureInfo.InvariantCulture);
                if (_hzBox != null) _hzBox.Text = preset.Hz.ToString(CultureInfo.InvariantCulture);
                _modelText.Text = preset.Name + "  ·  " + preset.Width.ToString(CultureInfo.InvariantCulture) + "×" +
                                  preset.Height.ToString(CultureInfo.InvariantCulture) + " @" + preset.Hz.ToString(CultureInfo.InvariantCulture) + "Hz";
            };
            modelRow.Children.Add(pickModel);
            stack.Children.Add(modelRow);

            stack.Children.Add(FieldLabel("手机分辨率（宽 × 高）"));

            var phoneRow = new StackPanel();
            phoneRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            phoneRow.Margin = new Thickness(0, 8, 0, 0);

            _phoneWBox = Theme.NumberField(device.PhoneWidth, 112);
            _phoneWBox.TextChanged += delegate { OnPhoneChanged(device); };
            _phoneWBox.VerticalAlignment = VerticalAlignment.Center;
            phoneRow.Children.Add(_phoneWBox);

            var times = Ui.T("×", 15, Palette.WeakBrush, FontWeights.Normal);
            times.Margin = new Thickness(12, 0, 12, 0);
            times.VerticalAlignment = VerticalAlignment.Center;
            phoneRow.Children.Add(times);

            _phoneHBox = Theme.NumberField(device.PhoneHeight, 112);
            _phoneHBox.TextChanged += delegate { OnPhoneChanged(device); };
            _phoneHBox.VerticalAlignment = VerticalAlignment.Center;
            phoneRow.Children.Add(_phoneHBox);
            stack.Children.Add(phoneRow);

            var previewRow = new StackPanel();
            previewRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            previewRow.Margin = new Thickness(0, 14, 0, 0);

            _hostSummary = Ui.T("", 11.5, Palette.SubBrush, FontWeights.Normal);
            _hostSummary.VerticalAlignment = VerticalAlignment.Center;
            _hostSummary.TextWrapping = TextWrapping.Wrap;
            _hostSummary.TextTrimming = TextTrimming.None;
            previewRow.Children.Add(_hostSummary);

            _restoreAutoButton = Theme.LinkButton("恢复自动匹配");
            _restoreAutoButton.Margin = new Thickness(12, 0, 0, 0);
            _restoreAutoButton.VerticalAlignment = VerticalAlignment.Center;
            _restoreAutoButton.Click += delegate { RestoreAutoMatching(device); };
            previewRow.Children.Add(_restoreAutoButton);
            stack.Children.Add(previewRow);

            UpdateHostSummary(device);
            return Ui.Card("基础设置", "手机分辨率会自动换算成电脑端的横屏分辨率", stack);
        }

        private TextBlock FieldLabel(string text)
        {
            return Ui.T(text, 11, Palette.WeakBrush, FontWeights.Normal);
        }

        private Border BuildDisplayCard(DeviceModel device)
        {
            var stack = new StackPanel();

            var hzRow = new StackPanel();
            hzRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            _hzBox = Theme.NumberField(device.RefreshHz, 84);
            _hzBox.TextChanged += delegate
            {
                if (_loading) return;
                int value;
                if (int.TryParse(_hzBox.Text, out value) && value >= 24 && value <= 500)
                {
                    device.RefreshHz = value;
                    UpdateDirtyUi();
                    UpdateListEntry(_selectedIndex);
                    UpdateHostSummary(device);
                    UpdateModeUi();
                }
            };
            var hzLabel = Ui.T("Hz", 12, Palette.SubBrush, FontWeights.Normal);
            hzLabel.Margin = new Thickness(8, 0, 0, 0);
            hzRow.Children.Add(_hzBox);
            hzRow.Children.Add(hzLabel);
            stack.Children.Add(Ui.SettingRow("刷新率", "电脑端串流时使用的刷新率", hzRow));

            stack.Children.Add(SpacedDivider(16, 16));

            var scaleRow = new StackPanel();
            scaleRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            _scaleSlider = new GwenSlider();
            _scaleSlider.Minimum = 100;
            _scaleSlider.Maximum = 200;
            _scaleSlider.TickFrequency = 10;
            _scaleSlider.Width = 190;
            _scaleSlider.Value = Math.Max(100, Math.Min(200, device.TextScalePercent));
            _scaleValue = Ui.T(device.TextScalePercent.ToString(CultureInfo.InvariantCulture) + "%", 12, Palette.TextBrush, FontWeights.SemiBold);
            _scaleValue.Width = 46;
            _scaleValue.TextAlignment = TextAlignment.Right;
            _scaleValue.Margin = new Thickness(12, 0, 0, 0);
            _scaleSlider.ValueChanged += delegate
            {
                if (_loading) return;
                int value = (int)Math.Round(_scaleSlider.Value);
                device.TextScalePercent = value;
                _scaleValue.Text = value.ToString(CultureInfo.InvariantCulture) + "%";
                UpdateDirtyUi();
            };
            scaleRow.Children.Add(_scaleSlider);
            scaleRow.Children.Add(_scaleValue);
            stack.Children.Add(Ui.SettingRow("文本缩放", "串流端界面文字缩放比例，100% – 200%", scaleRow));

            stack.Children.Add(SpacedDivider(16, 16));

            _taskbarToggle = new GwenToggle();
            _taskbarToggle.IsChecked = device.ShowTaskbar;
            _taskbarToggle.Checked += delegate { if (!_loading) { device.ShowTaskbar = true; UpdateDirtyUi(); } };
            _taskbarToggle.Unchecked += delegate { if (!_loading) { device.ShowTaskbar = false; UpdateDirtyUi(); } };
            stack.Children.Add(Ui.SettingRow("串流时开启任务栏", "开启：串流时保留 Windows 任务栏；关闭：串流时自动隐藏任务栏", _taskbarToggle));

            stack.Children.Add(SpacedDivider(12, 12));

            _iconsToggle = new GwenToggle();
            _iconsToggle.IsChecked = device.RestoreIcons;
            _iconsToggle.Checked += delegate { if (!_loading) { device.RestoreIcons = true; UpdateDirtyUi(); } };
            _iconsToggle.Unchecked += delegate { if (!_loading) { device.RestoreIcons = false; UpdateDirtyUi(); } };
            stack.Children.Add(Ui.SettingRow("还原桌面图标", "退出串流后恢复桌面图标的位置", _iconsToggle));

            return Ui.Card("显示与体验", "", stack);
        }

        private Border SpacedDivider(double top, double bottom)
        {
            var divider = Ui.Divider();
            divider.Margin = new Thickness(0, top, 0, bottom);
            return divider;
        }

        private Border BuildModesCard(DeviceModel device)
        {
            var stack = new StackPanel();
            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _modeField = new DropdownField();
            _modeField.Text = FormatMode(device);
            _modeField.Committed += delegate { CommitModeText(device); };
            _modeField.Selected += delegate(object sender, DropdownSelectedEventArgs e)
            {
                ApplyMode(device, e.Item == null ? null : e.Item.Tag as ModeInfo);
            };
            row.Children.Add(_modeField);

            _modeRefreshButton = Theme.SmallButton("刷新");
            _modeRefreshButton.MinWidth = 76;
            _modeRefreshButton.Click += delegate { RefreshModes(); };
            Grid.SetColumn(_modeRefreshButton, 2);
            row.Children.Add(_modeRefreshButton);
            stack.Children.Add(row);

            _modeWarning = new Border();
            _modeWarning.CornerRadius = new CornerRadius(10);
            _modeWarning.Background = Palette.WarnBgBrush;
            _modeWarning.BorderBrush = Palette.WarnBorderBrush;
            _modeWarning.BorderThickness = new Thickness(1);
            _modeWarning.Padding = new Thickness(12, 9, 12, 9);
            _modeWarning.Margin = new Thickness(0, 12, 0, 0);
            _modeWarning.Visibility = Visibility.Collapsed;
            var warnContent = new StackPanel();
            warnContent.Orientation = System.Windows.Controls.Orientation.Horizontal;
            var warnIcon = Ui.Glyph(Glyph.Warning, 13, Palette.WarningBrush);
            warnIcon.Margin = new Thickness(0, 0, 8, 0);
            warnIcon.VerticalAlignment = VerticalAlignment.Top;
            warnContent.Children.Add(warnIcon);
            var warnText = Ui.Wrap(Ui.T("该分辨率在当前显卡上不存在，需要先在显卡控制面板添加自定义分辨率。", 11.5, Palette.WarningBrush, FontWeights.Normal));
            warnText.MaxWidth = 480;
            warnContent.Children.Add(warnText);
            _modeWarning.Child = warnContent;
            stack.Children.Add(_modeWarning);

            _modeHint = Ui.T("", 11, Palette.WeakBrush, FontWeights.Normal);
            _modeHint.Margin = new Thickness(0, 10, 0, 0);
            _modeHint.TextWrapping = TextWrapping.Wrap;
            stack.Children.Add(_modeHint);

            return Ui.Card("分辨率选择", "从当前显卡支持的显示模式中选择，选中后立即写入电脑端分辨率与刷新率", stack);
        }

        private Border BuildIpCard(DeviceModel device)
        {
            var stack = new StackPanel();
            var box = Theme.TextField("例如 192.168.1.143, 192.168.1.144（留空 = 所有客户端）");
            box.Text = string.Join(", ", device.MatchIps.ToArray());
            box.TextChanged += delegate
            {
                if (_loading) return;
                device.MatchIps = ParseIpList(box.Text);
                UpdateDirtyUi();
            };
            stack.Children.Add(box);

            var statusRow = new StackPanel();
            statusRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            statusRow.Margin = new Thickness(0, 10, 0, 0);
            var dot = new Border();
            dot.Width = 6;
            dot.Height = 6;
            dot.CornerRadius = new CornerRadius(3);
            dot.VerticalAlignment = VerticalAlignment.Center;
            bool hasIp = device.MatchIps != null && device.MatchIps.Count > 0;
            dot.Background = hasIp ? Palette.SuccessBrush : Palette.WeakBrush;
            statusRow.Children.Add(dot);
            string statusText = hasIp
                ? "已记录：" + string.Join("、", device.MatchIps.ToArray()) + " · 只有这个 IP 会命中这台设备的配置"
                : "尚未记录 IP · 手机下次配对成功（或第一次串流）时会自动写入";
            var status = Ui.Wrap(Ui.T(statusText, 11.5, hasIp ? Palette.SubBrush : Palette.WeakBrush, FontWeights.Normal));
            status.Margin = new Thickness(8, 0, 0, 0);
            status.VerticalAlignment = VerticalAlignment.Center;
            status.MaxWidth = 520;
            statusRow.Children.Add(status);
            stack.Children.Add(statusRow);

            var readButton = Theme.SecondaryButton("立即读取当前连接并记录");
            readButton.Height = 32;
            readButton.FontSize = 11.5;
            readButton.MinWidth = 172;
            readButton.HorizontalAlignment = HorizontalAlignment.Left;
            readButton.Margin = new Thickness(0, 12, 0, 0);
            readButton.Click += delegate { ReadClientIpAndBind(device); };
            stack.Children.Add(readButton);

            return Ui.Card("匹配的设备 IP", "配对成功后自动写入这台手机的 IP；多台手机靠它区分，配置不会互串。也可以手动填写", stack);
        }

        private void ReadClientIpAndBind(DeviceModel device)
        {
            if (device == null) return;
            _host.ShowToast("正在读取手机地址…", false);
            _engine.Run("DetectClient -Json", delegate(EngineResult result)
            {
                string ip = ExtractDetectedIp(result);
                if (string.IsNullOrEmpty(ip))
                {
                    _host.ShowToast("没读到手机地址：请让手机先配对一次或开始一次串流，再点这个按钮", true);
                    return;
                }
                if (device.MatchIps == null) device.MatchIps = new List<string>();
                if (!device.MatchIps.Contains(ip)) device.MatchIps.Add(ip);
                bool saved = _configService.SaveImmediately();
                _baseline = device.Clone();
                RebuildEditor();
                UpdateListEntry(_selectedIndex);
                UpdateDirtyUi();
                if (saved) _host.ShowToast("已记录这台手机的 IP：" + ip, false);
                else _host.ShowToast("读取到了 " + ip + "，但保存失败，请检查数据目录权限", true);
            });
        }

        internal static string ExtractDetectedIp(EngineResult result)
        {
            if (result == null || string.IsNullOrEmpty(result.StdOut)) return "";
            try
            {
                JValue node;
                if (!Json.TryParse(result.StdOut, out node) || node.Kind != JKind.Object) return "";
                string ip = node.Get("ip").AsString("");
                return ip == null ? "" : ip.Trim();
            }
            catch
            {
                return "";
            }
        }

        private Border BuildFooterCard(DeviceModel device)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var idText = Ui.T("设备 ID · " + device.Id, 10.5, Palette.WeakBrush, FontWeights.Normal);
            idText.VerticalAlignment = VerticalAlignment.Center;
            grid.Children.Add(idText);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            var copy = Theme.SecondaryButton("复制此设备");
            copy.Margin = new Thickness(0, 0, 10, 0);
            copy.Click += delegate { CopyDevice(); };
            var delete = Theme.DangerButton("删除设备");
            delete.Click += delegate { DeleteDevice(); };
            buttons.Children.Add(copy);
            buttons.Children.Add(delete);
            Grid.SetColumn(buttons, 1);
            grid.Children.Add(buttons);

            var card = new Border();
            card.Background = Palette.CardBrush;
            card.BorderBrush = Palette.CardBorderBrush;
            card.BorderThickness = new Thickness(1);
            card.CornerRadius = new CornerRadius(14);
            card.Padding = new Thickness(16, 14, 16, 14);
            card.Child = grid;
            return card;
        }

        private static List<string> ParseIpList(string text)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(text)) return result;
            var parts = text.Split(new char[] { ',', '，', ';', '；', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                string value = part.Trim();
                if (value.Length == 0) continue;
                if (!result.Contains(value)) result.Add(value);
            }
            return result;
        }

        // ------------------------------ 字段联动 ------------------------------

        private void OnPhoneChanged(DeviceModel device)
        {
            if (_loading) return;
            int w;
            int h;
            bool wOk = int.TryParse(_phoneWBox.Text, out w) && w >= 320 && w <= 16384;
            bool hOk = int.TryParse(_phoneHBox.Text, out h) && h >= 320 && h <= 16384;
            if (wOk) device.PhoneWidth = w;
            if (hOk) device.PhoneHeight = h;
            if (!device.HostManual)
            {
                int shortSide = Math.Min(device.PhoneWidth, device.PhoneHeight);
                int longSide = Math.Max(device.PhoneWidth, device.PhoneHeight);
                device.HostWidth = longSide;
                device.HostHeight = shortSide;
            }
            UpdateDirtyUi();
            UpdateHostSummary(device);
            UpdateListEntry(_selectedIndex);
            UpdateModeUi();
        }

        private void RestoreAutoMatching(DeviceModel device)
        {
            device.HostManual = false;
            int shortSide = Math.Min(device.PhoneWidth, device.PhoneHeight);
            int longSide = Math.Max(device.PhoneWidth, device.PhoneHeight);
            device.HostWidth = longSide;
            device.HostHeight = shortSide;
            UpdateDirtyUi();
            UpdateHostSummary(device);
            UpdateListEntry(_selectedIndex);
            UpdateModeUi();
            _host.ShowToast("已恢复自动匹配电脑端分辨率", false);
        }

        private void UpdateHostSummary(DeviceModel device)
        {
            if (_hostSummary == null) return;
            string phone = device.PhoneWidth.ToString(CultureInfo.InvariantCulture) + " × " + device.PhoneHeight.ToString(CultureInfo.InvariantCulture);
            string orientation = device.PhoneHeight >= device.PhoneWidth ? "竖" : "横";
            string host = device.HostWidth.ToString(CultureInfo.InvariantCulture) + " × " +
                          device.HostHeight.ToString(CultureInfo.InvariantCulture) + "  @" +
                          device.RefreshHz.ToString(CultureInfo.InvariantCulture) + " Hz";
            string manualSuffix = device.HostManual ? "（手动指定）" : "";
            _hostSummary.Text = "手机 " + phone + "（" + orientation + "）→ 电脑 " + host + manualSuffix;
            _hostSummary.Foreground = Palette.SubBrush;
            if (_restoreAutoButton != null)
            {
                _restoreAutoButton.Visibility = device.HostManual ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void UpdateListEntry(int index)
        {
            if (index < 0 || index >= _entries.Count || index >= _config.Devices.Count) return;
            var device = _config.Devices[index];
            var entry = _entries[index];
            entry.Name.Text = string.IsNullOrEmpty(device.Name) ? "未命名设备" : device.Name;
            entry.Sub.Text = device.Subtitle + "  ·  " + device.PhoneLabel;
        }

        private static string FormatMode(DeviceModel device)
        {
            return device.HostWidth.ToString(CultureInfo.InvariantCulture) + " × " +
                   device.HostHeight.ToString(CultureInfo.InvariantCulture) + "  @" +
                   device.RefreshHz.ToString(CultureInfo.InvariantCulture) + " Hz";
        }

        // ------------------------------ 分辨率列表 ------------------------------

        private void RefreshModes()
        {
            if (_busyModes) return;
            if (!_engine.IsInstalled)
            {
                _modesError = "引擎未安装，无法读取当前显示器的模式列表";
                UpdateModeUi();
                return;
            }
            _busyModes = true;
            if (_modeRefreshButton != null) Ui.Busy(_modeRefreshButton, "读取中…");
            UpdateModeUi();
            _engine.FetchModes(delegate(List<ModeInfo> list, string error)
            {
                _busyModes = false;
                _modesRequested = true;
                _modes = list == null ? new List<ModeInfo>() : list;
                _modesError = error;
                if (_modeRefreshButton != null) Ui.Unbusy(_modeRefreshButton);
                UpdateModeUi();
            });
        }

        private void UpdateModeUi()
        {
            var device = CurrentDevice;
            if (device == null || _modeField == null) return;
            try
            {
                var items = new List<DropdownItem>();
                foreach (var mode in _modes)
                {
                    items.Add(new DropdownItem(mode.Friendly, mode));
                }
                _modeField.SetItems(items);
                _modeField.Text = FormatMode(device);

                bool missing = _modes.Count > 0 && !HasMode(device.HostWidth, device.HostHeight);
                if (_modeWarning != null)
                {
                    _modeWarning.Visibility = missing ? Visibility.Visible : Visibility.Collapsed;
                }

                if (_modeHint != null)
                {
                    if (_busyModes)
                    {
                        _modeHint.Text = "正在读取显卡支持的显示模式…";
                        _modeHint.Foreground = Palette.WeakBrush;
                    }
                    else if (!_engine.IsInstalled)
                    {
                        _modeHint.Text = "引擎未安装，无法读取当前显示器的模式列表；可手动输入分辨率，例如 2670 × 1878 @ 120 Hz。";
                        _modeHint.Foreground = Palette.WeakBrush;
                    }
                    else if (_modesError != null && _modes.Count == 0)
                    {
                        _modeHint.Text = _modesError;
                        _modeHint.Foreground = Palette.WeakBrush;
                    }
                    else
                    {
                        _modeHint.Text = "已读取 " + _modes.Count.ToString(CultureInfo.InvariantCulture) + " 个可用模式，按像素数量从高到低排列。也可在输入框中手动填写。";
                        _modeHint.Foreground = Palette.WeakBrush;
                    }
                }

                if (_modeRefreshButton != null && !_busyModes)
                {
                    _modeRefreshButton.IsEnabled = _engine.IsInstalled;
                }
            }
            catch (Exception ex)
            {
                Log.Error("刷新分辨率选择区失败", ex);
            }
        }

        private bool HasMode(int width, int height)
        {
            for (int i = 0; i < _modes.Count; i++)
            {
                if (_modes[i].SameResolution(width, height)) return true;
            }
            return false;
        }

        private void ApplyMode(DeviceModel device, ModeInfo mode)
        {
            if (mode == null) return;
            device.HostWidth = mode.Width;
            device.HostHeight = mode.Height;
            if (mode.Hz > 0) device.RefreshHz = mode.Hz;
            device.HostManual = true;
            CommitModeChange(device);
        }

        private void CommitModeChange(DeviceModel device)
        {
            UpdateDirtyUi();
            _loading = true;
            try
            {
                if (_hzBox != null) _hzBox.Text = device.RefreshHz.ToString(CultureInfo.InvariantCulture);
            }
            finally
            {
                _loading = false;
            }
            UpdateHostSummary(device);
            UpdateListEntry(_selectedIndex);
            UpdateModeUi();
        }

        private void CommitModeText(DeviceModel device)
        {
            if (_modeField == null) return;
            string text = _modeField.Text;
            var match = Regex.Match(text == null ? "" : text, @"(\d+)\s*[xX×*]\s*(\d+)(?:\s*[@＠]\s*(\d+))?");
            int width;
            int height;
            if (!match.Success || !int.TryParse(match.Groups[1].Value, out width) || !int.TryParse(match.Groups[2].Value, out height) ||
                width < 320 || height < 320 || width > 16384 || height > 16384)
            {
                _modeField.Text = FormatMode(device);
                return;
            }
            device.HostWidth = width;
            device.HostHeight = height;
            int hz;
            if (match.Groups[3].Success && int.TryParse(match.Groups[3].Value, out hz) && hz >= 24 && hz <= 500)
            {
                device.RefreshHz = hz;
            }
            device.HostManual = true;
            CommitModeChange(device);
            _host.ShowToast("已应用自定义分辨率 " + FormatMode(device), false);
        }

        // ------------------------------ 设备增删 ------------------------------

        public void AddDeviceFromShortcut()
        {
            AddDevice();
        }

        private void AddDevice()
        {
            if (!ConfirmLeaveCurrentDevice()) return;
            int number = _config.Devices.Count + 1;
            string name = number == 1 ? "新设备" : "新设备 " + number.ToString(CultureInfo.InvariantCulture);
            var device = DeviceModel.CreateDefault(name);
            _config.Devices.Add(device);
            // 新建路径例外：立即落盘一份默认值，避免切设备后丢失。
            _configService.SaveImmediately();
            _baseline = null;
            _selectedIndex = _config.Devices.Count - 1;
            RebuildDeviceList();
            RebuildEditor();
            _host.ShowToast("已添加设备（默认值已保存），修改后点「应用更改」保存", false);
        }

        private void CopyDevice()
        {
            var device = CurrentDevice;
            if (device == null) return;
            var copy = device.Clone();
            copy.Id = DeviceModel.NewId();
            copy.Name = string.IsNullOrEmpty(device.Name) ? "设备副本" : device.Name + " 副本";
            copy.MatchIps = new List<string>(device.MatchIps);
            copy.CreatedAt = DateTimeOffset.Now;
            _config.Devices.Insert(_selectedIndex + 1, copy);
            _configService.SaveImmediately();
            _baseline = null;
            _selectedIndex = _selectedIndex + 1;
            RebuildDeviceList();
            RebuildEditor();
            _host.ShowToast("已复制设备配置（已保存）", false);
        }

        private void DeleteDevice()
        {
            var device = CurrentDevice;
            if (device == null) return;
            string name = string.IsNullOrEmpty(device.Name) ? "未命名设备" : device.Name;
            bool confirmed = ConfirmWindow.Show(_host, "删除设备", "确定要删除「" + name + "」吗？这台设备的串流配置会一并移除。", "删除设备", true);
            if (!confirmed) return;
            _config.Devices.RemoveAt(_selectedIndex);
            if (_config.Devices.Count == 0) _selectedIndex = -1;
            else if (_selectedIndex >= _config.Devices.Count) _selectedIndex = _config.Devices.Count - 1;
            _configService.SaveImmediately();
            _baseline = null;
            RebuildDeviceList();
            RebuildEditor();
            _host.ShowToast("设备已删除", false);
        }

        // ------------------------------ 草稿 / 应用更改 ------------------------------

        private Border BuildActionBar()
        {
            var bar = new Border();
            bar.CornerRadius = new CornerRadius(12);
            bar.Background = Palette.CardBrush;
            bar.BorderBrush = Palette.CardBorderBrush;
            bar.BorderThickness = new Thickness(1);
            bar.Padding = new Thickness(14, 10, 14, 10);
            bar.Margin = new Thickness(0, 10, 14, 0);
            bar.Visibility = Visibility.Collapsed;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _applyChangesButton = Theme.PrimaryButton("应用更改");
            _applyChangesButton.Height = 34;
            _applyChangesButton.MinWidth = 104;
            _applyChangesButton.FontSize = 11.5;
            _applyChangesButton.IsEnabled = false;
            _applyChangesButton.Click += delegate { ApplyChanges(); };
            grid.Children.Add(_applyChangesButton);

            _discardChangesButton = Theme.SecondaryButton("放弃更改");
            _discardChangesButton.Height = 34;
            _discardChangesButton.MinWidth = 96;
            _discardChangesButton.FontSize = 11.5;
            _discardChangesButton.Margin = new Thickness(8, 0, 0, 0);
            _discardChangesButton.IsEnabled = false;
            _discardChangesButton.Click += delegate { DiscardChanges(); };
            Grid.SetColumn(_discardChangesButton, 1);
            grid.Children.Add(_discardChangesButton);

            _dirtyLabel = Ui.T("没有未保存的更改", 11.5, Palette.WeakBrush, FontWeights.Normal);
            _dirtyLabel.HorizontalAlignment = HorizontalAlignment.Right;
            _dirtyLabel.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_dirtyLabel, 2);
            grid.Children.Add(_dirtyLabel);

            bar.Child = grid;
            return bar;
        }

        private int CountUnsavedChanges()
        {
            var device = CurrentDevice;
            if (device == null || _baseline == null) return 0;
            int count = 0;
            if (!string.Equals(device.Name, _baseline.Name, StringComparison.Ordinal)) count++;
            if (device.PhoneWidth != _baseline.PhoneWidth || device.PhoneHeight != _baseline.PhoneHeight) count++;
            if (device.HostWidth != _baseline.HostWidth || device.HostHeight != _baseline.HostHeight || device.HostManual != _baseline.HostManual) count++;
            if (device.RefreshHz != _baseline.RefreshHz) count++;
            if (device.TextScalePercent != _baseline.TextScalePercent) count++;
            if (device.ShowTaskbar != _baseline.ShowTaskbar) count++;
            if (device.MatchColorSpace != _baseline.MatchColorSpace) count++;
            if (device.RestoreIcons != _baseline.RestoreIcons) count++;
            if (!IpListEquals(device.MatchIps, _baseline.MatchIps)) count++;
            return count;
        }

        private static bool IpListEquals(List<string> a, List<string> b)
        {
            if (a == null) a = new List<string>();
            if (b == null) b = new List<string>();
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
            {
                if (!string.Equals(a[i], b[i], StringComparison.Ordinal)) return false;
            }
            return true;
        }

        private void UpdateDirtyUi()
        {
            try
            {
                bool hasDevice = CurrentDevice != null;
                if (_actionBar != null) _actionBar.Visibility = hasDevice ? Visibility.Visible : Visibility.Collapsed;
                int count = hasDevice ? CountUnsavedChanges() : 0;
                if (_applyChangesButton != null) _applyChangesButton.IsEnabled = count > 0;
                if (_discardChangesButton != null) _discardChangesButton.IsEnabled = count > 0;
                if (_dirtyLabel != null)
                {
                    _dirtyLabel.Text = count > 0
                        ? "有 " + count.ToString(CultureInfo.InvariantCulture) + " 项未保存"
                        : "没有未保存的更改";
                    _dirtyLabel.Foreground = count > 0 ? Palette.WarningBrush : Palette.WeakBrush;
                }
            }
            catch (Exception ex)
            {
                Log.Error("刷新未保存状态失败", ex);
            }
        }

        private void ApplyChanges()
        {
            var device = CurrentDevice;
            if (device == null) return;
            if (CountUnsavedChanges() == 0) return;
            bool saved = _configService.SaveImmediately();
            if (saved)
            {
                _baseline = device.Clone();
                UpdateDirtyUi();
                UpdateListEntry(_selectedIndex);
                _host.ShowToast("已保存", false);
            }
            else
            {
                _host.ShowToast("保存失败，请检查数据目录权限", true);
            }
        }

        private void DiscardChanges()
        {
            var device = CurrentDevice;
            if (device == null || _baseline == null) return;
            CopyDeviceValues(_baseline, device);
            RebuildEditor();
            UpdateListEntry(_selectedIndex);
            _host.ShowToast("已放弃未保存的更改", false);
        }

        private static void CopyDeviceValues(DeviceModel source, DeviceModel target)
        {
            target.Name = source.Name;
            target.Enabled = source.Enabled;
            target.PhoneWidth = source.PhoneWidth;
            target.PhoneHeight = source.PhoneHeight;
            target.HostWidth = source.HostWidth;
            target.HostHeight = source.HostHeight;
            target.RefreshHz = source.RefreshHz;
            target.TextScalePercent = source.TextScalePercent;
            target.ShowTaskbar = source.ShowTaskbar;
            target.MatchColorSpace = source.MatchColorSpace;
            target.RestoreIcons = source.RestoreIcons;
            target.HostManual = source.HostManual;
            target.MatchIps = new List<string>(source.MatchIps == null ? new List<string>() : source.MatchIps);
            target.CreatedAt = source.CreatedAt;
        }

        private bool ConfirmLeaveCurrentDevice()
        {
            int count = CountUnsavedChanges();
            if (count == 0) return true;
            int result = SaveChangesDialog.Show(Window.GetWindow(_root), "当前设备有 " + count.ToString(CultureInfo.InvariantCulture) + " 项未保存的更改，是否保存？");
            if (result == 1)
            {
                ApplyChanges();
                return CountUnsavedChanges() == 0;
            }
            if (result == 0)
            {
                DiscardChanges();
                return true;
            }
            return false;
        }

        public bool OnLeaving()
        {
            return ConfirmLeaveCurrentDevice();
        }

        // ------------------------------ 外部改动（自动记录 IP） ------------------------------

        /// <summary>没有未保存的草稿时才允许外部改配置后刷新界面。</summary>
        public bool HasUnsavedChanges
        {
            get { return CountUnsavedChanges() > 0; }
        }

        /// <summary>自动记录设备 IP 后刷新列表与编辑区。</summary>
        public void RefreshFromExternalConfig()
        {
            try
            {
                if (HasUnsavedChanges) return;
                if (_selectedIndex >= _config.Devices.Count) _selectedIndex = _config.Devices.Count - 1;
                if (_selectedIndex < 0 && _config.Devices.Count > 0) _selectedIndex = 0;
                _baseline = null;
                RebuildDeviceList();
                RebuildEditor();
            }
            catch (Exception ex)
            {
                Log.Error("刷新设备页失败", ex);
            }
        }

        /// <summary>
        /// 宿主（自动记录 IP）已经写盘后调用：刷新界面，并把当前设备当作“已保存”，
        /// 否则刚写进模型的 IP 会被算成未保存更改，界面还显示旧的空 IP。
        /// </summary>
        public void RefreshAfterHostSave()
        {
            try
            {
                if (_selectedIndex >= _config.Devices.Count) _selectedIndex = _config.Devices.Count - 1;
                if (_selectedIndex < 0 && _config.Devices.Count > 0) _selectedIndex = 0;
                _baseline = CurrentDevice == null ? null : CurrentDevice.Clone();
                RebuildDeviceList();
                RebuildEditor();
                UpdateDirtyUi();
            }
            catch (Exception ex)
            {
                Log.Error("刷新设备页失败", ex);
            }
        }

        /// <summary>把当前设备的 IP 列表写回模型并保存（自动记录用）。</summary>
        public void ApplyExternalIpToDevice(string deviceId, string ip)
        {
            try
            {
                if (string.IsNullOrEmpty(deviceId) || string.IsNullOrEmpty(ip)) return;
                foreach (var device in _config.Devices)
                {
                    if (device.Id != deviceId) continue;
                    if (device.MatchIps == null) device.MatchIps = new List<string>();
                    foreach (var existing in device.MatchIps)
                    {
                        if (string.Equals(existing, ip, StringComparison.Ordinal)) return;
                    }
                    device.MatchIps.Add(ip);
                    return;
                }
            }
            catch (Exception ex)
            {
                Log.Error("写入设备 IP 失败", ex);
            }
        }
        // ------------------------------ 状态 ------------------------------

        public void OnActivated()
        {
            if (!_modesRequested && !_busyModes)
            {
                RefreshModes();
            }
            else
            {
                UpdateModeUi();
            }
        }

        public void OnStatus(StatusSnapshot status)
        {
        }
    }

    // ------------------------------------------------------------------------
    //  设置页
    // ------------------------------------------------------------------------
    internal sealed class SettingsPage : IAppPage
    {
        private readonly MainWindow _host;
        private readonly AppConfig _config;
        private readonly ConfigService _configService;
        private readonly EngineService _engine;

        private readonly Grid _root;
        private readonly ScrollHost _scroll;
        private readonly StackPanel _contentPanel;

        private TextBox _sunshineBox;
        private Border _sunshineDot;
        private TextBlock _sunshineStatus;
        private Button _resetSunshineButton;
        private TextBox _pollBox;
        private GwenToggle _autoRunToggle;
        private GwenToggle _bridgeToggle;
        private GwenToggle _fallbackToggle;
        private TextBlock _installStatus;
        private TextBlock _logPathText;
        private TextBlock _engineVersionText;
        private Border _sunshineWarning;
        private Border _certDot;
        private TextBlock _certStatusTitle;
        private TextBlock _certDetail;
        private Button _certFixButton;
        private DispatcherTimer _certTimer;
        private DateTime _certBaselineWrite;
        private bool _loading;
        private Button _localeZhButton;
        private Button _localeEnButton;
        private TextBlock _localeStatus;
        private StackPanel _monitorInputRow;
        private TextBlock _monitorInputStatus;
        private List<KeyValuePair<int, string>> _monitorInputs = new List<KeyValuePair<int, string>>();
        private int _monitorCurrentInput = -1;
        private bool _monitorInputOk;
        private string _monitorInputReason = "";
        private bool _monitorInputsLoaded;

        public SettingsPage(MainWindow host, AppConfig config, ConfigService configService, EngineService engine)
        {
            _host = host;
            _config = config;
            _configService = configService;
            _engine = engine;

            _contentPanel = new StackPanel();
            _contentPanel.Margin = new Thickness(0, 4, 0, 24);
            BuildCards();

            _scroll = Ui.Scroll(_contentPanel);
            _scroll.Viewer.Padding = new Thickness(0, 0, 14, 20);

            _root = new Grid();
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _root.Margin = new Thickness(24, 0, 24, 0);
            var logButton = Theme.PrimaryButton("打开日志文件夹");
            logButton.MinWidth = 132;
            logButton.Click += delegate
            {
                Ui.OpenFolder(Paths.StateDir);
                _host.ShowToast("已打开日志目录", false);
            };
            _root.Children.Add(Ui.PageHeader("设置", "连接信息、全局选项与 Sunshine 集成", logButton));
            Grid.SetRow(_scroll, 1);
            _root.Children.Add(_scroll);
        }

        public UIElement View
        {
            get { return _root; }
        }

        private void BuildCards()
        {
            _contentPanel.Children.Add(BuildConnectionCard());
            _contentPanel.Children.Add(Spacer(14));
            _contentPanel.Children.Add(BuildSunshineCard());
            _contentPanel.Children.Add(Spacer(14));
            _contentPanel.Children.Add(BuildLanguageCard());
            _contentPanel.Children.Add(Spacer(14));
            _contentPanel.Children.Add(BuildCertificateCard());
            _contentPanel.Children.Add(Spacer(14));
            _contentPanel.Children.Add(BuildWatcherCard());
            _contentPanel.Children.Add(Spacer(14));
            _contentPanel.Children.Add(BuildTogglesCard());
            _contentPanel.Children.Add(Spacer(14));
            _contentPanel.Children.Add(BuildMonitorCard());
            _contentPanel.Children.Add(Spacer(14));
            _contentPanel.Children.Add(BuildMaintenanceCard());
            _contentPanel.Children.Add(Spacer(14));
            _contentPanel.Children.Add(BuildAboutCard());
        }

        private static Border Spacer(double height)
        {
            return new Border { Height = height, Background = Palette.TransparentBrush };
        }

        private Border BuildSunshineCard()
        {
            var stack = new StackPanel();

            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _sunshineBox = Theme.TextField("自动探测");
            _sunshineBox.Text = _config.Watch.LogPath == "auto" ? "" : _config.Watch.LogPath;
            _sunshineBox.LostKeyboardFocus += delegate { CommitSunshinePath(); };
            _sunshineBox.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) CommitSunshinePath();
            };
            row.Children.Add(_sunshineBox);

            var browse = Theme.SmallButton("浏览…");
            browse.Margin = new Thickness(10, 0, 0, 0);
            browse.Click += delegate { BrowseSunshine(); };
            Grid.SetColumn(browse, 1);
            row.Children.Add(browse);

            var detect = Theme.SmallButton("自动探测");
            detect.Margin = new Thickness(8, 0, 0, 0);
            detect.Click += delegate { DetectSunshine(); };
            Grid.SetColumn(detect, 2);
            row.Children.Add(detect);

            _resetSunshineButton = Theme.LinkButton("恢复自动");
            _resetSunshineButton.Margin = new Thickness(8, 0, 0, 0);
            _resetSunshineButton.VerticalAlignment = VerticalAlignment.Center;
            _resetSunshineButton.Click += delegate
            {
                _config.Watch.LogPath = "auto";
                _configService.Touch();
                _loading = true;
                _sunshineBox.Text = "";
                _loading = false;
                RefreshSunshineStatus(_host.CurrentStatus);
            };
            Grid.SetColumn(_resetSunshineButton, 3);
            row.Children.Add(_resetSunshineButton);
            stack.Children.Add(row);

            var statusRow = new StackPanel();
            statusRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            statusRow.Margin = new Thickness(0, 12, 0, 0);
            _sunshineDot = new Border();
            _sunshineDot.Width = 6;
            _sunshineDot.Height = 6;
            _sunshineDot.CornerRadius = new CornerRadius(3);
            _sunshineDot.Background = Palette.WeakBrush;
            _sunshineDot.VerticalAlignment = VerticalAlignment.Center;
            statusRow.Children.Add(_sunshineDot);
            _sunshineStatus = Ui.T("尚未探测 Sunshine 日志", 11.5, Palette.WeakBrush, FontWeights.Normal);
            _sunshineStatus.Margin = new Thickness(8, 0, 0, 0);
            _sunshineStatus.TextTrimming = TextTrimming.CharacterEllipsis;
            statusRow.Children.Add(_sunshineStatus);
            stack.Children.Add(statusRow);

            _sunshineWarning = BuildSunshineWarning();
            stack.Children.Add(_sunshineWarning);

            RefreshSunshineStatus(_host.CurrentStatus);
            return Ui.Card("Sunshine 集成", "用于监听串流开始与结束事件。", stack);
        }

        private Border BuildLanguageCard()
        {
            var stack = new StackPanel();
            var desc = Ui.Wrap(Ui.T("内置 Sunshine 控制台的界面语言，默认中文。切换后 Sunshine 会重启一次（约 30 秒），重启期间不能串流。", 11.5, Palette.SubBrush, FontWeights.Normal));
            desc.MaxWidth = 580;
            stack.Children.Add(desc);

            var row = new StackPanel();
            row.Orientation = System.Windows.Controls.Orientation.Horizontal;
            row.Margin = new Thickness(0, 14, 0, 0);

            _localeZhButton = Theme.SmallButton("中文");
            _localeZhButton.MinWidth = 108;
            _localeZhButton.Height = 34;
            _localeZhButton.FontSize = 12;
            _localeZhButton.Click += delegate { SwitchLanguage("zh"); };
            row.Children.Add(_localeZhButton);

            _localeEnButton = Theme.SmallButton("English");
            _localeEnButton.MinWidth = 108;
            _localeEnButton.Height = 34;
            _localeEnButton.FontSize = 12;
            _localeEnButton.Margin = new Thickness(10, 0, 0, 0);
            _localeEnButton.Click += delegate { SwitchLanguage("en"); };
            row.Children.Add(_localeEnButton);
            stack.Children.Add(row);

            _localeStatus = Ui.T("", 11, Palette.WeakBrush, FontWeights.Normal);
            _localeStatus.Margin = new Thickness(0, 10, 0, 0);
            stack.Children.Add(_localeStatus);

            RefreshLanguageUi();
            return Ui.Card("控制台语言", "内置 Sunshine 后台的显示语言（默认中文）", stack);
        }

        private void SwitchLanguage(string locale)
        {
            _host.SetConsoleLanguage(locale);
            RefreshLanguageUi();
        }

        private void RefreshLanguageUi()
        {
            try
            {
                bool zh = _host.ConsoleLanguage == "zh";
                if (_localeZhButton != null) _localeZhButton.Content = zh ? "中文 · 当前" : "中文";
                if (_localeEnButton != null) _localeEnButton.Content = zh ? "English" : "English · 当前";
                if (_localeStatus != null) _localeStatus.Text = zh ? "当前：中文（内置控制台默认中文）" : "Current: English";
            }
            catch
            {
            }
        }

        private static readonly FontFamily MonoFont = new FontFamily("Cascadia Mono, Consolas, Courier New");

        private Border BuildSunshineWarning()
        {
            var warn = new Border();
            warn.CornerRadius = new CornerRadius(10);
            warn.Background = Palette.WarnBgBrush;
            warn.BorderBrush = Palette.WarnBorderBrush;
            warn.BorderThickness = new Thickness(1);
            warn.Padding = new Thickness(12, 10, 12, 10);
            warn.Margin = new Thickness(0, 12, 0, 0);
            warn.Visibility = Visibility.Collapsed;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var texts = new StackPanel();
            texts.Orientation = System.Windows.Controls.Orientation.Horizontal;
            var icon = Ui.Glyph(Glyph.Warning, 13, Palette.WarningBrush);
            icon.Margin = new Thickness(0, 1, 8, 0);
            icon.VerticalAlignment = VerticalAlignment.Top;
            texts.Children.Add(icon);
            var message = Ui.Wrap(Ui.T("未检测到 Sunshine。本软件是串流画面的“控制器”，需要先装 Sunshine 才能工作。", 11.5, Palette.WarningBrush, FontWeights.Normal));
            message.MaxWidth = 500;
            texts.Children.Add(message);
            grid.Children.Add(texts);

            var get = Theme.SecondaryButton("获取 Sunshine");
            get.Height = 30;
            get.FontSize = 11.5;
            get.Padding = new Thickness(12, 0, 12, 0);
            get.MinWidth = 96;
            get.Margin = new Thickness(12, 0, 0, 0);
            get.VerticalAlignment = VerticalAlignment.Center;
            get.Click += delegate
            {
                try
                {
                    Process.Start(new ProcessStartInfo { FileName = "https://github.com/LizardByte/Sunshine/releases", UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Log.Error("打开 Sunshine 下载页失败", ex);
                }
            };
            Grid.SetColumn(get, 1);
            grid.Children.Add(get);

            warn.Child = grid;
            return warn;
        }

        private StackPanel _connectionBody;

        private Border BuildConnectionCard()
        {
            var stack = new StackPanel();
            _connectionBody = new StackPanel();
            stack.Children.Add(_connectionBody);

            var footer = new Grid();
            footer.Margin = new Thickness(0, 14, 0, 0);
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var note = Ui.Wrap(Ui.T("手机和电脑需要在同一个局域网；Sunshine 端口默认 47984/47989/48010", 10.5, Palette.WeakBrush, FontWeights.Normal));
            footer.Children.Add(note);
            var refresh = Theme.LinkButton("刷新");
            refresh.Margin = new Thickness(12, 0, 0, 0);
            refresh.VerticalAlignment = VerticalAlignment.Center;
            refresh.Click += delegate { RefreshConnectionInfo(); };
            Grid.SetColumn(refresh, 1);
            footer.Children.Add(refresh);
            stack.Children.Add(footer);

            RefreshConnectionInfo();
            return Ui.Card("连接信息", "手机端填这个地址连接", stack);
        }

        private void RefreshConnectionInfo()
        {
            if (_connectionBody == null) return;
            try
            {
                _connectionBody.Children.Clear();
                uint ipv4Index = NetRoute.GetIPv4InterfaceIndex();
                uint ipv6Index = NetRoute.GetIPv6InterfaceIndex();
                var ipv4 = GetAddressesForInterface(ipv4Index, AddressFamily.InterNetwork, false);
                var ipv6Global = GetAddressesForInterface(ipv6Index, AddressFamily.InterNetworkV6, false);
                var ipv6Link = GetAddressesForInterface(ipv6Index, AddressFamily.InterNetworkV6, true);

                AddAddressGroup(_connectionBody, "IPv4（局域网）", ipv4);
                _connectionBody.Children.Add(AddressDivider(10, 10));
                AddAddressGroup(_connectionBody, "IPv6（公网/固定）", ipv6Global);
                _connectionBody.Children.Add(AddressDivider(10, 10));
                AddAddressGroup(_connectionBody, "IPv6（链路本地）", ipv6Link);
            }
            catch (Exception ex)
            {
                Log.Error("刷新连接信息失败", ex);
            }
        }

        private void AddAddressGroup(StackPanel stack, string label, List<string> addresses)
        {
            bool hasAddress = addresses != null && addresses.Count > 0;
            var values = hasAddress ? addresses : new List<string>(new string[] { "未获取到" });
            for (int i = 0; i < values.Count; i++)
            {
                var row = new Grid();
                row.Margin = new Thickness(0, i == 0 ? 0 : 6, 0, 0);
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(128) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                if (i == 0)
                {
                    var caption = Ui.T(label, 11.5, Palette.SubBrush, FontWeights.Normal);
                    caption.VerticalAlignment = VerticalAlignment.Center;
                    Grid.SetColumn(caption, 0);
                    row.Children.Add(caption);
                }

                var address = Ui.T(values[i], 12, hasAddress ? Palette.TextBrush : Palette.WeakBrush, FontWeights.Normal);
                address.FontFamily = MonoFont;
                address.Margin = new Thickness(8, 0, 12, 0);
                address.VerticalAlignment = VerticalAlignment.Center;
                address.TextTrimming = TextTrimming.CharacterEllipsis;
                if (hasAddress) address.ToolTip = values[i];
                Grid.SetColumn(address, 1);
                row.Children.Add(address);

                if (hasAddress)
                {
                    var copy = Theme.SmallButton("复制");
                    copy.Height = 26;
                    copy.MinWidth = 54;
                    copy.FontSize = 11;
                    copy.Padding = new Thickness(10, 0, 10, 0);
                    AttachCopy(copy, values[i]);
                    Grid.SetColumn(copy, 2);
                    row.Children.Add(copy);
                }
                stack.Children.Add(row);
            }
        }

        private static Border AddressDivider(double top, double bottom)
        {
            var divider = Ui.Divider();
            divider.Margin = new Thickness(0, top, 0, bottom);
            return divider;
        }

        private void AttachCopy(Button button, string text)
        {
            button.Click += delegate
            {
                bool copied = true;
                try
                {
                    Clipboard.SetText(text);
                }
                catch (Exception ex)
                {
                    copied = false;
                    try
                    {
                        Clipboard.SetDataObject(text, true);
                        copied = true;
                    }
                    catch (Exception inner)
                    {
                        Log.Warn("复制地址失败：" + ex.Message + " / " + inner.Message);
                    }
                }
                button.Content = copied ? "已复制" : "复制失败";
                var pending = button.Tag as DispatcherTimer;
                if (pending != null) pending.Stop();
                var timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromMilliseconds(1200);
                timer.Tick += delegate
                {
                    timer.Stop();
                    button.Content = "复制";
                    button.Tag = null;
                };
                button.Tag = timer;
                timer.Start();
            };
        }

        private static List<string> GetAddressesForInterface(uint interfaceIndex, AddressFamily family, bool linkLocalOnly)
        {
            var result = new List<string>();
            if (interfaceIndex == 0) return result;
            try
            {
                var stable = new List<string>();
                var temporary = new List<string>();
                var interfaces = NetworkInterface.GetAllNetworkInterfaces();
                for (int i = 0; i < interfaces.Length; i++)
                {
                    var ni = interfaces[i];
                    IPInterfaceProperties props;
                    try
                    {
                        props = ni.GetIPProperties();
                    }
                    catch
                    {
                        continue;
                    }
                    if (props == null) continue;
                    int index = -1;
                    try
                    {
                        if (family == AddressFamily.InterNetwork)
                        {
                            var v4 = props.GetIPv4Properties();
                            if (v4 != null) index = v4.Index;
                        }
                        else
                        {
                            var v6 = props.GetIPv6Properties();
                            if (v6 != null) index = v6.Index;
                        }
                    }
                    catch
                    {
                        continue;
                    }
                    if (index != (int)interfaceIndex) continue;
                    foreach (var unicast in props.UnicastAddresses)
                    {
                        if (unicast == null || unicast.Address == null) continue;
                        if (unicast.Address.AddressFamily != family) continue;
                        string ip = unicast.Address.ToString();
                        if (family == AddressFamily.InterNetwork)
                        {
                            if (ip.StartsWith("169.254.", StringComparison.Ordinal)) continue;
                            if (!result.Contains(ip)) result.Add(ip);
                        }
                        else
                        {
                            bool isLinkLocal = unicast.Address.IsIPv6LinkLocal;
                            if (linkLocalOnly != isLinkLocal) continue;
                            if (isLinkLocal)
                            {
                                if (ip.IndexOf('%') < 0 && unicast.Address.ScopeId != 0)
                                {
                                    ip = ip + "%" + unicast.Address.ScopeId.ToString(CultureInfo.InvariantCulture);
                                }
                                if (!result.Contains(ip)) result.Add(ip);
                            }
                            else
                            {
                                if (unicast.Address.IsIPv6SiteLocal || unicast.Address.IsIPv6Multicast) continue;
                                if (ip.StartsWith("fc", StringComparison.OrdinalIgnoreCase) ||
                                    ip.StartsWith("fd", StringComparison.OrdinalIgnoreCase)) continue;
                                bool temporaryAddress = unicast.SuffixOrigin == SuffixOrigin.Random;
                                if (temporaryAddress)
                                {
                                    if (!temporary.Contains(ip)) temporary.Add(ip);
                                }
                                else
                                {
                                    if (!stable.Contains(ip)) stable.Add(ip);
                                }
                            }
                        }
                    }
                    break;
                }
                if (family != AddressFamily.InterNetwork && !linkLocalOnly)
                {
                    return stable.Count > 0 ? stable : temporary;
                }
            }
            catch (Exception ex)
            {
                Log.Error("读取网卡地址失败", ex);
            }
            return result;
        }

        private static string CertificateResultPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Gwen", "cert-fix-result.txt");
            }
        }

        private Border BuildCertificateCard()
        {
            var stack = new StackPanel();

            var statusRow = new StackPanel();
            statusRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            _certDot = new Border();
            _certDot.Width = 8;
            _certDot.Height = 8;
            _certDot.CornerRadius = new CornerRadius(4);
            _certDot.Background = Palette.WeakBrush;
            _certDot.VerticalAlignment = VerticalAlignment.Center;
            statusRow.Children.Add(_certDot);
            _certStatusTitle = Ui.T("尚未修复过", 13, Palette.TextBrush, FontWeights.SemiBold);
            _certStatusTitle.Margin = new Thickness(10, 0, 0, 0);
            _certStatusTitle.VerticalAlignment = VerticalAlignment.Center;
            statusRow.Children.Add(_certStatusTitle);
            stack.Children.Add(statusRow);

            _certDetail = Ui.Wrap(Ui.T("", 11.5, Palette.SubBrush, FontWeights.Normal));
            _certDetail.Margin = new Thickness(18, 8, 0, 0);
            stack.Children.Add(_certDetail);

            var desc = Ui.Wrap(Ui.T("手机报 Certificate verification failed 时点这里；修复后需要在手机上删除本机、重新添加配对。", 11, Palette.WeakBrush, FontWeights.Normal));
            desc.Margin = new Thickness(0, 10, 0, 0);
            stack.Children.Add(desc);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.Margin = new Thickness(0, 12, 0, 0);
            _certFixButton = Theme.PrimaryButton("修复配对证书（管理员）");
            _certFixButton.MinWidth = 196;
            _certFixButton.Click += delegate { FixPairingCertificate(); };
            buttons.Children.Add(_certFixButton);
            var open = Theme.SecondaryButton("打开结果文件");
            open.Margin = new Thickness(8, 0, 0, 0);
            open.Click += delegate { OpenCertificateResult(); };
            buttons.Children.Add(open);
            stack.Children.Add(buttons);

            RefreshCertificateInfo();
            return Ui.Card("配对证书", "修复手机配对时报的证书错误", stack);
        }

        private void RefreshCertificateInfo()
        {
            try
            {
                if (_certStatusTitle == null) return;
                string path = CertificateResultPath;
                if (!File.Exists(path))
                {
                    _certDot.Background = Palette.WeakBrush;
                    _certStatusTitle.Text = "尚未修复过";
                    _certStatusTitle.Foreground = Palette.TextBrush;
                    _certDetail.Text = "还没有执行过修复。";
                    return;
                }
                string text;
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    text = reader.ReadToEnd();
                }
                string[] lines = text.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
                string[] defaultKeys = new string[] { "time", "subject", "notBefore", "notAfter", "thumbprint", "service" };
                string notBefore = "";
                string thumbprint = "";
                string timeText = "";
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0) continue;
                    string key = defaultKeys[Math.Min(i, defaultKeys.Length - 1)];
                    string value = line;
                    int eq = line.IndexOf('=');
                    if (eq > 0)
                    {
                        key = line.Substring(0, eq).Trim();
                        value = line.Substring(eq + 1).Trim();
                    }
                    if (key.Equals("notBefore", StringComparison.OrdinalIgnoreCase)) notBefore = value;
                    else if (key.Equals("thumbprint", StringComparison.OrdinalIgnoreCase)) thumbprint = value;
                    else if (key.Equals("time", StringComparison.OrdinalIgnoreCase)) timeText = value;
                }
                DateTime lastWrite = File.GetLastWriteTime(path);
                bool fixed2020 = notBefore.StartsWith("2020", StringComparison.Ordinal);
                if (fixed2020)
                {
                    _certDot.Background = Palette.SuccessBrush;
                    _certStatusTitle.Text = "已修复（2020 年生效）";
                    _certStatusTitle.Foreground = Palette.SuccessBrush;
                }
                else
                {
                    _certDot.Background = Palette.WarningBrush;
                    _certStatusTitle.Text = "证书可能仍然过早生效";
                    _certStatusTitle.Foreground = Palette.WarningBrush;
                }
                string thumb16 = thumbprint.Length > 16 ? thumbprint.Substring(0, 16) : thumbprint;
                string when = string.IsNullOrEmpty(timeText) ? lastWrite.ToString("yyyy-MM-dd HH:mm:ss") : timeText;
                _certDetail.Text = "证书生效时间：" + (string.IsNullOrEmpty(notBefore) ? "未知" : notBefore) +
                    "　指纹：" + (string.IsNullOrEmpty(thumb16) ? "未知" : thumb16) +
                    "\n结果时间：" + when + "（文件更新 " + lastWrite.ToString("yyyy-MM-dd HH:mm:ss") + "）";
            }
            catch (Exception ex)
            {
                Log.Warn("读取配对证书修复结果失败：" + ex.Message);
            }
        }

        private void FixPairingCertificate()
        {
            try
            {
                string script = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "install", "Fix-Pairing-Cert.ps1");
                if (!File.Exists(script))
                {
                    _host.ShowToast("找不到修复脚本：" + script, true);
                    return;
                }
                string result = CertificateResultPath;
                _certBaselineWrite = File.Exists(result) ? File.GetLastWriteTime(result) : DateTime.MinValue;
                Ui.Busy(_certFixButton, "执行中…");
                _certFixButton.IsEnabled = false;
                var info = new ProcessStartInfo();
                info.FileName = "powershell.exe";
                info.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\"";
                info.UseShellExecute = true;
                info.Verb = "runas";
                info.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(info);
                StartCertificatePolling();
            }
            catch (Exception ex)
            {
                Log.Error("启动配对证书修复失败", ex);
                Ui.Unbusy(_certFixButton);
                _certFixButton.IsEnabled = true;
                _host.ShowToast("未获得管理员授权或无法启动修复脚本", true);
            }
        }

        private void StartCertificatePolling()
        {
            if (_certTimer != null)
            {
                _certTimer.Stop();
                _certTimer = null;
            }
            int elapsedSeconds = 0;
            _certTimer = new DispatcherTimer();
            _certTimer.Interval = TimeSpan.FromSeconds(1);
            _certTimer.Tick += delegate
            {
                elapsedSeconds++;
                bool changed = false;
                try
                {
                    changed = File.Exists(CertificateResultPath) && File.GetLastWriteTime(CertificateResultPath) > _certBaselineWrite;
                }
                catch
                {
                }
                if (!changed && elapsedSeconds < 30) return;
                _certTimer.Stop();
                Ui.Unbusy(_certFixButton);
                _certFixButton.IsEnabled = true;
                RefreshCertificateInfo();
                if (changed)
                {
                    _host.ShowToast("证书已更新，请在手机上删除本机后重新配对", false);
                    _host.RefreshConsoleIfReady();
                }
                else
                {
                    _host.ShowToast("30 秒内没有检测到修复结果，请点「打开结果文件」查看", true);
                }
            };
            _certTimer.Start();
        }

        private void OpenCertificateResult()
        {
            try
            {
                string path = CertificateResultPath;
                if (!File.Exists(path))
                {
                    _host.ShowToast("还没有修复结果文件", true);
                    return;
                }
                Process.Start("notepad.exe", "\"" + path + "\"");
            }
            catch (Exception ex)
            {
                Log.Error("打开证书修复结果失败", ex);
            }
        }
        private Border BuildWatcherCard()
        {
            var stack = new StackPanel();
            var row = new StackPanel();
            row.Orientation = System.Windows.Controls.Orientation.Horizontal;
            _pollBox = Theme.NumberField(_config.Watch.PollMs, 96);
            _pollBox.TextChanged += delegate
            {
                if (_loading) return;
                int value;
                if (int.TryParse(_pollBox.Text, out value) && value >= 100 && value <= 10000)
                {
                    _config.Watch.PollMs = value;
                    _configService.Touch();
                }
            };
            var unit = Ui.T("毫秒", 12, Palette.SubBrush, FontWeights.Normal);
            unit.Margin = new Thickness(8, 0, 0, 0);
            row.Children.Add(_pollBox);
            row.Children.Add(unit);
            stack.Children.Add(Ui.SettingRow("轮询间隔", "检测 Sunshine 日志变化的频率，默认 600 毫秒", row));
            return Ui.Card("引擎监听", "后台 watcher 的工作参数，通常保持默认即可。", stack);
        }

        private Border BuildTogglesCard()
        {
            var stack = new StackPanel();

            _autoRunToggle = new GwenToggle();
            _autoRunToggle.IsChecked = AutoRun.IsEnabled();
            _autoRunToggle.Checked += delegate
            {
                if (_loading) return;
                AutoRun.SetEnabled(true);
                _host.ShowToast("已设置开机自启", false);
            };
            _autoRunToggle.Unchecked += delegate
            {
                if (_loading) return;
                AutoRun.SetEnabled(false);
                _host.ShowToast("已取消开机自启", false);
            };
            stack.Children.Add(Ui.SettingRow("随 Windows 启动", "登录后自动打开 Gwen的串流助手", _autoRunToggle));

            stack.Children.Add(SpacedDivider(14, 14));

            _bridgeToggle = new GwenToggle();
            _bridgeToggle.IsChecked = _config.Engine.BridgeEnabled;
            _bridgeToggle.Checked += delegate { if (!_loading) { _config.Engine.BridgeEnabled = true; _configService.Touch(); } };
            _bridgeToggle.Unchecked += delegate { if (!_loading) { _config.Engine.BridgeEnabled = false; _configService.Touch(); } };
            stack.Children.Add(Ui.SettingRow("锁屏时也切换分辨率", "锁屏后由 SYSTEM 桥接服务继续应用串流分辨率", _bridgeToggle));

            stack.Children.Add(SpacedDivider(14, 14));

            _fallbackToggle = new GwenToggle();
            _fallbackToggle.IsChecked = _config.Engine.FallbackToClosestMode;
            _fallbackToggle.Checked += delegate { if (!_loading) { _config.Engine.FallbackToClosestMode = true; _configService.Touch(); } };
            _fallbackToggle.Unchecked += delegate { if (!_loading) { _config.Engine.FallbackToClosestMode = false; _configService.Touch(); } };
            stack.Children.Add(Ui.SettingRow("目标分辨率不可用时退回最接近的模式", "找不到精确模式时自动选择像素数量最接近的候选", _fallbackToggle));

            return Ui.Card("全局开关", "这些开关对所有设备生效", stack);
        }

        private Border SpacedDivider(double top, double bottom)
        {
            var divider = Ui.Divider();
            divider.Margin = new Thickness(0, top, 0, bottom);
            return divider;
        }

        private Border BuildMaintenanceCard()
        {
            var stack = new StackPanel();
            _installStatus = Ui.Wrap(Ui.T(DescribeInstallState(), 11.5, Palette.SubBrush, FontWeights.Normal));
            stack.Children.Add(_installStatus);

            var buttons = new StackPanel();
            buttons.Orientation = System.Windows.Controls.Orientation.Horizontal;
            buttons.Margin = new Thickness(0, 14, 0, 0);
            var repair = Theme.PrimaryButton("安装或修复");
            repair.MinWidth = 108;
            repair.Margin = new Thickness(0, 0, 10, 0);
            repair.Click += delegate { RepairInstall(); };
            var uninstall = Theme.DangerButton("卸载");
            uninstall.MinWidth = 88;
            uninstall.Click += delegate { Uninstall(); };
            buttons.Children.Add(repair);
            buttons.Children.Add(uninstall);
            stack.Children.Add(buttons);

            return Ui.Card("安装维护", "安装程序会把主程序与引擎放到安装目录（用户级安装时在 %LOCALAPPDATA%\\Programs\\Gwen），并授权数据目录。", stack);
        }

        private string DescribeInstallState()
        {
            string script = Paths.FindEngineScript();
            if (!string.IsNullOrEmpty(script))
            {
                return "引擎已就绪： " + script;
            }
            return "当前未检测到引擎脚本。安装后串流会自动生效。";
        }

        private Border BuildAboutCard()
        {
            var stack = new StackPanel();

            var versionRow = new Grid();
            versionRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
            versionRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            versionRow.Children.Add(Ui.T("版本", 11.5, Palette.WeakBrush, FontWeights.Normal));
            _engineVersionText = Ui.T(AppInfo.Version + "  ·  UI " + AppInfo.Version, 11.5, Palette.SubBrush, FontWeights.Normal);
            Grid.SetColumn(_engineVersionText, 1);
            versionRow.Children.Add(_engineVersionText);
            stack.Children.Add(versionRow);

            var githubRow = new Grid();
            githubRow.Margin = new Thickness(0, 9, 0, 0);
            githubRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
            githubRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            githubRow.Children.Add(Ui.T("GitHub", 11.5, Palette.WeakBrush, FontWeights.Normal));
            var link = Ui.T(AppInfo.GitHubUrl, 11.5, Palette.AccentBrush, FontWeights.Normal);
            link.Cursor = Cursors.Hand;
            link.ToolTip = "在浏览器中打开项目主页";
            link.MouseLeftButtonUp += delegate { Ui.OpenUrl(AppInfo.GitHubUrl); };
            Grid.SetColumn(link, 1);
            githubRow.Children.Add(link);
            stack.Children.Add(githubRow);

            var logRow = new Grid();
            logRow.Margin = new Thickness(0, 9, 0, 0);
            logRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
            logRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            logRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            logRow.Children.Add(Ui.T("界面日志", 11.5, Palette.WeakBrush, FontWeights.Normal));
            _logPathText = Ui.T(Paths.UiLogPath, 11.5, Palette.SubBrush, FontWeights.Normal);
            _logPathText.TextTrimming = TextTrimming.CharacterEllipsis;
            _logPathText.ToolTip = Paths.UiLogPath;
            _logPathText.Margin = new Thickness(0, 0, 10, 0);
            Grid.SetColumn(_logPathText, 1);
            logRow.Children.Add(_logPathText);
            var openLog = Theme.LinkButton("打开");
            openLog.Click += delegate { Ui.OpenFolder(Paths.StateDir); };
            Grid.SetColumn(openLog, 2);
            logRow.Children.Add(openLog);
            stack.Children.Add(logRow);

            var actions = new StackPanel();
            actions.Orientation = System.Windows.Controls.Orientation.Horizontal;
            actions.Margin = new Thickness(0, 14, 0, 0);
            var dataDir = Theme.SmallButton("打开数据目录");
            dataDir.Margin = new Thickness(0, 0, 10, 0);
            dataDir.Click += delegate { Ui.OpenFolder(Paths.DataRoot); };
            var configFile = Theme.SmallButton("打开配置文件");
            configFile.Click += delegate
            {
                if (File.Exists(Paths.ConfigPath)) Ui.OpenFolder(Paths.ConfigPath);
                else _host.ShowToast("配置文件尚未创建", true);
            };
            actions.Children.Add(dataDir);
            actions.Children.Add(configFile);
            stack.Children.Add(actions);

            return Ui.Card("关于", null, stack);
        }

        // ------------------------------ 串流关屏 ------------------------------

        private Border BuildMonitorCard()
        {
            var stack = new StackPanel();
            var desc = Ui.Wrap(Ui.T("串流时「关闭电脑显示器」会把显示器切到下面选择的输入口（屏幕无信号变黑）。Windows 仍在正常渲染，所以串流画面和手机操作都不受影响；串流结束会自动切回。", 11.5, Palette.SubBrush, FontWeights.Normal));
            desc.MaxWidth = 620;
            stack.Children.Add(desc);

            _monitorInputRow = new StackPanel();
            _monitorInputRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            _monitorInputRow.Margin = new Thickness(0, 14, 0, 0);
            stack.Children.Add(_monitorInputRow);

            _monitorInputStatus = Ui.Wrap(Ui.T("正在读取显示器信息…", 11, Palette.WeakBrush, FontWeights.Normal));
            _monitorInputStatus.Margin = new Thickness(0, 10, 0, 0);
            stack.Children.Add(_monitorInputStatus);

            return Ui.Card("串流关屏方式", "选择黑屏时把显示器切到哪个接口", stack);
        }

        private void LoadMonitorInputs()
        {
            try
            {
                if (_monitorInputStatus != null) _monitorInputStatus.Text = "正在读取显示器信息…";
                _host.RunEngineQuery("MonitorInputs -Json", delegate(JValue node)
                {
                    try
                    {
                        _monitorInputsLoaded = true;
                        if (node == null || node.Kind != JKind.Object)
                        {
                            _monitorInputOk = false;
                            _monitorInputReason = "engine";
                            _monitorInputs = DefaultMonitorInputs();
                            RefreshMonitorInputUi();
                            return;
                        }
                        _monitorInputOk = node.Get("ok").AsBool(false);
                        _monitorCurrentInput = node.Get("current").AsInt(-1);
                        _monitorInputReason = node.Get("reason").AsString("");
                        var list = new List<KeyValuePair<int, string>>();
                        JValue supported = node.Get("supported");
                        if (supported.Kind == JKind.Array && supported.Items != null)
                        {
                            foreach (var item in supported.Items)
                            {
                                int value = item.Get("value").AsInt(0);
                                string name = item.Get("name").AsString("");
                                if (value <= 0) continue;
                                list.Add(new KeyValuePair<int, string>(value, string.IsNullOrEmpty(name) ? ("输入 0x" + value.ToString("x", CultureInfo.InvariantCulture)) : name));
                            }
                        }
                        _monitorInputs = list.Count > 0 ? list : DefaultMonitorInputs();
                        RefreshMonitorInputUi();
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("显示关屏接口设置失败：" + ex.Message);
                    }
                });
            }
            catch (Exception ex)
            {
                Log.Warn("读取关屏接口失败：" + ex.Message);
            }
        }

        private static List<KeyValuePair<int, string>> DefaultMonitorInputs()
        {
            var list = new List<KeyValuePair<int, string>>();
            list.Add(new KeyValuePair<int, string>(0x11, "HDMI 1"));
            list.Add(new KeyValuePair<int, string>(0x12, "HDMI 2"));
            list.Add(new KeyValuePair<int, string>(0x0F, "DisplayPort"));
            return list;
        }

        private void RefreshMonitorInputUi()
        {
            try
            {
                if (_monitorInputRow == null) return;
                _monitorInputRow.Children.Clear();
                int selected = _config.Engine.MonitorBlankInput;

                Button auto = selected == 0 ? Theme.PrimaryButton("自动（推荐）") : Theme.SmallButton("自动（推荐）");
                auto.MinWidth = 128;
                auto.Height = 34;
                auto.FontSize = 12;
                auto.Click += delegate { SetMonitorBlankInput(0, "自动"); };
                _monitorInputRow.Children.Add(auto);

                foreach (var item in _monitorInputs)
                {
                    int value = item.Key;
                    string name = item.Value;
                    if (value == _monitorCurrentInput) continue; // 当前 PC 所在接口不能用来黑屏
                    Button button = selected == value ? Theme.PrimaryButton(name) : Theme.SmallButton(name);
                    button.MinWidth = 108;
                    button.Height = 34;
                    button.FontSize = 12;
                    button.Margin = new Thickness(10, 0, 0, 0);
                    button.Click += delegate { SetMonitorBlankInput(value, name); };
                    _monitorInputRow.Children.Add(button);
                }

                if (_monitorInputStatus == null) return;
                if (!_monitorInputOk)
                {
                    _monitorInputStatus.Text = _monitorInputReason == "engine"
                        ? "读取不到显示器信息：引擎未就绪。串流不受影响，关屏功能会在引擎就绪后可用。"
                        : "这台显示器不支持 DDC/CI 输入切换（或读取失败），无法用「关屏」功能；串流本身不受影响。";
                    _monitorInputStatus.Foreground = Palette.WarningBrush;
                    return;
                }
                string currentName = "";
                foreach (var pref in _monitorInputs)
                {
                    if (pref.Key == _monitorCurrentInput) { currentName = pref.Value; break; }
                }
                if (string.IsNullOrEmpty(currentName)) currentName = "0x" + _monitorCurrentInput.ToString("x", CultureInfo.InvariantCulture);
                _monitorInputStatus.Foreground = Palette.WeakBrush;
                _monitorInputStatus.Text = "当前电脑接在：" + currentName + "。黑屏时会切到上面选中的接口（自动 = 选一个空闲接口），串流结束自动切回。";
            }
            catch (Exception ex)
            {
                Log.Warn("刷新关屏接口选项失败：" + ex.Message);
            }
        }

        private void SetMonitorBlankInput(int value, string name)
        {
            try
            {
                if (_config.Engine.MonitorBlankInput == value) return;
                _config.Engine.MonitorBlankInput = value;
                _configService.Touch();
                RefreshMonitorInputUi();
                bool inflight = _host.CurrentStatus != null && _host.CurrentStatus.Inflight;
                if (value == 0)
                {
                    _host.ShowToast("已设为自动：黑屏时自动挑一个空闲接口", false);
                }
                else
                {
                    _host.ShowToast("黑屏时将切到：" + name + (inflight ? "（正在串流，立即生效）" : ""), false);
                }
                if (inflight) _host.SyncMonitorNow();
            }
            catch (Exception ex)
            {
                Log.Warn("保存关屏接口设置失败：" + ex.Message);
            }
        }

        // ------------------------------ 行为 ------------------------------

        public void OnActivated()
        {
            RefreshStatusDisplay();
            RefreshConnectionInfo();
            RefreshCertificateInfo();
            if (!_monitorInputsLoaded) LoadMonitorInputs();
        }

        public void OnStatus(StatusSnapshot status)
        {
            RefreshSunshineStatus(status);
        }

        public bool OnLeaving()
        {
            return true;
        }

        private void RefreshStatusDisplay()
        {
            RefreshSunshineStatus(_host.CurrentStatus);
            if (_installStatus != null) _installStatus.Text = DescribeInstallState();
            if (_engineVersionText != null)
            {
                var status = _host.CurrentStatus;
                string engineVersion = status != null && !string.IsNullOrEmpty(status.Version) ? status.Version : "未知";
                _engineVersionText.Text = AppInfo.Version + "  ·  引擎 " + engineVersion;
            }
        }

        private void RefreshSunshineStatus(StatusSnapshot status)
        {
            if (_sunshineDot == null || _sunshineStatus == null) return;
            try
            {
                string path = FindSunshineLog(status, out _sunshineFound);
                if (_sunshineFound && !string.IsNullOrEmpty(path))
                {
                    _sunshineDot.Background = Palette.SuccessBrush;
                    _sunshineStatus.Foreground = Palette.SubBrush;
                    _sunshineStatus.Text = "已找到 Sunshine 日志：" + path;
                    _sunshineStatus.ToolTip = path;
                }
                else if (_config.Watch.LogPath != "auto")
                {
                    _sunshineDot.Background = Palette.DangerBrush;
                    _sunshineStatus.Foreground = Palette.SubBrush;
                    _sunshineStatus.Text = "指定的日志路径不存在，请重新选择。";
                    _sunshineStatus.ToolTip = _config.Watch.LogPath;
                }
                else
                {
                    _sunshineDot.Background = Palette.WarningBrush;
                    _sunshineStatus.Foreground = Palette.SubBrush;
                    _sunshineStatus.Text = "尚未找到 Sunshine 日志，可手动指定，或先启动一次 Sunshine。";
                    _sunshineStatus.ToolTip = null;
                }
                if (_resetSunshineButton != null)
                {
                    _resetSunshineButton.Visibility = _config.Watch.LogPath == "auto" ? Visibility.Collapsed : Visibility.Visible;
                }
                if (_sunshineWarning != null)
                {
                    _sunshineWarning.Visibility = _sunshineFound ? Visibility.Collapsed : Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                Log.Error("刷新 Sunshine 状态失败", ex);
            }
        }

        private bool _sunshineFound;
        private string _sunshineFoundPath;

        private string FindSunshineLog(StatusSnapshot status, out bool found)
        {
            found = false;
            try
            {
                if (!string.IsNullOrEmpty(_config.Watch.LogPath) && _config.Watch.LogPath != "auto")
                {
                    string manual = _config.Watch.LogPath.Trim().Trim('"');
                    _sunshineFoundPath = manual;
                    found = File.Exists(manual);
                    return manual;
                }
                bool fresh = status != null && status.Exists && status.ParseOk && status.IsFresh;
                if (fresh)
                {
                    // 引擎是最权威的来源：它直接看 Sunshine 进程与日志。
                    _sunshineFoundPath = status.SunshinePath;
                    found = status.SunshineFound && !string.IsNullOrEmpty(status.SunshinePath) && File.Exists(status.SunshinePath);
                    return string.IsNullOrEmpty(status.SunshinePath) ? null : status.SunshinePath;
                }
                if (!string.IsNullOrEmpty(_sunshineFoundPath) && File.Exists(_sunshineFoundPath))
                {
                    found = true;
                    return _sunshineFoundPath;
                }
                string detected = DetectSunshinePathLocal();
                if (detected != null)
                {
                    found = true;
                    _sunshineFoundPath = detected;
                    return detected;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        private static string DetectSunshinePathLocal()
        {
            var candidates = new List<string>();
            string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            if (!string.IsNullOrEmpty(pf)) candidates.Add(Path.Combine(pf, "Sunshine", "config", "sunshine.log"));
            if (!string.IsNullOrEmpty(pf86)) candidates.Add(Path.Combine(pf86, "Sunshine", "config", "sunshine.log"));
            if (!string.IsNullOrEmpty(programData)) candidates.Add(Path.Combine(programData, "Sunshine", "config", "sunshine.log"));
            candidates.Add(@"C:\Program Files\Sunshine\config\sunshine.log");
            for (int i = 0; i < candidates.Count; i++)
            {
                try
                {
                    if (File.Exists(candidates[i])) return candidates[i];
                }
                catch
                {
                }
            }
            return null;
        }

        private void CommitSunshinePath()
        {
            if (_loading || _sunshineBox == null) return;
            string text = _sunshineBox.Text == null ? "" : _sunshineBox.Text.Trim();
            if (text.Length == 0)
            {
                _config.Watch.LogPath = "auto";
            }
            else
            {
                _config.Watch.LogPath = text;
            }
            _configService.Touch();
            RefreshSunshineStatus(_host.CurrentStatus);
        }

        private void BrowseSunshine()
        {
            try
            {
                var dialog = new OpenFileDialog();
                dialog.Title = "选择 Sunshine 日志文件";
                dialog.Filter = "Sunshine 日志 (sunshine.log)|sunshine.log|日志文件 (*.log)|*.log|所有文件 (*.*)|*.*";
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(Window.GetWindow(this._root)) != true) return;
                _config.Watch.LogPath = dialog.FileName;
                _configService.Touch();
                _loading = true;
                _sunshineBox.Text = dialog.FileName;
                _loading = false;
                RefreshSunshineStatus(_host.CurrentStatus);
                _host.ShowToast("已设置 Sunshine 日志路径", false);
            }
            catch (Exception ex)
            {
                Log.Error("浏览 Sunshine 日志失败", ex);
                _host.ShowToast("选择日志文件失败", true);
            }
        }

        private void DetectSunshine()
        {
            string local = DetectSunshinePathLocal();
            if (local != null)
            {
                _config.Watch.LogPath = local;
                _configService.Touch();
                _loading = true;
                _sunshineBox.Text = local;
                _loading = false;
                RefreshSunshineStatus(_host.CurrentStatus);
                _host.ShowToast("已自动探测到 Sunshine 日志", false);
                return;
            }
            if (!_engine.IsInstalled)
            {
                _host.ShowToast("未找到 Sunshine 日志，且引擎未安装", true);
                return;
            }
            _engine.Run("DetectSunshine", delegate(EngineResult result)
            {
                string detected = result.StdOut == null ? "" : result.StdOut.Trim();
                if (result.Started && result.ExitCode == 0 && detected.Length > 0 && File.Exists(detected))
                {
                    _config.Watch.LogPath = detected;
                    _configService.Touch();
                    _loading = true;
                    _sunshineBox.Text = detected;
                    _loading = false;
                    RefreshSunshineStatus(_host.CurrentStatus);
                    _host.ShowToast("已自动探测到 Sunshine 日志", false);
                }
                else
                {
                    _host.ShowToast("未能自动探测到 Sunshine 日志", true);
                }
            });
        }

        private void RepairInstall()
        {
            string error = SetupHelper.LaunchInstaller();
            if (string.IsNullOrEmpty(error))
            {
                _host.ShowToast("已启动安装程序", false);
            }
            else
            {
                _host.ShowToast(error, true);
            }
        }

        private void Uninstall()
        {
            string uninstaller = SetupHelper.FindUninstaller();
            if (string.IsNullOrEmpty(uninstaller))
            {
                _host.ShowToast("未找到卸载程序（Uninstall.exe / uninstall.ps1）", true);
                return;
            }
            bool confirmed = ConfirmWindow.Show(_host, "卸载 Gwen的串流助手",
                "确定要卸载吗？程序与引擎文件会被移除，数据目录中的配置会保留。", "继续卸载", true);
            if (!confirmed) return;
            string error = SetupHelper.LaunchUninstaller();
            if (string.IsNullOrEmpty(error)) _host.ShowToast("已启动卸载程序", false);
            else _host.ShowToast(error, true);
        }
    }

    // ------------------------------------------------------------------------
    //  Win32 辅助
    // ------------------------------------------------------------------------
    internal static class Native
    {
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern int RegisterWindowMessage(string lpString);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        internal static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("dwmapi.dll")]
        internal static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("shcore.dll")]
        private static extern int SetProcessDpiAwareness(int value);

        [DllImport("user32.dll")]
        private static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        public static void EnableDpiAwareness()
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2
                if (SetProcessDpiAwarenessContext(new IntPtr(-4))) return;
            }
            catch
            {
            }
            try
            {
                // PROCESS_PER_MONITOR_DPI_AWARE
                if (SetProcessDpiAwareness(2) == 0) return;
            }
            catch
            {
            }
            try
            {
                SetProcessDPIAware();
            }
            catch
            {
            }
        }

        public static void RoundWindowCorners(IntPtr hwnd)
        {
            try
            {
                // DWMWA_WINDOW_CORNER_PREFERENCE = 33, DWMWCP_ROUND = 2
                int preference = 2;
                DwmSetWindowAttribute(hwnd, 33, ref preference, 4);
            }
            catch
            {
            }
            try
            {
                // DWMWA_USE_IMMERSIVE_DARK_MODE = 20
                int dark = 1;
                DwmSetWindowAttribute(hwnd, 20, ref dark, 4);
            }
            catch
            {
            }
        }

        public static void BroadcastActivate()
        {
            try
            {
                int message = RegisterWindowMessage(AppInfo.ActivateMessageName);
                if (message == 0) return;
                PostMessage(new IntPtr(0xFFFF), message, IntPtr.Zero, IntPtr.Zero);
            }
            catch
            {
            }
        }
    }

    // ------------------------------------------------------------------------
    //  默认路由探测（用于「连接信息」的 IP 显示）
    // ------------------------------------------------------------------------
    internal static class NetRoute
    {
        [DllImport("iphlpapi.dll")]
        private static extern int GetBestInterface(uint dwDestAddr, out uint pdwBestIfIndex);

        [DllImport("iphlpapi.dll")]
        private static extern int GetBestInterfaceEx(byte[] pDestAddr, out uint pdwBestIfIndex);

        public static uint GetIPv4InterfaceIndex()
        {
            try
            {
                uint index;
                // 8.8.8.8 的网络字节序，仅用于让系统按默认路由选网卡。
                if (GetBestInterface(0x08080808u, out index) == 0) return index;
            }
            catch (Exception ex)
            {
                Log.Warn("GetBestInterface 失败：" + ex.Message);
            }
            return 0;
        }

        public static uint GetIPv6InterfaceIndex()
        {
            try
            {
                var addressBytes = IPAddress.Parse("2001:4860:4860::8888").GetAddressBytes();
                // sockaddr_in6: family(2) + port(2) + flowinfo(4) + addr(16) + scope_id(4)
                var sockaddr = new byte[28];
                sockaddr[0] = 23; // AF_INET6
                Buffer.BlockCopy(addressBytes, 0, sockaddr, 8, 16);
                uint index;
                if (GetBestInterfaceEx(sockaddr, out index) == 0) return index;
            }
            catch (Exception ex)
            {
                Log.Warn("GetBestInterfaceEx 失败：" + ex.Message);
            }
            return 0;
        }
    }
    // ------------------------------------------------------------------------
    //  托盘菜单的深色渲染
    // ------------------------------------------------------------------------
    internal sealed class DarkColorTable : WinForms.ProfessionalColorTable
    {
        private static readonly Drawing.Color Bg = Drawing.Color.FromArgb(0x17, 0x1C, 0x26);
        private static readonly Drawing.Color Selected = Drawing.Color.FromArgb(0x1E, 0x26, 0x36);
        private static readonly Drawing.Color Border = Drawing.Color.FromArgb(0x2A, 0x33, 0x45);

        public override Drawing.Color ToolStripDropDownBackground
        {
            get { return Bg; }
        }

        public override Drawing.Color MenuItemSelected
        {
            get { return Selected; }
        }

        public override Drawing.Color MenuItemBorder
        {
            get { return Selected; }
        }

        public override Drawing.Color MenuBorder
        {
            get { return Border; }
        }

        public override Drawing.Color ImageMarginGradientBegin
        {
            get { return Bg; }
        }

        public override Drawing.Color ImageMarginGradientMiddle
        {
            get { return Bg; }
        }

        public override Drawing.Color ImageMarginGradientEnd
        {
            get { return Bg; }
        }

        public override Drawing.Color SeparatorDark
        {
            get { return Border; }
        }

        public override Drawing.Color SeparatorLight
        {
            get { return Border; }
        }
    }

    // ------------------------------------------------------------------------
    //  主窗口
    // ------------------------------------------------------------------------
    internal sealed class MainWindow : Window
    {
        private readonly AppConfig _config;
        private readonly ConfigService _configService;
        private readonly EngineService _engine;
        private readonly bool _selfTest;

        private readonly List<NavItem> _navItems = new List<NavItem>();
        private readonly Grid _pageHost;
        private Border _statusDot;
        private TextBlock _statusText;
        private readonly Border _toast;
        private readonly TextBlock _toastText;
        private readonly Border _toastDot;
        private readonly DispatcherTimer _toastTimer;
        private readonly DispatcherTimer _statusTimer;
        private readonly IAppPage[] _pages;

        private StatusSnapshot _status;
        private int _polling;
        private int _selectedPage = -1;
        private int _activateMessage;
        private HwndSource _source;

        private WinForms.NotifyIcon _tray;
        private Drawing.Icon _trayIcon;
        private bool _allowClose;
        private bool _trayHintShown;
        private bool _sunshineRunning;
        private bool _sunshineCheckStarted;
        private string _sunshineUser = "";
        private string _sunshinePassword = "";
        private string _sunshineAuthHeader = "";
        private Border _sunshineDot;
        private TextBlock _sunshineText;
        private readonly ConsolePage _consolePage;
        private readonly DevicesPage _devicesPage;
        private readonly OverviewPage _overviewPage;
        private bool _engineAutoStartBusy;
        private bool _sunshineStarting;
        private bool _sunshineApplyBusy;
        private bool _notifyInflight;
        private int _notifyBalloonAction;
        private string _lastPendingSig = "";
        private string _pendingPairIp = "";
        private DateTime _pendingPairAt = DateTime.MinValue;
        private DateTime _lastPendingPoll = DateTime.MinValue;
        private int _pendingPollBusy;

        public event Action SunshineChanged;

        public MainWindow(AppConfig config, ConfigService configService, EngineService engine, bool selfTest)
        {
            _config = config;
            _configService = configService;
            _engine = engine;
            _selfTest = selfTest;

            Title = AppInfo.Name;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = false;
            Background = Palette.BgBrush;
            Width = 1180;
            Height = 760;
            MinWidth = 980;
            MinHeight = 640;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.CanResize;
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            FontFamily = Ui.FontFamily;
            FontSize = 12.5;
            Foreground = Palette.TextBrush;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);

            try
            {
                var icon = IconHelper.ExeIcon;
                if (icon == null) icon = IconHelper.AppIcon;
                if (icon != null) Icon = icon;
            }
            catch
            {
            }

            Theme.Register(this);
            ApplyWindowChrome();

            var root = new Grid();
            root.Background = Palette.BgBrush;
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var titleBar = BuildTitleBar();
            root.Children.Add(titleBar);

            var body = new Grid();
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(224) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var sidebar = BuildSidebar();
            body.Children.Add(sidebar);
            _pageHost = new Grid();
            _pageHost.Background = Palette.BgBrush;
            Grid.SetColumn(_pageHost, 1);
            body.Children.Add(_pageHost);
            Grid.SetRow(body, 1);
            root.Children.Add(body);

            _toastDot = new Border();
            _toastDot.Width = 7;
            _toastDot.Height = 7;
            _toastDot.CornerRadius = new CornerRadius(3.5);
            _toastDot.Background = Palette.SuccessBrush;
            _toastDot.VerticalAlignment = VerticalAlignment.Center;
            _toastText = Ui.T("", 11.5, Palette.TextBrush, FontWeights.Normal);
            _toastText.Margin = new Thickness(9, 0, 0, 0);
            var toastContent = new StackPanel();
            toastContent.Orientation = System.Windows.Controls.Orientation.Horizontal;
            toastContent.Children.Add(_toastDot);
            toastContent.Children.Add(_toastText);
            _toast = new Border();
            _toast.CornerRadius = new CornerRadius(10);
            _toast.Background = Palette.MakeBrush(0x18, 0x1E, 0x2B);
            _toast.BorderBrush = Palette.SecondaryBorderBrush;
            _toast.BorderThickness = new Thickness(1);
            _toast.Padding = new Thickness(14, 10, 14, 10);
            _toast.Child = toastContent;
            _toast.HorizontalAlignment = HorizontalAlignment.Center;
            _toast.VerticalAlignment = VerticalAlignment.Bottom;
            _toast.Margin = new Thickness(0, 0, 0, 26);
            _toast.Opacity = 0;
            _toast.Visibility = Visibility.Collapsed;
            _toast.IsHitTestVisible = false;
            _toast.Effect = Ui.Shadow(24, 6, 0.5, Colors.Black);
            Grid.SetRowSpan(_toast, 2);
            root.Children.Add(_toast);
            Content = root;

            _toastTimer = new DispatcherTimer();
            _toastTimer.Interval = TimeSpan.FromMilliseconds(2400);
            _toastTimer.Tick += OnToastTimerTick;

            _statusTimer = new DispatcherTimer();
            _statusTimer.Interval = TimeSpan.FromSeconds(1);
            _statusTimer.Tick += delegate { PollStatus(); };

            _overviewPage = new OverviewPage(this, _config, _configService, _engine);
            _consolePage = new ConsolePage(this);
            _devicesPage = new DevicesPage(this, _config, _configService, _engine);
            _pages = new IAppPage[]
            {
                _overviewPage,
                _consolePage,
                _devicesPage,
                new SettingsPage(this, _config, _configService, _engine),
                new GuidePage(this)
            };
            // 所有页面只构造一次并常驻可视树，用 Visibility 切换：
            // WebView2 是 HwndHost，反复插拔可视树容易出句柄问题。
            for (int i = 0; i < _pages.Length; i++)
            {
                var pageView = _pages[i].View;
                pageView.Visibility = Visibility.Collapsed;
                _pageHost.Children.Add(pageView);
            }

            SourceInitialized += OnSourceInitialized;
            Loaded += OnWindowLoaded;
            Closing += OnWindowClosing;
            Closed += OnWindowClosed;

            Navigate(0, false);
        }

        // ------------------------------ 公共接口 ------------------------------

        public StatusSnapshot CurrentStatus
        {
            get { return _status; }
        }

        public bool SelfTest
        {
            get { return _selfTest; }
        }

        public void ShowToast(string text, bool error)
        {
            try
            {
                if (_toast == null) return;
                _toastText.Text = text == null ? "" : text;
                _toastDot.Background = error ? Palette.DangerBrush : Palette.SuccessBrush;
                _toast.Visibility = Visibility.Visible;
                _toast.BeginAnimation(UIElement.OpacityProperty, null);
                _toast.Opacity = 0;
                var fadeIn = new DoubleAnimation(1, TimeSpan.FromMilliseconds(140));
                _toast.BeginAnimation(UIElement.OpacityProperty, fadeIn);
                _toastTimer.Stop();
                _toastTimer.Start();
                if (!IsVisible && _tray != null && !_selfTest)
                {
                    try
                    {
                        _tray.ShowBalloonTip(2500, AppInfo.Name, text, WinForms.ToolTipIcon.None);
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("显示提示失败", ex);
            }
        }

        public void RunEngineAction(Button button, string actionArgs, string busyText, string successText, Action onDone)
        {
            if (!_engine.IsInstalled)
            {
                ShowToast("引擎未安装，请先完成安装", true);
                if (onDone != null) onDone();
                return;
            }
            try
            {
                Ui.Busy(button, busyText);
                _engine.Run(actionArgs, delegate(EngineResult result)
                {
                    try
                    {
                        Ui.Unbusy(button);
                        if (!result.Started)
                        {
                            ShowToast("无法启动引擎进程：" + (string.IsNullOrEmpty(result.Error) ? "未知错误" : result.Error), true);
                        }
                        else if (result.TimedOut)
                        {
                            ShowToast("操作超时，请检查引擎日志", true);
                        }
                        else if (result.ExitCode == 0)
                        {
                            ShowToast(successText, false);
                        }
                        else if (result.ExitCode == 2)
                        {
                            ShowToast("目标分辨率不可用：需要先在显卡控制面板添加自定义分辨率（退出码 2）", true);
                        }
                        else if (result.ExitCode == 4)
                        {
                            ShowToast("部分还原失败，请检查 engine.log（退出码 4）", true);
                        }
                        else
                        {
                            ShowToast("操作失败（退出码 " + result.ExitCode.ToString(CultureInfo.InvariantCulture) + "）", true);
                        }
                        if (!string.IsNullOrEmpty(result.StdErr)) Log.Warn("引擎 stderr: " + result.StdErr.Trim());
                        PollStatus();
                    }
                    catch (Exception ex)
                    {
                        Log.Error("处理引擎结果失败", ex);
                    }
                    finally
                    {
                        if (onDone != null)
                        {
                            try
                            {
                                onDone();
                            }
                            catch (Exception ex)
                            {
                                Log.Error("引擎动作回调失败", ex);
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Log.Error("执行引擎动作失败：" + actionArgs, ex);
                Ui.Unbusy(button);
                if (onDone != null) onDone();
            }
        }

        public void RefreshStatusNow()
        {
            PollStatus();
        }

        public void AllowSilentClose()
        {
            _allowClose = true;
            try
            {
                if (_statusTimer != null) _statusTimer.Stop();
                if (_toastTimer != null) _toastTimer.Stop();
            }
            catch
            {
            }
        }

        /// <summary>跳到「串流控制台」（使用指南/外部按钮会调用）。</summary>
        public void NavigateToConsole()
        {
            Navigate(1, true);
        }

        /// <summary>跳到「设备」。</summary>
        public void NavigateToDevices()
        {
            Navigate(2, true);
        }

        /// <summary>跳到「使用指南」。</summary>
        public void NavigateToGuide()
        {
            Navigate(4, true);
        }

        /// <summary>跳到「概览」。</summary>
        /// <summary>配对证书修复 / 重启 Sunshine 后刷新一次内置控制台。</summary>
        public void RefreshConsoleIfReady()
        {
            try
            {
                if (_consolePage != null) _consolePage.RefreshFromOutside();
            }
            catch (Exception ex)
            {
                Log.Warn("刷新内置控制台失败：" + ex.Message);
            }
        }

        /// <summary>执行一个返回 JSON 的引擎动作（例如 MonitorInputs），结果通过回调返回。</summary>
        public void RunEngineQuery(string actionArgs, Action<JValue> onResult)
        {
            try
            {
                if (_engine == null || !_engine.IsInstalled)
                {
                    if (onResult != null) onResult(null);
                    return;
                }
                _engine.Run(actionArgs, delegate(EngineResult result)
                {
                    JValue node = null;
                    try
                    {
                        if (result != null && result.Started && !result.TimedOut && !string.IsNullOrEmpty(result.StdOut))
                        {
                            JValue parsed;
                            if (Json.TryParse(result.StdOut.Trim(), out parsed)) node = parsed;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("解析引擎 JSON 输出失败：" + ex.Message);
                    }
                    try
                    {
                        if (onResult != null) onResult(node);
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("处理引擎 JSON 结果失败：" + ex.Message);
                    }
                });
            }
            catch (Exception ex)
            {
                Log.Warn("执行引擎查询失败：" + ex.Message);
                if (onResult != null) onResult(null);
            }
        }

        /// <summary>把「串流时关闭显示器」的开关即时应用到手头正在进行的这次串流。</summary>
        public void SyncMonitorNow()
        {
            try
            {
                if (_selfTest) return;
                if (_engine == null || !_engine.IsInstalled) return;
                StatusSnapshot st = _status;
                if (st == null || !st.IsFresh || !st.Inflight) return;
                _engine.Run("Monitor", delegate(EngineResult result)
                {
                    try
                    {
                        if (result != null && result.ExitCode == 0) Log.Info("串流中已即时应用显示器开关设置");
                        else Log.Warn("串流中应用显示器开关设置失败 exit=" + (result == null ? "null" : result.ExitCode.ToString(CultureInfo.InvariantCulture)));
                    }
                    catch
                    {
                    }
                    PollStatus();
                });
            }
            catch (Exception ex)
            {
                Log.Warn("即时应用显示器开关设置失败：" + ex.Message);
            }
        }

        // ------------------------------ 配对后自动记录设备 IP ------------------------------

        private sealed class PairClientHint
        {
            public string Ip = "";
            public DateTimeOffset At = DateTimeOffset.MinValue;
        }

        /// <summary>读 watcher 在配对/连接时写下的客户端地址。</summary>
        private static PairClientHint ReadPairClientHint()
        {
            try
            {
                if (!File.Exists(Paths.PairClientPath)) return null;
                string text = File.ReadAllText(Paths.PairClientPath, Encoding.UTF8);
                JValue root;
                if (!Json.TryParse(text, out root) || root.Kind != JKind.Object) return null;
                string ip = root.Get("ip").AsString("");
                if (string.IsNullOrEmpty(ip)) return null;
                var hint = new PairClientHint();
                hint.Ip = ip.Trim();
                DateTimeOffset? at = StatusSnapshot.ParseTime(root.Get("at").AsString(""));
                hint.At = at ?? new DateTimeOffset(File.GetLastWriteTime(Paths.PairClientPath));
                return hint;
            }
            catch (Exception ex)
            {
                Log.Warn("读取配对客户端记录失败：" + ex.Message);
                return null;
            }
        }

        private int _pairedClientCount = -1;
        private DateTime _lastClientCountPoll = DateTime.MinValue;
        private bool _pairDialogOpen;
        private int _clientPollBusy;

        /// <summary>
        /// 配对成功后弹窗：把当前手机保存成新设备（填一次参数）或加入已有设备。
        /// 应用内输 PIN 和控制台网页配对都会走到这里。
        /// </summary>
        public void OnPairingSucceeded(string pairName)
        {
            try
            {
                if (_selfTest) return;
                if (_pairDialogOpen) return;
                string ip = "";
                if (!string.IsNullOrEmpty(_pendingPairIp) && (DateTime.Now - _pendingPairAt).TotalMinutes <= 10) ip = _pendingPairIp;
                if (string.IsNullOrEmpty(ip))
                {
                    var hint = ReadPairClientHint();
                    if (hint != null && (DateTimeOffset.Now - hint.At).TotalMinutes <= 10) ip = hint.Ip;
                }
                _pairDialogOpen = true;
                bool saved = false;
                try
                {
                    saved = DeviceAssignDialog.Show(this, _config, _configService, ip, pairName);
                }
                finally
                {
                    _pairDialogOpen = false;
                }
                if (saved)
                {
                    if (_devicesPage != null) _devicesPage.RefreshAfterHostSave();
                    if (_overviewPage != null)
                    {
                        _overviewPage.RefreshConfigDependentUi();
                        _overviewPage.ShowPairStatus("配对成功：设备已保存" + (string.IsNullOrEmpty(ip) ? "" : "（IP " + ip + "）") + "，开始串流时会自动使用这套参数", false);
                    }
                    ShowToast("设备已保存", false);
                    PollStatus();
                }
                else if (_overviewPage != null)
                {
                    _overviewPage.ShowPairStatus("配对成功，但这次没有保存设备：可以到「设备」页添加，或下次配对时再保存。", true);
                }
            }
            catch (Exception ex)
            {
                Log.Error("处理配对成功失败", ex);
                _pairDialogOpen = false;
            }
        }

        private DateTime _lastStreamBindCheck = DateTime.MinValue;

        /// <summary>串流真正连上时，把这次客户端的地址补记进当前设备（IPv4/IPv6 都可能）。</summary>
        private void TryRememberStreamIp(StatusSnapshot status)
        {
            try
            {
                if (status == null || !status.IsFresh || !status.Inflight) return;
                if (string.IsNullOrEmpty(status.DeviceName)) return;
                if ((DateTime.Now - _lastStreamBindCheck).TotalSeconds < 3) return;
                _lastStreamBindCheck = DateTime.Now;
                string ip = ReadStreamClientIp();
                if (string.IsNullOrEmpty(ip)) return;
                DeviceModel device = null;
                if (_config.Devices != null)
                {
                    foreach (var d in _config.Devices)
                    {
                        if (d != null && string.Equals(d.Name, status.DeviceName, StringComparison.Ordinal)) { device = d; break; }
                    }
                }
                if (device == null) return;
                if (device.MatchIps == null) device.MatchIps = new List<string>();
                foreach (var existing in device.MatchIps)
                {
                    if (string.Equals(existing, ip, StringComparison.OrdinalIgnoreCase)) return;
                }
                device.MatchIps.Add(ip);
                if (_configService.SaveImmediately() && _devicesPage != null)
                {
                    _devicesPage.RefreshAfterHostSave();
                }
                Log.Info("补记串流客户端 IP：" + device.Name + " <- " + ip);
            }
            catch (Exception ex)
            {
                Log.Warn("补记串流客户端 IP 失败：" + ex.Message);
            }
        }

        private static string ReadStreamClientIp()
        {
            try
            {
                string path = Path.Combine(Paths.StateDir, "client.json");
                if (!File.Exists(path)) return "";
                string text = File.ReadAllText(path, Encoding.UTF8);
                JValue root;
                if (!Json.TryParse(text, out root) || root.Kind != JKind.Object) return "";
                string ip = root.Get("ip").AsString("");
                return string.IsNullOrEmpty(ip) ? "" : ip.Trim();
            }
            catch
            {
                return "";
            }
        }
        /// <summary>控制台网页里完成配对时也能发现：客户端数量增加就弹保存设备窗口。</summary>
        private void PollPairedClients()
        {
            try
            {
                if (_selfTest) return;
                if (_pairDialogOpen) return;
                if (Interlocked.CompareExchange(ref _clientPollBusy, 1, 0) != 0) return;
                string auth = GetSunshineAuthHeader();
                if (string.IsNullOrEmpty(auth))
                {
                    Interlocked.Exchange(ref _clientPollBusy, 0);
                    return;
                }
                ThreadPool.QueueUserWorkItem(delegate
                {
                    int count = -1;
                    string newestName = "";
                    try
                    {
                        if (SunshineApi.TryGetClientCount(auth, out count) && count > 0)
                        {
                            SunshineApi.TryGetNewestClientName(auth, out newestName);
                        }
                    }
                    catch
                    {
                        count = -1;
                    }
                    Interlocked.Exchange(ref _clientPollBusy, 0);
                    if (count < 0) return;
                    EngineService.Dispatch(delegate
                    {
                        try
                        {
                            if (_pairedClientCount < 0)
                            {
                                _pairedClientCount = count;
                                return;
                            }
                            if (count > _pairedClientCount)
                            {
                                Log.Info("发现新配对的客户端（" + count.ToString(CultureInfo.InvariantCulture) + " 个）");
                                _pairedClientCount = count;
                                _notifyBalloonAction = 0;
                                ShowToast(string.IsNullOrEmpty(newestName) ? "配对成功：手机已加入，正在让你保存设备" : ("配对成功：" + newestName + "，正在让你保存设备"), false);
                                OnPairingSucceeded(newestName);
                            }
                            else if (count < _pairedClientCount)
                            {
                                _pairedClientCount = count;
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("配对轮询回调失败", ex);
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                Interlocked.Exchange(ref _clientPollBusy, 0);
                Log.Warn("配对轮询失败：" + ex.Message);
            }
        }
        // ------------------------------ 应用启动时自动拉起后台 watcher ------------------------------

        private void AutoStartEngineIfNeeded()
        {
            try
            {
                if (_selfTest) return;
                if (_engineAutoStartBusy) return;
                if (!_engine.IsInstalled) return;
                if (!_config.Engine.AutoStart) return;
                if (File.Exists(Paths.PausedPath))
                {
                    Log.Info("后台服务已被暂停，跳过自动启动");
                    return;
                }
                if (_status != null && _status.IsFresh && _status.EngineRunning) return;
                _engineAutoStartBusy = true;
                _engine.Run("StartEngine", delegate(EngineResult result)
                {
                    _engineAutoStartBusy = false;
                    bool ok = result != null && result.Started && !result.TimedOut && result.ExitCode == 0;
                    Log.Info(ok ? "后台 watcher 已自动启动" : "自动启动后台 watcher 失败");
                    PollStatus();
                });
            }
            catch (Exception ex)
            {
                _engineAutoStartBusy = false;
                Log.Warn("自动启动后台 watcher 异常：" + ex.Message);
            }
        }
        public void NavigateToOverview()
        {
            Navigate(0, true);
        }

        /// <summary>跳到「设备」并立即新增一台。</summary>
        public void NavigateToDevicesAndAdd()
        {
            Navigate(2, true);
            if (_devicesPage != null) _devicesPage.AddDeviceFromShortcut();
        }

        /// <summary>跳到「串流控制台」并导航到 /pin。</summary>
        public void NavigateToConsolePin()
        {
            Navigate(1, true);
            if (_consolePage != null) _consolePage.NavigateToPin();
        }

        // ------------------------------ Sunshine 服务 / 凭据 ------------------------------

        public bool SunshineRunning
        {
            get { return _sunshineRunning; }
        }

        public string SunshineUserName
        {
            get { return _sunshineUser; }
        }

        public string SunshinePassword
        {
            get { return _sunshinePassword; }
        }

        public string GetSunshineAuthHeader()
        {
            if (string.IsNullOrEmpty(_sunshineAuthHeader))
            {
                string user;
                string password;
                if (_configService.TryLoadSunshineCredentials(out user, out password))
                {
                    _sunshineUser = user;
                    _sunshinePassword = password;
                    _sunshineAuthHeader = SunshineApi.BuildBasicHeader(user, password);
                }
            }
            return _sunshineAuthHeader;
        }

        public bool GetSunshineCredentials(out string user, out string password)
        {
            if (string.IsNullOrEmpty(_sunshineAuthHeader)) GetSunshineAuthHeader();
            user = _sunshineUser;
            password = _sunshinePassword;
            return !string.IsNullOrEmpty(_sunshineAuthHeader);
        }

        public void SaveSunshineCredentials(string user, string password, bool remember)
        {
            _sunshineUser = user;
            _sunshinePassword = password;
            _sunshineAuthHeader = SunshineApi.BuildBasicHeader(user, password);
            _configService.SaveSunshineCredentials(user, password, remember);
            RaiseSunshineChanged();
            // 登录成功后顺手校正 Sunshine 配置（托盘/语言），这样用户不用再管 Sunshine 自己的图标。
            ApplySunshineSettings(false);
        }

        public void ForgetSunshineSession()
        {
            _sunshineAuthHeader = "";
            _sunshineUser = "";
            _sunshinePassword = "";
            RaiseSunshineChanged();
        }

        public void ClearSunshineCredentials()
        {
            _sunshineAuthHeader = "";
            _sunshineUser = "";
            _sunshinePassword = "";
            try
            {
                _configService.SaveSunshineCredentials("", "", false);
            }
            catch
            {
            }
            RaiseSunshineChanged();
        }

        public void ShowSunshineLogin(Action<bool> onDone)
        {
            try
            {
                var credentials = SunshineLoginDialog.Show(this, SunshineApi.ConsoleUrl);
                if (credentials == null)
                {
                    if (onDone != null) onDone(false);
                    return;
                }
                SaveSunshineCredentials(credentials.UserName, credentials.Password, credentials.Remember);
                if (onDone != null) onDone(true);
            }
            catch (Exception ex)
            {
                Log.Error("显示 Sunshine 登录框失败", ex);
                if (onDone != null) onDone(false);
            }
        }

        public void RaiseSunshineChanged()
        {
            try
            {
                UpdateSunshineSidebar();
                var handler = SunshineChanged;
                if (handler != null) handler();
            }
            catch (Exception ex)
            {
                Log.Error("刷新 Sunshine 状态失败", ex);
            }
        }

        private void UpdateSunshineSidebar()
        {
            try
            {
                if (_sunshineDot == null || _sunshineText == null) return;
                if (_sunshineRunning)
                {
                    _sunshineDot.Background = Palette.SuccessBrush;
                    _sunshineText.Text = "Sunshine 运行中";
                    _sunshineText.Foreground = Palette.SubBrush;
                }
                else
                {
                    _sunshineDot.Background = Palette.WeakBrush;
                    _sunshineText.Text = "Sunshine 已停止";
                    _sunshineText.Foreground = Palette.WeakBrush;
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// 启动时：确保 Sunshine 服务在跑 → 等它的网页接口就绪 → 校正配置
        /// （system_tray=disabled：只保留串流助手一个托盘图标；控制台语言跟随设置）。
        /// </summary>
        public void BeginSunshineStartupCheck()
        {
            if (_sunshineCheckStarted) return;
            _sunshineCheckStarted = true;
            SetSunshineStarting(true);
            ThreadPool.QueueUserWorkItem(delegate
            {
                bool running = QuerySunshineServiceState() == "RUNNING";
                if (!running)
                {
                    RunGwenStartSunshineTask();
                    for (int i = 0; i < 15; i++)
                    {
                        Thread.Sleep(1000);
                        if (QuerySunshineServiceState() == "RUNNING")
                        {
                            running = true;
                            break;
                        }
                    }
                }
                // 服务在跑不等于网页可用：Sunshine 首次启动要初始化显卡/编码器（约 20–30 秒）。
                bool ready = SunshineApi.WaitForReady(running ? 45000 : 12000);
                EngineService.Dispatch(delegate
                {
                    _sunshineRunning = running && ready;
                    SetSunshineStarting(false);
                    RaiseSunshineChanged();
                    if (_sunshineRunning) Log.Info("Sunshine 网页接口已就绪");
                });
                if (running && ready) ApplySunshineSettings(false);
            });
        }

        /// <summary>Sunshine 是否正在启动（用于概览/侧栏显示“启动中”而不是“已停止”）。</summary>
        public bool SunshineStarting
        {
            get { return _sunshineStarting; }
        }

        private void SetSunshineStarting(bool starting)
        {
            _sunshineStarting = starting;
            try
            {
                if (_overviewPage != null) _overviewPage.RefreshSunshineRunningUi();
            }
            catch
            {
            }
        }

        private static bool LocaleEquals(string current, string want)
        {
            string a = SunshineApi.NormalizeLocale(current);
            string b = SunshineApi.NormalizeLocale(want);
            return a == b;
        }

        /// <summary>
        /// 校正 Sunshine 配置：强制 system_tray=disabled（只保留串流助手一个托盘图标，
        /// 同时关掉 Sunshine 自带的英文提醒），并让网页语言跟随设置（默认中文）。
        /// 只有读取到的配置与目标不一致时才写配置并重启 Sunshine。
        /// </summary>
        public void ApplySunshineSettings(bool interactive)
        {
            if (_selfTest) return;
            if (_sunshineApplyBusy)
            {
                if (interactive) ShowToast("正在应用设置，请稍候…", false);
                return;
            }
            _sunshineApplyBusy = true;
            ThreadPool.QueueUserWorkItem(delegate
            {
                string message = "";
                bool changed = false;
                bool ok = false;
                try
                {
                    string auth = GetSunshineAuthHeader();
                    if (string.IsNullOrEmpty(auth))
                    {
                        message = "还没有登录 Sunshine 后台：先登录一次，才能应用语言/托盘设置。";
                    }
                    else
                    {
                        JValue config;
                        int status;
                        if (!SunshineApi.TryGetConfig(auth, out config, out status))
                        {
                            message = status == 401 ? "Sunshine 后台账号或密码已失效，请点「登录 Sunshine 后台」重新登录。" : "读取 Sunshine 设置失败。";
                        }
                        else
                        {
                            string wantLocale = SunshineApi.NormalizeLocale(_config.ConsoleLocale);
                            string currentLocale = config.Get("locale").AsString("");
                            string tray = config.Get("system_tray").AsString("enabled");
                            if (LocaleEquals(currentLocale, wantLocale) && string.Equals(tray, "disabled", StringComparison.OrdinalIgnoreCase))
                            {
                                ok = true;
                            }
                            else if (_status != null && _status.IsFresh && _status.Inflight)
                            {
                                // 正在串流：重启 Sunshine 会打断串流，等下次启动/断开后再校正。
                                message = interactive ? "正在串流中：等你断开串流后再切换语言。" : "";
                            }
                            else
                            {
                                changed = true;
                                string body = SunshineApi.BuildConfigBody(config, wantLocale, true);
                                int postStatus;
                                string postError;
                                if (!SunshineApi.PostConfig(auth, body, out postStatus, out postError))
                                {
                                    message = "写入 Sunshine 设置失败（HTTP " + postStatus.ToString(CultureInfo.InvariantCulture) + "）。";
                                }
                                else
                                {
                                    Log.Info("Sunshine 设置已更新（locale=" + wantLocale + " system_tray=disabled），正在重启");
                                    if (_consolePage != null) _consolePage.NotifySunshineRestarting();
                                    int restartStatus;
                                    string restartError;
                                    SunshineApi.RestartSunshine(auth, out restartStatus, out restartError);
                                    ok = SunshineApi.WaitForReady(80000);
                                    if (!ok) message = "Sunshine 重启后还没就绪，稍后再试一次。";
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Warn("应用 Sunshine 设置失败：" + ex.Message);
                    message = "应用 Sunshine 设置失败：" + ex.Message;
                }
                finally
                {
                    _sunshineApplyBusy = false;
                }
                EngineService.Dispatch(delegate
                {
                    if (changed && ok)
                    {
                        ShowToast("Sunshine 设置已更新：只剩串流助手一个托盘图标", false);
                        RefreshConsoleIfReady();
                        RaiseSunshineChanged();
                    }
                    else if (!string.IsNullOrEmpty(message))
                    {
                        ShowToast(message, true);
                    }
                    else if (interactive)
                    {
                        ShowToast(changed ? "设置已应用" : "Sunshine 设置已是最新", false);
                    }
                });
            });
        }

        /// <summary>当前控制台界面语言（zh / en）。</summary>
        public string ConsoleLanguage
        {
            get { return SunshineApi.NormalizeLocale(_config.ConsoleLocale); }
        }

        /// <summary>设置里的「控制台语言」：保存到本软件配置，再让 Sunshine 应用并重启一次。</summary>
        public void SetConsoleLanguage(string locale)
        {
            string normalized = SunshineApi.NormalizeLocale(locale);
            if (normalized == SunshineApi.NormalizeLocale(_config.ConsoleLocale))
            {
                ApplySunshineSettings(true);
                return;
            }
            _config.ConsoleLocale = normalized;
            _configService.SaveImmediately();
            ShowToast(normalized == "zh" ? "正在切换到中文控制台，Sunshine 会重启一次（约 30 秒）…" : "Switching console to English, Sunshine will restart (~30s)…", false);
            ApplySunshineSettings(true);
        }

        public void RetrySunshine(Action<bool> onDone)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                bool running = QuerySunshineServiceState() == "RUNNING";
                if (!running)
                {
                    RunGwenStartSunshineTask();
                    for (int i = 0; i < 15; i++)
                    {
                        Thread.Sleep(1000);
                        if (QuerySunshineServiceState() == "RUNNING")
                        {
                            running = true;
                            break;
                        }
                    }
                }
                EngineService.Dispatch(delegate
                {
                    _sunshineRunning = running;
                    RaiseSunshineChanged();
                    if (onDone != null) onDone(running);
                });
            });
        }

        public void StartSunshineElevated()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-NoProfile -ExecutionPolicy Bypass -Command \"Start-Service sunshineservice\"",
                    UseShellExecute = true,
                    Verb = "runas"
                });
            }
            catch (Exception ex)
            {
                Log.Error("以管理员身份启动 Sunshine 失败", ex);
                ShowToast("提权启动失败或已被取消", true);
            }
        }

        private static string QuerySunshineServiceState()
        {
            try
            {
                var info = new ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = "query sunshineservice",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                using (var process = Process.Start(info))
                {
                    if (process == null) return "UNKNOWN";
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit(4000);
                    if (process.HasExited && process.ExitCode != 0)
                    {
                        if ((output + error).IndexOf("1060", StringComparison.Ordinal) >= 0) return "MISSING";
                        return "UNKNOWN";
                    }
                    if (output.IndexOf("RUNNING", StringComparison.OrdinalIgnoreCase) >= 0) return "RUNNING";
                    if (output.IndexOf("STOPPED", StringComparison.OrdinalIgnoreCase) >= 0) return "STOPPED";
                    if (output.IndexOf("_PENDING", StringComparison.OrdinalIgnoreCase) >= 0) return "STARTING";
                    return "UNKNOWN";
                }
            }
            catch (Exception ex)
            {
                Log.Warn("查询 Sunshine 服务状态失败：" + ex.Message);
                return "UNKNOWN";
            }
        }

        private static void RunGwenStartSunshineTask()
        {
            try
            {
                var info = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = "/Run /TN GwenStartSunshine",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                using (var process = Process.Start(info))
                {
                    if (process != null)
                    {
                        process.StandardOutput.ReadToEnd();
                        process.StandardError.ReadToEnd();
                        process.WaitForExit(4000);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn("启动 GwenStartSunshine 计划任务失败：" + ex.Message);
            }
        }

        // ------------------------------ 窗口构建 ------------------------------

        private void ApplyWindowChrome()
        {
            try
            {
                var chrome = new WindowChrome();
                chrome.GlassFrameThickness = new Thickness(0);
                chrome.CaptionHeight = 0;
                chrome.ResizeBorderThickness = new Thickness(6);
                chrome.UseAeroCaptionButtons = false;
                chrome.CornerRadius = new CornerRadius(12);
                WindowChrome.SetWindowChrome(this, chrome);
            }
            catch (Exception ex)
            {
                Log.Error("设置 WindowChrome 失败", ex);
            }
        }

        private Grid BuildTitleBar()
        {
            var bar = new Grid();
            bar.Height = 40;
            bar.Background = Palette.SidebarBgBrush;
            bar.MouseLeftButtonDown += delegate(object sender, MouseButtonEventArgs e)
            {
                if (e.ClickCount == 2) return;
                if (e.ButtonState != MouseButtonState.Pressed) return;
                try
                {
                    DragMove();
                }
                catch
                {
                }
            };

            var left = new StackPanel();
            left.Orientation = System.Windows.Controls.Orientation.Horizontal;
            left.Margin = new Thickness(14, 0, 0, 0);
            left.VerticalAlignment = VerticalAlignment.Center;
            var icon = IconHelper.ExeIcon;
            if (icon == null) icon = IconHelper.AppIcon;
            if (icon != null)
            {
                var iconBorder = new Border();
                iconBorder.Width = 18;
                iconBorder.Height = 18;
                iconBorder.CornerRadius = new CornerRadius(5);
                iconBorder.Clip = new RectangleGeometry(new Rect(0, 0, 18, 18), 5, 5);
                var image = new Image();
                image.Source = icon;
                image.Stretch = Stretch.UniformToFill;
                iconBorder.Child = image;
                left.Children.Add(iconBorder);
            }
            var title = Ui.T(AppInfo.Name, 12, Palette.SubBrush, FontWeights.Medium);
            title.Margin = new Thickness(9, 0, 0, 0);
            left.Children.Add(title);
            bar.Children.Add(left);

            var right = new StackPanel();
            right.Orientation = System.Windows.Controls.Orientation.Horizontal;
            right.HorizontalAlignment = HorizontalAlignment.Right;
            right.VerticalAlignment = VerticalAlignment.Top;
            right.Margin = new Thickness(0, 4, 4, 0);

            var minimize = Theme.MakeButton("", Theme.IconButtonStyle);
            minimize.Content = Ui.Glyph(Glyph.Minimize, 10, Palette.SubBrush);
            minimize.Width = 38;
            minimize.Height = 32;
            minimize.ToolTip = "最小化";
            minimize.Click += delegate
            {
                try
                {
                    WindowState = WindowState.Minimized;
                }
                catch
                {
                }
            };
            right.Children.Add(minimize);

            var close = Theme.MakeButton("", Theme.CloseButtonStyle);
            close.Content = Ui.Glyph(Glyph.Close, 10, Palette.SubBrush);
            close.Width = 44;
            close.Height = 32;
            close.ToolTip = "关闭到托盘";
            close.Click += delegate { Close(); };
            right.Children.Add(close);
            bar.Children.Add(right);
            return bar;
        }

        private Border BuildSidebar()
        {
            var sidebar = new Border();
            sidebar.Background = Palette.SidebarBgBrush;
            sidebar.BorderBrush = Palette.DividerBrush;
            sidebar.BorderThickness = new Thickness(0, 0, 1, 0);

            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // 品牌区
            var header = new Grid();
            header.Margin = new Thickness(18, 20, 18, 6);
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var iconBorder = new Border();
            iconBorder.Width = 48;
            iconBorder.Height = 48;
            iconBorder.CornerRadius = new CornerRadius(14);
            iconBorder.Background = Palette.CardBrush;
            iconBorder.BorderBrush = Palette.CardBorderBrush;
            iconBorder.BorderThickness = new Thickness(1);
            iconBorder.Clip = new RectangleGeometry(new Rect(0, 0, 48, 48), 14, 14);
            var appIcon = IconHelper.AppIcon;
            if (appIcon != null)
            {
                var image = new Image();
                image.Source = appIcon;
                image.Stretch = Stretch.UniformToFill;
                iconBorder.Child = image;
            }
            else
            {
                var letter = Ui.T("G", 20, Palette.WhiteBrush, FontWeights.SemiBold);
                letter.HorizontalAlignment = HorizontalAlignment.Center;
                letter.VerticalAlignment = VerticalAlignment.Center;
                iconBorder.Background = Palette.AccentGradient;
                iconBorder.Child = letter;
            }
            header.Children.Add(iconBorder);

            var brand = new StackPanel();
            brand.VerticalAlignment = VerticalAlignment.Center;
            brand.Margin = new Thickness(12, 0, 0, 0);
            var brandName = Ui.T(AppInfo.Name, 13, Palette.TextBrush, FontWeights.SemiBold);
            brand.Children.Add(brandName);
            var brandVersion = Ui.T("v" + AppInfo.Version, 10.5, Palette.WeakBrush, FontWeights.Normal);
            brandVersion.Margin = new Thickness(0, 3, 0, 0);
            brand.Children.Add(brandVersion);
            Grid.SetColumn(brand, 1);
            header.Children.Add(brand);
            Grid.SetRow(header, 0);
            grid.Children.Add(header);

            // 导航
            var nav = new StackPanel();
            nav.Margin = new Thickness(0, 12, 0, 0);
            _navItems.Add(new NavItem(Glyph.Home, "概览"));
            _navItems.Add(new NavItem(Glyph.Globe, "串流控制台"));
            _navItems.Add(new NavItem(Glyph.Display, "设备"));
            _navItems.Add(new NavItem(Glyph.Settings, "设置"));
            _navItems.Add(new NavItem(Glyph.Help, "使用指南"));
            for (int i = 0; i < _navItems.Count; i++)
            {
                int index = i;
                _navItems[i].Clicked += delegate { Navigate(index, true); };
                nav.Children.Add(_navItems[i]);
            }
            Grid.SetRow(nav, 1);
            grid.Children.Add(nav);

            // 底部引擎状态
            var bottom = new StackPanel();
            bottom.Margin = new Thickness(20, 0, 20, 18);
            bottom.VerticalAlignment = VerticalAlignment.Bottom;
            var divider = Ui.Divider();
            divider.Margin = new Thickness(0, 0, 0, 14);
            bottom.Children.Add(divider);
            var statusRow = new StackPanel();
            statusRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            _statusDot = new Border();
            _statusDot.Width = 7;
            _statusDot.Height = 7;
            _statusDot.CornerRadius = new CornerRadius(3.5);
            _statusDot.Background = Palette.DangerBrush;
            _statusDot.VerticalAlignment = VerticalAlignment.Center;
            statusRow.Children.Add(_statusDot);
            _statusText = Ui.T("引擎未安装", 11, Palette.WeakBrush, FontWeights.Normal);
            _statusText.Margin = new Thickness(8, 0, 0, 0);
            statusRow.Children.Add(_statusText);
            bottom.Children.Add(statusRow);

            var sunshineRow = new StackPanel();
            sunshineRow.Orientation = System.Windows.Controls.Orientation.Horizontal;
            sunshineRow.Margin = new Thickness(0, 8, 0, 0);
            _sunshineDot = new Border();
            _sunshineDot.Width = 7;
            _sunshineDot.Height = 7;
            _sunshineDot.CornerRadius = new CornerRadius(3.5);
            _sunshineDot.Background = Palette.WeakBrush;
            _sunshineDot.VerticalAlignment = VerticalAlignment.Center;
            sunshineRow.Children.Add(_sunshineDot);
            _sunshineText = Ui.T("Sunshine 检测中…", 11, Palette.WeakBrush, FontWeights.Normal);
            _sunshineText.Margin = new Thickness(8, 0, 0, 0);
            sunshineRow.Children.Add(_sunshineText);
            bottom.Children.Add(sunshineRow);
            Grid.SetRow(bottom, 3);
            grid.Children.Add(bottom);

            sidebar.Child = grid;
            return sidebar;
        }

        // ------------------------------ 导航 ------------------------------

        private void Navigate(int index, bool animate)
        {
            try
            {
                if (index < 0 || index >= _pages.Length) return;
                if (_selectedPage == index) return;
                if (_selectedPage >= 0 && !_pages[_selectedPage].OnLeaving()) return;
                _selectedPage = index;
                for (int i = 0; i < _navItems.Count; i++) _navItems[i].SetSelected(i == index);
                for (int i = 0; i < _pages.Length; i++)
                {
                    _pages[i].View.Visibility = i == index ? Visibility.Visible : Visibility.Collapsed;
                }
                _pages[index].OnActivated();
                if (_status != null) _pages[index].OnStatus(_status);
            }
            catch (Exception ex)
            {
                Log.Error("切换页面失败", ex);
            }
        }

        // ------------------------------ 生命周期 / 状态 ------------------------------

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            try
            {
                var handle = new WindowInteropHelper(this).Handle;
                Native.RoundWindowCorners(handle);
                _activateMessage = Native.RegisterWindowMessage(AppInfo.ActivateMessageName);
                _source = HwndSource.FromHwnd(handle);
                if (_source != null) _source.AddHook(WndProc);
            }
            catch (Exception ex)
            {
                Log.Error("窗口初始化失败", ex);
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            try
            {
                if (_activateMessage != 0 && msg == _activateMessage)
                {
                    ShowFromTray();
                    ConsumePendingGoto();
                    handled = true;
                }
            }
            catch (Exception ex)
            {
                Log.Error("窗口消息处理失败", ex);
            }
            return IntPtr.Zero;
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_selfTest) CreateTray();
                PollStatus();
                _statusTimer.Start();
                GetSunshineAuthHeader();
                ThreadPool.QueueUserWorkItem(delegate
                {
                    EnsureToastShortcut();
                    EnsureToastProtocol();
                });
                var startGotoDelay = new DispatcherTimer();
                startGotoDelay.Interval = TimeSpan.FromMilliseconds(1400);
                startGotoDelay.Tick += delegate
                {
                    startGotoDelay.Stop();
                    string startupPage = Program.StartupPage;
                    if (!string.IsNullOrEmpty(startupPage))
                    {
                        Program.StartupPage = "";
                        switch (startupPage)
                        {
                            case "console-pin": NavigateToConsolePin(); break;
                            case "console": NavigateToConsole(); break;
                            case "devices": NavigateToDevices(); break;
                            case "settings": Navigate(3, true); break;
                            default: NavigateToOverview(); break;
                        }
                        try
                        {
                            if (File.Exists(Paths.LastToastPath)) File.Delete(Paths.LastToastPath);
                        }
                        catch
                        {
                        }
                    }
                    else
                    {
                        ConsumeStartupToastPage();
                    }
                    ConsumePendingGoto();
                };
                startGotoDelay.Start();
                var sunshineDelay = new DispatcherTimer();
                sunshineDelay.Interval = TimeSpan.FromMilliseconds(1500);
                sunshineDelay.Tick += delegate
                {
                    sunshineDelay.Stop();
                    BeginSunshineStartupCheck();
                };
                sunshineDelay.Start();
                var engineDelay = new DispatcherTimer();
                engineDelay.Interval = TimeSpan.FromMilliseconds(2600);
                engineDelay.Tick += delegate
                {
                    engineDelay.Stop();
                    AutoStartEngineIfNeeded();
                };
                engineDelay.Start();
                // dev/test hook: a state\test-dialog file opens the "save device" dialog with a fake IP
                if (File.Exists(Path.Combine(Paths.StateDir, "test-dialog")) && !_selfTest)
                {
                    var dialogDelay = new DispatcherTimer();
                    dialogDelay.Interval = TimeSpan.FromMilliseconds(1400);
                    dialogDelay.Tick += delegate
                    {
                        dialogDelay.Stop();
                        OnPairingSucceeded("iPhone 15");
                    };
                    dialogDelay.Start();
                }
                Activate();
            }
            catch (Exception ex)
            {
                Log.Error("窗口加载失败", ex);
            }
        }

        private void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                _configService.SaveNow();
                if (_allowClose || _selfTest)
                {
                    DisposeTray();
                    return;
                }
                e.Cancel = true;
                Hide();
                if (!_trayHintShown && _tray != null)
                {
                    _trayHintShown = true;
                    try
                    {
                        _tray.ShowBalloonTip(3000, AppInfo.Name, "窗口已隐藏到托盘。双击托盘图标可以重新打开，右键菜单可立即应用或还原。", WinForms.ToolTipIcon.None);
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("关闭窗口失败", ex);
            }
        }

        private void OnWindowClosed(object sender, EventArgs e)
        {
            try
            {
                if (_statusTimer != null) _statusTimer.Stop();
                if (_toastTimer != null) _toastTimer.Stop();
                if (_source != null)
                {
                    _source.RemoveHook(WndProc);
                    _source = null;
                }
                DisposeTray();
            }
            catch
            {
            }
        }

        private void PollStatus()
        {
            if (Interlocked.CompareExchange(ref _polling, 1, 0) != 0) return;
            try
            {
                _engine.ReadStatus(delegate(StatusSnapshot snapshot)
                {
                    Interlocked.Exchange(ref _polling, 0);
                    _status = snapshot;
                    UpdateStatusUi();
                    for (int i = 0; i < _pages.Length; i++)
                    {
                        try
                        {
                            _pages[i].OnStatus(snapshot);
                        }
                        catch (Exception ex)
                        {
                            Log.Error("页面状态刷新失败", ex);
                        }
                    }
                    // 控制台网页里配对成功时，客户端数量会增加 → 弹「保存设备」窗口
                    try
                    {
                        if ((DateTime.Now - _lastClientCountPoll).TotalSeconds >= 4)
                        {
                            _lastClientCountPoll = DateTime.Now;
                            PollPairedClients();
                        }
                        if ((DateTime.Now - _lastPendingPoll).TotalSeconds >= 2)
                        {
                            _lastPendingPoll = DateTime.Now;
                            PollPendingPairings();
                        }
                        TryRememberStreamIp(snapshot);
                        UpdateNotifications(snapshot);
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("配对轮询检查失败：" + ex.Message);
                    }
                });
            }
            catch (Exception ex)
            {
                Interlocked.Exchange(ref _polling, 0);
                Log.Error("轮询状态失败", ex);
            }
        }

        private void UpdateStatusUi()
        {
            try
            {
                if (_statusDot == null || _statusText == null) return;
                bool installed = _engine.IsInstalled;
                if (!installed)
                {
                    _statusDot.Background = Palette.DangerBrush;
                    _statusText.Text = "引擎未安装";
                    _statusText.Foreground = Palette.WeakBrush;
                    _statusText.ToolTip = "未找到 Gwen.Engine.ps1";
                    return;
                }
                bool running = _status != null && _status.IsFresh && _status.EngineRunning;
                if (running)
                {
                    _statusDot.Background = Palette.SuccessBrush;
                    _statusText.Text = "引擎运行中";
                    _statusText.Foreground = Palette.SubBrush;
                }
                else
                {
                    _statusDot.Background = Palette.WeakBrush;
                    _statusText.Text = "引擎已停止";
                    _statusText.Foreground = Palette.WeakBrush;
                }
                _statusText.ToolTip = _engine.ScriptPath;
            }
            catch (Exception ex)
            {
                Log.Error("更新状态栏失败", ex);
            }
        }

        private void OnToastTimerTick(object sender, EventArgs e)
        {
            try
            {
                _toastTimer.Stop();
                var fadeOut = new DoubleAnimation(0, TimeSpan.FromMilliseconds(220));
                fadeOut.Completed += delegate
                {
                    try
                    {
                        _toast.Visibility = Visibility.Collapsed;
                    }
                    catch
                    {
                    }
                };
                _toast.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            }
            catch
            {
            }
        }

        // ------------------------------ Windows 通知（Action Center 气泡） ------------------------------

        private const string ToastAumid = "Gwen.StreamAssistant";

        /// <summary>确认开始菜单快捷方式带上 AUMID：Windows 只给注册过 AUMID 的桌面应用弹通知。</summary>
        private static void EnsureToastShortcut()
        {
            try
            {
                string script = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "engine"), "Fix-ToastShortcut.ps1");
                if (!File.Exists(script)) return;
                var info = new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + script + "\" -ExePath \"" + Paths.ExePath + "\"");
                info.UseShellExecute = false;
                info.CreateNoWindow = true;
                info.WindowStyle = ProcessWindowStyle.Hidden;
                using (var process = Process.Start(info))
                {
                    if (process != null) process.WaitForExit(12000);
                }
            }
            catch (Exception ex)
            {
                Log.Warn("注册通知快捷方式失败：" + ex.Message);
            }
        }

        private static bool SendWindowsToast(string title, string body, string page)
        {
            try
            {
                string script = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "engine"), "Notify-Toast.ps1");
                if (!File.Exists(script)) return false;
                var args = new StringBuilder();
                args.Append("-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"").Append(script).Append("\"");
                args.Append(" -Aumid \"").Append(ToastAumid).Append("\"");
                args.Append(" -Title \"").Append(SafeArg(title)).Append("\"");
                if (!string.IsNullOrEmpty(body)) args.Append(" -Body \"").Append(SafeArg(body)).Append("\"");
                if (!string.IsNullOrEmpty(page)) args.Append(" -Launch \"").Append(SafeArg(page)).Append("\"");
                var info = new ProcessStartInfo("powershell.exe", args.ToString());
                info.UseShellExecute = false;
                info.CreateNoWindow = true;
                info.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(info);
                return true;
            }
            catch (Exception ex)
            {
                Log.Warn("发送 Windows 通知失败：" + ex.Message);
                return false;
            }
        }

        /// <summary>注册 gwen-stream:// 协议（兼容旧通知）并把 AUMID 的点击激活登记到本软件。</summary>
        private static void EnsureToastProtocol()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Classes\gwen-stream"))
                {
                    if (key != null)
                    {
                        key.SetValue("", "URL:Gwen Stream Assistant", Microsoft.Win32.RegistryValueKind.String);
                        key.SetValue("URL Protocol", "", Microsoft.Win32.RegistryValueKind.String);
                        using (var command = key.CreateSubKey(@"shell\open\command"))
                        {
                            if (command != null) command.SetValue("", "\"" + Paths.ExePath + "\" \"%1\"", Microsoft.Win32.RegistryValueKind.String);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn("注册通知点击协议失败：" + ex.Message);
            }
            ToastActivation.Register();
        }

        private static string SafeArg(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Replace("\"", "'").Replace("\r", " ").Replace("\n", " ");
        }

        /// <summary>
        /// 事件提醒：先写 last-toast（点通知回来后决定跳哪一页），再发 Windows 通知；
        /// 窗口开着时同时显示应用内提示，通知发不出去就退回托盘气泡。
        /// </summary>
        private void NotifyEvent(string title, string body, string page)
        {
            try
            {
                Directory.CreateDirectory(Paths.StateDir);
                string json = "{\"page\":\"" + SafeArg(page == null ? "" : page) + "\",\"at\":\"" + DateTime.Now.ToString("o", CultureInfo.InvariantCulture) + "\"}";
                File.WriteAllText(Paths.LastToastPath, json, Encoding.UTF8);
            }
            catch
            {
            }
            bool sent = SendWindowsToast(title, body, page);
            if (IsVisible || !sent)
            {
                ShowToast(string.IsNullOrEmpty(body) ? title : (title + "：" + body), false);
            }
        }

        /// <summary>点 Windows 通知回来时跳转到对应页面（第二个实例会写 goto-page.txt）。</summary>
        public void ConsumePendingGoto()
        {
            try
            {
                string file = Paths.GotoPagePath;
                if (!File.Exists(file)) return;
                string page = File.ReadAllText(file, Encoding.UTF8).Trim();
                try { File.Delete(file); }
                catch { }
                if (string.IsNullOrEmpty(page)) return;
                ShowFromTray();
                switch (page)
                {
                    case "console-pin":
                        Log.Info("通知点击：打开配对页");
                        NavigateToConsolePin();
                        break;
                    case "console":
                        NavigateToConsole();
                        break;
                    case "devices":
                        NavigateToDevices();
                        break;
                    case "settings":
                        Navigate(3, true);
                        break;
                    default:
                        NavigateToOverview();
                        break;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("处理通知跳转失败：" + ex.Message);
            }
        }

        /// <summary>冷启动（应用没在运行）时点了通知：打开后直接跳到对应页面。</summary>
        private void ConsumeStartupToastPage()
        {
            try
            {
                if (!File.Exists(Paths.LastToastPath)) return;
                string text = File.ReadAllText(Paths.LastToastPath, Encoding.UTF8);
                try { File.Delete(Paths.LastToastPath); }
                catch { }
                int pageIndex = text.IndexOf("\"page\"", StringComparison.Ordinal);
                if (pageIndex < 0) return;
                int colon = text.IndexOf(':', pageIndex);
                int q1 = colon >= 0 ? text.IndexOf('"', colon + 1) : -1;
                int q2 = q1 >= 0 ? text.IndexOf('"', q1 + 1) : -1;
                if (q1 < 0 || q2 <= q1) return;
                string page = text.Substring(q1 + 1, q2 - q1 - 1);
                int atIndex = text.IndexOf("\"at\"", StringComparison.Ordinal);
                if (atIndex >= 0)
                {
                    int c2 = text.IndexOf(':', atIndex);
                    int a1 = c2 >= 0 ? text.IndexOf('"', c2 + 1) : -1;
                    int a2 = a1 >= 0 ? text.IndexOf('"', a1 + 1) : -1;
                    if (a1 > 0 && a2 > a1)
                    {
                        DateTimeOffset at;
                        if (DateTimeOffset.TryParse(text.Substring(a1 + 1, a2 - a1 - 1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out at))
                        {
                            if ((DateTimeOffset.Now - at).TotalMinutes > 5) return;
                        }
                    }
                }
                if (string.IsNullOrEmpty(page)) return;
                switch (page)
                {
                    case "console-pin": NavigateToConsolePin(); break;
                    case "console": NavigateToConsole(); break;
                    case "devices": NavigateToDevices(); break;
                    default: NavigateToOverview(); break;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("启动时处理通知跳转失败：" + ex.Message);
            }
        }

        /// <summary>概览的「注册账号」按钮：注册成功就记住账号并应用设置。</summary>
        public void ShowSunshineRegister()
        {
            try
            {
                var credentials = SunshineRegisterDialog.Show(this);
                if (credentials == null) return;
                SaveSunshineCredentials(credentials.UserName, credentials.Password, credentials.Remember);
                ShowToast("Sunshine 后台账号已创建，配对和设置可以用了", false);
                if (_overviewPage != null) _overviewPage.RefreshSunshineRunningUi();
                RefreshConsoleIfReady();
            }
            catch (Exception ex)
            {
                Log.Error("注册 Sunshine 后台账号失败", ex);
                ShowToast("注册失败：" + ex.Message, true);
            }
        }

        // ------------------------------ 通知（由串流助手统一发，替代 Sunshine 自带英文提醒） ------------------------------

        /// <summary>串流开始/结束 + 配对请求提醒：全部由本软件用中文发，图标也是串流助手自己的。</summary>
        private void UpdateNotifications(StatusSnapshot snapshot)
        {
            try
            {
                if (_selfTest || snapshot == null) return;
                bool inflight = snapshot.IsFresh && snapshot.Inflight;
                string device = snapshot.DeviceName == null ? "" : snapshot.DeviceName.Trim();
                if (inflight && !_notifyInflight)
                {
                    NotifyEvent("开始串流", string.IsNullOrEmpty(device) ? "手机已连接，正在自动调整电脑画面" : ("「" + device + "」已连接，正在自动调整电脑画面"), "overview");
                }
                else if (!inflight && _notifyInflight)
                {
                    NotifyEvent("串流结束", "已还原电脑原来的显示设置与桌面图标", "overview");
                }
                _notifyInflight = inflight;
            }
            catch (Exception ex)
            {
                Log.Warn("更新通知失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 通过 Sunshine 的 /api/pin 发现“手机正在请求配对”（比从 TCP 连接猜准确），
        /// 并立刻把请求里的手机名/IP 记下来，配对成功后保存设备时直接带出来。
        /// </summary>
        private void PollPendingPairings()
        {
            try
            {
                if (_selfTest || _pairDialogOpen) return;
                if (_status != null && _status.IsFresh && _status.Inflight) return;
                string auth = GetSunshineAuthHeader();
                if (string.IsNullOrEmpty(auth)) return;
                if (Interlocked.CompareExchange(ref _pendingPollBusy, 1, 0) != 0) return;
                ThreadPool.QueueUserWorkItem(delegate
                {
                    List<SunshineApi.PendingPairing> list = null;
                    bool ok = false;
                    try
                    {
                        ok = SunshineApi.TryGetPendingPairings(auth, out list);
                    }
                    catch
                    {
                        ok = false;
                    }
                    Interlocked.Exchange(ref _pendingPollBusy, 0);
                    if (!ok || list == null) return;
                    EngineService.Dispatch(delegate
                    {
                        try
                        {
                            OnPendingPairings(list);
                        }
                        catch (Exception ex)
                        {
                            Log.Warn("处理配对请求提醒失败：" + ex.Message);
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                Interlocked.Exchange(ref _pendingPollBusy, 0);
                Log.Warn("轮询配对请求失败：" + ex.Message);
            }
        }

        private void OnPendingPairings(List<SunshineApi.PendingPairing> list)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < list.Count; i++) sb.Append(list[i].Id).Append('|');
            string signature = sb.ToString();
            if (list.Count > 0)
            {
                var first = list[0];
                if (!string.IsNullOrEmpty(first.Address))
                {
                    _pendingPairIp = first.Address.Trim();
                    _pendingPairAt = DateTime.Now;
                }
            }
            if (signature == _lastPendingSig) return;
            _lastPendingSig = signature;
            if (list.Count == 0) return;
            var item = list[0];
            string who;
            if (!string.IsNullOrEmpty(item.Name))
            {
                who = item.Name;
                if (!string.IsNullOrEmpty(item.Address)) who += "（" + item.Address + "）";
            }
            else
            {
                who = string.IsNullOrEmpty(item.Address) ? "有手机" : item.Address;
            }
            _notifyBalloonAction = 1;
            NotifyEvent("有设备请求配对", who + "：打开「配对页」输入手机上的 4 位 PIN", "console-pin");
        }

        // ------------------------------ 托盘 ------------------------------

        private void CreateTray()
        {
            try
            {
                _trayIcon = IconHelper.TrayIcon();
                _tray = new WinForms.NotifyIcon();
                if (_trayIcon != null) _tray.Icon = _trayIcon;
                _tray.Text = AppInfo.Name;
                _tray.Visible = true;

                var menu = new WinForms.ContextMenuStrip();
                menu.BackColor = Drawing.Color.FromArgb(0x17, 0x1C, 0x26);
                menu.ForeColor = Drawing.Color.FromArgb(0xE9, 0xED, 0xF5);
                menu.ShowImageMargin = false;
                menu.Renderer = new WinForms.ToolStripProfessionalRenderer(new DarkColorTable());
                try
                {
                    menu.Font = new Drawing.Font("Microsoft YaHei UI", 9F);
                }
                catch
                {
                }

                var open = new WinForms.ToolStripMenuItem("打开 " + AppInfo.Name);
                open.Click += delegate { ShowFromTray(); };
                var pin = new WinForms.ToolStripMenuItem("打开配对页");
                pin.Click += delegate
                {
                    ShowFromTray();
                    NavigateToConsolePin();
                };
                var apply = new WinForms.ToolStripMenuItem("立即应用");
                apply.Click += delegate { TrayAction("Begin", "已进入串流布局"); };
                var restore = new WinForms.ToolStripMenuItem("立即还原");
                restore.Click += delegate { TrayAction("End", "已还原桌面布局"); };
                var exit = new WinForms.ToolStripMenuItem("退出");
                exit.Click += delegate { ExitApplication(); };

                menu.Items.Add(open);
                menu.Items.Add(pin);
                menu.Items.Add(new WinForms.ToolStripSeparator());
                menu.Items.Add(apply);
                menu.Items.Add(restore);
                menu.Items.Add(new WinForms.ToolStripSeparator());
                menu.Items.Add(exit);

                _tray.ContextMenuStrip = menu;
                _tray.MouseClick += delegate(object sender, WinForms.MouseEventArgs e)
                {
                    if (e.Button == WinForms.MouseButtons.Left) ShowFromTray();
                };
                // 点气泡通知：配对请求直接带到配对页，其它通知把主界面叫出来。
                _tray.BalloonTipClicked += delegate
                {
                    try
                    {
                        ShowFromTray();
                        if (_notifyBalloonAction == 1)
                        {
                            _notifyBalloonAction = 0;
                            NavigateToConsolePin();
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("处理气泡通知点击失败：" + ex.Message);
                    }
                };
            }
            catch (Exception ex)
            {
                Log.Error("创建托盘图标失败", ex);
            }
        }

        private void TrayAction(string action, string success)
        {
            try
            {
                if (!_engine.IsInstalled)
                {
                    ShowToast("引擎未安装，请先完成安装", true);
                    return;
                }
                ShowToast("已发送命令，正在处理…", false);
                _engine.Run(action, delegate(EngineResult result)
                {
                    if (result.Started && result.ExitCode == 0) ShowToast(success, false);
                    else ShowToast("操作失败，请打开日志查看详情", true);
                    PollStatus();
                });
            }
            catch (Exception ex)
            {
                Log.Error("托盘命令失败", ex);
            }
        }

        private void ShowFromTray()
        {
            try
            {
                Show();
                if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
                Activate();
                var handle = new WindowInteropHelper(this).Handle;
                Native.SetForegroundWindow(handle);
            }
            catch (Exception ex)
            {
                Log.Error("从托盘恢复窗口失败", ex);
            }
        }

        private void ExitApplication()
        {
            try
            {
                _allowClose = true;
                _configService.SaveNow();
                DisposeTray();
                Application.Current.Shutdown(0);
            }
            catch (Exception ex)
            {
                Log.Error("退出应用失败", ex);
            }
        }

        private void DisposeTray()
        {
            try
            {
                if (_tray != null)
                {
                    _tray.Visible = false;
                    _tray.Dispose();
                    _tray = null;
                }
                if (_trayIcon != null)
                {
                    _trayIcon.Dispose();
                    _trayIcon = null;
                }
            }
            catch
            {
            }
        }
    }

    // ------------------------------------------------------------------------
    //  Windows 通知点击激活
    //  桌面应用（非 UWP）点通知要能回到对应页面，必须注册 COM activator：
    //  AppUserModelId 指向我们的 CLSID，LocalServer32 启动本 exe 的 -ToastActivated 模式，
    //  Windows 再回调 Activate(invokedArgs)，我们在那里写 goto-page 并唤醒主窗口。
    // ------------------------------------------------------------------------
    internal static class ToastActivation
    {
        public const string Aumid = "Gwen.StreamAssistant";
        public static readonly Guid Clsid = new Guid("A2A7C0DE-9F3B-4D0B-8B8E-6A1C2D3E4F50");

        [ComVisible(true), Guid("53E31837-6600-4A81-9395-75CFFE746F94"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface INotificationActivationCallback
        {
            void Activate(IntPtr appUserModelId, IntPtr invokedArgs, IntPtr data, uint count);
        }

        [ComVisible(true)]
        public sealed class Activator : INotificationActivationCallback
        {
            private readonly ManualResetEvent _done;

            public Activator(ManualResetEvent done)
            {
                _done = done;
            }

            public void Activate(IntPtr appUserModelId, IntPtr invokedArgs, IntPtr data, uint count)
            {
                try
                {
                    string raw = HStringToString(invokedArgs);
                    string page = MapPage(raw);
                    Log.Info("通知点击激活：" + raw + " -> " + page);
                    Route(page);
                }
                catch (Exception ex)
                {
                    Log.Warn("处理通知激活失败：" + ex.Message);
                }
                finally
                {
                    try
                    {
                        if (_done != null) _done.Set();
                    }
                    catch
                    {
                    }
                }
            }
        }

        [ComVisible(true), Guid("00000001-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface IClassFactory
        {
            [PreserveSig]
            int CreateInstance(IntPtr outer, ref Guid riid, out IntPtr ppv);

            [PreserveSig]
            int LockServer(bool fLock);
        }

        [ComVisible(true)]
        public sealed class ClassFactory : IClassFactory
        {
            private readonly ManualResetEvent _done;

            public ClassFactory(ManualResetEvent done)
            {
                _done = done;
            }

            public int CreateInstance(IntPtr outer, ref Guid riid, out IntPtr ppv)
            {
                ppv = IntPtr.Zero;
                try
                {
                    Log.Info("通知激活 COM CreateInstance riid=" + riid.ToString("B"));
                    var instance = new Activator(_done);
                    ppv = Marshal.GetComInterfaceForObject(instance, typeof(INotificationActivationCallback));
                    return 0;
                }
                catch (Exception ex)
                {
                    Log.Warn("通知激活 COM CreateInstance 失败：" + ex.Message);
                    return unchecked((int)0x80004005);
                }
            }

            public int LockServer(bool fLock)
            {
                return 0;
            }
        }

        [DllImport("combase.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr WindowsGetStringRawBuffer(IntPtr hstring, out uint length);

        [DllImport("ole32.dll")]
        private static extern int CoInitializeEx(IntPtr pvReserved, uint coInit);

        [DllImport("ole32.dll")]
        private static extern int CoRegisterClassObject(ref Guid rclsid, [MarshalAs(UnmanagedType.Interface)] IClassFactory classFactory, uint context, uint flags, out uint cookie);

        [DllImport("ole32.dll")]
        private static extern int CoRevokeClassObject(uint cookie);

        private static string HStringToString(IntPtr hstring)
        {
            if (hstring == IntPtr.Zero) return "";
            try
            {
                uint length;
                IntPtr buffer = WindowsGetStringRawBuffer(hstring, out length);
                if (buffer == IntPtr.Zero) return "";
                return Marshal.PtrToStringUni(buffer, (int)length);
            }
            catch
            {
                return "";
            }
        }

        public static string MapPage(string raw)
        {
            string page = raw == null ? "" : raw.Trim().ToLowerInvariant();
            if (page.StartsWith("gwen-stream://", StringComparison.Ordinal)) page = page.Substring("gwen-stream://".Length);
            page = page.TrimEnd('/');
            int query = page.IndexOf('?');
            if (query >= 0) page = page.Substring(0, query);
            if (page == "pin" || page == "pair") return "console-pin";
            if (page == "console" || page == "console-pin" || page == "overview" || page == "devices" || page == "settings") return page;
            return "overview";
        }

        private static void Route(string page)
        {
            try
            {
                Directory.CreateDirectory(Paths.StateDir);
                File.WriteAllText(Paths.GotoPagePath, page, Encoding.UTF8);
            }
            catch
            {
            }
            bool running = false;
            try
            {
                using (var mutex = Mutex.OpenExisting(AppInfo.SingleInstanceMutex))
                {
                    running = true;
                }
            }
            catch
            {
                running = false;
            }
            if (running)
            {
                try
                {
                    if (File.Exists(Paths.LastToastPath)) File.Delete(Paths.LastToastPath);
                }
                catch
                {
                }
                Native.BroadcastActivate();
            }
            else
            {
                try
                {
                    var info = new ProcessStartInfo(Paths.ExePath);
                    info.UseShellExecute = false;
                    Process.Start(info);
                }
                catch (Exception ex)
                {
                    Log.Warn("通知激活后启动主程序失败：" + ex.Message);
                }
            }
        }

        /// <summary>注册 AUMID 的 COM activator（HKCU，不需要管理员权限）。</summary>
        public static void Register()
        {
            try
            {
                string exe = Paths.ExePath;
                using (var clsid = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Classes\CLSID\" + Clsid.ToString("B")))
                {
                    if (clsid != null)
                    {
                        using (var server = clsid.CreateSubKey("LocalServer32"))
                        {
                            if (server != null) server.SetValue("", "\"" + exe + "\" -ToastActivated", Microsoft.Win32.RegistryValueKind.String);
                        }
                    }
                }
                using (var app = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Classes\AppUserModelId\" + Aumid))
                {
                    if (app != null)
                    {
                        app.SetValue("DisplayName", "Gwen的串流助手", Microsoft.Win32.RegistryValueKind.String);
                        app.SetValue("CustomActivator", Clsid.ToString("B"), Microsoft.Win32.RegistryValueKind.String);
                        string icon = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets"), "gwen.ico");
                        if (File.Exists(icon)) app.SetValue("IconUri", icon, Microsoft.Win32.RegistryValueKind.String);
                    }
                }
                Log.Info("通知点击激活已注册");
            }
            catch (Exception ex)
            {
                Log.Warn("注册通知点击激活失败：" + ex.Message);
            }
        }

        /// <summary>
        /// -ToastActivated 模式：Windows 点通知时用 COM 激活拉起本 exe（带 -Embedding）。
        /// 这里不等 COM 回调：直接按最近一条通知的页面把主窗口叫出来并切页，然后立刻退出，
        /// 避免留下一个看不见的后台进程。
        /// </summary>
        public static int RunAndWait()
        {
            try
            {
                string page = ReadLastToastPage();
                if (string.IsNullOrEmpty(page)) page = "overview";
                Log.Info("通知点击：跳转到 " + page);
                Route(page);
            }
            catch (Exception ex)
            {
                Log.Warn("处理通知点击失败：" + ex.Message);
            }
            return 0;
        }

        private static string ReadLastToastPage()
        {
            try
            {
                if (!File.Exists(Paths.LastToastPath)) return "";
                string text = File.ReadAllText(Paths.LastToastPath, Encoding.UTF8);
                int index = text.IndexOf("\"page\"", StringComparison.Ordinal);
                if (index < 0) return "";
                int colon = text.IndexOf(':', index);
                int q1 = colon >= 0 ? text.IndexOf('"', colon + 1) : -1;
                int q2 = q1 >= 0 ? text.IndexOf('"', q1 + 1) : -1;
                if (q1 < 0 || q2 <= q1) return "";
                return MapPage(text.Substring(q1 + 1, q2 - q1 - 1));
            }
            catch
            {
                return "";
            }
        }
    }

    // ------------------------------------------------------------------------
    //  程序入口
    // ------------------------------------------------------------------------
    internal static class Program
    {
        public static bool SelfTest;
        public static string StartupPage = "";
        private static Mutex _instanceMutex;

        /// <summary>第二个实例：把“用户点的是哪条通知”写给第一个实例，然后激活它的窗口。</summary>
        private static void WriteGotoPageFromLastToast()
        {
            try
            {
                string last = Paths.LastToastPath;
                if (!File.Exists(last)) return;
                string text = File.ReadAllText(last, Encoding.UTF8);
                try { File.Delete(last); }
                catch { }
                int i = text.IndexOf("\"page\"", StringComparison.Ordinal);
                if (i < 0) return;
                int colon = text.IndexOf(':', i);
                int q1 = colon >= 0 ? text.IndexOf('"', colon + 1) : -1;
                int q2 = q1 >= 0 ? text.IndexOf('"', q1 + 1) : -1;
                if (q1 < 0 || q2 <= q1) return;
                string page = text.Substring(q1 + 1, q2 - q1 - 1);
                if (string.IsNullOrEmpty(page)) return;
                Directory.CreateDirectory(Paths.StateDir);
                File.WriteAllText(Paths.GotoPagePath, page, Encoding.UTF8);
            }
            catch
            {
            }
        }

        [STAThread]
        private static int Main(string[] args)
        {
            bool toastActivated = args != null && args.Any(delegate(string a) { return string.Equals(a, "-ToastActivated", StringComparison.OrdinalIgnoreCase); });
            if (toastActivated) return ToastActivation.RunAndWait();
            SelfTest = args != null && args.Any(delegate(string a) { return string.Equals(a, "--selftest", StringComparison.OrdinalIgnoreCase); });
            for (int i = 0; args != null && i < args.Length; i++)
            {
                string arg = args[i] == null ? "" : args[i].Trim();
                int index = arg.IndexOf("gwen-stream://", StringComparison.OrdinalIgnoreCase);
                if (index < 0) continue;
                string page = arg.Substring(index + "gwen-stream://".Length).Trim().TrimEnd('/').ToLowerInvariant();
                int query = page.IndexOf('?');
                if (query >= 0) page = page.Substring(0, query);
                if (page == "pin" || page == "pair") page = "console-pin";
                StartupPage = page;
            }
            Native.EnableDpiAwareness();

            if (!SelfTest)
            {
                try
                {
                    bool created;
                    _instanceMutex = new Mutex(true, AppInfo.SingleInstanceMutex, out created);
                    if (!created)
                    {
                        if (!string.IsNullOrEmpty(StartupPage))
                        {
                            try
                            {
                                Directory.CreateDirectory(Paths.StateDir);
                                File.WriteAllText(Paths.GotoPagePath, StartupPage, Encoding.UTF8);
                            }
                            catch
                            {
                            }
                            try
                            {
                                if (File.Exists(Paths.LastToastPath)) File.Delete(Paths.LastToastPath);
                            }
                            catch
                            {
                            }
                        }
                        else
                        {
                            WriteGotoPageFromLastToast();
                        }
                        Native.BroadcastActivate();
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    Log.Warn("单实例检测失败：" + ex.Message);
                }
            }

            try
            {
                var app = new Application();
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;

                AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
                {
                    var ex = e.ExceptionObject as Exception;
                    Log.Error("未处理异常", ex);
                };
                app.DispatcherUnhandledException += delegate(object sender, DispatcherUnhandledExceptionEventArgs e)
                {
                    Log.Error("UI 线程未处理异常", e.Exception);
                    e.Handled = true;
                };
                TaskScheduler.UnobservedTaskException += delegate(object sender, UnobservedTaskExceptionEventArgs e)
                {
                    Log.Error("未观察的任务异常", e.Exception);
                    e.SetObserved();
                };
                app.SessionEnding += delegate(object sessionSender, SessionEndingCancelEventArgs sessionArgs)
                {
                    try
                    {
                        if (_instanceMutex != null)
                        {
                            try
                            {
                                _instanceMutex.ReleaseMutex();
                            }
                            catch
                            {
                            }
                        }
                    }
                    catch
                    {
                    }
                };

                Log.Info("启动 Gwen UI" + (SelfTest ? "（自检模式）" : ""));
                var configService = new ConfigService();
                var engine = new EngineService();
                var window = new MainWindow(configService.Config, configService, engine, SelfTest);
                window.Show();

                if (SelfTest)
                {
                    var timer = new DispatcherTimer();
                    timer.Interval = TimeSpan.FromMilliseconds(1400);
                    timer.Tick += delegate
                    {
                        try
                        {
                            timer.Stop();
                            window.AllowSilentClose();
                            window.Close();
                        }
                        catch (Exception ex)
                        {
                            Log.Error("自检关闭窗口失败", ex);
                        }
                        try
                        {
                            app.Shutdown(0);
                        }
                        catch
                        {
                        }
                    };
                    timer.Start();
                }

                int exitCode = app.Run();
                return exitCode;
            }
            catch (Exception ex)
            {
                Log.Error("程序启动失败", ex);
                return 1;
            }
            finally
            {
                if (_instanceMutex != null)
                {
                    try
                    {
                        _instanceMutex.ReleaseMutex();
                    }
                    catch
                    {
                    }
                    try
                    {
                        _instanceMutex.Dispose();
                    }
                    catch
                    {
                    }
                    _instanceMutex = null;
                }
            }
        }
    }
}
