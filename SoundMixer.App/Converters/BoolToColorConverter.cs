using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace SoundMixer.App.Converters;

/// <summary>
/// Цвет индикатора состояния: берётся из ресурсов активной темы.
/// Зелёный (PrimaryBrush) при работе, акцент (AccentBrush) при простое.
/// Раньше цвета были захардкожены и не менялись при смене темы.
/// </summary>
public class BoolToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool isRunning = value is bool b && b;
        string key = isRunning ? "PrimaryBrush" : "AccentBrush";

        if (Application.Current?.TryFindResource(key) is SolidColorBrush brush)
            return brush;

        // Фолбэк на случай отсутствия темы (например, в дизайнере)
        return isRunning
            ? new SolidColorBrush(Color.FromRgb(29, 185, 84))
            : new SolidColorBrush(Color.FromRgb(108, 99, 255));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
