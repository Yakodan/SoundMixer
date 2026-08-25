using Hardcodet.Wpf.TaskbarNotification;
using Microsoft.Win32;
using SoundMixer.App.Helpers;
using SoundMixer.App.Localization;
using SoundMixer.App.ViewModels;
using SoundMixer.App.Views;
using SoundMixer.Core.Audio;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;

namespace SoundMixer.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly GlobalHotKeyManager _hotKeyManager;
    private TaskbarIcon? _trayIcon;
    private OverlayWindow? _overlayWindow;
    private bool _isExiting = false;
    private AudioEngine _engine => _viewModel.Engine;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        _hotKeyManager = new GlobalHotKeyManager();
        DataContext = _viewModel;

        _viewModel.TrimClipRequested += OnTrimClipRequested;

        Loaded += OnWindowLoaded;
        Closing += OnWindowClosing;
    }

    private void OpenClipSettings_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement el) return;
        if (el.Tag is not SoundClipViewModel clipVm) return;

        var settingsWin = new ClipSettingsWindow(clipVm, _hotKeyManager, ResolveClipName) { Owner = this };
        if (settingsWin.ShowDialog() == true)
        {
            if (settingsWin.WasDeleted)
            {
                _viewModel.RemoveSoundClipCommand.Execute(clipVm.Id);
                return;
            }

            if (settingsWin.WasSaved)
            {
                // Перерегистрируем хоткей
                _hotKeyManager.Unregister(clipVm.Id);
                if (!string.IsNullOrEmpty(clipVm.HotKeyRaw))
                {
                    var clipId = clipVm.Id;
                    var ok = _hotKeyManager.TryRegister(clipId, clipVm.HotKeyRaw, () =>
                    {
                        Dispatcher.BeginInvoke(() => _viewModel.Engine.Soundboard.ToggleClip(clipId));
                    }, out var failureKind);
                    clipVm.HotKeyConflict = !ok;
                    if (!ok && failureKind == GlobalHotKeyManager.HotKeyConflictKind.OsTaken)
                    {
                        ShowHotKeyRegistrationFailures(new[] { LocalizationManager.Instance.Format("HotKey.OsTaken", clipVm.HotKeyRaw) });
                    }
                }
                else
                {
                    clipVm.HotKeyConflict = false;
                }
                clipVm.RefreshHotKeyTag();

                _viewModel.ForceSave();
            }

            if (settingsWin.WantsTrim)
            {
                OnTrimClipRequested(null, clipVm);
            }

            if (settingsWin.WantsExport)
            {
                _viewModel.ExportClipCommand.Execute(clipVm.Id);
            }
        }
    }

    // ==================== ОВЕРЛЕЙ ====================

    private void ToggleOverlay_Click(object sender, RoutedEventArgs e) => ToggleOverlay();

    private void ShowHelp_Click(object sender, RoutedEventArgs e)
    {
        var help = new HelpWindow { Owner = this };
        help.ShowDialog();
    }

    private void ShowAbout_Click(object sender, RoutedEventArgs e)
    {
        var about = new AboutWindow { Owner = this };
        about.ShowDialog();
    }

    private void ToggleOverlay()
    {
        if (_overlayWindow == null || !_overlayWindow.IsVisible)
            ShowOverlay();
        else
            _overlayWindow.Hide();
    }

    private void ShowOverlay()
    {
        if (_overlayWindow == null)
        {
            _overlayWindow = new OverlayWindow(_viewModel) { Owner = null };
            // Позиция по умолчанию — нижний правый угол экрана
            var screen = SystemParameters.WorkArea;
            _overlayWindow.Left = screen.Right - _overlayWindow.Width - 20;
            _overlayWindow.Top = screen.Bottom - _overlayWindow.Height - 20;
        }
        _overlayWindow.Show();
        _viewModel.ShowStatus("Msg.OverlayShown");
    }

    // ==================== DRAG & DROP с превью ====================

    private SoundClipViewModel? _draggedClip;
    private DragGhostWindow? _dragGhost;

    private void Card_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed) return;
        if (sender is not FrameworkElement el) return;
        if (el.Tag is not SoundClipViewModel clipVm) return;
        if (_draggedClip != null) return;

        _draggedClip = clipVm;
        clipVm.IsDragging = true;

        // Показываем призрак под курсором
        _dragGhost = new DragGhostWindow(clipVm.Emoji);
        _dragGhost.UpdatePosition(PointToScreen(e.GetPosition(this)));
        _dragGhost.Show();

        // Подписываемся на GiveFeedback для обновления позиции призрака
        el.GiveFeedback += Card_GiveFeedback;

        var data = new DataObject("SoundClipVM", clipVm);
        DragDrop.DoDragDrop(el, data, DragDropEffects.Move);

        // После завершения перетаскивания — убираем призрак
        el.GiveFeedback -= Card_GiveFeedback;
        _dragGhost?.Close();
        _dragGhost = null;

        ClearDropIndicators();
        if (_draggedClip != null)
        {
            _draggedClip.IsDragging = false;
            _draggedClip = null;
        }
    }

    private void Card_GiveFeedback(object sender, GiveFeedbackEventArgs e)
    {
        if (_dragGhost != null)
        {
            var pos = Win32GetCursorPos();
            _dragGhost.UpdatePosition(pos);
            _dragGhost.Topmost = true;
        }
        e.UseDefaultCursors = false;
        e.Handled = true;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct POINT { public int X; public int Y; }

    private static Point Win32GetCursorPos()
    {
        GetCursorPos(out POINT p);
        return new Point(p.X, p.Y);
    }

    private void SoundboardPanel_DragOver(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent("SoundClipVM") || _draggedClip == null)
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;
            return;
        }
        e.Effects = DragDropEffects.Move;
        UpdateDropIndicator(e.GetPosition(SoundClipsList));
        e.Handled = true;
    }

    private void SoundboardPanel_DragLeave(object sender, DragEventArgs e) => ClearDropIndicators();

    private void SoundboardPanel_Drop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent("SoundClipVM") || _draggedClip == null) { ClearDropIndicators(); return; }

        var pos = e.GetPosition(SoundClipsList);
        int targetIndex = GetDropIndex(pos);

        int sourceIndex = _viewModel.SoundClips.IndexOf(_draggedClip);
        ClearDropIndicators();
        if (sourceIndex < 0) return;

        if (sourceIndex < targetIndex) targetIndex--;
        targetIndex = Math.Clamp(targetIndex, 0, _viewModel.SoundClips.Count - 1);
        if (sourceIndex == targetIndex) return;

        _viewModel.SoundClips.Move(sourceIndex, targetIndex);
        _viewModel.ForceSave();
    }

    private void UpdateDropIndicator(Point position)
    {
        var generator = SoundClipsList.ItemContainerGenerator;
        int count = _viewModel.SoundClips.Count;
        int bestIndex = -1;
        double bestDist = double.MaxValue;
        bool beforeCard = true;

        for (int i = 0; i < count; i++)
        {
            if (generator.ContainerFromIndex(i) is not FrameworkElement container) continue;
            try
            {
                var transform = container.TransformToVisual(SoundClipsList);
                var center = transform.Transform(new Point(container.ActualWidth / 2, container.ActualHeight / 2));
                double dx = center.X - position.X;
                double dy = center.Y - position.Y;
                double dist = dx * dx + dy * dy;
                if (dist < bestDist) { bestDist = dist; bestIndex = i; beforeCard = position.X < center.X; }
            }
            catch { }
        }

        ClearDropIndicators();
        if (bestIndex >= 0 && bestIndex < count)
        {
            var target = _viewModel.SoundClips[bestIndex];
            if (target == _draggedClip) return;
            if (beforeCard) target.IsDropTargetBefore = true;
            else target.IsDropTargetAfter = true;
        }
    }

    private void ClearDropIndicators()
    {
        foreach (var clip in _viewModel.SoundClips)
        { clip.IsDropTargetBefore = false; clip.IsDropTargetAfter = false; }
    }

    /// <summary>
    /// Вычисляет индекс вставки по позиции курсора: находит ближайшую карточку
    /// и определяет, вставлять перед ней (i) или после (i+1).
    /// </summary>
    private int GetDropIndex(Point position)
    {
        var generator = SoundClipsList.ItemContainerGenerator;
        int count = _viewModel.SoundClips.Count;
        if (count == 0) return 0;

        int bestIndex = count;
        double bestDist = double.MaxValue;

        for (int i = 0; i < count; i++)
        {
            if (generator.ContainerFromIndex(i) is not FrameworkElement container) continue;
            try
            {
                var transform = container.TransformToVisual(SoundClipsList);
                var center = transform.Transform(new Point(container.ActualWidth / 2, container.ActualHeight / 2));
                double dx = center.X - position.X;
                double dy = center.Y - position.Y;
                double dist = dx * dx + dy * dy;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestIndex = position.X < center.X ? i : i + 1;
                }
            }
            catch { }
        }

        return Math.Clamp(bestIndex, 0, count);
    }

    private void OnTrimClipRequested(object? sender, SoundClipViewModel clipVm)
    {
        var editor = new TrimEditorWindow(clipVm.Clip) { Owner = this };
        if (editor.ShowDialog() == true && editor.Applied)
        {
            clipVm.Clip.SetTrim(editor.ResultTrimStart, editor.ResultTrimEnd);
            clipVm.RefreshTrimInfo();
            _viewModel.ForceSave();
            _viewModel.ShowStatus("Msg.TrimApplied", clipVm.EffectiveName);
        }
    }

    private void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        _hotKeyManager.Initialize(this);
        RegisterAllHotKeys();
        InitializeTrayIcon();

        // 挂接主窗口消息钩子：处理新实例发来的「显示窗口」自定义消息
        // （避免跨进程 ShowWindow 恢复隐藏窗口导致渲染未恢复 → 黑窗）
        var helper = new WindowInteropHelper(this);
        _windowSource = HwndSource.FromHwnd(helper.Handle);
        _windowSource?.AddHook(WindowMessageHook);

        // 延迟检查虚拟声卡（等启动加载界面关闭、主窗渲染后再提示）
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(CheckVirtualCableOnce));
    }

    private bool _virtualCableChecked;
    private HwndSource? _windowSource;

    /// <summary>
    /// 检测系统是否安装 VB-Cable 虚拟声卡；缺失则提示并引导运行官方安装程序（仅提示一次）。
    /// </summary>
    private void CheckVirtualCableOnce()
    {
        if (_virtualCableChecked) return;
        _virtualCableChecked = true;

        if (VirtualCableHelper.IsInstalled(_viewModel.Engine.DeviceManager))
            return;

        var loc = LocalizationManager.Instance;
        var result = MessageBox.Show(loc["Driver.NoCableBody"], loc["Driver.NoCableTitle"],
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result == MessageBoxResult.Yes)
            LaunchVirtualCableInstaller();
    }

    /// <summary>解压随包驱动并提权运行官方安装程序（VB-Cable Setup）。</summary>
    private void LaunchVirtualCableInstaller()
    {
        var zipPath = Path.Combine(AppContext.BaseDirectory, VirtualCableHelper.DriverPackFileName);
        var setup = VirtualCableHelper.ExtractDriverPack(zipPath);
        var loc = LocalizationManager.Instance;
        if (setup == null)
        {
            MessageBox.Show(loc["Driver.ZipMissing"], loc["Driver.NoCableTitle"], MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        bool launched = VirtualCableHelper.LaunchInstaller(setup);
        MessageBox.Show(
            launched ? loc["Driver.InstallLaunched"] : loc["Driver.LaunchFailed"],
            loc["Driver.NoCableTitle"], MessageBoxButton.OK,
            launched ? MessageBoxImage.Information : MessageBoxImage.Warning);
    }

    /// <summary>处理自定义窗口消息：新实例请求显示主窗口。</summary>
    private IntPtr WindowMessageHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == App.ActivateWindowMessage)
        {
            ShowFromTray();
            handled = true;
        }
        return IntPtr.Zero;
    }

    private void InitializeTrayIcon()
    {
        var loc = LocalizationManager.Instance;
        var contextMenu = new ContextMenu();

        var showItem = new MenuItem { Header = loc["Tray.ShowWindow"] };
        showItem.Click += (s, e) => ShowFromTray();

        var overlayItem = new MenuItem { Header = loc["Tray.Overlay"], IsCheckable = true };
        overlayItem.Click += (s, e) =>
        {
            if (overlayItem.IsChecked) ShowOverlay();
            else _overlayWindow?.Hide();
        };

        var startStopItem = new MenuItem { Header = loc["Tray.StartStop"] };
        startStopItem.Click += (s, e) => _viewModel.StartStopCommand.Execute(null);

        var autoStartItem = new MenuItem
        {
            Header = loc["Tray.AutoStart"],
            IsCheckable = true,
            IsChecked = IsInStartup()
        };
        autoStartItem.Click += (s, e) => ToggleAutoStart(autoStartItem.IsChecked);

        var exitItem = new MenuItem { Header = loc["Tray.Exit"] };
        exitItem.Click += (s, e) => ExitApplication();

        var helpItem = new MenuItem { Header = loc["Tray.Help"] };
        helpItem.Click += (s, e) => ShowHelp_Click(this, e);

        contextMenu.Items.Add(showItem);
        contextMenu.Items.Add(overlayItem);
        contextMenu.Items.Add(startStopItem);
        contextMenu.Items.Add(new Separator());
        contextMenu.Items.Add(autoStartItem);
        contextMenu.Items.Add(new Separator());
        contextMenu.Items.Add(helpItem);
        contextMenu.Items.Add(new Separator());
        contextMenu.Items.Add(exitItem);

        _trayIcon = new TaskbarIcon
        {
            ToolTipText = "SoundMixer Pro",
            ContextMenu = contextMenu,
            Visibility = Visibility.Visible
        };

        try
        {
            var iconUri = new Uri("pack://application:,,,/Resources/Icons/app.ico");
            var iconStream = Application.GetResourceStream(iconUri)?.Stream;
            if (iconStream != null)
                _trayIcon.Icon = new System.Drawing.Icon(iconStream);
        }
        catch
        {
            _trayIcon.Icon = System.Drawing.SystemIcons.Application;
        }

        _trayIcon.TrayMouseDoubleClick += (s, e) => ShowFromTray();
    }

    private void OnWindowClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_isExiting) return;

        if (_viewModel.CloseBehavior == "exit")
        {
            // 设置「直接退出」：保存设置并允许关闭（资源释放在 OnClosed）
            _isExiting = true;
            try { _viewModel.ForceSave(); } catch { }
            return; // 不取消关闭
        }

        // 默认「隐藏到托盘」：取消关闭并隐藏（窗口保持存活，可从托盘恢复）
        e.Cancel = true;
        Hide();
    }

    private void ShowFromTray()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
        Focus();
    }

    private void ExitApplication()
    {
        _isExiting = true;

        // 1. Сначала сохраняем
        try
        {
            _viewModel.ForceSave();
            System.Diagnostics.Debug.WriteLine("[Exit] Settings saved");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Exit] Save error: {ex.Message}");
        }

        // 2. Потом освобождаем ресурсы
        _hotKeyManager.Dispose();
        _overlayWindow?.Close();
        _trayIcon?.Dispose();
        _viewModel.Dispose();

        // 3. Закрываем
        Application.Current.Shutdown();
    }

    // ==================== AUTO START ====================

    private const string AppRegistryName = "SoundMixerPro";

    private static bool IsInStartup()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false);
            return key?.GetValue(AppRegistryName) != null;
        }
        catch { return false; }
    }

    private static void ToggleAutoStart(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
            if (key == null) return;

            if (enable)
            {
                var exePath = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exePath))
                    key.SetValue(AppRegistryName, $"\"{exePath}\" --minimized");
            }
            else
            {
                key.DeleteValue(AppRegistryName, false);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(LocalizationManager.Instance.Format("Msg.Error", ex.Message));
        }
    }

    // ==================== HOT KEYS ====================

    private const string EngineKeyId = "__engine__";
    private const string StopAllKeyId = "__stopall__";

    private void RegisterAllHotKeys()
    {
        _hotKeyManager.UnregisterAll();
        var failures = new List<string>();

        foreach (var clipVm in _viewModel.SoundClips)
        {
            if (!string.IsNullOrEmpty(clipVm.HotKeyRaw))
            {
                var clipId = clipVm.Id;
                var ok = _hotKeyManager.TryRegister(clipId, clipVm.HotKeyRaw, () =>
                {
                    Dispatcher.BeginInvoke(() => _viewModel.Engine.Soundboard.ToggleClip(clipId));
                }, out var kind);
                if (!ok)
                {
                    clipVm.HotKeyConflict = true;
                    if (kind == GlobalHotKeyManager.HotKeyConflictKind.OsTaken)
                    {
                        failures.Add(LocalizationManager.Instance.Format("HotKey.OsTaken", clipVm.HotKeyRaw));
                    }
                }
                else
                {
                    clipVm.HotKeyConflict = false;
                }
                clipVm.RefreshHotKeyTag();
            }
            else
            {
                clipVm.HotKeyConflict = false;
                clipVm.RefreshHotKeyTag();
            }
        }

        // Глобальные хоткеи движка и стоп-всех
        if (!RegisterGlobalHotKey(EngineKeyId, _viewModel.Engine.Settings.EngineHotKey,
            () => Dispatcher.BeginInvoke(() => _viewModel.StartStopCommand.Execute(null))))
        {
            if (!string.IsNullOrEmpty(_viewModel.Engine.Settings.EngineHotKey))
                failures.Add(LocalizationManager.Instance.Format("HotKey.OsTaken", _viewModel.Engine.Settings.EngineHotKey));
        }
        if (!RegisterGlobalHotKey(StopAllKeyId, _viewModel.Engine.Settings.StopAllHotKey,
            () => Dispatcher.BeginInvoke(() => _viewModel.StopAllClipsCommand.Execute(null))))
        {
            if (!string.IsNullOrEmpty(_viewModel.Engine.Settings.StopAllHotKey))
                failures.Add(LocalizationManager.Instance.Format("HotKey.OsTaken", _viewModel.Engine.Settings.StopAllHotKey));
        }

        var none = LocalizationManager.Instance["Common.None"];
        EngineKeyBox.Text = _viewModel.Engine.Settings.EngineHotKey ?? none;
        StopAllKeyBox.Text = _viewModel.Engine.Settings.StopAllHotKey ?? none;

        if (failures.Count > 0)
            ShowHotKeyRegistrationFailures(failures);
    }

    private bool RegisterGlobalHotKey(string id, string? hotKey, Action callback)
    {
        if (string.IsNullOrEmpty(hotKey)) return true;
        _hotKeyManager.Unregister(id);
        return _hotKeyManager.Register(id, hotKey, callback);
    }

    /// <summary>clipId → 片段显示名（用于冲突提示）。</summary>
    private string? ResolveClipName(string clipId)
        => _viewModel.SoundClips.FirstOrDefault(c => c.Id == clipId)?.EffectiveName;

    /// <summary>弹窗列出注册失败的快捷键（系统/他程序占用）。</summary>
    private void ShowHotKeyRegistrationFailures(IEnumerable<string> failures)
    {
        var loc = LocalizationManager.Instance;
        var list = string.Join("\n", failures.Distinct());
        MessageBox.Show(loc.Format("HotKey.RegisterFailuresBody", list), loc["HotKey.RegisterFailuresTitle"],
            MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void EngineKeyBox_GotFocus(object sender, RoutedEventArgs e) => EngineKeyBox.Text = LocalizationManager.Instance["Main.HotkeyPlaceholder"];

    private void EngineKeyBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        e.Handled = true;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (IsModifierKey(key)) return;
        if (key == Key.Escape) { EngineKeyBox.Text = _viewModel.Engine.Settings.EngineHotKey ?? LocalizationManager.Instance["Common.None"]; Keyboard.ClearFocus(); return; }

        string hotKey = GlobalHotKeyManager.KeyEventToString(e);
        if (!string.IsNullOrEmpty(hotKey))
        {
            _hotKeyManager.Unregister(EngineKeyId);
            _viewModel.Engine.Settings.EngineHotKey = hotKey;
            EngineKeyBox.Text = hotKey;
            bool ok = RegisterGlobalHotKey(EngineKeyId, hotKey,
                () => Dispatcher.BeginInvoke(() => _viewModel.StartStopCommand.Execute(null)));
            _viewModel.ForceSave();
            if (ok)
                _viewModel.ShowStatus("Msg.EngineHotkey", hotKey);
            else
                _viewModel.ShowStatus("HotKey.OsTaken", hotKey);
        }
        Keyboard.ClearFocus();
    }

    private void ClearEngineKey_Click(object sender, RoutedEventArgs e)
    {
        _hotKeyManager.Unregister(EngineKeyId);
        _viewModel.Engine.Settings.EngineHotKey = null;
        EngineKeyBox.Text = LocalizationManager.Instance["Common.None"];
        _viewModel.ForceSave();
    }

    private void StopAllKeyBox_GotFocus(object sender, RoutedEventArgs e) => StopAllKeyBox.Text = LocalizationManager.Instance["Main.HotkeyPlaceholder"];

    private void StopAllKeyBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        e.Handled = true;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (IsModifierKey(key)) return;
        if (key == Key.Escape) { StopAllKeyBox.Text = _viewModel.Engine.Settings.StopAllHotKey ?? LocalizationManager.Instance["Common.None"]; Keyboard.ClearFocus(); return; }

        string hotKey = GlobalHotKeyManager.KeyEventToString(e);
        if (!string.IsNullOrEmpty(hotKey))
        {
            _hotKeyManager.Unregister(StopAllKeyId);
            _viewModel.Engine.Settings.StopAllHotKey = hotKey;
            StopAllKeyBox.Text = hotKey;
            bool ok = RegisterGlobalHotKey(StopAllKeyId, hotKey,
                () => Dispatcher.BeginInvoke(() => _viewModel.StopAllClipsCommand.Execute(null)));
            _viewModel.ForceSave();
            if (ok)
                _viewModel.ShowStatus("Msg.StopAllHotkey", hotKey);
            else
                _viewModel.ShowStatus("HotKey.OsTaken", hotKey);
        }
        Keyboard.ClearFocus();
    }

    private void ClearStopAllKey_Click(object sender, RoutedEventArgs e)
    {
        _hotKeyManager.Unregister(StopAllKeyId);
        _viewModel.Engine.Settings.StopAllHotKey = null;
        StopAllKeyBox.Text = LocalizationManager.Instance["Common.None"];
        _viewModel.ForceSave();
    }

    private static bool IsModifierKey(Key key) =>
        key == Key.LeftCtrl || key == Key.RightCtrl ||
        key == Key.LeftAlt || key == Key.RightAlt ||
        key == Key.LeftShift || key == Key.RightShift ||
        key == Key.LWin || key == Key.RWin;

    protected override void OnClosed(EventArgs e)
    {
        if (!_isExiting)
        {
            // Если OnClosed вызвался без ExitApplication (например Alt+F4 дважды)
            try { _viewModel.ForceSave(); } catch { }
        }
        _windowSource?.RemoveHook(WindowMessageHook);
        _hotKeyManager.Dispose();
        _trayIcon?.Dispose();
        _viewModel.Dispose();
        base.OnClosed(e);
    }
}
