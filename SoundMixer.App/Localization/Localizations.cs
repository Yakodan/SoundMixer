using System.Collections.Generic;

namespace SoundMixer.App.Localization;

/// <summary>
/// 三语词条容器。数据分散在 Localizations.Zh.cs / .Ru.cs / .En.cs 三个分部文件中，
/// 经静态构造合并进三张字典。
/// </summary>
internal static partial class Localizations
{
    internal static readonly Dictionary<string, string> Zh = new();
    internal static readonly Dictionary<string, string> Ru = new();
    internal static readonly Dictionary<string, string> En = new();

    static Localizations()
    {
        FillZh(Zh);
        FillRu(Ru);
        FillEn(En);
    }

    static partial void FillZh(Dictionary<string, string> d);
    static partial void FillRu(Dictionary<string, string> d);
    static partial void FillEn(Dictionary<string, string> d);
}
