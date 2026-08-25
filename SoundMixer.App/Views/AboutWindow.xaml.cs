using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Navigation;

namespace SoundMixer.App.Views;

public partial class AboutWindow : Window
{
    /// <summary>显示版本（从程序集版本取，如 1.0.2）。</summary>
    public string VersionText { get; } = "Version " + GetAppVersion();

    public AboutWindow()
    {
        InitializeComponent();
        DataContext = this;
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true }); }
        catch { }
        e.Handled = true;
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private static string GetAppVersion()
    {
        try
        {
            var v = Assembly.GetExecutingAssembly().GetName().Version;
            return v == null ? "1.0.2" : $"{v.Major}.{v.Minor}.{v.Build}";
        }
        catch { return "1.0.2"; }
    }
}
