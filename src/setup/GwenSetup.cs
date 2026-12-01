using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Windows.Threading;

namespace GwenSetup
{
    internal static class Palette
    {
        public static readonly Color Bg = Color.FromRgb(0x0E, 0x10, 0x15);
        public static readonly Color Card = Color.FromRgb(0x15, 0x19, 0x22);
        public static readonly Color CardBorder = Color.FromRgb(0x22, 0x28, 0x36);
        public static readonly Color Text = Color.FromRgb(0xEC, 0xEF, 0xF5);
        public static readonly Color Sub = Color.FromRgb(0x9A, 0xA3, 0xB5);
        public static readonly Color Weak = Color.FromRgb(0x5E, 0x66, 0x78);
        public static readonly Color Accent = Color.FromRgb(0x4A, 0x8F, 0xE7);
        public static readonly Color Accent2 = Color.FromRgb(0x7A, 0x6B, 0xE8);
        public static readonly Color Success = Color.FromRgb(0x3D, 0xBE, 0x7B);
        public static readonly Color Danger = Color.FromRgb(0xE5, 0x48, 0x4D);

        public static SolidColorBrush Make(Color color) { return new SolidColorBrush(color); }
        public static readonly SolidColorBrush BgBrush = Make(Bg);
        public static readonly SolidColorBrush CardBrush = Make(Card);
        public static readonly SolidColorBrush CardBorderBrush = Make(CardBorder);
        public static readonly SolidColorBrush TextBrush = Make(Text);
        public static readonly SolidColorBrush SubBrush = Make(Sub);
        public static readonly SolidColorBrush WeakBrush = Make(Weak);
        public static readonly SolidColorBrush AccentBrush = Make(Accent);
        public static readonly SolidColorBrush SuccessBrush = Make(Success);
        public static readonly SolidColorBrush DangerBrush = Make(Danger);
        public static readonly SolidColorBrush WhiteBrush = Brushes.White;
        public static readonly SolidColorBrush TransparentBrush = Brushes.Transparent;

        public static readonly LinearGradientBrush AccentGradient = BuildGradient();
        public static readonly LinearGradientBrush BackdropGlow = BuildGlow();

        private static LinearGradientBrush BuildGradient()
        {
            var brush = new LinearGradientBrush();
            brush.StartPoint = new Point(0, 0);
            brush.EndPoint = new Point(1, 1);
            brush.GradientStops.Add(new GradientStop(Accent, 0));
            brush.GradientStops.Add(new GradientStop(Accent2, 1));
            return brush;
        }

        private static LinearGradientBrush BuildGlow()
        {
            var brush = new LinearGradientBrush();
            brush.StartPoint = new Point(0, 0);
            brush.EndPoint = new Point(1, 1);
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(0x50, 0x4A, 0x8F, 0xE7), 0));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(0x18, 0x7A, 0x6B, 0xE8), 0.55));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, 0x0E, 0x10, 0x15), 1));
            return brush;
        }

        public static readonly FontFamily Font = new FontFamily("Segoe UI Variable Display, Microsoft YaHei UI");
    }

    internal static class Ui
    {
        public static TextBlock T(string text, double size, Brush brush, FontWeight weight)
        {
            var block = new TextBlock();
            block.Text = text;
            block.FontSize = size;
            block.Foreground = brush;
            block.FontWeight = weight;
            block.FontFamily = Palette.Font;
            block.TextWrapping = TextWrapping.NoWrap;
            return block;
        }

        public static TextBlock Wrap(TextBlock source)
        {
            source.TextWrapping = TextWrapping.Wrap;
            return source;
        }

        public static DropShadowEffect Shadow(double blur, double depth, double opacity)
        {
            var effect = new DropShadowEffect();
            effect.BlurRadius = blur;
            effect.ShadowDepth = depth;
            effect.Opacity = opacity;
            effect.Color = Colors.Black;
            return effect;
        }

        public static Border Card(UIElement child, double padding)
        {
            var border = new Border();
            border.Background = Palette.CardBrush;
            border.BorderBrush = Palette.CardBorderBrush;
            border.BorderThickness = new Thickness(1);
            border.CornerRadius = new CornerRadius(14);
            border.Padding = new Thickness(padding);
            border.Child = child;
            return border;
        }

        public static Button Primary(string text)
        {
            return MakeButton(text, Palette.AccentGradient, Palette.WhiteBrush);
        }

        public static Button Secondary(string text)
        {
            return MakeButton(text, Palette.CardBrush, Palette.TextBrush);
        }

        private static Button MakeButton(string text, Brush background, Brush foreground)
        {
            var button = new Button();
            button.Content = text;
            button.Height = 38;
            button.MinWidth = 108;
            button.Padding = new Thickness(18, 0, 18, 0);
            button.Foreground = foreground;
            button.Background = background;
            button.BorderThickness = new Thickness(1);
            button.BorderBrush = Palette.CardBorderBrush;
            button.FontFamily = Palette.Font;
            button.FontSize = 12.5;
            button.Cursor = Cursors.Hand;
            button.Template = BuildButtonTemplate();
            return button;
        }

        private static ControlTemplate BuildButtonTemplate()
        {
            var template = new ControlTemplate(typeof(Button));
            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(10));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);
            template.VisualTree = border;
            return template;
        }

        public static Border GlyphCircle(string glyph, Color color, double size)
        {
            var border = new Border();
            border.Width = size;
            border.Height = size;
            border.CornerRadius = new CornerRadius(size / 2);
            border.Background = Palette.Make(Color.FromArgb(0x22, color.R, color.G, color.B));
            border.BorderBrush = Palette.Make(Color.FromArgb(0x55, color.R, color.G, color.B));
            border.BorderThickness = new Thickness(1);
            var text = T(glyph, size * 0.44, Palette.Make(color), FontWeights.SemiBold);
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.VerticalAlignment = VerticalAlignment.Center;
            border.Child = text;
            return border;
        }
    }

    internal sealed class InstallStepRow
    {
        public Border Dot;
        public TextBlock Label;
        public TextBlock State;
    }

    internal sealed class SetupWindow : Window
    {

        private readonly string _initialDir;
        private readonly bool _demo;
        private string _targetDir;
        private readonly Grid _pageHost;
        private readonly FrameworkElement _step1;
        private readonly FrameworkElement _step2;
        private readonly FrameworkElement _step3;
        private readonly TextBox _dirBox;
        private readonly TextBox _logBox;
        private readonly List<InstallStepRow> _stepRows = new List<InstallStepRow>();
        private readonly ProgressBar _progress;
        private readonly TextBlock _statusText;
        private readonly TextBlock _failureLink;
        private readonly CheckBox _launchCheck;
        private readonly DispatcherTimer _logTimer;
        private int _currentStep;
        private bool _installing;
        private bool _finished;
        private string _logPath;
        private int _demoStep;
        private CheckBox _enhanceCheck;
        private StackPanel _stepListPanel;
        private string _installLogPath;
        private bool _adminMode;
        private bool _enhanceRequested;
        private bool _secondPass;
        private int _seenSteps;
        private int _totalSteps;
        private InstallStepRow _currentRow;
        private readonly Dictionary<string, InstallStepRow> _rowsByStep = new Dictionary<string, InstallStepRow>();
        private readonly StringBuilder _installOutput = new StringBuilder();
        private readonly object _outputLock = new object();
        private Process _installProcess;

        internal static string DefaultInstallDir()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Gwen");
        }
        private FrameworkElement _s1Ref;
        private FrameworkElement _s2Ref;
        private FrameworkElement _s3Ref;
        private TextBox _dirBoxRef;
        private TextBox _logBoxRef;
        private ProgressBar _progressRef;
        private TextBlock _statusRef;
        private TextBlock _failureRef;
        private CheckBox _launchRef;

        public SetupWindow(string initialDir, bool demo)
        {
            _initialDir = string.IsNullOrEmpty(initialDir) ? DefaultInstallDir() : initialDir;
            _targetDir = _initialDir;
            _demo = demo;

            Title = "Gwen的串流助手 安装程序";
            Width = 880;
            Height = 560;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            FontFamily = Palette.Font;
            FontSize = 12.5;
            WindowChrome.SetWindowChrome(this, new WindowChrome
            {
                CaptionHeight = 0,
                ResizeBorderThickness = new Thickness(0),
                CornerRadius = new CornerRadius(16),
                GlassFrameThickness = new Thickness(0),
                UseAeroCaptionButtons = false
            });

            var root = new Grid();
            root.Margin = new Thickness(18);
            root.Effect = Ui.Shadow(34, 10, 0.55);

            var shell = new Border();
            shell.CornerRadius = new CornerRadius(16);
            shell.Background = Palette.CardBrush;
            shell.BorderBrush = Palette.CardBorderBrush;
            shell.BorderThickness = new Thickness(1);
            shell.ClipToBounds = true;
            shell.Child = BuildShell();
            root.Children.Add(shell);
            Content = root;

            _dirBox = _dirBoxRef;
            _logBox = _logBoxRef;
            _progress = _progressRef;
            _statusText = _statusRef;
            _failureLink = _failureRef;
            _launchCheck = _launchRef;
            _step1 = _s1Ref;
            _step2 = _s2Ref;
            _step3 = _s3Ref;

            _logTimer = new DispatcherTimer();
            _logTimer.Interval = TimeSpan.FromMilliseconds(500);
            _logTimer.Tick += delegate { PollLog(); };

            // ShutdownMode=OnExplicitShutdown：只关窗口不会退出进程，会留下一个看不见的
            // GwenSetup 进程；关窗时显式退出。
            Closed += delegate
            {
                try
                {
                    if (Application.Current != null) Application.Current.Shutdown(0);
                }
                catch
                {
                }
            };
        }

        private FrameworkElement BuildShell()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(46) });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // title bar
            var bar = new Border();
            bar.Background = Palette.TransparentBrush;
            bar.MouseLeftButtonDown += delegate { try { DragMove(); } catch { } };
            var barGrid = new Grid();
            barGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            barGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            barGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var brand = new StackPanel();
            brand.Orientation = System.Windows.Controls.Orientation.Horizontal;
            brand.Margin = new Thickness(20, 0, 0, 0);
            brand.VerticalAlignment = VerticalAlignment.Center;
            brand.Children.Add(BuildLogo(22));
            var brandText = Ui.T("Gwen 安装程序", 11.5, Palette.SubBrush, FontWeights.Normal);
            brandText.Margin = new Thickness(10, 0, 0, 0);
            brandText.VerticalAlignment = VerticalAlignment.Center;
            brand.Children.Add(brandText);
            barGrid.Children.Add(brand);

            var close = new Button();
            close.Content = "✕";
            close.Width = 42;
            close.Height = 30;
            close.Margin = new Thickness(0, 8, 12, 0);
            close.Background = Palette.TransparentBrush;
            close.Foreground = Palette.SubBrush;
            close.BorderThickness = new Thickness(0);
            close.FontSize = 12;
            close.Cursor = Cursors.Hand;
            close.Click += delegate { Close(); };
            Grid.SetColumn(close, 2);
            barGrid.Children.Add(close);
            bar.Child = barGrid;
            grid.Children.Add(bar);

            var content = new Grid();
            content.Margin = new Thickness(28, 4, 28, 24);
            content.Children.Add(BuildStep1());
            content.Children.Add(BuildStep2());
            content.Children.Add(BuildStep3());
            Grid.SetRow(content, 1);
            grid.Children.Add(content);

            RegisterNames(grid);
            return grid;
        }

        private void RegisterNames(FrameworkElement shell)
        {
            // names are resolved via FindName after the tree is built
            var step1 = (FrameworkElement)shell.FindName("__none__");
            // actual registration happens in BuildStepN using RegisterName on this window
        }

        private Border BuildLogo(double size)
        {
            var border = new Border();
            border.Width = size;
            border.Height = size;
            border.CornerRadius = new CornerRadius(size / 2);
            border.Background = Palette.AccentGradient;
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "gwen-512.png");
                if (File.Exists(path))
                {
                    var image = new Image();
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(path, UriKind.Absolute);
                    bitmap.EndInit();
                    image.Source = bitmap;
                    image.Stretch = Stretch.UniformToFill;
                    var clip = new Border();
                    clip.CornerRadius = new CornerRadius(size / 2);
                    clip.ClipToBounds = true;
                    clip.Child = image;
                    border.Child = clip;
                }
            }
            catch
            {
            }
            return border;
        }

        private FrameworkElement BuildStep1()
        {
            var grid = new Grid();
            grid.Name = "Step1";
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var header = new StackPanel();
            header.Orientation = System.Windows.Controls.Orientation.Horizontal;
            header.Margin = new Thickness(0, 6, 0, 0);
            var logo = BuildLogo(72);
            logo.Margin = new Thickness(0, 0, 18, 0);
            header.Children.Add(logo);
            var titles = new StackPanel();
            titles.VerticalAlignment = VerticalAlignment.Center;
            titles.Children.Add(Ui.T("欢迎使用 Gwen的串流助手", 24, Palette.TextBrush, FontWeights.SemiBold));
            var sub = Ui.Wrap(Ui.T("把手机串流变成手机尺寸的画面", 13, Palette.SubBrush, FontWeights.Normal));
            sub.Margin = new Thickness(0, 6, 0, 0);
            titles.Children.Add(sub);
            header.Children.Add(titles);
            grid.Children.Add(header);

            var card = new StackPanel();
            card.Margin = new Thickness(0, 26, 0, 0);
            card.Children.Add(Ui.T("安装位置", 12.5, Palette.SubBrush, FontWeights.Normal));
            var row = new StackPanel();
            row.Orientation = System.Windows.Controls.Orientation.Horizontal;
            row.Margin = new Thickness(0, 8, 0, 0);
            var box = new TextBox();
            box.Name = "DirBox";
            box.Text = _targetDir;
            box.Height = 38;
            box.Width = 600;
            box.IsReadOnly = true;
            box.FontFamily = Palette.Font;
            box.FontSize = 12.5;
            box.Foreground = Palette.TextBrush;
            box.Background = Palette.BgBrush;
            box.BorderBrush = Palette.CardBorderBrush;
            box.BorderThickness = new Thickness(1);
            box.Padding = new Thickness(10, 0, 10, 0);
            box.VerticalContentAlignment = VerticalAlignment.Center;
            row.Children.Add(box);
            var browse = Ui.Secondary("浏览…");
            browse.MinWidth = 84;
            browse.Height = 38;
            browse.Margin = new Thickness(10, 0, 0, 0);
            browse.Click += delegate { BrowseFolder(); };
            row.Children.Add(browse);
            card.Children.Add(row);
            var note = Ui.T("装在这里不需要管理员权限；需要约 120 MB 空间", 11, Palette.WeakBrush, FontWeights.Normal);
            note.Margin = new Thickness(0, 10, 0, 0);
            card.Children.Add(note);

            var advancedTitle = Ui.T("高级选项（可选）", 12, Palette.SubBrush, FontWeights.SemiBold);
            advancedTitle.Margin = new Thickness(0, 22, 0, 0);
            card.Children.Add(advancedTitle);
            _enhanceCheck = new CheckBox();
            _enhanceCheck.Content = "安装系统增强功能（锁屏时也能切换分辨率、自动启动 Sunshine）—— 需要一次管理员授权";
            _enhanceCheck.IsChecked = false;
            _enhanceCheck.Foreground = Palette.TextBrush;
            _enhanceCheck.FontFamily = Palette.Font;
            _enhanceCheck.FontSize = 12;
            _enhanceCheck.Margin = new Thickness(0, 8, 0, 0);
            card.Children.Add(_enhanceCheck);
            Grid.SetRow(card, 1);
            grid.Children.Add(card);

            var footer = new StackPanel();
            footer.Orientation = System.Windows.Controls.Orientation.Horizontal;
            footer.HorizontalAlignment = HorizontalAlignment.Right;
            footer.Margin = new Thickness(0, 18, 0, 0);
            var start = Ui.Primary("开始安装");
            start.MinWidth = 132;
            start.Click += delegate { StartInstall(); };
            footer.Children.Add(start);
            Grid.SetRow(footer, 2);
            grid.Children.Add(footer);

            Remember("DirBox", box);
            Remember("Step1", grid);
            _dirBoxRef = box;
            _s1Ref = grid;
            return grid;
        }

        private FrameworkElement BuildStep2()
        {
            var grid = new Grid();
            grid.Name = "Step2";
            grid.Visibility = Visibility.Collapsed;
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var titles = new StackPanel();
            titles.Children.Add(Ui.T("正在安装", 22, Palette.TextBrush, FontWeights.SemiBold));
            var sub = Ui.T("马上就好，请不要关闭窗口。", 12, Palette.SubBrush, FontWeights.Normal);
            sub.Margin = new Thickness(0, 6, 0, 0);
            titles.Children.Add(sub);
            grid.Children.Add(titles);

            var list = new StackPanel();
            list.Margin = new Thickness(0, 18, 0, 0);
            _stepListPanel = new StackPanel();
            list.Children.Add(_stepListPanel);

            var progress = new ProgressBar();
            progress.Name = "Progress";
            progress.Height = 6;
            progress.Minimum = 0;
            progress.Maximum = 100;
            progress.Value = 0;
            progress.Margin = new Thickness(0, 16, 0, 0);
            progress.Foreground = Palette.AccentGradient;
            progress.Background = Palette.BgBrush;
            progress.BorderThickness = new Thickness(0);
            list.Children.Add(progress);

            var status = Ui.T("准备中…", 11, Palette.WeakBrush, FontWeights.Normal);
            status.Name = "StatusText";
            status.Margin = new Thickness(0, 10, 0, 0);
            list.Children.Add(status);

            var logBox = new TextBox();
            logBox.Name = "LogBox";
            logBox.Height = 130;
            logBox.Margin = new Thickness(0, 12, 0, 0);
            logBox.IsReadOnly = true;
            logBox.FontFamily = new FontFamily("Consolas, Courier New");
            logBox.FontSize = 10.5;
            logBox.Foreground = Palette.WeakBrush;
            logBox.Background = Palette.BgBrush;
            logBox.BorderBrush = Palette.CardBorderBrush;
            logBox.BorderThickness = new Thickness(1);
            logBox.Padding = new Thickness(8);
            logBox.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            list.Children.Add(logBox);

            var failure = Ui.T("", 11.5, Palette.DangerBrush, FontWeights.Normal);
            failure.Name = "FailureLink";
            failure.Cursor = Cursors.Hand;
            failure.Margin = new Thickness(0, 8, 0, 0);
            failure.Visibility = Visibility.Collapsed;
            failure.MouseLeftButtonUp += delegate { OpenLog(); };
            list.Children.Add(failure);

            Grid.SetRow(list, 1);
            grid.Children.Add(list);

            Remember("Step2", grid);
            _s2Ref = grid;
            _progressRef = progress;
            _logBoxRef = logBox;
            _statusRef = status;
            _failureRef = failure;
            return grid;
        }
        private FrameworkElement BuildStep3()
        {
            var grid = new Grid();
            grid.Name = "Step3";
            grid.Visibility = Visibility.Collapsed;

            var center = new StackPanel();
            center.VerticalAlignment = VerticalAlignment.Center;
            center.HorizontalAlignment = HorizontalAlignment.Center;

            var check = Ui.GlyphCircle("✓", Palette.Success, 74);
            check.HorizontalAlignment = HorizontalAlignment.Center;
            center.Children.Add(check);
            var done = Ui.T("安装完成！", 26, Palette.TextBrush, FontWeights.SemiBold);
            done.HorizontalAlignment = HorizontalAlignment.Center;
            done.Margin = new Thickness(0, 18, 0, 0);
            center.Children.Add(done);
            var sub = Ui.T("Gwen的串流助手 已经装好，随时可以开始串流。", 12.5, Palette.SubBrush, FontWeights.Normal);
            sub.HorizontalAlignment = HorizontalAlignment.Center;
            sub.Margin = new Thickness(0, 8, 0, 0);
            center.Children.Add(sub);

            // 不再用“勾选立即启动”的复选框：勾选框容易被用户点一下反而取消。
            // 直接给两个按钮，意图明确。
            var launchButton = Ui.Primary("立即打开软件");
            launchButton.MinWidth = 168;
            launchButton.Margin = new Thickness(0, 26, 0, 0);
            launchButton.HorizontalAlignment = HorizontalAlignment.Center;
            launchButton.Click += delegate { Finish(true); };
            center.Children.Add(launchButton);

            var finish = Ui.Secondary("完成，不打开");
            finish.MinWidth = 140;
            finish.Margin = new Thickness(0, 12, 0, 0);
            finish.HorizontalAlignment = HorizontalAlignment.Center;
            finish.Click += delegate { Finish(false); };
            center.Children.Add(finish);

            grid.Children.Add(center);
            Remember("Step3", grid);
            _s3Ref = grid;
            _launchRef = null;
            return grid;
        }

        private void Remember(string name, object value)
        {
            try
            {
                base.RegisterName(name, value);
            }
            catch
            {
            }
        }

        private void BrowseFolder()
        {
            try
            {
                var dialog = new System.Windows.Forms.FolderBrowserDialog();
                dialog.Description = "选择 Gwen 的安装位置";
                dialog.SelectedPath = _targetDir;
                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK && !string.IsNullOrEmpty(dialog.SelectedPath))
                {
                    _targetDir = dialog.SelectedPath;
                    if (_dirBox != null) _dirBox.Text = _targetDir;
                }
            }
            catch (Exception ex)
            {
                ShowFailure("无法打开文件夹选择框：" + ex.Message);
            }
        }

        private void StartInstall()
        {
            if (_installing) return;
            _installing = true;
            _finished = false;
            _enhanceRequested = _enhanceCheck != null && _enhanceCheck.IsChecked == true;
            _rowsByStep.Clear();
            _seenSteps = 0;
            _secondPass = false;
            _adminMode = false;
            _elevatedExitHandled = false;
            lock (_outputLock) { _installOutput.Length = 0; }
            _installLogPath = Path.Combine(Path.GetTempPath(), "gwen-setup.log");
            try { if (File.Exists(_installLogPath)) File.Delete(_installLogPath); }
            catch { }
            if (_stepListPanel != null) _stepListPanel.Children.Clear();
            _currentRow = null;
            if (_step1 != null) _step1.Visibility = Visibility.Collapsed;
            if (_step2 != null) _step2.Visibility = Visibility.Visible;
            if (_step3 != null) _step3.Visibility = Visibility.Collapsed;
            if (_failureLink != null) _failureLink.Visibility = Visibility.Collapsed;
            if (_logBox != null) _logBox.Text = "";
            if (_progress != null) _progress.Value = 0;
            if (_statusText != null)
            {
                _statusText.Text = "准备中…";
                _statusText.Foreground = Palette.WeakBrush;
            }

            if (_demo)
            {
                _totalSteps = 8;
                RunDemo();
                return;
            }

            bool writable = IsWritableDirectory(_targetDir);
            if (writable)
            {
                _adminMode = false;
                _totalSteps = 8;
                StartUserInstall(false);
            }
            else
            {
                _adminMode = true;
                _totalSteps = 10;
                StartElevatedInstall(false);
            }
        }

        internal static bool IsWritableDirectory(string dir)
        {
            try
            {
                if (string.IsNullOrEmpty(dir)) return false;
                string probeDir = dir;
                while (!Directory.Exists(probeDir))
                {
                    string parent = Path.GetDirectoryName(probeDir);
                    if (string.IsNullOrEmpty(parent) || parent == probeDir) return false;
                    probeDir = parent;
                }
                string probe = Path.Combine(probeDir, ".gwen-write-" + Guid.NewGuid().ToString("N") + ".tmp");
                using (var stream = File.Create(probe))
                {
                    stream.WriteByte(1);
                }
                File.Delete(probe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void StartUserInstall(bool secondPass)
        {
            string installScript = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "install", "Install.ps1");
            if (!File.Exists(installScript))
            {
                ShowFailure("找不到安装脚本：" + installScript);
                return;
            }
            try
            {
                var info = new ProcessStartInfo();
                info.FileName = "powershell.exe";
                info.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + installScript + "\" -UserScope -TargetDir \"" + _targetDir + "\"";
                info.UseShellExecute = false;
                info.CreateNoWindow = true;
                info.RedirectStandardOutput = true;
                info.RedirectStandardError = true;
                var process = new Process();
                process.StartInfo = info;
                process.EnableRaisingEvents = true;
                process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
                {
                    if (e.Data != null) AppendInstallLine(e.Data);
                };
                process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e)
                {
                    if (e.Data != null) AppendInstallLine(e.Data);
                };
                process.Exited += delegate
                {
                    int code = 0;
                    try { code = process.ExitCode; }
                    catch { }
                    Dispatcher.BeginInvoke(new Action(delegate { OnUserProcessExit(code, secondPass); }));
                };
                _installProcess = process;
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                if (_statusText != null)
                {
                    _statusText.Text = secondPass ? "正在安装系统增强功能（管理员授权）…" : "正在安装（用户级，无需管理员权限）…";
                }
            }
            catch (Exception ex)
            {
                ShowFailure("安装未能启动：" + ex.Message);
            }
        }

        private void AppendInstallLine(string line)
        {
            lock (_outputLock)
            {
                _installOutput.AppendLine(line);
                try
                {
                    if (!string.IsNullOrEmpty(_installLogPath)) File.AppendAllText(_installLogPath, line + Environment.NewLine, Encoding.UTF8);
                }
                catch { }
            }
            string trimmed = line.Trim();
            if (trimmed.StartsWith("STEP=", StringComparison.Ordinal))
            {
                string step = trimmed.Substring(5).Trim();
                Dispatcher.BeginInvoke(new Action(delegate { HandleStep(step); }));
            }
            Dispatcher.BeginInvoke(new Action(delegate
            {
                if (_logBox == null) return;
                string text;
                lock (_outputLock) { text = _installOutput.ToString(); }
                if (text.Length > 5000) text = text.Substring(text.Length - 5000);
                _logBox.Text = text;
                _logBox.ScrollToEnd();
            }));
        }

        private void OnUserProcessExit(int code, bool secondPass)
        {
            if (!secondPass && _enhanceRequested)
            {
                // 用户级装完，再提权补装系统增强（SYSTEM 桥 + Sunshine 任务）。
                _secondPass = true;
                _adminMode = true;
                _totalSteps = 10;
                _elevatedExitHandled = false;
                StartElevatedInstall(true);
                return;
            }
            if (code == 0) CompleteInstall();
            else ShowFailure("安装失败（退出码 " + code.ToString() + "），点这里查看日志");
        }

        private void StartElevatedInstall(bool secondPass)
        {
            try
            {
                string installScript = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "install", "Install.ps1");
                if (!File.Exists(installScript))
                {
                    ShowFailure("找不到安装脚本：" + installScript);
                    return;
                }
                string wrapper = BuildWrapper(_targetDir, installScript);
                var info = new ProcessStartInfo();
                info.FileName = "powershell.exe";
                info.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + wrapper + "\"";
                info.UseShellExecute = true;
                info.Verb = "runas";
                info.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(info);
                if (_statusText != null) _statusText.Text = "正在安装系统增强功能（需要管理员授权）…";
                _logTimer.Start();
            }
            catch (Exception ex)
            {
                ShowFailure("安装未能启动：" + ex.Message);
            }
        }

        private string BuildWrapper(string targetDir, string installScript)
        {
            string wrapper = Path.Combine(Path.GetTempPath(), "gwen-setup-run.ps1");
            var text = new StringBuilder();
            text.AppendLine("$ErrorActionPreference = 'Continue'");
            text.AppendLine("$log = Join-Path $env:TEMP 'gwen-setup.log'");
            text.AppendLine("try { & '" + installScript.Replace("'", "''") + "' -TargetDir '" + targetDir.Replace("'", "''") + "' *>> $log } catch { $_ | Out-String | Add-Content $log }");
            text.AppendLine("$code = 0");
            text.AppendLine("if ($LASTEXITCODE -ne $null) { $code = $LASTEXITCODE }");
            text.AppendLine("Add-Content $log (\"GWEN_EXIT=\" + $code)");
            File.WriteAllText(wrapper, text.ToString(), new UTF8Encoding(true));
            return wrapper;
        }

        private void PollLog()
        {
            try
            {
                if (string.IsNullOrEmpty(_installLogPath) || !File.Exists(_installLogPath)) return;
                string text;
                using (var stream = new FileStream(_installLogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    text = reader.ReadToEnd();
                }
                if (_logBox != null)
                {
                    string tail = text.Length > 5000 ? text.Substring(text.Length - 5000) : text;
                    _logBox.Text = tail;
                    _logBox.ScrollToEnd();
                }
                ProcessLogText(text);
            }
            catch
            {
            }
        }

        private void ProcessLogText(string text)
        {
            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.StartsWith("STEP=", StringComparison.Ordinal))
                {
                    HandleStep(line.Substring(5).Trim());
                }
            }
            int index = text.LastIndexOf("GWEN_EXIT=", StringComparison.Ordinal);
            if (index >= 0 && !_elevatedExitHandled)
            {
                string tail = text.Substring(index + 10).Trim();
                int code;
                if (!int.TryParse(tail, out code)) return;
                _elevatedExitHandled = true;
                _logTimer.Stop();
                if (code == 0) CompleteInstall();
                else ShowFailure("安装失败（退出码 " + tail + "），点这里查看日志");
            }
        }

        private void RunDemo()
        {
            string[] steps = new string[] { "stop", "copy", "config", "autostart", "shortcut", "start", "done" };
            int index = 0;
            var timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(650);
            timer.Tick += delegate
            {
                if (index < steps.Length) HandleStep(steps[index++]);
                if (index >= steps.Length)
                {
                    timer.Stop();
                    CompleteInstall();
                }
            };
            timer.Start();
        }

        private void HandleStep(string step)
        {
            try
            {
                if (string.IsNullOrEmpty(step)) return;
                if (_rowsByStep.ContainsKey(step)) return;
                var row = CreateStepRow(StepLabel(step));
                _rowsByStep[step] = row;
                if (_currentRow != null) MarkStepRow(_currentRow, true);
                _currentRow = row;
                MarkStepRow(row, false);
                _seenSteps = _rowsByStep.Count;
                int total = _totalSteps <= 0 ? 8 : _totalSteps;
                if (_progress != null) _progress.Value = Math.Min(96, 100.0 * (_seenSteps - 1) / total);
                if (_statusText != null) _statusText.Text = "正在 " + StepLabel(step) + "…";
            }
            catch
            {
            }
        }

        private static string StepLabel(string step)
        {
            switch (step)
            {
                case "stop": return "停止旧版本";
                case "copy": return "复制文件";
                case "config": return "写入配置";
                case "autostart": return "注册开机自启";
                case "shortcut": return "创建快捷方式";
                case "sunshine": return "安装并配置 Sunshine（首次启动约 20–30 秒）";
                case "tasks": return "注册后台任务";
                case "start": return "启动守护进程";
                case "done": return "完成";
                default: return step;
            }
        }

        private InstallStepRow CreateStepRow(string label)
        {
            var rowPanel = new StackPanel();
            rowPanel.Orientation = System.Windows.Controls.Orientation.Horizontal;
            rowPanel.Margin = new Thickness(0, 6, 0, 6);
            var dot = Ui.GlyphCircle("…", Palette.Accent, 22);
            rowPanel.Children.Add(dot);
            var text = Ui.T(label, 12.5, Palette.TextBrush, FontWeights.Normal);
            text.Margin = new Thickness(12, 0, 0, 0);
            text.VerticalAlignment = VerticalAlignment.Center;
            rowPanel.Children.Add(text);
            var state = Ui.T("进行中", 11, Palette.AccentBrush, FontWeights.Normal);
            state.Margin = new Thickness(14, 0, 0, 0);
            state.VerticalAlignment = VerticalAlignment.Center;
            rowPanel.Children.Add(state);
            if (_stepListPanel != null) _stepListPanel.Children.Add(rowPanel);
            var row = new InstallStepRow();
            row.Dot = dot;
            row.Label = text;
            row.State = state;
            return row;
        }

        private static void MarkStepRow(InstallStepRow row, bool done)
        {
            if (row == null) return;
            if (done)
            {
                row.Dot.Background = Palette.SuccessBrush;
                row.Dot.BorderBrush = Palette.SuccessBrush;
                var glyphDone = row.Dot.Child as TextBlock;
                if (glyphDone != null) glyphDone.Text = "✓";
                row.State.Text = "完成";
                row.State.Foreground = Palette.SuccessBrush;
            }
            else
            {
                row.Dot.Background = Palette.Make(Color.FromArgb(0x33, 0x4A, 0x8F, 0xE7));
                row.Dot.BorderBrush = Palette.AccentBrush;
                var glyphRun = row.Dot.Child as TextBlock;
                if (glyphRun != null) glyphRun.Text = "…";
                row.State.Text = "进行中";
                row.State.Foreground = Palette.AccentBrush;
            }
        }

        private void CompleteInstall()
        {
            _finished = true;
            _installing = false;
            foreach (var pair in _rowsByStep) MarkStepRow(pair.Value, true);
            if (_progress != null) _progress.Value = 100;
            if (_statusText != null) _statusText.Text = "安装完成";
            if (_step2 != null) _step2.Visibility = Visibility.Collapsed;
            if (_step3 != null) _step3.Visibility = Visibility.Visible;
        }

        private void ShowFailure(string message)
        {
            _installing = false;
            _logTimer.Stop();
            try { if (_installProcess != null && !_installProcess.HasExited) _installProcess.Kill(); }
            catch { }
            if (_failureLink != null)
            {
                _failureLink.Text = message + "（点这里打开日志）";
                _failureLink.Visibility = Visibility.Visible;
            }
            if (_statusText != null)
            {
                _statusText.Text = "安装失败";
                _statusText.Foreground = Palette.DangerBrush;
            }
        }

        private void OpenLog()
        {
            try
            {
                string log = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Gwen", "install.log");
                if (!File.Exists(log)) log = _installLogPath;
                if (string.IsNullOrEmpty(log) || !File.Exists(log)) log = Path.Combine(Path.GetTempPath(), "gwen-setup.log");
                if (File.Exists(log)) Process.Start("notepad.exe", "\"" + log + "\"");
            }
            catch
            {
            }
        }

        private bool _elevatedExitHandled;
        private void Finish(bool launch)
        {
            if (launch)
            {
                string dir = ResolveInstalledDir();
                string exe = Path.Combine(dir, "Gwen的串流助手.exe");
                SetupLog("launch requested: dir=" + dir + " exeExists=" + File.Exists(exe) + " elevated=" + IsElevated());
                if (!File.Exists(exe))
                {
                    ShowLaunchFailure("找不到已安装的程序：" + exe + "（点这里打开安装日志）");
                }
                else
                {
                    bool ok = TryLaunch(exe, dir);
                    SetupLog("launch result=" + ok);
                    if (!ok)
                    {
                        ShowLaunchFailure("启动软件失败（点这里打开安装日志）。也可以双击桌面的「Gwen的串流助手」快捷方式打开。");
                    }
                }
            }
            Close();
        }

        private static string SetupLaunchLogPath()
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Gwen");
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "setup-launch.log");
            }
            catch
            {
                return Path.Combine(Path.GetTempPath(), "gwen-setup-launch.log");
            }
        }

        private static void SetupLog(string message)
        {
            try
            {
                File.AppendAllText(SetupLaunchLogPath(), "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + message + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {
            }
        }

        /// <summary>用 explorer 拉起程序（即使安装器是管理员身份，软件也会以普通权限运行）。</summary>
        private bool TryLaunch(string exe, string dir)
        {
            // 1) explorer.exe "路径"：最稳，且从提权上下文启动也能回到普通权限。
            try
            {
                var shell = new ProcessStartInfo();
                shell.FileName = "explorer.exe";
                shell.Arguments = "\"" + exe + "\"";
                shell.UseShellExecute = true;
                Process.Start(shell);
                SetupLog("launched via explorer");
                System.Threading.Thread.Sleep(1200);
                if (IsAppRunning()) return true;
            }
            catch (Exception ex)
            {
                SetupLog("explorer launch failed: " + ex.Message);
            }

            // 2) 直接启动（普通权限下通常也没问题）。
            try
            {
                var info = new ProcessStartInfo();
                info.FileName = exe;
                info.WorkingDirectory = dir;
                info.UseShellExecute = true;
                Process.Start(info);
                SetupLog("launched directly");
                System.Threading.Thread.Sleep(1200);
                if (IsAppRunning()) return true;
            }
            catch (Exception ex)
            {
                SetupLog("direct launch failed: " + ex.Message);
            }

            // 3) 再试一次 explorer（软件已在托盘里时，新实例会广播激活；两种都会成功）。
            try
            {
                var shell2 = new ProcessStartInfo();
                shell2.FileName = "explorer.exe";
                shell2.Arguments = "\"" + exe + "\"";
                shell2.UseShellExecute = true;
                Process.Start(shell2);
                SetupLog("retried via explorer");
                System.Threading.Thread.Sleep(1500);
                return IsAppRunning();
            }
            catch (Exception ex)
            {
                SetupLog("retry launch failed: " + ex.Message);
                return false;
            }
        }

        private static bool IsAppRunning()
        {
            try
            {
                return Process.GetProcessesByName("Gwen的串流助手").Length > 0;
            }
            catch
            {
                return false;
            }
        }

        private void ShowLaunchFailure(string message)
        {
            try
            {
                if (_failureLink != null)
                {
                    _failureLink.Text = message;
                    _failureLink.Visibility = Visibility.Visible;
                }
            }
            catch
            {
            }
        }

        /// <summary>安装目录以安装日志里最后一次 target= 为准（用户级安装、自选目录都能对上）。</summary>
        private string ResolveInstalledDir()
        {
            try
            {
                string log = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Gwen", "install.log");
                if (File.Exists(log))
                {
                    string[] lines = File.ReadAllLines(log);
                    for (int i = lines.Length - 1; i >= 0; i--)
                    {
                        int index = lines[i].IndexOf("target=", StringComparison.Ordinal);
                        if (index < 0) continue;
                        string rest = lines[i].Substring(index + 7);
                        int cut = rest.IndexOf("  userScope=", StringComparison.Ordinal);
                        if (cut < 0) cut = rest.IndexOf("  admin=", StringComparison.Ordinal);
                        if (cut > 0) rest = rest.Substring(0, cut);
                        string dir = rest.Trim();
                        if (string.IsNullOrEmpty(dir)) continue;
                        if (File.Exists(Path.Combine(dir, "Gwen的串流助手.exe"))) return dir;
                    }
                }
            }
            catch
            {
            }
            return _targetDir;
        }

        private static bool IsElevated()
        {
            try
            {
                var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
                var principal = new System.Security.Principal.WindowsPrincipal(identity);
                return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            bool quiet = false;
            bool selftest = false;
            bool demo = false;
            string dir = "";
            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i] == null ? "" : args[i].TrimStart('-', '/').ToLowerInvariant();
                if (arg == "quiet") quiet = true;
                else if (arg == "selftest") selftest = true;
                else if (arg == "demo") demo = true;
                else if (arg == "dir" && i + 1 < args.Length)
                {
                    dir = args[i + 1];
                    i++;
                }
            }
            try
            {
                var app = new Application();
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                var window = new SetupWindow(dir, demo);
                if (quiet)
                {
                    int code = QuietInstall(window, dir);
                    app.Shutdown(code);
                    return;
                }
                window.Show();
                if (selftest)
                {
                    var timer = new DispatcherTimer();
                    timer.Interval = TimeSpan.FromSeconds(2);
                    timer.Tick += delegate
                    {
                        timer.Stop();
                        Environment.Exit(0);
                    };
                    timer.Start();
                }
                app.Run();
            }
            catch (Exception ex)
            {
                try
                {
                    File.AppendAllText(Path.Combine(Path.GetTempPath(), "gwen-setup-error.log"), ex.ToString());
                }
                catch
                {
                }
                Environment.Exit(1);
            }
        }

        private static int QuietInstall(SetupWindow window, string dir)
        {
            // 静默安装：目标可写时走用户级（不提权），受保护目录才提权；进度不需要 UI。
            try
            {
                string setupDir = AppDomain.CurrentDomain.BaseDirectory;
                string installScript = Path.Combine(setupDir, "install", "Install.ps1");
                if (!File.Exists(installScript)) return 2;
                string target = string.IsNullOrEmpty(dir) ? SetupWindow.DefaultInstallDir() : dir;
                if (SetupWindow.IsWritableDirectory(target))
                {
                    var info = new ProcessStartInfo();
                    info.FileName = "powershell.exe";
                    info.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + installScript + "\" -UserScope -TargetDir \"" + target + "\"";
                    info.UseShellExecute = false;
                    info.CreateNoWindow = true;
                    info.RedirectStandardOutput = true;
                    info.RedirectStandardError = true;
                    using (var process = Process.Start(info))
                    {
                        if (process == null) return 1;
                        process.StandardOutput.ReadToEnd();
                        process.StandardError.ReadToEnd();
                        process.WaitForExit();
                        return process.ExitCode;
                    }
                }
                string wrapper = Path.Combine(Path.GetTempPath(), "gwen-setup-run.ps1");
                var text = new StringBuilder();
                text.AppendLine("$ErrorActionPreference = 'Continue'");
                text.AppendLine("$log = Join-Path $env:TEMP 'gwen-setup.log'");
                text.AppendLine("try { & '" + installScript.Replace("'", "''") + "' -TargetDir '" + target.Replace("'", "''") + "' *>> $log } catch { $_ | Out-String | Add-Content $log }");
                text.AppendLine("$code = 0");
                text.AppendLine("if ($LASTEXITCODE -ne $null) { $code = $LASTEXITCODE }");
                text.AppendLine("Add-Content $log (\"GWEN_EXIT=\" + $code)");
                File.WriteAllText(wrapper, text.ToString(), new UTF8Encoding(true));
                var elevated = new ProcessStartInfo();
                elevated.FileName = "powershell.exe";
                elevated.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + wrapper + "\"";
                elevated.UseShellExecute = true;
                elevated.Verb = "runas";
                elevated.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(elevated);
                string log = Path.Combine(Path.GetTempPath(), "gwen-setup.log");
                for (int i = 0; i < 300; i++)
                {
                    Thread.Sleep(1000);
                    if (!File.Exists(log)) continue;
                    string content;
                    try
                    {
                        using (var stream = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        using (var reader = new StreamReader(stream, Encoding.UTF8))
                        {
                            content = reader.ReadToEnd();
                        }
                    }
                    catch
                    {
                        continue;
                    }
                    int index = content.LastIndexOf("GWEN_EXIT=", StringComparison.Ordinal);
                    if (index >= 0)
                    {
                        string tail = content.Substring(index + 10).Trim();
                        return tail.StartsWith("0") ? 0 : 1;
                    }
                }
                return 3;
            }
            catch
            {
                return 1;
            }
        }    }
}
