using SoundMixer.App.Localization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace SoundMixer.App;

public partial class App : Application
{
    /// <summary>崩溃日志路径（运行时数据目录，不进 git）。</summary>
    private static string CrashLogPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SoundMixer", "crash.log");

    protected override void OnStartup(StartupEventArgs e)
    {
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

        base.OnStartup(e);

        bool startMinimized = false;
        foreach (var arg in e.Args)
        {
            if (arg.Equals("--minimized", StringComparison.OrdinalIgnoreCase))
            {
                startMinimized = true;
                break;
            }
        }

        var window = new MainWindow();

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
    }

    /// <summary>安全获取本地化单例；静态初始化异常时返回 null（避免二次崩溃）。</summary>
    private static LocalizationManager? SafeLoc()
    {
        try { return LocalizationManager.Instance; }
        catch { return null; }
    }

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
