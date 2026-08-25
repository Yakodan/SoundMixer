using System.Collections.Generic;

namespace SoundMixer.App.Localization;

internal static partial class Localizations
{
    static partial void FillEn(Dictionary<string, string> d)
    {
        // ============ 通用 ============
        d["Common.Clear"] = "Clear";
        d["Common.Cancel"] = "Cancel";
        d["Common.Save"] = "Save";
        d["Common.None"] = "None";
        d["Common.Enable"] = "Enable";
        d["Common.Threshold"] = "Threshold: ";
        d["Common.On"] = "on";
        d["Common.Off"] = "off";
        d["Common.SecShort"] = "{0:F1}s";
        d["App.Lang"] = "Language: ";
        d["App.ErrorTitle"] = "SoundMixer Pro Error";
        d["App.CloseBehavior.Tray"] = "Hide to system tray";
        d["App.CloseBehavior.Exit"] = "Exit immediately";
        d["HotKey.CardConflicted"] = "Hotkey taken";
        d["InputDlg.Title"] = "Input";
        d["InputDlg.OK"] = "OK";
        d["InputDlg.VolumeLimitPrompt"] = "Enter the volume limit in percent (5% – 500%):";
        d["InputDlg.VolumeLimitHint"] = "Enter a number between 5 and 500, e.g. 250 for 250%.";
        d["Splash.Subtitle"] = "Virtual audio mixer";
        d["Splash.Loading"] = "Loading…";
        d["Splash.Initializing"] = "Initializing audio engine…";
        d["Splash.LoadingClips"] = "Loading sound clips…";
        d["Splash.Starting"] = "Starting interface…";
        d["Splash.Version"] = "Version {0}";
        d["Splash.Copyright"] = "© 2024-2026 Yakodan & D BOY · MIT License";
        d["Splash.ClipsLoaded"] = "{0} sound clip(s) loaded";
        d["Driver.NoCableTitle"] = "Virtual audio cable not detected";
        d["Driver.NoCableBody"] = "SoundMixer needs a VB-Cable virtual audio cable to work (it sends the processed sound to CABLE Input for Discord/Zoom, etc.). No matching device was detected.\n\nLaunch the official VB-Cable installer now?";
        d["Driver.InstallNow"] = "Install now";
        d["Driver.Later"] = "Later";
        d["Driver.InstallLaunched"] = "The VB-Cable installer was launched. Follow its steps (a reboot may be needed), then refresh the device list.";
        d["Driver.ZipMissing"] = "The bundled driver pack (VBCABLE_Driver_Pack43.zip) was not found. Please download VB-Cable from vb-cable.com and install it.";
        d["Driver.LaunchFailed"] = "Could not launch the installer (admin rights may have been denied). Please run VBCABLE_Setup_x64.exe manually as administrator.";

        // ============ About window ============
        d["About.Title"] = "About SoundMixer Pro";
        d["About.Description"] = "A free virtual microphone mixer with a built-in soundboard for Windows. Based on the open-source project by Yakodan, maintained by D BOY.";
        d["About.Author"] = "Maintainer";
        d["About.BasedOn"] = "Based on";
        d["About.Repository"] = "Repository";
        d["About.License"] = "License";
        d["About.Ok"] = "OK";

        // ============ Theme names ============
        d["Theme.Name.DarkPurple"] = "Dark · Purple";
        d["Theme.Name.DarkSlate"] = "Dark · Graphite";
        d["Theme.Name.LightClean"] = "Light · Clean";
        d["Theme.Name.LightWarm"] = "Light · Sand";

        // ============ 主窗口 ============
        d["Main.Overlay"] = "🖥 Overlay";
        d["Main.OverlayTooltip"] = "Show/hide game overlay";
        d["Main.HelpTooltip"] = "Help";
        d["Main.ThemeLabel"] = "Theme: ";
        d["Main.RefreshTooltip"] = "Refresh device list";
        d["Main.SaveTooltip"] = "Save settings";
        d["Main.AboutTooltip"] = "About";
        d["Main.Tab.Mixer"] = "🔊 Mixer";
        d["Main.Tab.Effects"] = "🎚 Effects";
        d["Main.Section.Devices"] = "Devices";
        d["Main.Device.Mic"] = "Microphone";
        d["Main.Device.VirtualCable"] = "Virtual Cable";
        d["Main.Device.Output"] = "Headphones (monitor)";
        d["Main.Section.Levels"] = "Signal levels";
        d["Main.Level.Input"] = "Input";
        d["Main.Level.Output"] = "Output";
        d["Main.Section.Volume"] = "Volume & monitor";
        d["Main.Volume.Mic"] = "Microphone: ";
        d["Main.Volume.Soundboard"] = "Soundboard: ";
        d["Main.Volume.MonitorToggle"] = "🎧 Enable monitoring";
        d["Main.Volume.MonitorMic"] = "🎙 Hear your voice";
        d["Main.Volume.MonitorSnd"] = "🔊 Hear sounds";
        d["Main.Volume.MonitorVolume"] = "Monitor volume: ";
        d["Main.Section.Hotkeys"] = "⚡ Global hotkeys";
        d["Main.Section.App"] = "⚙️ App";
        d["Main.App.CloseBehavior"] = "On close button:";
        d["Main.Hotkeys.Engine"] = "▶/⏸ Start / stop engine";
        d["Main.Hotkeys.StopAll"] = "⏹ Stop all sounds";
        d["Main.HotkeyTooltip"] = "Click and press a key combination";
        d["Main.HotkeyPlaceholder"] = "Press a combination...";
        d["Main.Fx.Group.Voice"] = "🎤 Voice effects";
        d["Main.Fx.Off"] = "✕ Off";
        d["Main.Fx.Squeaky"] = "🐿 Squeaky";
        d["Main.Fx.Bass"] = "🔊 Bass";
        d["Main.Fx.Robot"] = "🤖 Robot";
        d["Main.Fx.Echo"] = "📡 Echo";
        d["Main.Fx.Space"] = "🌌 Space";
        d["Main.Fx.Phone"] = "☎ Phone";
        d["Main.Fx.Tremolo"] = "〰 Tremolo";
        d["Main.Fx.Underwater"] = "🌊 Underwater";
        d["Main.Fx.Megaphone"] = "📣 Megaphone";
        d["Main.Fx.Vibrato"] = "🎵 Vibrato";
        d["Main.Fx.Demon"] = "😈 Demon";
        d["Main.Fx.Intensity"] = "Intensity: ";
        d["Main.Fx.Group.Gain"] = "🎚 Gain";
        d["Main.Fx.GainDb"] = "Gain: ";
        d["Main.Fx.Group.NoiseGate"] = "🔇 Noise gate";
        d["Main.Fx.Group.NoiseSuppression"] = "🧹 Noise suppression";
        d["Main.Fx.Degree"] = "Amount: ";
        d["Main.Fx.Group.Compressor"] = "🔨 Compressor";
        d["Main.Fx.CompressionRatio"] = "Compression ratio: ";
        d["Main.Fx.Group.Equalizer"] = "🎛 Equalizer (10 bands)";
        d["Main.Soundboard.Title"] = "🎵 Sounds";
        d["Main.Soundboard.Add"] = "＋ Add";
        d["Main.Soundboard.StopAll"] = "⏹ Stop all";
        d["Main.Soundboard.EmptyTitle"] = "Nothing here yet";
        d["Main.Soundboard.EmptyHint"] = "Press 「＋ Add」 or drag audio files here";
        d["Main.Footer.Storage"] = "💾 Storage: ";
        d["Main.Footer.Sounds"] = "Sounds: ";
        d["Main.Status.Engine"] = "Engine: ";
        d["Main.StartStopStart"] = "▶ Start";
        d["Main.StartStopStop"] = "⏹ Stop";

        // ============ 状态消息 ============
        d["Msg.Ready"] = "Ready";
        d["Msg.Error"] = "Error: {0}";
        d["Msg.Warning"] = "Warning: {0}";
        d["Msg.EngineRunning"] = "Engine running";
        d["Msg.EngineStopped"] = "Engine stopped";
        d["Msg.Added"] = "Added: {0}";
        d["Msg.AddError"] = "Error — {0}: {1}";
        d["Msg.Exported"] = "Exported: {0}";
        d["Msg.VoiceEffect"] = "Voice effect: {0}";
        d["Msg.Saved"] = "Settings saved";
        d["Msg.OverlayShown"] = "Overlay shown";
        d["Msg.TrimApplied"] = "Trim applied: {0}";
        d["Msg.EngineHotkey"] = "Engine hotkey: {0}";
        d["Msg.StopAllHotkey"] = "Stop-all hotkey: {0}";
        d["Fx.Name.0"] = "off";
        d["Fx.Name.1"] = "squeaky";
        d["Fx.Name.2"] = "bass";
        d["Fx.Name.3"] = "robot";
        d["Fx.Name.4"] = "echo";
        d["Fx.Name.5"] = "space";
        d["Fx.Name.6"] = "phone";
        d["Fx.Name.7"] = "tremolo";
        d["Fx.Name.8"] = "underwater";
        d["Fx.Name.9"] = "megaphone";
        d["Fx.Name.10"] = "vibrato";
        d["Fx.Name.11"] = "demon";

        // ============ 托盘菜单 ============
        d["Tray.ShowWindow"] = "Show window";
        d["Tray.Overlay"] = "🖥 Overlay";
        d["Tray.StartStop"] = "Start/Stop";
        d["Tray.AutoStart"] = "Auto start";
        d["Tray.Exit"] = "Exit";
        d["Tray.Help"] = "❓ Help";
        d["Tray.Tooltip"] = "SoundMixer Pro";

        // ============ 文件对话框 ============
        d["Dlg.AddTitle"] = "Select audio files";
        d["Dlg.AudioFilter"] = "Audio|*.wav;*.mp3;*.ogg;*.flac;*.wma;*.aac|All files|*.*";
        d["Dlg.AllFiles"] = "All files|*.*";

        // ============ Sound settings window ============
        d["ClipSettings.Title"] = "Sound settings";
        d["ClipSettings.EmojiTooltip"] = "Click to change";
        d["ClipSettings.Name"] = "Name: ";
        d["ClipSettings.Volume"] = "Volume: ";
        d["ClipSettings.VolumeLimit"] = "Volume limit:";
        d["ClipSettings.VolumeLimitCustom"] = "Custom…";
        d["ClipSettings.Loop"] = "Loop";
        d["ClipSettings.Hotkey"] = "Hotkey: ";
        d["ClipSettings.HotkeyTooltip"] = "Click and press a combination";
        d["HotKey.ConflictWithClip"] = "⚠️ This hotkey is already used by clip “{0}”. Please choose another combination.";
        d["HotKey.OsTaken"] = "Hotkey {0} is already taken by the system or another program.";
        d["HotKey.InAppConflictTitle"] = "Hotkey conflict";
        d["HotKey.RegisterFailuresTitle"] = "Hotkey registration failed";
        d["HotKey.RegisterFailuresBody"] = "The following hotkeys failed to register (likely taken by the system or another program) and will not trigger playback:\n{0}";
        d["ClipSettings.Trim"] = "✂️ Trim";
        d["ClipSettings.Export"] = "💾 Export";
        d["ClipSettings.Delete"] = "🗑 Delete sound";
        d["ClipSettings.NoTrim"] = "No trim";
        d["ClipSettings.DeleteConfirm"] = "Delete \"{0}\"?";
        d["ClipSettings.DeleteTitle"] = "Delete";

        // ============ Trim editor window ============
        d["Trim.Title"] = "Trim clip";
        d["Trim.Of"] = "Trim: {0}";
        d["Trim.FullDuration"] = "Full duration: {0}";
        d["Trim.StartLabel"] = "Start: {0}";
        d["Trim.EndLabel"] = "End: {0}";
        d["Trim.SelectedLabel"] = "Selected: {0}";
        d["Trim.StartSec"] = "Start (sec): ";
        d["Trim.EndSec"] = "End (sec): ";
        d["Trim.Reset"] = "Reset trim";
        d["Trim.Apply"] = "Apply";
        d["Trim.Time.Min"] = "{0}:{1:D2}.{2:D2}";
        d["Trim.Time.Sec"] = "{0}.{1:D2}s";

        // ============ Emoji picker window ============
        d["Emoji.Title"] = "Choose emoji";
        d["Emoji.Search"] = "Search...";
        d["Emoji.All"] = "All";
        d["Emoji.Cat.Sounds"] = "Sounds";
        d["Emoji.Cat.People"] = "People";
        d["Emoji.Cat.Animals"] = "Animals";
        d["Emoji.Cat.Objects"] = "Objects";
        d["Emoji.Cat.Food"] = "Food";
        d["Emoji.Cat.Symbols"] = "Symbols";

        // ============ Overlay ============
        d["Overlay.Header"] = "🎙 Overlay";
        d["Overlay.PinTooltip"] = "Pin on top";
        d["Overlay.HideTooltip"] = "Hide";

        // ============ Help window ============
        d["Help.Title"] = "Help · SoundMixer Pro";
        d["Help.Header"] = "SoundMixer Pro Help";
        d["Help.Subtitle"] = "Everything you need to know";
        d["Help.Close"] = "Close";
        d["Help.Nav.Start"] = "🚀 Getting Started";
        d["Help.Nav.Audio"] = "🎙 Microphone & Output";
        d["Help.Nav.Soundboard"] = "🎵 Soundboard";
        d["Help.Nav.Effects"] = "🎤 Voice Effects";
        d["Help.Nav.Dsp"] = "🎚 Equalizer & DSP";
        d["Help.Nav.Overlay"] = "🖥 Game Overlay";
        d["Help.Nav.Hotkeys"] = "⌨ Hotkeys";
        d["Help.Nav.Themes"] = "🎨 Themes";
        d["Help.Nav.Faq"] = "❓ FAQ";

        d["Help.Section.Start"] = "#H1§🚀 Getting Started\n" +
            "#LEAD§SoundMixer Pro is a virtual microphone mixer with a built-in soundboard. It captures your voice, processes it in real time, mixes in sounds, and outputs through a virtual audio cable to Discord, Zoom, OBS, or any other program.\n" +
            "#H2§What you need\n" +
            "#P§The app runs only on Windows 10/11 (64-bit) and requires the VB-Audio Virtual Cable driver — a virtual audio device through which the processed sound reaches other programs.\n" +
            "#H2§First run — 4 steps\n" +
            "#STEP§1§Install VB-Audio Virtual Cable§Download from vb-audio.com/Cable, run VBCABLE_Setup_x64.exe as administrator, and restart your computer.\n" +
            "#STEP§2§Choose devices§In the '🔊 Mixer' tab select your microphone, virtual cable (CABLE Input), and headphones for monitoring.\n" +
            "#STEP§3§Press '▶ Start'§The engine starts capturing and processing sound. The status bar shows the 'Engine: on' indicator.\n" +
            "#STEP§4§Configure Discord/Zoom§In voice settings choose 'CABLE Output' as the microphone — others will hear the processed voice and sounds.\n" +
            "#TIP§If there is no sound, check that the engine is running and Discord uses CABLE Output rather than your physical microphone.\n" +
            "#H2§What's next\n" +
            "#P§• Add sounds to the soundboard — right panel, the '＋ Add' button.\n" +
            "#P§• Enable voice effects — the '🎚 Effects' tab (robot, demon, echo, etc.).\n" +
            "#P§• Configure the equalizer and noise suppression for a clean voice.\n" +
            "#P§• Enable the overlay to control sounds right during a game.";

        d["Help.Section.Audio"] = "#H1§🎙 Microphone & Output\n" +
            "#LEAD§Sound routing and monitoring setup.\n" +
            "#H2§Three devices\n" +
            "#P§• Microphone — your physical input (HyperX, Blue Yeti, webcam, etc.).\n" +
            "#P§• Virtual cable — CABLE Input (VB-Audio). The final mix is sent here for other programs.\n" +
            "#P§• Headphones (monitor) — where you listen to yourself and the sounds (optional).\n" +
            "#H2§Monitoring\n" +
            "#P§Enable the '🎧 Enable monitoring' checkbox to hear yourself through headphones. This helps evaluate how your voice sounds after processing.\n" +
            "#P§Two monitoring modes:\n" +
            "#P§   • '🎙 Hear your voice' — processed microphone in headphones.\n" +
            "#P§   • '🔊 Hear sounds' — soundboard sounds in headphones.\n" +
            "#P§Monitor volume is set separately and does not affect the virtual-cable output.\n" +
            "#TIP§Monitoring can be toggled on the fly without restarting the engine. Changing headphones also works in real time.\n" +
            "#H2§Level meters\n" +
            "#P§The green 'Input' bar shows the microphone signal level; the purple 'Output' bar shows the final mix going to the virtual cable. If the green bar does not move, the microphone is not being captured.";

        d["Help.Section.Soundboard"] = "#H1§🎵 Soundboard\n" +
            "#LEAD§A collection of sounds you can play over your voice with one click.\n" +
            "#H2§Adding sounds\n" +
            "#P§Press '＋ Add' or simply drag audio files into the soundboard area. Supported: WAV, MP3, FLAC, OGG, WMA, AAC.\n" +
            "#P§Files are copied to the app folder (%AppData%/SoundMixer/Clips), so deleting the originals breaks nothing.\n" +
            "#H2§Working with cards\n" +
            "#P§• Click the emoji — play / stop the sound.\n" +
            "#P§• The slider under the name — clip volume (0–200%).\n" +
            "#P§• The ⚙ button — open clip settings (name, emoji, hotkey, trim, export, delete).\n" +
            "#H2§Drag & drop\n" +
            "#P§Hold a card and drag — others move apart showing a blue insertion line. Order is preserved across restarts.\n" +
            "#TIP§Double-clicking the emoji in settings opens a searchable, categorized picker of 200+ emojis.\n" +
            "#H2§Trimming clips\n" +
            "#P§In clip settings (⚙) press '✂️ Trim'. A visual editor opens with a waveform and two markers. Holding a marker still for 2 seconds enables auto-zoom for precise trimming.";

        d["Help.Section.Effects"] = "#H1§🎤 Voice Effects\n" +
            "#LEAD§11 real-time effects that change your voice. For games, pranks, and streams.\n" +
            "#H2§How to enable\n" +
            "#P§In the '🎚 Effects' tab → '🎤 Voice effects' section, press the effect button — it applies instantly. The active effect is highlighted with the theme color. '✕ Off' disables all effects.\n" +
            "#H2§Intensity slider\n" +
            "#P§Below the buttons is the 'Intensity' slider. It affects each effect differently:\n" +
            "#P§   • Squeaky/Bass — how much the pitch changes.\n" +
            "#P§   • Robot — modulation frequency and depth.\n" +
            "#P§   • Echo — feedback strength.\n" +
            "#P§   • Space — reverb 'wetness'.\n" +
            "#P§   • Demon — depth of pitch-down and distortion.\n" +
            "#TIP§Effects can be combined with the equalizer and compressor — they work independently.\n" +
            "#H2§All effects (11)\n" +
            "#P§🐿 Squeaky — raises pitch\n" +
            "#P§🔊 Bass — lowers pitch\n" +
            "#P§🤖 Robot — metallic voice\n" +
            "#P§📡 Echo — repeated reverberation\n" +
            "#P§🌌 Space — spatial reverb\n" +
            "#P§☎ Phone — narrow band like a handset\n" +
            "#P§〰 Tremolo — volume pulsation\n" +
            "#P§🌊 Underwater — muffled bubbling\n" +
            "#P§📣 Megaphone — sharp loud sound\n" +
            "#P§🎵 Vibrato — pitch wobble\n" +
            "#P§😈 Demon — low evil voice";

        d["Help.Section.Dsp"] = "#H1§🎚 Equalizer & Processing\n" +
            "#LEAD§Tools for a clean, professional voice.\n" +
            "#H2§Noise gate\n" +
            "#P§Automatically mutes the microphone when you are silent. Removes background noise (fans, keyboard, room echo). Threshold — the level below which sound counts as silence. Typical values: −40 dB (gentle) to −25 dB (aggressive).\n" +
            "#H2§Noise suppression\n" +
            "#P§An adaptive filter that estimates the noise floor and suppresses it. Strength is adjustable with the slider. Works well on constant noise (air conditioners, coolers).\n" +
            "#H2§Compressor\n" +
            "#P§Levels out the volume: quiet sounds become clearer, loud ones softer. The voice sounds denser and more professional.\n" +
            "#P§• Threshold — the level where compression starts (−30 to −10 dB).\n" +
            "#P§• Ratio — how hard to compress (2:1 gentle, 8:1 limiter).\n" +
            "#H2§Equalizer (10 bands)\n" +
            "#P§Fine timbre correction. Frequencies: 31, 62, 125, 250, 500 Hz, 1, 2, 4, 8, 16 kHz. ±15 dB per band.\n" +
            "#TIP§Warm voice: boost 100–250 Hz. Speech clarity: boost 2–4 kHz. Air: boost 8–16 kHz.\n" +
            "#H2§Microphone volume\n" +
            "#P§Overall pre-processing gain. Useful for quiet microphones. Range 0–200%.";

        d["Help.Section.Overlay"] = "#H1§🖥 Game Overlay\n" +
            "#LEAD§A translucent sound panel above any program — control the soundboard without leaving your game.\n" +
            "#H2§Enabling\n" +
            "#P§Press '🖥 Overlay' in the app header or choose the item in the tray context menu. The overlay appears in the bottom-right corner of the screen.\n" +
            "#H2§Controls\n" +
            "#P§• Drag — hold the overlay anywhere and move it.\n" +
            "#P§• Mouse wheel — adjusts transparency (25–100%).\n" +
            "#P§• 📌 — pin / unpin on top of all windows.\n" +
            "#P§• ✕ — hide the overlay (not close).\n" +
            "#P§• Corner — resize the window.\n" +
            "#H2§Sound buttons\n" +
            "#P§Each soundboard clip appears as an emoji button. Click to play/stop. Playing buttons are highlighted green with a dot indicator. Changes in the main window (new sounds, renames) are reflected immediately.\n" +
            "#TIP§The overlay does not appear in the taskbar or Alt+Tab — it works like a widget. Fullscreen exclusive games may cover it; use windowed or borderless mode.";

        d["Help.Section.Hotkeys"] = "#H1§⌨ Hotkeys\n" +
            "#LEAD§Global combinations that work even when the window is minimized.\n" +
            "#H2§Two types\n" +
            "#P§• Per sound — assigned in clip settings (⚙).\n" +
            "#P§• Global (control) — in the '🔊 Mixer' tab → '⚡ Global hotkeys'.\n" +
            "#H2§Global keys\n" +
            "#P§• ▶/⏸ Start/stop engine — toggles processing.\n" +
            "#P§• ⏹ Stop all sounds — instantly stops all playing clips.\n" +
            "#H2§Assigning\n" +
            "#P§1. Click the key field — 'Press a combination...' appears.\n" +
            "#P§2. Press the desired combination (e.g. Ctrl+F9).\n" +
            "#P§3. Esc — cancel, no change.\n" +
            "#P§4. 'Clear' — remove the assignment.\n" +
            "#TIP§Use modifiers (Ctrl/Alt/Shift) — plain letter keys may be captured by other programs while typing.\n" +
            "#H2§Sound hotkeys\n" +
            "#P§Clip settings (⚙) include a 'Hotkey' field. Assign a unique combination and the sound can be played from any program without opening SoundMixer Pro. Pressing again stops it.";

        d["Help.Section.Themes"] = "#H1§🎨 Themes\n" +
            "#LEAD§10 built-in themes — 5 dark and 5 light. Choose at the top of the app.\n" +
            "#H2§Dark themes\n" +
            "#P§• Purple (default) — mint green + purple.\n" +
            "#P§• Blue — turquoise + blue.\n" +
            "#P§• Green — lime + emerald.\n" +
            "#P§• Maroon — rose + red.\n" +
            "#P§• Graphite — neutral, professional.\n" +
            "#H2§Light themes\n" +
            "#P§• Clean — pure cool tones.\n" +
            "#P§• Sand — warm beige.\n" +
            "#P§• Rose — gentle pastel.\n" +
            "#P§• Mint — fresh, calm.\n" +
            "#P§• Cloud — neutral grey-blue.\n" +
            "#TIP§The theme applies instantly to all elements, including sound cards and the overlay. The choice persists between launches.";

        d["Help.Section.Faq"] = "#H1§❓ FAQ\n" +
            "#H2§Others can't hear my voice\n" +
            "#P§Check: 1) engine is running (status 'on'); 2) Discord/Zoom uses 'CABLE Output' as the microphone; 3) VB-Audio Virtual Cable is installed; 4) microphone level is not zero.\n" +
            "#H2§Robotic sound / latency\n" +
            "#P§Make sure not too many heavy effects are enabled at once. Noise suppression and voice effects are the most resource-hungry.\n" +
            "#H2§No sound, but the engine runs\n" +
            "#P§Check the 'Input' meter — it should react to your voice. If not, pick another microphone in settings.\n" +
            "#H2§How to delete a sound?\n" +
            "#P§Open clip settings (⚙) → '🗑 Delete sound'. The file is removed from storage without recovery.\n" +
            "#H2§Changes are not saved\n" +
            "#P§Settings are saved automatically every 10 seconds and on exit. Force-save with the 💾 button in the header.\n" +
            "#H2§How to export a sound?\n" +
            "#P§In clip settings (⚙) → '💾 Export'. The file is saved in its original format.\n" +
            "#H2§Overlay not above the game\n" +
            "#P§Fullscreen exclusive games hide overlays. Switch the game to windowed or borderless mode.\n" +
            "#H2§Hotkey does not work\n" +
            "#P§It may be taken by another program. Try another combination, preferably with a modifier (Ctrl/Alt/Shift).";
    }
}
