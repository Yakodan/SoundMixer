using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SoundMixer.App.Views;

/// <summary>
/// Прозрачное окно-призрак, следующее за курсором во время перетаскивания.
/// Показывает эмодзи перетаскиваемого клипа в полупрозрачной карточке.
/// </summary>
public class DragGhostWindow : Window
{
    public DragGhostWindow(string emoji)
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        ShowInTaskbar = false;
        Background = Brushes.Transparent;
        Topmost = true;
        IsHitTestVisible = false;
        Width = 80;
        Height = 80;
        ShowActivated = false;

        var border = new Border
        {
            Background = new SolidColorBrush(Color.FromArgb(140, 108, 99, 255)),
            CornerRadius = new CornerRadius(12),
            Width = 64,
            Height = 64,
            Opacity = 0.85,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        border.Child = new TextBlock
        {
            Text = emoji,
            FontSize = 30,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        Content = border;
    }

    /// <summary>
    /// Обновить позицию окна по физическим экранным координатам курсора.
    /// Конвертирует физические пиксели (от Win32 GetCursorPos) в WPF DIP,
    /// чтобы призрак точно следовал за курсором при любом DPI-масштабировании.
    /// </summary>
    public void UpdatePosition(Point physicalPoint)
    {
        var source = PresentationSource.FromVisual(Application.Current.MainWindow);
        double dpiX = 1.0, dpiY = 1.0;
        if (source?.CompositionTarget != null)
        {
            dpiX = source.CompositionTarget.TransformToDevice.M11;
            dpiY = source.CompositionTarget.TransformToDevice.M22;
        }

        Left = physicalPoint.X / dpiX - Width / 2;
        Top = physicalPoint.Y / dpiY - Height / 2 - 8;
    }
}
