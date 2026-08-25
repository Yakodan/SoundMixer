using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace SoundMixer.App.Helpers;

/// <summary>
/// Управляет глобальными горячими клавишами Windows.
/// Работает даже когда приложение не в фокусе.
/// </summary>
public class GlobalHotKeyManager : IDisposable
{
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private const int WM_HOTKEY = 0x0312;

    // Модификаторы
    public const uint MOD_NONE = 0x0000;
    public const uint MOD_ALT = 0x0001;
    public const uint MOD_CONTROL = 0x0002;
    public const uint MOD_SHIFT = 0x0004;
    public const uint MOD_WIN = 0x0008;
    public const uint MOD_NOREPEAT = 0x4000;

    private IntPtr _windowHandle;
    private HwndSource? _source;
    private readonly Dictionary<int, Action> _hotKeyActions = new();
    private readonly Dictionary<string, int> _hotKeyIds = new();
    /// <summary>反向表：组合键字符串 → 占用它的 clipId（用于应用内冲突检测）。</summary>
    private readonly Dictionary<string, string> _hotKeyToClip = new();
    private int _nextId = 9000;

    public void Initialize(Window window)
    {
        var helper = new WindowInteropHelper(window);
        _windowHandle = helper.Handle;

        _source = HwndSource.FromHwnd(_windowHandle);
        _source?.AddHook(HwndHook);
    }

    /// <summary>注册失败原因分类。</summary>
    public enum HotKeyConflictKind
    {
        None,          // 未冲突 / 注册成功
        ParseFailed,   // 热键字符串无法解析
        InAppConflicted, // 已被应用内其他片段占用
        OsTaken        // 被系统或其他程序占用（RegisterHotKey 返回 false）
    }

    /// <summary>
    /// Зарегистрировать горячую клавишу.
    /// hotKeyString формат: "Ctrl+Shift+F1", "Alt+Q", "F5" и т.д.
    /// </summary>
    public bool Register(string clipId, string hotKeyString, Action callback)
        => TryRegister(clipId, hotKeyString, callback, out _);

    /// <summary>
    /// 注册热键并返回详细结果（区分「应用内冲突」与「系统/他程序占用」）。
    /// </summary>
    public bool TryRegister(string clipId, string hotKeyString, Action callback, out HotKeyConflictKind failureKind)
    {
        failureKind = HotKeyConflictKind.None;
        if (_windowHandle == IntPtr.Zero) return false;

        // Сначала удаляем старую привязку если была
        Unregister(clipId);

        // Парсим строку
        if (!TryParseHotKey(hotKeyString, out uint modifiers, out uint vk))
        {
            failureKind = HotKeyConflictKind.ParseFailed;
            return false;
        }

        // 应用内冲突检测：该组合是否已被其他片段占用
        if (_hotKeyToClip.TryGetValue(hotKeyString, out string? owner) && owner != clipId)
        {
            failureKind = HotKeyConflictKind.InAppConflicted;
            System.Diagnostics.Debug.WriteLine(
                $"[HotKey] 应用内冲突: {hotKeyString} 已被 {owner} 占用");
            return false;
        }

        int id = _nextId++;

        if (RegisterHotKey(_windowHandle, id, modifiers | MOD_NOREPEAT, vk))
        {
            _hotKeyActions[id] = callback;
            _hotKeyIds[clipId] = id;
            _hotKeyToClip[hotKeyString] = clipId;

            System.Diagnostics.Debug.WriteLine(
                $"[HotKey] Зарегистрирован: {hotKeyString} (id={id}) для {clipId}");
            return true;
        }

        failureKind = HotKeyConflictKind.OsTaken;
        System.Diagnostics.Debug.WriteLine(
            $"[HotKey] Не удалось зарегистрировать: {hotKeyString} (OS занял)");
        return false;
    }

    /// <summary>
    /// 查询某个组合键是否已被应用内占用（排除指定的 clipId）。
    /// 返回占用它的片段 Id；未被占用则返回 null。
    /// </summary>
    public string? IsInAppTaken(string hotKeyString, string? excludeClipId)
    {
        if (string.IsNullOrWhiteSpace(hotKeyString)) return null;
        if (_hotKeyToClip.TryGetValue(hotKeyString, out string? owner) && owner != excludeClipId)
            return owner;
        return null;
    }

    /// <summary>
    /// 查询某个 clipId 当前已注册的组合键（用于展示/冲突定位）；未注册返回 null。
    /// </summary>
    public string? GetRegisteredHotKey(string clipId)
    {
        foreach (var kvp in _hotKeyToClip)
        {
            if (kvp.Value == clipId) return kvp.Key;
        }
        return null;
    }

    /// <summary>
    /// 全部已注册的组合键（clipId → 组合键字符串）。用于启动时核对/冲突展示。
    /// </summary>
    public IReadOnlyDictionary<string, string> AllRegisteredHotKeys => _hotKeyToClip;

    /// <summary>
    /// Снять регистрацию горячей клавиши.
    /// </summary>
    public void Unregister(string clipId)
    {
        if (_hotKeyIds.TryGetValue(clipId, out int id))
        {
            UnregisterHotKey(_windowHandle, id);
            _hotKeyActions.Remove(id);
            _hotKeyIds.Remove(clipId);
        }
        // 同步清理反向表
        var entry = _hotKeyToClip.FirstOrDefault(kv => kv.Value == clipId);
        if (!string.IsNullOrEmpty(entry.Key))
            _hotKeyToClip.Remove(entry.Key);
    }

    /// <summary>
    /// Снять все горячие клавиши.
    /// </summary>
    public void UnregisterAll()
    {
        foreach (var kvp in _hotKeyIds)
        {
            UnregisterHotKey(_windowHandle, kvp.Value);
        }
        _hotKeyActions.Clear();
        _hotKeyIds.Clear();
        _hotKeyToClip.Clear();
    }

    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY)
        {
            int id = wParam.ToInt32();
            if (_hotKeyActions.TryGetValue(id, out var action))
            {
                action.Invoke();
                handled = true;
            }
        }
        return IntPtr.Zero;
    }

    /// <summary>
    /// Парсит строку вида "Ctrl+Shift+F1" в модификаторы и виртуальный код.
    /// </summary>
    public static bool TryParseHotKey(string hotKeyString, out uint modifiers, out uint vk)
    {
        modifiers = 0;
        vk = 0;

        if (string.IsNullOrWhiteSpace(hotKeyString))
            return false;

        var parts = hotKeyString.Split('+').Select(p => p.Trim()).ToArray();

        foreach (var part in parts)
        {
            switch (part.ToUpper())
            {
                case "CTRL":
                case "CONTROL":
                    modifiers |= MOD_CONTROL;
                    break;
                case "ALT":
                    modifiers |= MOD_ALT;
                    break;
                case "SHIFT":
                    modifiers |= MOD_SHIFT;
                    break;
                case "WIN":
                    modifiers |= MOD_WIN;
                    break;
                default:
                    // Это должна быть клавиша
                    if (Enum.TryParse<Key>(part, true, out var key))
                    {
                        vk = (uint)KeyInterop.VirtualKeyFromKey(key);
                    }
                    else if (uint.TryParse(part, out uint numericVk))
                    {
                        vk = numericVk;
                    }
                    else
                    {
                        return false;
                    }
                    break;
            }
        }

        return vk != 0;
    }

    /// <summary>
    /// Конвертировать нажатие клавиш в строку.
    /// </summary>
    public static string KeyEventToString(KeyEventArgs e)
    {
        var parts = new List<string>();

        if ((Keyboard.Modifiers & ModifierKeys.Control) != 0) parts.Add("Ctrl");
        if ((Keyboard.Modifiers & ModifierKeys.Alt) != 0) parts.Add("Alt");
        if ((Keyboard.Modifiers & ModifierKeys.Shift) != 0) parts.Add("Shift");

        var key = e.Key == Key.System ? e.SystemKey : e.Key;

        // Пропускаем сами модификаторы
        if (key != Key.LeftCtrl && key != Key.RightCtrl &&
            key != Key.LeftAlt && key != Key.RightAlt &&
            key != Key.LeftShift && key != Key.RightShift &&
            key != Key.LWin && key != Key.RWin)
        {
            parts.Add(key.ToString());
        }

        return string.Join("+", parts);
    }

    public void Dispose()
    {
        UnregisterAll();
        _source?.RemoveHook(HwndHook);
    }
}
