using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Win32;
using SoundMixer.Core.Audio;
using SoundMixer.Core.Models;
using SoundMixer.Core.Soundboard;
using SoundMixer.App.Helpers;
using SoundMixer.App.Localization;

namespace SoundMixer.App.ViewModels;

public class MainViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly AudioEngine _engine;
    private readonly DispatcherTimer _uiTimer;
    private readonly DispatcherTimer _autoSaveTimer;
    private readonly Dispatcher _dispatcher;
    private bool _disposed = false;

    public ObservableCollection<AudioDeviceInfo> InputDevices { get; } = new();
    public ObservableCollection<AudioDeviceInfo> OutputDevices { get; } = new();
    public ObservableCollection<AudioDeviceInfo> VirtualCableDevices { get; } = new();
    public ObservableCollection<SoundClipViewModel> SoundClips { get; } = new();
    public ObservableCollection<EqualizerBandViewModel> EqualizerBands { get; } = new();
    public ICommand TrimClipCommand { get; }

    private AudioDeviceInfo? _selectedInputDevice;
    public AudioDeviceInfo? SelectedInputDevice
    {
        get => _selectedInputDevice;
        set { _selectedInputDevice = value; if (value != null) _engine.Settings.InputDeviceId = value.Id; OnPropertyChanged(); }
    }

    private AudioDeviceInfo? _selectedOutputDevice;
    public AudioDeviceInfo? SelectedOutputDevice
    {
        get => _selectedOutputDevice;
        set
        {
            _selectedOutputDevice = value;
            if (value != null)
            {
                bool changed = _engine.Settings.OutputDeviceId != value.Id;
                _engine.Settings.OutputDeviceId = value.Id;
                if (changed && _engine.IsRunning)
                    _engine.RestartMonitoring();
            }
            OnPropertyChanged();
        }
    }

    private AudioDeviceInfo? _selectedVirtualCable;
    public AudioDeviceInfo? SelectedVirtualCable
    {
        get => _selectedVirtualCable;
        set { _selectedVirtualCable = value; if (value != null) _engine.Settings.VirtualCableDeviceId = value.Id; OnPropertyChanged(); }
    }

    private float _inputLevel;
    public float InputLevel { get => _inputLevel; set { _inputLevel = value; OnPropertyChanged(); } }

    private float _outputLevel;
    public float OutputLevel { get => _outputLevel; set { _outputLevel = value; OnPropertyChanged(); } }

    public float MicrophoneVolume { get => _engine.Settings.MicrophoneVolume; set { _engine.Settings.MicrophoneVolume = value; _engine.UpdateRuntimeParams(); OnPropertyChanged(); } }
    public float SoundboardVolume { get => _engine.Settings.SoundboardVolume; set { _engine.Settings.SoundboardVolume = value; _engine.UpdateRuntimeParams(); OnPropertyChanged(); } }
    public float MonitorVolume { get => _engine.Settings.MonitorVolume; set { _engine.Settings.MonitorVolume = value; _engine.UpdateRuntimeParams(); OnPropertyChanged(); } }
    public bool MonitorEnabled { get => _engine.Settings.MonitorEnabled; set { _engine.Settings.MonitorEnabled = value; _engine.UpdateRuntimeParams(); _engine.UpdateMonitoringState(); OnPropertyChanged(); } }
    public bool MonitorMicrophone { get => _engine.Settings.MonitorMicrophone; set { _engine.Settings.MonitorMicrophone = value; _engine.UpdateRuntimeParams(); OnPropertyChanged(); } }
    public bool MonitorSoundboard { get => _engine.Settings.MonitorSoundboard; set { _engine.Settings.MonitorSoundboard = value; _engine.UpdateRuntimeParams(); OnPropertyChanged(); } }

    private bool _isRunning;
    public bool IsRunning { get => _isRunning; set { _isRunning = value; OnPropertyChanged(); OnPropertyChanged(nameof(StartStopButtonText)); OnPropertyChanged(nameof(EngineStateText)); } }
    public string StartStopButtonText => IsRunning
        ? LocalizationManager.Instance["Main.StartStopStop"]
        : LocalizationManager.Instance["Main.StartStopStart"];

    /// <summary>状态栏「引擎: 开/关」。</summary>
    public string EngineStateText => IsRunning
        ? LocalizationManager.Instance["Common.On"]
        : LocalizationManager.Instance["Common.Off"];

    private enum StatusKind
    {
        Ready, Error, Warning, Running, Stopped,
        Added, AddError, Exported, VoiceEffect, Saved,
        OverlayShown, TrimApplied, EngineHotkey, StopAllHotkey
    }

    private string _statusKey = "Msg.Ready";
    private object[]? _statusArgs;

    public string StatusMessage => LocalizationManager.Instance.Format(_statusKey, _statusArgs ?? Array.Empty<object>());

    private void SetStatus(StatusKind kind, params object[] args)
    {
        _statusKey = kind switch
        {
            StatusKind.Error => "Msg.Error",
            StatusKind.Warning => "Msg.Warning",
            StatusKind.Running => "Msg.EngineRunning",
            StatusKind.Stopped => "Msg.EngineStopped",
            StatusKind.Added => "Msg.Added",
            StatusKind.AddError => "Msg.AddError",
            StatusKind.Exported => "Msg.Exported",
            StatusKind.VoiceEffect => "Msg.VoiceEffect",
            StatusKind.Saved => "Msg.Saved",
            StatusKind.OverlayShown => "Msg.OverlayShown",
            StatusKind.TrimApplied => "Msg.TrimApplied",
            StatusKind.EngineHotkey => "Msg.EngineHotkey",
            StatusKind.StopAllHotkey => "Msg.StopAllHotkey",
            _ => "Msg.Ready"
        };
        _statusArgs = args;
        OnPropertyChanged(nameof(StatusMessage));
    }

    /// <summary>供 code-behind 按任意键设置状态栏消息（实时本地化）。</summary>
    public void ShowStatus(string key, params object[] args)
    {
        _statusKey = key;
        _statusArgs = args;
        OnPropertyChanged(nameof(StatusMessage));
    }

    public string StorageSize => SoundClipStorage.FormatSize(SoundClipStorage.GetTotalSize());

    public bool NoiseGateEnabled { get => _engine.NoiseGate.IsEnabled; set { _engine.NoiseGate.IsEnabled = value; _engine.Settings.NoiseGateEnabled = value; OnPropertyChanged(); } }
    public float NoiseGateThreshold { get => _engine.NoiseGate.ThresholdDb; set { _engine.NoiseGate.ThresholdDb = value; _engine.Settings.NoiseGateThreshold = value; OnPropertyChanged(); } }
    public bool NoiseSuppressionEnabled { get => _engine.NoiseSuppression.IsEnabled; set { _engine.NoiseSuppression.IsEnabled = value; _engine.Settings.NoiseSuppressionEnabled = value; OnPropertyChanged(); } }
    public float NoiseSuppressionAmount { get => _engine.NoiseSuppression.SuppressionAmount; set { _engine.NoiseSuppression.SuppressionAmount = value; _engine.Settings.NoiseSuppressionAmount = value; OnPropertyChanged(); } }
    public bool CompressorEnabled { get => _engine.Compressor.IsEnabled; set { _engine.Compressor.IsEnabled = value; _engine.Settings.CompressorEnabled = value; OnPropertyChanged(); } }
    public float CompressorThreshold { get => _engine.Compressor.ThresholdDb; set { _engine.Compressor.ThresholdDb = value; _engine.Settings.CompressorThreshold = value; OnPropertyChanged(); } }
    public float CompressorRatio { get => _engine.Compressor.Ratio; set { _engine.Compressor.Ratio = value; _engine.Settings.CompressorRatio = value; OnPropertyChanged(); } }

    public bool GainEnabled { get => _engine.Gain.IsEnabled; set { _engine.Gain.IsEnabled = value; _engine.Settings.GainEnabled = value; OnPropertyChanged(); } }
    public float GainDb { get => _engine.Gain.GainDb; set { _engine.Gain.GainDb = value; _engine.Settings.GainDb = value; OnPropertyChanged(); } }

    public int VoiceEffectType
    {
        get => _engine.VoiceEffect.EffectType;
        set { _engine.VoiceEffect.EffectType = value; _engine.VoiceEffect.IsEnabled = value != 0; _engine.Settings.VoiceEffectType = value; OnPropertyChanged(); OnPropertyChanged(nameof(VoiceEffectEnabled)); }
    }
    public float VoiceEffectAmount { get => _engine.VoiceEffect.Amount; set { _engine.VoiceEffect.Amount = value; _engine.Settings.VoiceEffectAmount = value; OnPropertyChanged(); } }
    public bool VoiceEffectEnabled => VoiceEffectType != 0;

    public List<string> AvailableThemes { get; } = ThemeManager.AvailableThemes.ToList();
    private string _selectedTheme = "DarkPurple";
    public string SelectedTheme
    {
        get => _selectedTheme;
        set { _selectedTheme = value; ThemeManager.ApplyTheme(value); _engine.Settings.Theme = value; OnPropertyChanged(); }
    }

    // ---------- 关闭行为 ----------
    /// <summary>关闭行为选项（Key=存储值 "tray"/"exit"，Value=本地化显示名）。getter 每次重建以跟随语言切换。</summary>
    public List<KeyValuePair<string, string>> CloseBehaviorOptions => new()
    {
        new("tray", LocalizationManager.Instance["App.CloseBehavior.Tray"]),
        new("exit", LocalizationManager.Instance["App.CloseBehavior.Exit"]),
    };

    private string _closeBehavior = "tray";
    /// <summary>点击关闭按钮的行为："tray"=隐藏到托盘，"exit"=直接退出。默认 tray。</summary>
    public string CloseBehavior
    {
        get => _closeBehavior;
        set
        {
            if (_closeBehavior == value) return;
            _closeBehavior = value;
            _engine.Settings.CloseBehavior = value;
            OnPropertyChanged();
        }
    }

    // ---------- 语言 ----------
    /// <summary>界面可选语言（显示名由 ComboBox ItemTemplate 本地化）。</summary>
    public IReadOnlyList<System.Globalization.CultureInfo> AvailableLanguages => LocalizationManager.Instance.AvailableCultures;

    private string _selectedLanguage;
    public string SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (_selectedLanguage == value) return;
            _selectedLanguage = value;
            LanguageStore.Save(value);
            LocalizationManager.Instance.SetLanguage(value);
            OnPropertyChanged();
        }
    }

    public string CurrentLanguageName => LocalizationManager.Instance.CurrentCulture.NativeName;

    public ICommand StartStopCommand { get; }
    public ICommand AddSoundClipCommand { get; }
    public ICommand RemoveSoundClipCommand { get; }
    public ICommand PlayClipCommand { get; }
    public ICommand StopClipCommand { get; }
    public ICommand StopAllClipsCommand { get; }
    public ICommand RefreshDevicesCommand { get; }
    public ICommand SaveSettingsCommand { get; }
    public ICommand ExportClipCommand { get; }
    public ICommand EditClipCommand { get; }
    public ICommand SetVoiceEffectCommand { get; }

    public AudioEngine Engine => _engine;

    public MainViewModel()
    {
        _dispatcher = Dispatcher.CurrentDispatcher;
        _engine = new AudioEngine();

        _selectedLanguage = LanguageStore.Load();
        LocalizationManager.Instance.SetLanguage(_selectedLanguage);
        // 语言切换后刷新状态栏（StatusMessage/StartStopButtonText 为实时本地化）
        LocalizationManager.Instance.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == "Item[]")
            {
                OnPropertyChanged(nameof(StatusMessage));
                OnPropertyChanged(nameof(StartStopButtonText));
                OnPropertyChanged(nameof(EngineStateText));
                OnPropertyChanged(nameof(CurrentLanguageName));
                OnPropertyChanged(nameof(CloseBehaviorOptions));
            }
        }; // вкл

        _engine.InputLevelChanged += (s, level) => _dispatcher.BeginInvoke(() => InputLevel = level);
        _engine.OutputLevelChanged += (s, level) => _dispatcher.BeginInvoke(() => OutputLevel = level);
        _engine.ErrorOccurred += (s, msg) => _dispatcher.BeginInvoke(() => SetStatus(StatusKind.Error, msg));
        _engine.ClipLoadErrorOccurred += (s, msg) => _dispatcher.BeginInvoke(() => SetStatus(StatusKind.Warning, msg));
        _engine.RunningStateChanged += (s, running) => _dispatcher.BeginInvoke(() => { IsRunning = running; SetStatus(running ? StatusKind.Running : StatusKind.Stopped); });
        _engine.SoundboardReinitialized += (s, e) => _dispatcher.BeginInvoke(() => ReloadSoundClipsList());

        StartStopCommand = new RelayCommand(ToggleStartStop);
        AddSoundClipCommand = new RelayCommand(AddSoundClip);
        RemoveSoundClipCommand = new RelayCommand<string>(RemoveSoundClip);
        PlayClipCommand = new RelayCommand<string>(PlayClip);
        StopClipCommand = new RelayCommand<string>(StopClip);
        StopAllClipsCommand = new RelayCommand(StopAllClips);
        RefreshDevicesCommand = new RelayCommand(RefreshDevices);
        SaveSettingsCommand = new RelayCommand(SaveSettings);
        ExportClipCommand = new RelayCommand<string>(ExportClip);
        EditClipCommand = new RelayCommand<string>(ToggleEditClip);
        TrimClipCommand = new RelayCommand<string>(TrimClip);
        SetVoiceEffectCommand = new RelayCommand<string>(SetVoiceEffect);

        RefreshDevices();
        InitializeEqualizer();
        ReloadSoundClipsList();

        _selectedTheme = _engine.Settings.Theme;
        ThemeManager.ApplyTheme(_selectedTheme);
        _closeBehavior = _engine.Settings.CloseBehavior;

        _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _uiTimer.Tick += (s, e) => UpdateUI();
        _uiTimer.Start();

        // Автосохранение каждые 10 секунд
        _autoSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
        _autoSaveTimer.Tick += (s, e) =>
        {
            if (!_disposed)
            {
                SyncClipOrderToEngine();
                _engine.SaveSettings();
            }
        };
        _autoSaveTimer.Start();
    }

    private void TrimClip(string? clipId)
    {
        if (clipId == null) return;
        var vm = SoundClips.FirstOrDefault(c => c.Id == clipId);
        if (vm == null) return;

        // Открываем окно обрезки — вызовется через code-behind
        TrimClipRequested?.Invoke(this, vm);
    }

    /// <summary>
    /// Событие для открытия окна обрезки (обрабатывается в MainWindow)
    /// </summary>
    public event EventHandler<SoundClipViewModel>? TrimClipRequested;

    /// <summary>
    /// Принудительное сохранение. Вызывается ДО Dispose при выходе.
    /// </summary>
    public void ForceSave()
    {
        if (_disposed) return;
        try
        {
            SyncClipOrderToEngine();
            _engine.SaveSettings();
            System.Diagnostics.Debug.WriteLine("[MainViewModel] ForceSave completed");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[MainViewModel] ForceSave error: {ex.Message}");
        }
    }

    /// <summary>
    /// Синхронизирует порядок клипов из UI (SoundClips) в движок,
    /// чтобы GetClipInfos() вернул правильный порядок при сохранении.
    /// </summary>
    private void SyncClipOrderToEngine()
    {
        var orderedIds = SoundClips.Select(c => c.Id).ToList();
        _engine.Soundboard.Reorder(orderedIds);
    }

    private void InitializeEqualizer()
    {
        var bands = _engine.Equalizer.Bands;
        for (int i = 0; i < bands.Count; i++)
        {
            int index = i;
            EqualizerBands.Add(new EqualizerBandViewModel(bands[i], gain =>
            {
                _engine.Equalizer.SetBandGain(index, gain);
                if (index < _engine.Settings.EqualizerBands.Length)
                    _engine.Settings.EqualizerBands[index] = gain;
            }));
        }
    }

    private void ReloadSoundClipsList()
    {
        SoundClips.Clear();
        foreach (var clip in _engine.Soundboard.Clips)
            SoundClips.Add(new SoundClipViewModel(clip));
        OnPropertyChanged(nameof(StorageSize));
    }

    private void RefreshDevices()
    {
        InputDevices.Clear(); OutputDevices.Clear(); VirtualCableDevices.Clear();
        foreach (var dev in _engine.DeviceManager.GetInputDevices()) InputDevices.Add(dev);
        foreach (var dev in _engine.DeviceManager.GetOutputDevices())
        {
            OutputDevices.Add(dev);
            if (dev.IsVirtualCable) VirtualCableDevices.Add(dev);
        }
        SelectedInputDevice = InputDevices.FirstOrDefault(d => d.Id == _engine.Settings.InputDeviceId) ?? InputDevices.FirstOrDefault(d => d.IsDefault);
        SelectedOutputDevice = OutputDevices.FirstOrDefault(d => d.Id == _engine.Settings.OutputDeviceId) ?? OutputDevices.FirstOrDefault(d => d.IsDefault);
        SelectedVirtualCable = VirtualCableDevices.FirstOrDefault(d => d.Id == _engine.Settings.VirtualCableDeviceId) ?? VirtualCableDevices.FirstOrDefault();
    }

    private void ToggleStartStop() { if (IsRunning) _engine.Stop(); else _engine.Start(); }

    private void AddSoundClip()
    {
        var loc = LocalizationManager.Instance;
        var dialog = new OpenFileDialog
        {
            Title = loc["Dlg.AddTitle"],
            Filter = loc["Dlg.AudioFilter"],
            Multiselect = true
        };

        if (dialog.ShowDialog() == true)
        {
            foreach (var file in dialog.FileNames)
            {
                try
                {
                    var clip = _engine.Soundboard.AddClip(file);
                    SoundClips.Add(new SoundClipViewModel(clip));
                    OnPropertyChanged(nameof(StorageSize));

                    // Сохраняем СРАЗУ
                    _engine.SaveSettings();
                    SetStatus(StatusKind.Added, clip.Info.EffectiveName);
                }
                catch (Exception ex)
                {
                    SetStatus(StatusKind.AddError, Path.GetFileName(file), ex.Message);
                }
            }
        }
    }

    private void RemoveSoundClip(string? clipId)
    {
        if (clipId == null) return;
        _engine.Soundboard.RemoveClip(clipId);
        var vm = SoundClips.FirstOrDefault(c => c.Id == clipId);
        if (vm != null) SoundClips.Remove(vm);
        OnPropertyChanged(nameof(StorageSize));
        _engine.SaveSettings();
    }

    private void ExportClip(string? clipId)
    {
        if (clipId == null) return;
        var vm = SoundClips.FirstOrDefault(c => c.Id == clipId);
        if (vm == null) return;
        var loc = LocalizationManager.Instance;
        var dialog = new SaveFileDialog { FileName = vm.EffectiveName, Filter = loc["Dlg.AllFiles"], DefaultExt = Path.GetExtension(vm.Clip.Info.FilePath) };
        if (dialog.ShowDialog() == true)
        {
            try { _engine.Soundboard.ExportClip(clipId, dialog.FileName); SetStatus(StatusKind.Exported, vm.EffectiveName); }
            catch (Exception ex) { SetStatus(StatusKind.Error, ex.Message); }
        }
    }

    private void ToggleEditClip(string? clipId)
    {
        if (clipId == null) return;
        var vm = SoundClips.FirstOrDefault(c => c.Id == clipId);
        if (vm != null)
        {
            vm.IsEditing = !vm.IsEditing;
            if (!vm.IsEditing) _engine.SaveSettings();
        }
    }

    private void PlayClip(string? clipId)
    {
        if (clipId != null) _engine.Soundboard.ToggleClip(clipId);
    }

    private void SetVoiceEffect(string? effectStr)
    {
        if (int.TryParse(effectStr, out int effect))
        {
            VoiceEffectType = effect;
            string name = LocalizationManager.Instance["Fx.Name." + effect];
            SetStatus(StatusKind.VoiceEffect, name);
        }
    }
    private void StopClip(string? clipId) { if (clipId != null) _engine.Soundboard.StopClip(clipId); }
    private void StopAllClips() { _engine.Soundboard.StopAll(); }
    private void SaveSettings() { _engine.SaveSettings(); SetStatus(StatusKind.Saved); }

    private void UpdateUI()
    {
        foreach (var clip in SoundClips) clip.RefreshPlayState();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _uiTimer.Stop();
        _autoSaveTimer.Stop();

        // НЕ вызываем SaveSettings здесь — уже вызвали в ForceSave
        _engine.Stop();
        _engine.Dispose();
    }
}
