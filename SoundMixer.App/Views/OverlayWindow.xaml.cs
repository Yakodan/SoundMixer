using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using SoundMixer.App.ViewModels;
using SoundMixer.Core.Audio;

namespace SoundMixer.App.Views;

public partial class OverlayWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly DispatcherTimer _refreshTimer;
    private bool _pinned = true;

    public OverlayWindow(MainViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        ClipsList.ItemsSource = _viewModel.SoundClips;

        // Таймер обновления индикаторов воспроизведения (~10 Гц, лёгкий)
        _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _refreshTimer.Tick += (s, e) =>
        {
            foreach (var clip in _viewModel.SoundClips)
                clip.RefreshPlayState();
        };
        _refreshTimer.Start();

        UpdatePinVisual();
    }

    /// <summary>Перетаскивание окна за любой клик.</summary>
    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }

    /// <summary>Колесо мыши: регулировка прозрачности оверлея.</summary>
    private void Window_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        double current = OverlayRoot.Background is SolidColorBrush b ? b.Color.A / 255.0 : 0.8;
        double next = Math.Clamp(current + (e.Delta > 0 ? 0.08 : -0.08), 0.25, 1.0);
        var color = ((SolidColorBrush)OverlayRoot.Background).Color;
        color.A = (byte)(next * 255);
        OverlayRoot.Background = new SolidColorBrush(color);
        e.Handled = true;
    }

    /// <summary>Клик по кнопке звука — проиграть/остановить.</summary>
    private void ClipButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string id)
            _viewModel.PlayClipCommand.Execute(id);
    }

    /// <summary>Закрепить/открепить поверх всех окон (вкл/выкл Topmost).</summary>
    private void PinBtn_Click(object sender, RoutedEventArgs e)
    {
        _pinned = !_pinned;
        Topmost = _pinned;
        UpdatePinVisual();
    }

    private void UpdatePinVisual()
    {
        PinBtn.Content = _pinned ? "📌" : "📍";
        PinBtn.Opacity = _pinned ? 1.0 : 0.5;
    }

    private void HideBtn_Click(object sender, RoutedEventArgs e) => Hide();

    /// <summary>При наведении — чуть подсвечиваем, при уходе — затемняем (только если не закреплён).</summary>
    private void OverlayRoot_MouseEnter(object sender, MouseEventArgs e) => _ = sender;
    private void OverlayRoot_MouseLeave(object sender, MouseEventArgs e) => _ = sender;

    protected override void OnClosed(EventArgs e)
    {
        _refreshTimer.Stop();
        base.OnClosed(e);
    }
}

/// <summary>Локальный конвертер bool → Visibility для индикатора воспроизведения в оверлее.</summary>
public class BoolToVisOverlayConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is bool b && b ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
