using System.Windows;
using System.Windows.Input;

namespace SoundMixer.App.Views;

/// <summary>
/// 极简单行文本输入对话框。ShowDialog 返回 true 时用 ResultText 读取结果。
/// </summary>
public partial class InputDialogWindow : Window
{
    /// <summary>用户输入的结果（点击确定后有效）。</summary>
    public string? ResultText { get; private set; }

    public InputDialogWindow(string prompt, string? defaultValue = null, string? hint = null)
    {
        InitializeComponent();
        PromptText.Text = prompt;
        InputTextBox.Text = defaultValue ?? "";
        HintText.Text = hint ?? "";
        Loaded += (s, e) => { InputTextBox.Focus(); InputTextBox.SelectAll(); };
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        ResultText = InputTextBox.Text.Trim();
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { Ok_Click(sender, e); e.Handled = true; }
        else if (e.Key == Key.Escape) { Cancel_Click(sender, e); e.Handled = true; }
    }
}