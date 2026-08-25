using System.Windows;
using System.Windows.Threading;

namespace SoundMixer.App.Views;

/// <summary>
/// 启动加载界面（最简）：logo + 标题 + 「正在加载…」。
/// App 启动时显示，主窗口就绪后关闭。
/// </summary>
public partial class SplashWindow : Window
{
    public SplashWindow()
    {
        InitializeComponent();
    }

    /// <summary>更新加载提示文案（必须在 UI 线程调用，自动 BeginInvoke 兜底）。</summary>
    public void SetStatus(string text)
    {
        if (Dispatcher.CheckAccess())
            StatusText.Text = text;
        else
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => StatusText.Text = text));
    }
}