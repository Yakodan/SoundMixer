using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using SoundMixer.App.Localization;

namespace SoundMixer.App.Views;

public partial class HelpWindow : Window
{
    public HelpWindow()
    {
        InitializeComponent();
        // Выбираем первый раздел ПОСЛЕ InitializeComponent, иначе SelectionChanged
        // сработает во время парсинга XAML, когда ContentPanel ещё не создан (краш).
        NavList.SelectedIndex = 0;
    }

    private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (NavList.SelectedItem is ListBoxItem item && item.Tag is string tag)
            ShowSection(tag);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    // ==================== КОНТЕНТ РАЗДЕЛОВ ====================

    private void ShowSection(string tag)
    {
        ContentPanel.Children.Clear();
        string key = tag switch
        {
            "start" => "Help.Section.Start",
            "audio" => "Help.Section.Audio",
            "soundboard" => "Help.Section.Soundboard",
            "effects" => "Help.Section.Effects",
            "dsp" => "Help.Section.Dsp",
            "overlay" => "Help.Section.Overlay",
            "hotkeys" => "Help.Section.Hotkeys",
            "themes" => "Help.Section.Themes",
            "faq" => "Help.Section.Faq",
            _ => "Help.Section.Start"
        };
        RenderMarkedText(LocalizationManager.Instance[key]);
    }

    /// <summary>
    /// 渲染「标记行」格式的帮助正文。每行以 #前缀§内容 开头：
    ///   #H1§ / #LEAD§ / #H2§ / #P§ / #TIP§ / #STEP§n§标题§描述
    /// </summary>
    private void RenderMarkedText(string marked)
    {
        foreach (var rawLine in marked.Split('\n'))
        {
            string line = rawLine.TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(line)) continue;

            int sep = line.IndexOf('§');
            if (sep <= 0) { ContentPanel.Children.Add(P(line)); continue; }

            string prefix = line.Substring(0, sep);
            string body = line.Substring(sep + 1);

            switch (prefix)
            {
                case "#H1": ContentPanel.Children.Add(H1(body)); break;
                case "#LEAD": ContentPanel.Children.Add(Lead(body)); break;
                case "#H2": ContentPanel.Children.Add(H2(body)); break;
                case "#P": ContentPanel.Children.Add(P(body)); break;
                case "#TIP": ContentPanel.Children.Add(Tip(body)); break;
                case "#STEP":
                    {
                        int s1 = body.IndexOf('§');
                        if (s1 > 0)
                        {
                            string num = body.Substring(0, s1);
                            string rest = body.Substring(s1 + 1);
                            int s2 = rest.IndexOf('§');
                            if (s2 > 0)
                            {
                                string title = rest.Substring(0, s2);
                                string desc = rest.Substring(s2 + 1);
                                if (int.TryParse(num, out int n))
                                    ContentPanel.Children.Add(Step(n, title, desc));
                            }
                        }
                        break;
                    }
                default: ContentPanel.Children.Add(P(body)); break;
            }
        }
    }

    // Вспомогательные методы для построения UI
    private TextBlock H1(string text) => new()
    {
        Text = text, FontSize = 20, FontWeight = FontWeights.Bold,
        Foreground = (Brush)FindResource("TextPrimary"),
        Margin = new Thickness(0, 0, 0, 6)
    };

    private TextBlock Lead(string text) => new()
    {
        Text = text, FontSize = 13,
        Foreground = (Brush)FindResource("TextSecondary"),
        Margin = new Thickness(0, 0, 0, 16), TextWrapping = TextWrapping.Wrap
    };

    private TextBlock H2(string text) => new()
    {
        Text = text, FontSize = 15, FontWeight = FontWeights.SemiBold,
        Foreground = (Brush)FindResource("TextPrimary"),
        Margin = new Thickness(0, 14, 0, 8)
    };

    private TextBlock P(string text) => new()
    {
        Text = text, FontSize = 13,
        Foreground = (Brush)FindResource("TextPrimary"),
        Margin = new Thickness(0, 0, 0, 10), TextWrapping = TextWrapping.Wrap
    };

    private Border Tip(string text)
    {
        var tb = new TextBlock
        {
            Text = "💡 " + text, FontSize = 12.5, TextWrapping = TextWrapping.Wrap,
            Foreground = (Brush)FindResource("TextPrimary")
        };
        return new Border
        {
            Background = (Brush)FindResource("ComboBoxHoverBackground"),
            BorderBrush = (Brush)FindResource("AccentBrush"),
            BorderThickness = new Thickness(0, 0, 0, 0),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(14, 10, 14, 10),
            Margin = new Thickness(0, 4, 0, 14),
            Child = tb
        };
    }

    private Border Step(int n, string title, string desc)
    {
        var grid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(32) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var num = new Border
        {
            Width = 26, Height = 26, CornerRadius = new CornerRadius(13),
            Background = (Brush)FindResource("AccentBrush"),
            Child = new TextBlock
            {
                Text = n.ToString(), FontWeight = FontWeights.Bold, FontSize = 13,
                Foreground = (Brush)FindResource("TextOnAccent"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        Grid.SetColumn(num, 0);
        grid.Children.Add(num);

        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold,
            Foreground = (Brush)FindResource("TextPrimary"),
            Margin = new Thickness(0, 0, 0, 2)
        });
        sp.Children.Add(new TextBlock
        {
            Text = desc, FontSize = 12.5, TextWrapping = TextWrapping.Wrap,
            Foreground = (Brush)FindResource("TextSecondary")
        });
        Grid.SetColumn(sp, 1);
        grid.Children.Add(sp);

        return new Border { Child = grid };
    }
}