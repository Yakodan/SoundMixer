using System.Windows;
using System.Windows.Threading;

namespace SoundMixer.App.Views;

/// <summary>
/// 启动加载界面：logo + 加载文案 + 无限进度条。
/// App 启动时显示，主窗口就绪后关闭。SetStatus 可在 UI 线程更新加载文案。
/// </summary>
public partial class SplashWindow : Window
{
    public SplashWindow()
    {
        InitializeComponent();
    }

    /// <summary>更新加载状态文案（必须在 UI 线程调用，自动 BeginInvoke 兜底）。</summary>
    public void SetStatus(string text)
    {
        if (Dispatcher.CheckAccess())
            StatusText.Text = text;
        else
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => StatusText.Text = text));
    }

    /// <summary>更新副标题文案（本地化后调用）。</summary>
    public void SetSubtitle(string text) => SubtitleText.Text = text;
}