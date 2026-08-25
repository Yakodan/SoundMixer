using System.ComponentModel;
using System.Runtime.CompilerServices;
using SoundMixer.App.Localization;
using SoundMixer.Core.Soundboard;

namespace SoundMixer.App.ViewModels;

public class SoundClipViewModel : INotifyPropertyChanged
{
    private readonly SoundClip _clip;

    public string Id => _clip.Info.Id;
    public SoundClip Clip => _clip;

    public string Duration => _clip.TrimmedDuration.TotalSeconds > 0
        ? FormatDuration(_clip.TrimmedDuration)
        : FormatDuration(_clip.FullDuration);

    public string FullDuration => FormatDuration(_clip.FullDuration);

    public bool IsTrimmed => _clip.Info.TrimStart > 0 ||
                             (_clip.Info.TrimEnd > 0 && _clip.Info.TrimEnd < _clip.FullDuration.TotalSeconds);

    public string TrimInfo => IsTrimmed
        ? $"✂️ {FormatSeconds(_clip.Info.TrimStart)} — {FormatSeconds(_clip.Info.TrimEnd > 0 ? _clip.Info.TrimEnd : _clip.FullDuration.TotalSeconds)}"
        : "";

    public string EffectiveName => _clip.Info.EffectiveName;

    public string Emoji
    {
        get => _clip.Info.Emoji;
        set { _clip.Info.Emoji = value; OnPropertyChanged(); }
    }

    public string Name
    {
        get => _clip.Info.DisplayName ?? _clip.Info.Name;
        set
        {
            _clip.Info.DisplayName = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            OnPropertyChanged();
            OnPropertyChanged(nameof(EffectiveName));
        }
    }

    public bool IsPlaying => _clip.IsPlaying;

    private bool _isDragging;
    /// <summary>Истина во время перетаскивания карточки — делает её полупрозрачной.</summary>
    public bool IsDragging
    {
        get => _isDragging;
        set { _isDragging = value; OnPropertyChanged(); }
    }

    private bool _isDropTargetBefore;
    private bool _isDropTargetAfter;

    /// <summary>Показывает индикатор вставки перед этой карточкой.</summary>
    public bool IsDropTargetBefore
    {
        get => _isDropTargetBefore;
        set { _isDropTargetBefore = value; OnPropertyChanged(); }
    }

    /// <summary>Показывает индикатор вставки после этой карточки.</summary>
    public bool IsDropTargetAfter
    {
        get => _isDropTargetAfter;
        set { _isDropTargetAfter = value; OnPropertyChanged(); }
    }

    private bool _isEditing;
    public bool IsEditing
    {
        get => _isEditing;
        set { _isEditing = value; OnPropertyChanged(); }
    }

    public float Volume
    {
        get => _clip.Info.Volume;
        set { _clip.Info.Volume = value; OnPropertyChanged(); }
    }

    /// <summary>音量上限（1.0=100% … 3.0=300%）。</summary>
    public float VolumeLimit
    {
        get => _clip.Info.VolumeLimit;
        set { _clip.Info.VolumeLimit = value; OnPropertyChanged(); }
    }

    /// <summary>音量上限百分比显示（如 200%）。</summary>
    public string VolumeLimitDisplay => $"{_clip.Info.VolumeLimit * 100:0}%";

    public bool Loop
    {
        get => _clip.Info.Loop;
        set { _clip.Info.Loop = value; OnPropertyChanged(); }
    }

    public string Color
    {
        get => _clip.Info.Color;
        set { _clip.Info.Color = value; OnPropertyChanged(); }
    }

    public string HotKeyDisplay => string.IsNullOrEmpty(_clip.Info.HotKey) ? LocalizationManager.Instance["Common.None"] : _clip.Info.HotKey;

    public string? HotKeyRaw
    {
        get => _clip.Info.HotKey;
        set { _clip.Info.HotKey = value; OnPropertyChanged(); OnPropertyChanged(nameof(HotKeyDisplay)); }
    }

    private bool _isRecordingHotKey;
    public bool IsRecordingHotKey
    {
        get => _isRecordingHotKey;
        set { _isRecordingHotKey = value; OnPropertyChanged(); }
    }

    private bool _hotKeyConflict;
    /// <summary>该片段的快捷键是否注册失败（被系统/其他程序占用）——卡片上标红。</summary>
    public bool HotKeyConflict
    {
        get => _hotKeyConflict;
        set { _hotKeyConflict = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasHotKey)); }
    }

    /// <summary>是否绑定了快捷键（卡片上显示快捷键小字的前提）。</summary>
    public bool HasHotKey => !string.IsNullOrEmpty(_clip.Info.HotKey);

    /// <summary>卡片上显示的快捷键小字：绑定了就显示组合键；注册失败时显示「已占用」。未绑定返回空。</summary>
    public string HotKeyTag => !HasHotKey
        ? ""
        : _hotKeyConflict
            ? LocalizationManager.Instance["HotKey.CardConflicted"]
            : _clip.Info.HotKey!;

    public SoundClipViewModel(SoundClip clip)
    {
        _clip = clip;
    }

    public void RefreshPlayState()
    {
        OnPropertyChanged(nameof(IsPlaying));
    }

    /// <summary>刷新卡片快捷键显示（绑定变化/冲突状态变化后调用）。</summary>
    public void RefreshHotKeyTag()
    {
        OnPropertyChanged(nameof(HotKeyTag));
        OnPropertyChanged(nameof(HasHotKey));
    }

    public void RefreshTrimInfo()
    {
        OnPropertyChanged(nameof(Duration));
        OnPropertyChanged(nameof(IsTrimmed));
        OnPropertyChanged(nameof(TrimInfo));
    }

    private static string FormatDuration(TimeSpan ts)
    {
        return ts.TotalMinutes >= 1 ? ts.ToString(@"m\:ss") : LocalizationManager.Instance.Format("Common.SecShort", ts.TotalSeconds);
    }

    private static string FormatSeconds(double s)
    {
        return s < 60 ? LocalizationManager.Instance.Format("Common.SecShort", s) : TimeSpan.FromSeconds(s).ToString(@"m\:ss\.f");
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
