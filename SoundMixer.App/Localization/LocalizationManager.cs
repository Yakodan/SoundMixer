using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace SoundMixer.App.Localization;

/// <summary>
/// 运行时多语言管理器（中文 / 俄语 / 英语）。
///
/// 用法（XAML 绑定，不依赖 DataContext，可在 DataTemplate 内安全使用）：
///     Text="{Binding [Key.Name], Source={x:Static loc:LocalizationManager.Instance}}"
/// 用法（C# 代码）：
///     LocalizationManager.Instance["Key.Name"]
///
/// 切换语言：LocalizationManager.Instance.SetLanguage("zh") 会触发
/// InvalidateRequerySuggested + PropertyChanged，令所有绑定立即刷新，无需重启。
/// </summary>
public sealed class LocalizationManager : INotifyPropertyChanged
{
    /// <summary>实例（显式静态构造器中创建）。</summary>
    public static readonly LocalizationManager Instance;

    // 每种语言的数据，由单独分部文件填充（见 Localizations.*.cs）
    private static readonly Dictionary<CultureInfo, IReadOnlyDictionary<string, string>> Languages = new()
    {
        [CultureInfo.GetCultureInfo("zh-CN")] = Localizations.Zh,
        [CultureInfo.GetCultureInfo("ru-RU")] = Localizations.Ru,
        [CultureInfo.GetCultureInfo("en-US")] = Localizations.En,
    };

    private static readonly CultureInfo[] SupportedCultures =
    {
        CultureInfo.GetCultureInfo("zh-CN"),
        CultureInfo.GetCultureInfo("ru-RU"),
        CultureInfo.GetCultureInfo("en-US"),
    };

    private IReadOnlyDictionary<string, string> _current;
    private CultureInfo _currentCulture;

    /// <summary>
    /// 显式静态构造函数：消除 beforefieldinit，保证类型初始化由 CLR 加锁、
    /// 多线程首次访问时阻塞等待而非读到半初始化状态（此前曾导致偶发
    /// NullReferenceException → 类型初始化失败固化崩溃）。
    /// </summary>
    static LocalizationManager()
    {
        Instance = new LocalizationManager();
    }

    private LocalizationManager()
    {
        _current = Localizations.Zh;
        _currentCulture = SupportedCultures[0];
    }

    /// <summary>当前显示语言名称（用于界面下拉框显示）。</summary>
    public IReadOnlyList<CultureInfo> AvailableCultures => SupportedCultures;

    /// <summary>当前语言（CultureInfo）。默认中文。</summary>
    public CultureInfo CurrentCulture => _currentCulture;

    /// <summary>按键取字符串；找不到时回退：当前语言缺 → 英文 → 键名本身。</summary>
    public string this[string key]
    {
        get
        {
            if (_current.TryGetValue(key, out var v))
                return v;
            if (Localizations.En.TryGetValue(key, out v))
                return v;
            return key;
        }
    }

    /// <summary>按当前语言读取占位符格式化字符串，如 string.Format(L["Key"]， a, b)。</summary>
    public string Format(string key, params object[] args)
    {
        try { return string.Format(this[key], args); }
        catch { return this[key]; }
    }

    /// <summary>切换到指定语言（zh / ru / en）。触发 UI 全量刷新。</summary>
    public void SetLanguage(string cultureName)
    {
        var culture = FindCulture(cultureName);
        if (culture == null) return;

        _currentCulture = culture;
        _current = Languages[culture];

        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        // 同步 UI 线程文化，确保 WPF 绑定渲染一致；Dispatcher 上强制重设。
        if (Application.Current?.Dispatcher != null &&
            Application.Current.Dispatcher.CheckAccess())
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }

        // 刷新所有绑定到 Indexer 的 UI
        OnPropertyChanged("Item[]");
        CommandManager.InvalidateRequerySuggested();
    }

    /// <summary>切换语言（CultureInfo 传入）。</summary>
    public void SetLanguage(CultureInfo culture)
    {
        if (SupportedCultures.Contains(culture) && culture != _currentCulture)
            SetLanguage(culture.Name);
    }

    private static CultureInfo? FindCulture(string name)
    {
        foreach (var c in SupportedCultures)
            if (string.Equals(c.Name, name, System.StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c.TwoLetterISOLanguageName, name, System.StringComparison.OrdinalIgnoreCase))
                return c;
        return null;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
