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

    /// <summary>更新加载详情行（如「已加载 N 个声音片段」）。</summary>
    public void SetDetails(string text) => DetailsText.Text = text ?? "";

    /// <summary>设置版本号行（如 "Version 1.0.8"）。</summary>
    public void SetVersion(string text) => VersionText.Text = text ?? "";

    /// <summary>设置版权行（如 "© 2024-2026 Yakodan & D BOY · MIT"）。</summary>
    public void SetCopyright(string text) => CopyrightText.Text = text ?? "";

    /// <summary>
    /// 设置确定进度（0-100）：填充宽度与百分比文字平滑增长（0.25s 动画）。
    /// 必须在 UI 线程调用；非 UI 线程自动 BeginInvoke。
    /// </summary>
    public void SetProgress(double percent)
    {
        Action update = () =>
        {
            var pct = Math.Clamp(percent, 0, 100);
            double targetWidth = TrackGrid.ActualWidth <= 0 ? 0 : TrackGrid.ActualWidth * pct / 100.0;

            // 平滑增长填充宽度
            var wAnim = new System.Windows.Media.Animation.DoubleAnimation
            {
                To = targetWidth,
                Duration = TimeSpan.FromMilliseconds(250)
            };
            ProgressFill.BeginAnimation(System.Windows.Controls.Border.WidthProperty, wAnim);

            PercentText.Text = $"{(int)Math.Round(pct)}%";
        };

        if (Dispatcher.CheckAccess()) update();
        else Dispatcher.BeginInvoke(DispatcherPriority.Loaded, update);
    }
}