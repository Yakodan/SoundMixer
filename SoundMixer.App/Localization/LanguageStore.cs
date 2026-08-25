using System.IO;
using System.Text;

namespace SoundMixer.App.Localization;

/// <summary>
/// 持久化用户选择的语言。存于 %AppData%/SoundMixer/lang.json，默认 "zh"（中文）。
/// </summary>
public static class LanguageStore
{
    private static string Path =>
        System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SoundMixer", "lang.json");

    /// <summary>读取保存的语言代码；失败/未保存返回 "zh"。</summary>
    public static string Load()
    {
        try
        {
            if (File.Exists(Path))
                return File.ReadAllText(Path).Trim().Trim('"');
        }
        catch { }
        return "zh";
    }

    /// <summary>保存语言代码（只写两字母代号，如 zh / ru / en）。</summary>
    public static void Save(string language)
    {
        try
        {
            var dir = System.IO.Path.GetDirectoryName(Path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(Path, language, new UTF8Encoding(false));
        }
        catch { }
    }
}
