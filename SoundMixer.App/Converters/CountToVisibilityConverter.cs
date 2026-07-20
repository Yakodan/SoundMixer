using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SoundMixer.App.Converters;

/// <summary>
/// Конвертер для пустых состояний: по умолчанию ВИДЕН когда коллекция ПУСТА (count == 0).
/// Параметр "invert" — наоборот (виден когда есть элементы).
/// </summary>
public class CountToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool hasItems = value is int n && n > 0;
        bool invert = parameter?.ToString() == "invert";
        if (invert)
            return hasItems ? Visibility.Visible : Visibility.Collapsed;
        return hasItems ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
