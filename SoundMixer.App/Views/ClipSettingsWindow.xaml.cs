using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using SoundMixer.App.Helpers;
using SoundMixer.App.Localization;
using SoundMixer.App.ViewModels;

namespace SoundMixer.App.Views;

public partial class ClipSettingsWindow : Window
{
    private readonly SoundClipViewModel _clipVm;
    private readonly GlobalHotKeyManager _hotKeyManager;
    private readonly Func<string, string?> _clipNameResolver;
    private string? _newHotKey;
    private string? _newEmoji;
    private bool _hotKeyConflict;

    public bool WasDeleted { get; private set; }
    public bool WasSaved { get; private set; }
    public bool WantsTrim { get; private set; }
    public bool WantsExport { get; private set; }

    public ClipSettingsWindow(
        SoundClipViewModel clipVm,
        GlobalHotKeyManager hotKeyManager,
        Func<string, string?>? clipNameResolver = null)
    {
        InitializeComponent();
        _clipVm = clipVm;
        _hotKeyManager = hotKeyManager;
        _clipNameResolver = clipNameResolver ?? (id => id);

        _newEmoji = clipVm.Emoji;
        _newHotKey = clipVm.HotKeyRaw;

        EmojiButton.DataContext = clipVm;
        NameInput.Text = clipVm.Name;
        LoopCheck.IsChecked = clipVm.Loop;
        HotKeyBox.Text = clipVm.HotKeyDisplay;

        // 音量上限下拉：100%/150%/200%/300%（Tag 存小数），默认 200%
        VolumeLimitBox.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "100%", Tag = 1.0f });
        VolumeLimitBox.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "150%", Tag = 1.5f });
        VolumeLimitBox.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "200%", Tag = 2.0f });
        VolumeLimitBox.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "300%", Tag = 3.0f });
        SelectVolumeLimit(clipVm.VolumeLimit);

        // 按上限设置滑块最大值，再设当前值（若超出上限则钳到上限）
        VolumeSlider.Maximum = clipVm.VolumeLimit;
        VolumeSlider.Value = Math.Min(clipVm.Volume, clipVm.VolumeLimit);

        UpdateVolumeLabel();
        UpdateTrimInfo();
        UpdateHotKeyConflictVisibility();

        VolumeSlider.ValueChanged += (s, e) => UpdateVolumeLabel();
    }

    /// <summary>选中与给定上限最接近的上限项（未命中则取最接近；无匹配就 200%）。</summary>
    private void SelectVolumeLimit(float limit)
    {
        float best = 2.0f;
        double bestDist = double.MaxValue;
        foreach (System.Windows.Controls.ComboBoxItem item in VolumeLimitBox.Items)
        {
            if (item.Tag is float v && Math.Abs(v - limit) < bestDist)
            {
                bestDist = Math.Abs(v - limit);
                best = v;
            }
        }
        VolumeLimitBox.SelectedValue = best;
        foreach (System.Windows.Controls.ComboBoxItem item in VolumeLimitBox.Items)
        {
            if (item.Tag is float v && v == best) { VolumeLimitBox.SelectedItem = item; break; }
        }
    }

    private void VolumeLimitBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (VolumeLimitBox.SelectedItem is System.Windows.Controls.ComboBoxItem item && item.Tag is float limit)
        {
            VolumeSlider.Maximum = limit;
            if (VolumeSlider.Value > limit) VolumeSlider.Value = limit;
            UpdateVolumeLabel();
        }
    }

    private void UpdateVolumeLabel()
    {
        // 无级显示：保留 1 位小数（如 153.5%）
        VolumeLabel.Text = $"{VolumeSlider.Value * 100:0.#}%";
    }

    private void UpdateTrimInfo()
    {
        TrimInfoText.Text = _clipVm.IsTrimmed ? _clipVm.TrimInfo : LocalizationManager.Instance["ClipSettings.NoTrim"];
    }

    private void PickEmoji_Click(object sender, RoutedEventArgs e)
    {
        var picker = new EmojiPickerWindow { Owner = this };
        if (picker.ShowDialog() == true && picker.SelectedEmoji != null)
        {
            _newEmoji = picker.SelectedEmoji;
            _clipVm.Emoji = _newEmoji;
        }
    }

    private void HotKeyBox_GotFocus(object sender, RoutedEventArgs e)
    {
        HotKeyBox.Text = LocalizationManager.Instance["Main.HotkeyPlaceholder"];
    }

    private void HotKeyBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        e.Handled = true;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key == Key.LeftCtrl || key == Key.RightCtrl || key == Key.LeftAlt || key == Key.RightAlt ||
            key == Key.LeftShift || key == Key.RightShift || key == Key.LWin || key == Key.RWin) return;
        if (key == Key.Escape) { HotKeyBox.Text = _clipVm.HotKeyDisplay; Keyboard.ClearFocus(); return; }

        string hotKeyString = GlobalHotKeyManager.KeyEventToString(e);
        if (!string.IsNullOrEmpty(hotKeyString))
        {
            // 应用内占用检测：该组合是否已被其他片段占用
            string? ownerId = _hotKeyManager.IsInAppTaken(hotKeyString, _clipVm.Id);
            if (ownerId != null)
            {
                _hotKeyConflict = true;
                string ownerName = _clipNameResolver(ownerId) ?? ownerId;
                HotKeyConflictText.Text = LocalizationManager.Instance.Format("HotKey.ConflictWithClip", ownerName);
                HotKeyBox.Text = _clipVm.HotKeyDisplay; // 保持旧值，不绑定冲突键
            }
            else
            {
                _hotKeyConflict = false;
                _newHotKey = hotKeyString;
                HotKeyBox.Text = hotKeyString;
            }
            UpdateHotKeyConflictVisibility();
        }
        Keyboard.ClearFocus();
    }

    private void ClearHotKey_Click(object sender, RoutedEventArgs e)
    {
        _newHotKey = null;
        _hotKeyConflict = false;
        HotKeyBox.Text = LocalizationManager.Instance["Common.None"];
        UpdateHotKeyConflictVisibility();
    }

    private void Trim_Click(object sender, RoutedEventArgs e)
    {
        if (_hotKeyConflict) { ShowConflictBlocked(); return; }
        WantsTrim = true;
        WasSaved = true;
        ApplyValues();
        DialogResult = true;
        Close();
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_hotKeyConflict) { ShowConflictBlocked(); return; }
        WantsExport = true;
        WasSaved = true;
        ApplyValues();
        DialogResult = true;
        Close();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        var loc = LocalizationManager.Instance;
        var result = MessageBox.Show(loc.Format("ClipSettings.DeleteConfirm", _clipVm.EffectiveName), loc["ClipSettings.DeleteTitle"],
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result == MessageBoxResult.Yes)
        {
            WasDeleted = true;
            DialogResult = true;
            Close();
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        // 双重保险：保存前再次检查热键冲突
        if (_hotKeyConflict) { ShowConflictBlocked(); return; }
        WasSaved = true;
        ApplyValues();
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    /// <summary>更新冲突提示文字的可见性。</summary>
    private void UpdateHotKeyConflictVisibility()
    {
        HotKeyConflictText.Visibility = _hotKeyConflict ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>冲突时阻止保存并提示。</summary>
    private void ShowConflictBlocked()
    {
        var loc = LocalizationManager.Instance;
        string message = HotKeyConflictText.Text;
        if (string.IsNullOrWhiteSpace(message))
            message = loc["HotKey.ConflictWithClip"];
        MessageBox.Show(message, loc["HotKey.InAppConflictTitle"], MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void ApplyValues()
    {
        _clipVm.Name = NameInput.Text;
        _clipVm.Volume = (float)VolumeSlider.Value;
        if (VolumeLimitBox.SelectedItem is System.Windows.Controls.ComboBoxItem limitItem && limitItem.Tag is float limit)
            _clipVm.VolumeLimit = limit;
        _clipVm.Loop = LoopCheck.IsChecked ?? false;
        _clipVm.HotKeyRaw = _newHotKey;
        if (_newEmoji != null) _clipVm.Emoji = _newEmoji;
    }
}
