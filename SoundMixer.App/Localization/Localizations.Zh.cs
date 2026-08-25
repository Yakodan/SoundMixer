using System.Collections.Generic;

namespace SoundMixer.App.Localization;

internal static partial class Localizations
{
    static partial void FillZh(Dictionary<string, string> d)
    {
        // ============ 通用 ============
        d["Common.Clear"] = "清除";
        d["Common.Cancel"] = "取消";
        d["Common.Save"] = "保存";
        d["Common.None"] = "无";
        d["Common.Enable"] = "启用";
        d["Common.Threshold"] = "阈值: ";
        d["Common.On"] = "开";
        d["Common.Off"] = "关";
        d["Common.SecShort"] = "{0:F1} 秒";
        d["App.Lang"] = "语言: ";
        d["App.ErrorTitle"] = "SoundMixer Pro 错误";
        d["App.CloseBehavior.Tray"] = "隐藏到系统托盘";
        d["App.CloseBehavior.Exit"] = "直接退出";
        d["HotKey.CardConflicted"] = "快捷键已占用";
        d["InputDlg.Title"] = "输入";
        d["InputDlg.OK"] = "确定";
        d["InputDlg.VolumeLimitPrompt"] = "请输入音量上限百分比（5% ~ 500%）：";
        d["InputDlg.VolumeLimitHint"] = "输入 5 到 500 之间的数值，如 250 表示 250%。";
        d["Splash.Subtitle"] = "虚拟音频混音器";
        d["Splash.Loading"] = "正在加载…";
        d["Splash.Initializing"] = "正在初始化音频引擎…";
        d["Splash.LoadingClips"] = "正在加载声音片段…";
        d["Splash.Starting"] = "正在启动界面…";
        d["Splash.Version"] = "版本 {0}";
        d["Splash.Copyright"] = "© 2024-2026 Yakodan & D BOY · MIT 许可";
        d["Splash.ClipsLoaded"] = "已加载 {0} 个声音片段";
        d["Driver.NoCableTitle"] = "未检测到虚拟声卡";
        d["Driver.NoCableBody"] = "SoundMixer 需要 VB-Cable 虚拟声卡才能工作（把处理后的声音送到 CABLE Input，供 Discord/Zoom 等使用）。当前未检测到相关设备。\n\n是否立即打开 VB-Cable 官方安装程序？";
        d["Driver.InstallNow"] = "一键安装";
        d["Driver.Later"] = "稍后";
        d["Driver.InstallLaunched"] = "已打开 VB-Cable 安装程序，请按提示完成安装（可能需要重启），完成后刷新设备列表。";
        d["Driver.ZipMissing"] = "未找到随程序分发的驱动包（VBCABLE_Driver_Pack43.zip）。请从官网 vb-cable.com 下载 VB-Cable 并安装。";
        d["Driver.LaunchFailed"] = "无法启动安装程序（可能未授予管理员权限）。请手动以管理员身份运行 VBCABLE_Setup_x64.exe。";

        // ============ 关于窗口 ============
        d["About.Title"] = "关于 SoundMixer Pro";
        d["About.Description"] = "免费的 Windows 虚拟麦克风混音器，内置音效板。基于 Yakodan 的开源项目开发，由 D BOY 维护。";
        d["About.Author"] = "维护者";
        d["About.BasedOn"] = "基于";
        d["About.Repository"] = "代码仓库";
        d["About.License"] = "许可证";
        d["About.Ok"] = "确定";

        // ============ 主题名 ============
        d["Theme.Name.DarkPurple"] = "深色 · 紫色";
        d["Theme.Name.DarkSlate"] = "深色 · 石墨";
        d["Theme.Name.LightClean"] = "浅色 · 极简";
        d["Theme.Name.LightWarm"] = "浅色 · 沙色";

        // ============ 主窗口 ============
        d["Main.Overlay"] = "🖥 悬浮窗";
        d["Main.OverlayTooltip"] = "显示/隐藏游戏悬浮窗";
        d["Main.HelpTooltip"] = "帮助";
        d["Main.ThemeLabel"] = "主题: ";
        d["Main.RefreshTooltip"] = "刷新设备列表";
        d["Main.SaveTooltip"] = "保存设置";
        d["Main.AboutTooltip"] = "关于";
        d["Main.Tab.Mixer"] = "🔊 混音器";
        d["Main.Tab.Effects"] = "🎚 效果";
        d["Main.Section.Devices"] = "设备";
        d["Main.Device.Mic"] = "麦克风";
        d["Main.Device.VirtualCable"] = "虚拟声卡";
        d["Main.Device.Output"] = "耳机（监听）";
        d["Main.Section.Levels"] = "信号电平";
        d["Main.Level.Input"] = "输入";
        d["Main.Level.Output"] = "输出";
        d["Main.Section.Volume"] = "音量与监听";
        d["Main.Volume.Mic"] = "麦克风: ";
        d["Main.Volume.Soundboard"] = "声效板: ";
        d["Main.Volume.MonitorToggle"] = "🎧 开启监听";
        d["Main.Volume.MonitorMic"] = "🎙 听到自己的声音";
        d["Main.Volume.MonitorSnd"] = "🔊 听到声音";
        d["Main.Volume.MonitorVolume"] = "监听音量: ";
        d["Main.Section.Hotkeys"] = "⚡ 全局热键";
        d["Main.Section.App"] = "⚙️ 应用";
        d["Main.App.CloseBehavior"] = "点击关闭按钮时:";
        d["Main.Hotkeys.Engine"] = "▶/⏸ 启动 / 停止引擎";
        d["Main.Hotkeys.StopAll"] = "⏹ 停止所有声音";
        d["Main.HotkeyTooltip"] = "点击后按下组合键";
        d["Main.HotkeyPlaceholder"] = "按下组合键...";
        d["Main.Fx.Group.Voice"] = "🎤 变声效果";
        d["Main.Fx.Off"] = "✕ 关闭";
        d["Main.Fx.Squeaky"] = "🐿 尖锐";
        d["Main.Fx.Bass"] = "🔊 低音";
        d["Main.Fx.Robot"] = "🤖 机器人";
        d["Main.Fx.Echo"] = "📡 回声";
        d["Main.Fx.Space"] = "🌌 太空";
        d["Main.Fx.Phone"] = "☎ 电话";
        d["Main.Fx.Tremolo"] = "〰 颤音";
        d["Main.Fx.Underwater"] = "🌊 水下";
        d["Main.Fx.Megaphone"] = "📣 扩音";
        d["Main.Fx.Vibrato"] = "🎵 颤音";
        d["Main.Fx.Demon"] = "😈 恶魔";
        d["Main.Fx.Intensity"] = "强度: ";
        d["Main.Fx.Group.Gain"] = "🎚 增益";
        d["Main.Fx.GainDb"] = "增益: ";
        d["Main.Fx.Group.NoiseGate"] = "🔇 噪声门";
        d["Main.Fx.Group.NoiseSuppression"] = "🧹 噪声抑制";
        d["Main.Fx.Degree"] = "程度: ";
        d["Main.Fx.Group.Compressor"] = "🔨 压缩器";
        d["Main.Fx.CompressionRatio"] = "压缩比: ";
        d["Main.Fx.Group.Equalizer"] = "🎛 均衡器（10 段）";
        d["Main.Soundboard.Title"] = "🎵 声音";
        d["Main.Soundboard.Add"] = "＋ 添加";
        d["Main.Soundboard.StopAll"] = "⏹ 全部停止";
        d["Main.Soundboard.EmptyTitle"] = "这里还是空的";
        d["Main.Soundboard.EmptyHint"] = "点击「＋ 添加」或把音频文件拖到这里";
        d["Main.Footer.Storage"] = "💾 存储: ";
        d["Main.Footer.Sounds"] = "声音数: ";
        d["Main.Status.Engine"] = "引擎: ";
        d["Main.StartStopStart"] = "▶ 启动";
        d["Main.StartStopStop"] = "⏹ 停止";

        // ============ 状态消息 ============
        d["Msg.Ready"] = "准备就绪";
        d["Msg.Error"] = "错误: {0}";
        d["Msg.Warning"] = "警告: {0}";
        d["Msg.EngineRunning"] = "引擎已启动";
        d["Msg.EngineStopped"] = "引擎已停止";
        d["Msg.Added"] = "已添加: {0}";
        d["Msg.AddError"] = "错误 — {0}: {1}";
        d["Msg.Exported"] = "已导出: {0}";
        d["Msg.VoiceEffect"] = "变声效果: {0}";
        d["Msg.Saved"] = "设置已保存";
        d["Msg.OverlayShown"] = "悬浮窗已显示";
        d["Msg.TrimApplied"] = "已应用裁剪: {0}";
        d["Msg.EngineHotkey"] = "引擎热键: {0}";
        d["Msg.StopAllHotkey"] = "「全部停止」热键: {0}";
        d["Fx.Name.0"] = "关闭";
        d["Fx.Name.1"] = "尖锐";
        d["Fx.Name.2"] = "低音";
        d["Fx.Name.3"] = "机器人";
        d["Fx.Name.4"] = "回声";
        d["Fx.Name.5"] = "太空";
        d["Fx.Name.6"] = "电话";
        d["Fx.Name.7"] = "颤音";
        d["Fx.Name.8"] = "水下";
        d["Fx.Name.9"] = "扩音";
        d["Fx.Name.10"] = "颤音";
        d["Fx.Name.11"] = "恶魔";

        // ============ 托盘菜单 ============
        d["Tray.ShowWindow"] = "显示窗口";
        d["Tray.Overlay"] = "🖥 悬浮窗";
        d["Tray.StartStop"] = "启动 / 停止";
        d["Tray.AutoStart"] = "开机自启";
        d["Tray.Exit"] = "退出";
        d["Tray.Help"] = "❓ 帮助";
        d["Tray.Tooltip"] = "SoundMixer Pro";

        // ============ 文件对话框 ============
        d["Dlg.AddTitle"] = "选择音频文件";
        d["Dlg.AudioFilter"] = "音频|*.wav;*.mp3;*.ogg;*.flac;*.wma;*.aac|所有文件|*.*";
        d["Dlg.AllFiles"] = "所有文件|*.*";

        // ============ 声音设置窗口 ============
        d["ClipSettings.Title"] = "声音设置";
        d["ClipSettings.EmojiTooltip"] = "点击更换表情";
        d["ClipSettings.Name"] = "名称: ";
        d["ClipSettings.Volume"] = "音量: ";
        d["ClipSettings.VolumeLimit"] = "音量上限:";
        d["ClipSettings.VolumeLimitCustom"] = "自定义…";
        d["ClipSettings.Loop"] = "循环播放";
        d["ClipSettings.Hotkey"] = "热键: ";
        d["ClipSettings.HotkeyTooltip"] = "点击后按下组合键";
        d["HotKey.ConflictWithClip"] = "⚠️ 该快捷键已被片段「{0}」使用，请更换组合键。";
        d["HotKey.OsTaken"] = "快捷键 {0} 已被系统或其他程序占用，无法绑定。";
        d["HotKey.InAppConflictTitle"] = "快捷键冲突";
        d["HotKey.RegisterFailuresTitle"] = "快捷键注册失败";
        d["HotKey.RegisterFailuresBody"] = "以下快捷键注册失败（可能被系统或其他程序占用），播放将无法触发：\n{0}";
        d["ClipSettings.Trim"] = "✂️ 裁剪";
        d["ClipSettings.Export"] = "💾 导出";
        d["ClipSettings.Delete"] = "🗑 删除声音";
        d["ClipSettings.NoTrim"] = "未裁剪";
        d["ClipSettings.DeleteConfirm"] = "删除 \"{0}\"?";
        d["ClipSettings.DeleteTitle"] = "删除";

        // ============ 裁剪窗口 ============
        d["Trim.Title"] = "裁剪片段";
        d["Trim.Of"] = "裁剪: {0}";
        d["Trim.FullDuration"] = "完整时长: {0}";
        d["Trim.StartLabel"] = "开始: {0}";
        d["Trim.EndLabel"] = "结束: {0}";
        d["Trim.SelectedLabel"] = "已选: {0}";
        d["Trim.StartSec"] = "开始（秒）: ";
        d["Trim.EndSec"] = "结束（秒）: ";
        d["Trim.Reset"] = "重置裁剪";
        d["Trim.Apply"] = "应用";
        d["Trim.Time.Min"] = "{0}:{1:D2}.{2:D2}";
        d["Trim.Time.Sec"] = "{0}.{1:D2} 秒";

        // ============ 表情选择窗口 ============
        d["Emoji.Title"] = "选择表情";
        d["Emoji.Search"] = "搜索...";
        d["Emoji.All"] = "全部";
        d["Emoji.Cat.Sounds"] = "声音";
        d["Emoji.Cat.People"] = "人物";
        d["Emoji.Cat.Animals"] = "动物";
        d["Emoji.Cat.Objects"] = "物品";
        d["Emoji.Cat.Food"] = "食物";
        d["Emoji.Cat.Symbols"] = "符号";

        // ============ 悬浮窗 ============
        d["Overlay.Header"] = "🎙 悬浮窗";
        d["Overlay.PinTooltip"] = "置顶显示";
        d["Overlay.HideTooltip"] = "隐藏";

        // ============ 帮助窗口 ============
        d["Help.Title"] = "帮助 · SoundMixer Pro";
        d["Help.Header"] = "SoundMixer Pro 帮助";
        d["Help.Subtitle"] = "关于本程序你需要知道的一切";
        d["Help.Close"] = "关闭";
        d["Help.Nav.Start"] = "🚀 使用入门";
        d["Help.Nav.Audio"] = "🎙 麦克风与输出";
        d["Help.Nav.Soundboard"] = "🎵 音效板";
        d["Help.Nav.Effects"] = "🎤 变声效果";
        d["Help.Nav.Dsp"] = "🎚 均衡器与 DSP";
        d["Help.Nav.Overlay"] = "🖥 游戏悬浮窗";
        d["Help.Nav.Hotkeys"] = "⌨ 热键";
        d["Help.Nav.Themes"] = "🎨 主题";
        d["Help.Nav.Faq"] = "❓ 常见问题";

        d["Help.Section.Start"] = "#H1§🚀 使用入门\n" +
            "#LEAD§SoundMixer Pro 是一款内置音效板的虚拟麦克风混音器。程序实时采集你的声音、进行效果处理、混入音效，再通过虚拟声卡输出到 Discord、Zoom、OBS 等任何软件。\n" +
            "#H2§运行需要什么\n" +
            "#P§本程序仅支持 Windows 10/11（64 位），并要求安装 VB-Audio Virtual Cable 驱动程序——这是一个虚拟音频设备，处理后的声音经由它送入其他程序。\n" +
            "#H2§首次运行 —— 4 步\n" +
            "#STEP§1§安装 VB-Audio Virtual Cable§从 vb-audio.com/Cable 下载，以管理员身份运行 VBCABLE_Setup_x64.exe，然后重启电脑。\n" +
            "#STEP§2§选择设备§在「🔊 混音器」标签页指定你的麦克风、虚拟声卡（CABLE Input）以及用于监听的耳机。\n" +
            "#STEP§3§点击「▶ 启动」§引擎开始采集并处理声音，状态栏将出现「引擎: 开」指示灯。\n" +
            "#STEP§4§配置 Discord/Zoom§在语音设置中选择「CABLE Output」作为麦克风——对方将听到处理后的声音和音效。\n" +
            "#TIP§若没有声音——请检查引擎已启动，且 Discord 中选中的确实是 CABLE Output 而不是物理麦克风。\n" +
            "#H2§接下来做什么\n" +
            "#P§• 点击右上「＋ 添加」把音频文件加入音效板。\n" +
            "#P§• 在「🎚 效果」标签页开启变声效果（机器人、恶魔、回声等）。\n" +
            "#P§• 配置均衡器与降噪，让声音更干净。\n" +
            "#P§• 开启悬浮窗，游戏中也能随时控制。";

        d["Help.Section.Audio"] = "#H1§🎙 麦克风与输出\n" +
            "#LEAD§声音路由与监听设置。\n" +
            "#H2§三个设备\n" +
            "#P§• 麦克风 —— 你的物理输入（HyperX、Blue Yeti、摄像头等）。\n" +
            "#P§• 虚拟声卡 —— CABLE Input（VB-Audio）。处理完毕的混音从这里输出给其他程序。\n" +
            "#P§• 耳机（监听）—— 你用来听自己声音和音效的设备（可选）。\n" +
            "#H2§监听\n" +
            "#P§勾选「🎧 开启监听」即可通过耳机听到自己的声音，便于判断处理后的效果。\n" +
            "#P§两种监听模式：\n" +
            "#P§   • 「🎙 听到自己的声音」—— 耳机中播放处理后的麦克风。\n" +
            "#P§   • 「🔊 听到声音」—— 耳机中播放音效板的声音。\n" +
            "#P§监听音量单独调节，不影响输出到虚拟声卡的音量。\n" +
            "#TIP§监听可随时开关，无需重启引擎；更换耳机也能实时生效。\n" +
            "#H2§电平指示\n" +
            "#P§绿色「输入」条表示麦克风信号电平，紫色「输出」条是送入虚拟声卡的成品混音。若绿色条不动——说明麦克风未被采集。";

        d["Help.Section.Soundboard"] = "#H1§🎵 音效板\n" +
            "#LEAD§可一键叠加在语音上的声音集合。\n" +
            "#H2§添加声音\n" +
            "#P§点击「＋ 添加」或直接将音频文件拖入音效板区域。支持 WAV、MP3、FLAC、OGG、WMA、AAC。\n" +
            "#P§文件会复制到程序目录（%AppData%/SoundMixer/Clips），删除原始文件不影响使用。\n" +
            "#H2§卡片操作\n" +
            "#P§• 点击表情 —— 播放/停止该声音。\n" +
            "#P§• 名称下方滑条 —— 单个声音的音量（0–200%）。\n" +
            "#P§• 点 ⚙ —— 打开声音设置（名称、表情、热键、裁剪、导出、删除）。\n" +
            "#H2§拖拽排序\n" +
            "#P§按住卡片拖动，其他卡片会自动让位并用蓝线指示插入位置。顺序在重启后保留。\n" +
            "#TIP§在设置中双击表情可打开带搜索的分类表情选择器（200+ 表情）。\n" +
            "#H2§裁剪片段\n" +
            "#P§在声音设置（⚙）中点击「✂️ 裁剪」打开可视化编辑器：显示波形和两个标记。将标记按住不动 2 秒会启动自动放大，便于精确定位。";

        d["Help.Section.Effects"] = "#H1§🎤 变声效果\n" +
            "#LEAD§11 种实时变声效果，用于游戏、整蛊和直播。\n" +
            "#H2§如何开启\n" +
            "#P§在「🎚 效果」标签页 →「🎤 变声效果」区域点击效果按钮即时生效，当前效果以主题色高亮。「✕ 关闭」取消全部效果。\n" +
            "#H2§强度滑条\n" +
            "#P§按钮下方为「强度」滑条，对每种效果的影响不同：\n" +
            "#P§   • 尖锐/低音 —— 音高变化的程度。\n" +
            "#P§   • 机器人 —— 调制频率与深度。\n" +
            "#P§   • 回声 —— 反馈强度。\n" +
            "#P§   • 太空 —— 混响的“湿润”程度。\n" +
            "#P§   • 恶魔 —— 降调与失真深度。\n" +
            "#TIP§效果可与均衡器、压缩器叠加使用，彼此独立。\n" +
            "#H2§全部效果（11 种）\n" +
            "#P§🐿 尖锐 —— 升高音调\n" +
            "#P§🔊 低音 —— 降低音调\n" +
            "#P§🤖 机器人 —— 金属嗓音\n" +
            "#P§📡 回声 —— 带重复的回响\n" +
            "#P§🌌 太空 —— 空间混响\n" +
            "#P§☎ 电话 —— 窄带音质如听筒\n" +
            "#P§〰 颤音 —— 音量脉动\n" +
            "#P§🌊 水下 —— 闷闷的咕噜声\n" +
            "#P§📣 扩音 —— 尖锐响亮的扩音器声\n" +
            "#P§🎵 颤音 —— 音高摆动（vibrato）\n" +
            "#P§😈 恶魔 —— 低沉邪恶的嗓音";

        d["Help.Section.Dsp"] = "#H1§🎚 均衡器与处理\n" +
            "#LEAD§让声音更干净、更专业的工具。\n" +
            "#H2§噪声门\n" +
            "#P§在你不说话时自动压低麦克风，消除背景噪声（风扇、键盘、房间回声）。阈值 = 低于该电平视为静音。典型值：−40 dB（温和）到 −25 dB（激进）。\n" +
            "#H2§噪声抑制\n" +
            "#P§自适应滤波器，估算噪声底并加以抑制，强度可调。对持续噪声（空调、风扇）效果很好。\n" +
            "#H2§压缩器\n" +
            "#P§拉平音量：轻声更清晰、大声更柔和，声音更厚实专业。\n" +
            "#P§• 阈值 —— 开始压缩的电平（−30 到 −10 dB）。\n" +
            "#P§• 压缩比 —— 压缩强度（2:1 柔和，8:1 接近限制器）。\n" +
            "#H2§均衡器（10 段）\n" +
            "#P§精细的音色修正。频率：31、62、125、250、500 Hz、1、2、4、8、16 kHz，每段 ±15 dB。\n" +
            "#TIP§暖厚嗓音：提升 100–250 Hz。语言清晰度：提升 2–4 kHz。空气感：提升 8–16 kHz。\n" +
            "#H2§麦克风音量\n" +
            "#P§处理前的总增益，适合较弱的麦克风，范围 0–200%。";

        d["Help.Section.Overlay"] = "#H1§🖥 游戏悬浮窗\n" +
            "#LEAD§显示在所有程序之上的半透明声音面板——无需退出游戏即可操作音效板。\n" +
            "#H2§开启\n" +
            "#P§点击窗口顶部「🖥 悬浮窗」按钮，或使用托盘菜单。悬浮窗默认出现在屏幕右下角。\n" +
            "#H2§操作\n" +
            "#P§• 拖拽 —— 按住悬浮窗任意位置拖动。\n" +
            "#P§• 滚轮 —— 调节透明度（25–100%）。\n" +
            "#P§• 📌 —— 置顶/取消置顶。\n" +
            "#P§• ✕ —— 隐藏悬浮窗（并非关闭）。\n" +
            "#P§• 边角 —— 调整窗口大小。\n" +
            "#H2§声音按钮\n" +
            "#P§音效板中的每个声音显示为表情按钮，点击播放/停止，正在播放的按钮以绿色高亮并带圆点。主窗口的改动（新增、重命名）会立即同步到悬浮窗。\n" +
            "#TIP§悬浮窗不出现于任务栏和 Alt+Tab，像小部件一样工作。全屏独占游戏可能遮挡悬浮窗，建议使用窗口化或无边框模式。";

        d["Help.Section.Hotkeys"] = "#H1§⌨ 热键\n" +
            "#LEAD§即使窗口最小化也能触发的全局组合键。\n" +
            "#H2§两类热键\n" +
            "#P§• 单个声音 —— 在声音设置（⚙）中指定。\n" +
            "#P§• 全局（控制）—— 「🔊 混音器」标签页 →「⚡ 全局热键」。\n" +
            "#H2§全局热键\n" +
            "#P§• ▶/⏸ 启动/停止引擎 —— 开关声音处理。\n" +
            "#P§• ⏹ 停止所有声音 —— 立即停止所有正在播放的声音。\n" +
            "#H2§设置方法\n" +
            "#P§1. 点击热键输入框，出现「按下组合键...」。\n" +
            "#P§2. 按下组合键（例如 Ctrl+F9）。\n" +
            "#P§3. Esc —— 取消，不修改。\n" +
            "#P§4. 「清除」—— 移除设置。\n" +
            "#TIP§建议使用修饰键（Ctrl/Alt/Shift）——纯字母键可能被其他程序在输入时拦截。\n" +
            "#H2§声音热键\n" +
            "#P§在声音设置（⚙）中有「热键」字段。指定唯一组合后，即可在任意程序里不打开 SoundMixer Pro 播放该声音。再次按下停止播放。";

        d["Help.Section.Themes"] = "#H1§🎨 主题\n" +
            "#LEAD§内置 10 套主题 —— 5 套深色、5 套浅色，在窗口顶部选择。\n" +
            "#H2§深色主题\n" +
            "#P§• 紫色（默认）—— 薄荷绿 + 紫。\n" +
            "#P§• 蓝色 —— 青 + 蓝。\n" +
            "#P§• 绿色 —— 青柠 + 祖母绿。\n" +
            "#P§• 酒红 —— 玫红 + 红。\n" +
            "#P§• 石墨 —— 中性专业。\n" +
            "#H2§浅色主题\n" +
            "#P§• 极简 —— 纯净冷色调。\n" +
            "#P§• 沙色 —— 温暖米色。\n" +
            "#P§• 玫瑰 —— 柔和粉彩。\n" +
            "#P§• 薄荷 —— 清爽宁静。\n" +
            "#P§• 云端 —— 中性灰蓝。\n" +
            "#TIP§主题即时生效于所有元素，包括声音卡片和悬浮窗；选择会在重启后保留。";

        d["Help.Section.Faq"] = "#H1§❓ 常见问题\n" +
            "#H2§对方听不到我的声音\n" +
            "#P§检查：1）引擎已启动（状态「开」）；2）Discord/Zoom 中麦克风选择「CABLE Output」；3）已安装 VB-Audio Virtual Cable；4）麦克风电平不为零。\n" +
            "#H2§声音像机器人/有延迟\n" +
            "#P§同时开启的重型效果不要太多。降噪和变声效果最消耗资源。\n" +
            "#H2§没声音但引擎在运行\n" +
            "#P§看「输入」指示灯是否随声音跳动。若不动，请在设置中选择另一只麦克风。\n" +
            "#H2§如何删除声音\n" +
            "#P§打开声音设置（⚙）→「🗑 删除声音」。文件将从存储中删除且不可恢复。\n" +
            "#H2§设置没有保存\n" +
            "#P§设置每 10 秒自动保存一次，退出时也会保存。手动保存用顶部 💾 按钮。\n" +
            "#H2§如何导出声音\n" +
            "#P§在声音设置（⚙）→「💾 导出」。文件将以原始格式保存。\n" +
            "#H2§悬浮窗不显示在游戏上\n" +
            "#P§全屏独占游戏会遮住悬浮窗。请将游戏切换为窗口化或无边框模式。\n" +
            "#H2§热键不工作\n" +
            "#P§可能与其他程序冲突。请换一个组合键，最好带修饰键（Ctrl/Alt/Shift）。";
    }
}
