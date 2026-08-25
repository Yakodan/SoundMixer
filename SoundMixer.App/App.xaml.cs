using SoundMixer.App.Localization;
using SoundMixer.App.Views;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace SoundMixer.App;

public partial class App : Application
{
    /// <summary>单实例互斥体（命名互斥体跨进程唯一）。</summary>
    private Mutex? _singleInstanceMutex;

    /// <summary>主窗口标题（用于定位已有实例窗口）。</summary>
    private const string MainWindowTitle = "🎙 SoundMixer Pro";

    /// <summary>
    /// 跨进程「显示主窗口」自定义消息（RegisterWindowMessage 全系统唯一）。
    /// 新实例发此消息给已有实例，由旧实例用 WPF 托管方式 Show——避免跨进程
    /// ShowWindow(SW_RESTORE) 恢复隐藏窗口导致渲染未恢复出现全黑窗口。
    /// </summary>
    internal static readonly uint ActivateWindowMessage = RegisterWindowMessage("SoundMixerPro_ActivateWindow");

    /// <summary>崩溃日志路径（运行时数据目录，不进 git）。</summary>
    private static string CrashLogPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SoundMixer", "crash.log");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // ---------- 单实例 ----------
        // 若已有实例正在运行：激活其主窗口并退出本实例，不创建第二个窗口进程。
        bool createdNew;
        _singleInstanceMutex = new Mutex(true, @"Local\SoundMixerPro_SingleInstance", out createdNew);
        if (!createdNew)
        {
            ActivateExistingInstance();
            Shutdown();
            return;
        }
        // 实例退出时释放互斥体（进程结束也会自动释放，规范起见显式释放）
        Exit += (s, a) => { try { _singleInstanceMutex?.ReleaseMutex(); } catch { } };

        // 最先挂接 UI 线程异常处理器，确保任何启动期异常都能捕获
        DispatcherUnhandledException += (s, args) =>
        {
            WriteCrash("UI", args.Exception);
            var loc = SafeLoc();
            MessageBox.Show(
                (loc != null
                    ? loc["App.ErrorTitle"] + ":\n\n"
                    : "Error:\n\n") + args.Exception.Message + "\n\n" + args.Exception.StackTrace,
                loc != null ? loc["App.ErrorTitle"] : "SoundMixer Pro",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
        };

        InstallCrashLogger();

        // 启动时应用上次语言（默认中文）；失败时静默回退默认，不让程序崩
        try
        {
            LocalizationManager.Instance.SetLanguage(LanguageStore.Load());
        }
        catch (Exception ex)
        {
            WriteCrash("LANG-INIT", ex);
            try { LocalizationManager.Instance.SetLanguage("zh"); } catch { }
        }

        bool startMinimized = false;
        foreach (var arg in e.Args)
        {
            if (arg.Equals("--minimized", StringComparison.OrdinalIgnoreCase))
            {
                startMinimized = true;
                break;
            }
        }

        // 启动加载界面（确定性进度条：阶段推进并强制渲染，让用户看到增长过程）
        var loc = LocalizationManager.Instance;
        var splash = new SplashWindow();
        splash.SetSubtitle(loc["Splash.Subtitle"]);
        splash.SetVersion(loc.Format("Splash.Version", GetAppVersion()));
        splash.SetCopyright(loc["Splash.Copyright"]);
        splash.SetStatus(loc["Splash.Loading"]);
        splash.SetProgress(5);
        splash.Show();
        PumpRender();

        try
        {
            // 阶段推进：让进度条先平滑增长到 40%（期间 splash 可见并持续重绘）
            for (double p = 5; p <= 40; p += 5)
            {
                splash.SetProgress(p);
                PumpRender();
                Thread.Sleep(15); // 每档停留片刻，形成可见的增长过程
            }

            splash.SetStatus(loc["Splash.Initializing"]);
            var window = new MainWindow();
            // 主窗构造（音频引擎/声音加载）为阻塞耗时；完成后快速推到 100%
            splash.SetProgress(70);
            PumpRender();

            // 加载详情：已加载的声音片段数
            if (window.DataContext is SoundMixer.App.ViewModels.MainViewModel vm)
                splash.SetDetails(loc.Format("Splash.ClipsLoaded", vm.SoundClips.Count));

            splash.SetStatus(loc["Splash.Starting"]);
            splash.SetProgress(90);
            PumpRender();

            if (startMinimized)
            {
                window.WindowState = WindowState.Minimized;
                window.ShowActivated = false;
                window.Show();
                window.Hide();
            }
            else
            {
                window.Show();
            }

            splash.SetProgress(100);
            PumpRender();
        }
        finally
        {
            splash.Close();
        }
    }

    /// <summary>强制当前 Dispatcher 立即处理一次渲染（让 splash 进度条重绘）。</summary>
    private static void PumpRender()
    {
        Dispatcher.CurrentDispatcher.Invoke(new Action(() => { }), DispatcherPriority.Render);
    }

    /// <summary>安全获取本地化单例；静态初始化异常时返回 null（避免二次崩溃）。</summary>
    private static LocalizationManager? SafeLoc()
    {
        try { return LocalizationManager.Instance; }
        catch { return null; }
    }

    /// <summary>程序集版本号（如 "1.0.8"），异常时兜底 "1.0.0"。</summary>
    private static string GetAppVersion()
    {
        try
        {
            var v = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            return v == null ? "1.0.0" : $"{v.Major}.{v.Minor}.{v.Build}";
        }
        catch
        {
            return "1.0.0";
        }
    }

    // ==================== 单实例：激活已有窗口 ====================

    /// <summary>
    /// 已有实例正在运行时调用：找到其主窗口，恢复显示并置前台，
    /// 本（新）实例随即退出。
    /// </summary>
    private static void ActivateExistingInstance()
    {
        try
        {
            var hwnd = FindWindow(null, MainWindowTitle);
            if (hwnd == IntPtr.Zero)
            {
                // 兜底：枚举本程序已有进程，取第一个有主窗口的句柄
                var me = Process.GetCurrentProcess().ProcessName;
                foreach (var p in Process.GetProcessesByName(me))
                {
                    if (p.Id == Environment.ProcessId) continue;
                    if (p.MainWindowHandle != IntPtr.Zero) { hwnd = p.MainWindowHandle; break; }
                }
            }

            if (hwnd == IntPtr.Zero) return;

            // 发送自定义消息让已有实例用 WPF 托管方式显示窗口（跨进程 ShowWindow 会导致渲染未恢复→黑窗）
            SendMessage(hwnd, ActivateWindowMessage, IntPtr.Zero, IntPtr.Zero);
            SetForegroundWindow(hwnd);
            // 置顶一下再取消，让窗口醒目闪烁一次（仅在前台设置无效时）
            const uint SwpNoMoveNoSize = 0x0001 | 0x0002;
            SetWindowPos(hwnd, new IntPtr(-1), 0, 0, 0, 0, SwpNoMoveNoSize); // HWND_TOPMOST
            SetWindowPos(hwnd, new IntPtr(-2), 0, 0, 0, 0, SwpNoMoveNoSize); // HWND_NOTOPMOST
        }
        catch { }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern uint RegisterWindowMessage(string lpString);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    /// <summary>
    /// 捕获所有线程的未处理异常写入 %AppData%/SoundMixer/crash.log，
    /// 便于排查 UI 线程之外的崩溃（音频线程 / Task 等）。
    /// </summary>
    private void InstallCrashLogger()
    {
        AppDomain.CurrentDomain.UnhandledException += (s, args) =>
        {
            var ex = args.ExceptionObject as Exception;
            WriteCrash("APPDOMAIN", ex);
            MessageBox.Show(
                (ex?.ToString() ?? "Unknown error") + "\n\nIsTerminating: " + args.IsTerminating,
                "SoundMixer Pro",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        };

        TaskScheduler.UnobservedTaskException += (s, args) =>
        {
            WriteCrash("TASK", args.Exception);
            args.SetObserved();
        };
    }

    private static void WriteCrash(string kind, Exception? ex)
    {
        try
        {
            var dir = Path.GetDirectoryName(CrashLogPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.AppendAllText(CrashLogPath,
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{kind}] {ex}\n\n");
            // 双保险：%TEMP% 也写一份（某些环境下 AppData 不可写）
            var tmp = Path.Combine(Path.GetTempPath(), "SoundMixer_crash.log");
            File.AppendAllText(tmp,
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{kind}] {ex}\n\n");
        }
        catch { }
    }
}
