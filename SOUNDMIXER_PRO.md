\# SoundMixer Pro — Complete Application Overview



\## Table of Contents



1\. \[What is SoundMixer Pro?](#what-is-soundmixer-pro)

2\. \[Core Architecture](#core-architecture)

3\. \[Audio Pipeline](#audio-pipeline)

4\. \[Feature Catalog](#feature-catalog)

5\. \[User Interface](#user-interface)

6\. \[DSP Processing Chain](#dsp-processing-chain)

7\. \[Soundboard System](#soundboard-system)

8\. \[Storage \& Persistence](#storage--persistence)

9\. \[Theme System](#theme-system)

10\. \[Hotkey System](#hotkey-system)

11\. \[System Tray \& Auto-Start](#system-tray--auto-start)

12\. \[Technical Stack](#technical-stack)

13\. \[Project Structure](#project-structure)

14\. \[Build \& Publish](#build--publish)

15\. \[Known Limitations](#known-limitations)



\---



\## What is SoundMixer Pro?



SoundMixer Pro is a \*\*virtual microphone mixer with an integrated soundboard\*\* for Windows. It captures audio from a real microphone, applies real-time DSP effects (equalization, noise gating, compression), mixes in pre-loaded sound clips from a soundboard, and outputs the combined stream through a virtual audio device (VB-Audio Virtual Cable).



Other applications (Discord, Zoom, Teams, OBS, games) see this virtual device as a microphone input, receiving both the user's processed voice and any triggered soundboard clips.



\*\*Primary use case:\*\* enhancing voice communication with sound effects, background music, or pre-recorded clips during calls, streams, or recordings.



\---



\## Core Architecture



\### Design Pattern: MVVM (Model-View-ViewModel)



| Layer | Project | Responsibility |

|-------|---------|---------------|

| \*\*Model\*\* | `SoundMixer.Core` | Audio engine, DSP processors, soundboard logic, data models |

| \*\*ViewModel\*\* | `SoundMixer.App` | UI state, commands, data binding for WPF |

| \*\*View\*\* | `SoundMixer.App` | XAML windows, controls, themes |



\### Key Classes



| Class | Role |

|-------|------|

| `AudioEngine` | Central orchestrator. Connects microphone → DSP → mixer → virtual cable + monitor |

| `AudioDeviceManager` | WASAPI device enumeration and selection |

| `MicrophoneCapture` | Captures audio from the selected input device via WASAPI |

| `VirtualOutputWriter` | Writes the mixed audio stream to the virtual cable device |

| `SoundboardManager` | Manages the collection of loaded sound clips |

| `SoundClip` | Represents a single loaded audio file with playback state |

| `SoundClipStorage` | Filesystem operations: import, export, delete audio files |

| `MainViewModel` | Top-level ViewModel: device selection, levels, DSP settings, soundboard list |

| `SoundClipViewModel` | Per-clip ViewModel: name, emoji, volume, loop, hotkey, trim info |

| `EqualizerProcessor` | 10-band peaking EQ via BiQuad IIR filters |

| `NoiseGateProcessor` | Envelope-following noise gate with attack/hold/release |

| `CompressorProcessor` | Dynamic range compressor with threshold, ratio, makeup gain |

| `GlobalHotKeyManager` | Win32 RegisterHotKey wrapper for system-wide hotkeys |

| `ThemeManager` | Loads and applies ResourceDictionary theme files |



\---



\## Audio Pipeline



\### Signal Flow (simplified)

\[Real Microphone] ──▶ WASAPI Capture ──▶ float\[] buffer

│

┌─────────▼──────────┐

│ DSP Chain │

│ Gain → Gate → Supp │

│ → EQ → Compressor │

└─────────┬──────────┘

│ processedMic\[]

│

┌─────────────────────────▼────────────────────┐

│ AudioMixer.Mix(processedMic, soundboard\[]) │

│ → mixedOutput\[] │

└─────────────────────────┬────────────────────┘

│

┌───────────────┼───────────────┐

▼ ▼

\[Virtual Cable Output] \[Monitor Output]

(CABLE Input device) (Headphones)

│

▼

\[Discord/Zoom/Teams]

(sees as microphone)



text





\### Buffer Flow Details



1\. \*\*WASAPI Capture\*\* provides `float\[]` buffer in the native format of the microphone

2\. \*\*Microphone volume\*\* is applied: `buffer\[i] \*= micVolume`

3\. \*\*DSP chain\*\* processes in-place (no allocations in the hot path):

&#x20;  - Gain → Noise Gate → Noise Suppression → Equalizer → Compressor

4\. \*\*Soundboard\*\* reads mixed output from all playing clips into a separate buffer

5\. \*\*Soundboard attenuation\*\* is applied: `buffer\[i] \*= soundboardVolume \* 0.10`

&#x20;  - The `0.10` constant ensures soundboard sounds are never overwhelmingly loud even at 100% slider

6\. \*\*Main mixer\*\* combines processed microphone and soundboard into `mixedOutput\[]`

7\. \*\*Virtual cable\*\* receives `mixedOutput\[]` via `WasapiOut`

8\. \*\*Monitor\*\* (if enabled) mixes selected sources (mic, soundboard, or both) with monitor volume



\### Latency



\- WASAPI is configured for \*\*shared mode with 10ms buffer\*\*

\- All DSP operates on incoming buffer sizes (\~10ms at 48kHz)

\- No additional buffering in the application layer

\- Total round-trip latency: approximately \*\*10-20ms\*\*



\---



\## Feature Catalog



\### Audio Processing



| Feature | Implementation | Parameters |

|---------|---------------|------------|

| \*\*Gain\*\* | Multiplier applied to microphone buffer | -60dB to +30dB |

| \*\*Noise Gate\*\* | Envelope follower with attack/hold/release | Threshold: -60 to -10dB; Attack: 1ms; Release: 100ms; Hold: 50ms |

| \*\*Noise Suppression\*\* | Spectral noise floor estimation (learning mode) | Suppression amount: 0.0-1.0 |

| \*\*10-band Equalizer\*\* | BiQuad peaking filters (Audio EQ Cookbook) | 31, 62, 125, 250, 500, 1K, 2K, 4K, 8K, 16K Hz; ±15dB per band |

| \*\*Compressor\*\* | Envelope-following compressor | Threshold: -50 to 0dB; Ratio: 1:1 to 20:1; Makeup gain |



\### Soundboard



| Feature | Details |

|---------|---------|

| \*\*Supported Formats\*\* | WAV, MP3, FLAC, OGG, WMA, AAC |

| \*\*Storage\*\* | Files copied to `%AppData%/SoundMixer/Clips/` on import; original file can be deleted |

| \*\*Clip Volume\*\* | Per-clip slider, 0% to 200% |

| \*\*Clip Looping\*\* | Toggle per clip |

| \*\*Clip Trimming\*\* | Visual waveform editor with start/end markers |

| \*\*Emoji Icons\*\* | Built-in emoji picker with 7 categories, 200+ emojis |

| \*\*Custom Names\*\* | Editable display name per clip (original filename preserved) |

| \*\*Global Hotkeys\*\* | Win32 system-wide hotkeys; works when app is minimized |

| \*\*Drag \& Drop\*\* | Reorder clips by dragging in the UI |

| \*\*Export\*\* | Export any stored clip back to a user-chosen file |

| \*\*Deletion\*\* | Removes clip from UI and deletes stored copy |



\### Monitoring



| Feature | Details |

|---------|---------|

| \*\*Master Toggle\*\* | Enable/disable all monitoring |

| \*\*Microphone Monitoring\*\* | Hear your own processed voice |

| \*\*Soundboard Monitoring\*\* | Hear soundboard sounds independently of your voice |

| \*\*Monitor Volume\*\* | Separate volume control (0-100%) |



\### User Interface



| Feature | Details |

|---------|---------|

| \*\*Layout\*\* | Left panel: settings, levels, DSP controls, equalizer. Right panel: soundboard cards |

| \*\*Level Meters\*\* | Real-time input and output level bars |

| \*\*Status Bar\*\* | Running state indicator, status messages, storage usage |

| \*\*Device Selection\*\* | Dropdowns for microphone, virtual cable, monitor output |

| \*\*6 Color Themes\*\* | Dark Purple, Dark Blue, Dark Green, Dark Red, Light Clean, Light Warm |



\### System Integration



| Feature | Details |

|---------|---------|

| \*\*System Tray\*\* | Minimize to tray; right-click menu: Show, Start/Stop, Autostart, Exit |

| \*\*Auto-Start\*\* | Registry entry in `HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run` |

| \*\*Auto-Save\*\* | Settings saved every 10 seconds + on any soundboard change + on exit |

| \*\*Minimized Start\*\* | `--minimized` command-line argument for auto-start |



\---



\## User Interface



\### Main Window Layout

┌─────────────────────────────────────────────────────────────────┐

│ 🎙 SoundMixer Pro \[▶ Start] \[ComboBox Theme] \[🔄] \[💾] │

├──────────────────┬──────────────────────────────────────────────┤

│ Left Panel (320px) │ Right Panel (flex) │

│ │ │

│ 🔊 Devices │ 🎵 Soundboard │

│ Microphone dropdown │ \[+ Add] \[Stop All] │

│ Virtual Cable dropdown │ │

│ Headphones dropdown │ ┌──────┐ ┌──────┐ ┌──────┐ │

│ │ │ 😂 │ │ 💣 │ │ 🔥 │ │

│ 📊 Levels │ │ Name │ │ Name │ │ Name │ │

│ Input bar \[green] │ │ 3.2s │ │ 1.0s │ │ 5.6s │ │

│ Output bar \[purple] │ └──────┘ └──────┘ └──────┘ │

│ │ │

│ 🎚 Volume \& Monitoring │ │

│ Mic slider │ │

│ Soundboard slider │ │

│ Monitor toggle │ │

│ Mic monitor toggle │ │

│ Soundboard monitor toggle │ │

│ │ │

│ 🔇 Noise Gate │ │

│ Enable checkbox │ │

│ Threshold slider │ │

│ │ │

│ 🔨 Compressor │ │

│ Enable checkbox │ │

│ Threshold slider │ │

│ Ratio slider │ │

│ │ │

│ 🎛 Equalizer │ │

│ 31Hz \[slider] ±0.0dB │ │

│ 62Hz \[slider] ±0.0dB │ │

│ 125Hz \[slider] ±0.0dB │ │

│ 250Hz \[slider] ±0.0dB │ │

│ 500Hz \[slider] ±0.0dB │ │

│ 1KHz \[slider] ±0.0dB │ │

│ 2KHz \[slider] ±0.0dB │ │

│ 4KHz \[slider] ±0.0dB │ │

│ 8KHz \[slider] ±0.0dB │ │

│ 16KHz \[slider] ±0.0dB │ │

├──────────────────┴──────────────────────────────────────────────┤

│ Status: 🟢 Running ○ Active: True 📁 Storage: 2.4 MB │

└─────────────────────────────────────────────────────────────────┘



text





\### Sound Card (compact view)

┌──────────────┐

│ ┌──────┐ │ ← Emoji button (click to play/stop)

│ │ 😂 │ │ 64x64 icon with rounded corners

│ └──────┘ │

│ My Sound │ ← Display name (truncated)

│ 3.2s │ ← Duration

│ ✂️ 1.0-2.5s │ ← Trim info (if trimmed)

│ ⚙ │ ← Settings button (top-right corner)

└──────────────┘



text





\### Clip Settings Window (opened via gear icon)

┌──────────────────────────────┐

│ ┌──────────┐ │ ← Emoji button (click to change)

│ │ 😂 │ │ 80x80 icon

│ └──────────┘ │

│ │

│ Name: \[My Sound ] │

│ │

│ Volume: \[=======●====] 85% │

│ │

│ ☑ Loop │

│ │

│ Hotkey: \[Ctrl+F1 ] \[Clear]│

│ │

│ ───────────────────────── │

│ │

│ \[✂️ Trim] \[💾 Export] │

│ ✂️ 1.0s — 2.5s selected │

│ │

│ ───────────────────────── │

│ │

│ \[🗑 Delete] │

│ │

│ \[Cancel] \[Save] │

└──────────────────────────────┘



text





\### Trim Editor Window

┌─────────────────────────────────────────────────────────┐

│ Trim: My Sound │

│ Full duration: 0:08.43 │

│ │

│ ┌─────────────────────────────────────────────────────┐│

│ │ ▓▓▓▓▓░░░░░▓▓▓▓▓▓▓▓▓▓▓▓░░░░░░░▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││

│ │ ▓▓▓▓▓░░░░░▓▓▓▓▓▓▓▓▓▓▓▓░░░░░░░▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││

│ │◀─────────────────────────────────────────────────▶││

│ │▓▓▓▓▓░░▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓░░▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││

│ └─────────────────────────────────────────────────────┘│

│ │

│ Start: 0.00s Selected: 8.43s End: 8.43s │

│ │

│ Start (sec): \[0.00 ] End (sec): \[8.43 ] │

│ │

│ \[Reset] \[Cancel] \[Apply] │

└─────────────────────────────────────────────────────────┘



Legend:

░░░ = darkened (trimmed out) regions

▓▓▓ = selected playback region

◀ = left trim marker (blue, draggable)

▶ = right trim marker (red, draggable)



Zoom behavior:



Hold marker still for 2 seconds → zoom in (60% per step)

Move marker >5px → zoom timer resets

Release marker → zoom resets to full view

Minimum zoom: 2% of total duration or 0.3 seconds

text





\### Emoji Picker Window

┌──────────────────────────────────────┐

│ \[🔍 Search... ] 😂 │ ← Search + live preview

│ │

│ \[Звуки] \[Люди] \[Животные] \[Еда] ...│ ← Category tabs

│ │

│ ┌──────────────────────────────────┐│

│ │ 🔊 🔉 🔈 📢 📣 🔔 ││ ← White background

│ │ 🎵 🎶 🎼 🎧 🎤 🎙️ ││ for visibility

│ │ 🎺 🎸 🎹 🥁 🎷 🎻 ││

│ │ 📻 🔊 ││

│ └──────────────────────────────────┘│

│ │

│ \[Cancel]│

└──────────────────────────────────────┘



text





\---



\## DSP Processing Chain



\### Processing Order



DSP processors are applied to the microphone buffer \*\*in order\*\* before mixing with soundboard audio:

Input float\[] buffer

│

▼

\[1] GainProcessor (Order=0)

└── Multiply by linear gain (converted from dB)

└── Soft clipping via tanh() if exceeding ±1.0



\[2] NoiseGateProcessor (Order=1)

└── Envelope follower: attack/release coefficients

└── Threshold comparison → gate open/close

└── Hold counter → smooth gain transition



\[3] NoiseSuppressionProcessor (Order=2)

└── Noise floor estimation (learning mode)

└── Spectral gating with quadratic attenuation



\[4] EqualizerProcessor (Order=3)

└── 10 BiQuad peaking filters in series

└── Filter coefficients recalculated on band change



\[5] CompressorProcessor (Order=4)

└── Envelope follower

└── dB-based compression calculation

└── Makeup gain application



Output: processed float\[] buffer (in-place)



text





\### BiQuad Filter Implementation



Based on \*\*Audio EQ Cookbook by Robert Bristow-Johnson\*\*.



Filter types used:

\- \*\*Peaking EQ\*\*: for all 10 equalizer bands

\- \*\*Low-Pass\*\*: available for future use

\- \*\*High-Pass\*\*: available for future use



Coefficient calculation:

A = 10^(gainDb/40)

w0 = 2π \* freq / sampleRate

alpha = sin(w0) \* sinh(ln(2)/2 \* bandwidth \* w0 / sin(w0))



b0 = 1 + alpha \* A

b1 = -2 \* cos(w0)

b2 = 1 - alpha \* A

a0 = 1 + alpha / A

a1 = -2 \* cos(w0)

a2 = 1 - alpha / A



text





Safety measures:

\- Division by zero protection (a0, alpha, sinW0)

\- NaN/Infinity detection with state reset

\- Frequency clamping to Nyquist limit



\---



\## Soundboard System



\### Clip Lifecycle

User clicks "+ Add" → OpenFileDialog

SoundClipStorage.ImportFile() copies file to %AppData%/SoundMixer/Clips/{guid}.ext

SoundClip created with SoundClipInfo

SoundClip.Load() called:

AudioFileReader opens the file

MediaFoundationResampler converts to target format if needed

All samples read into float\[] \_fullAudioData

Trim bounds applied → \_playStartSample, \_playEndSample

Duration calculated

Clip added to SoundboardManager.\_clips list

Clip added to SoundClips ObservableCollection in MainViewModel

Settings saved immediately

text





\### Playback Cycle

User clicks emoji button → SoundClip.TogglePlay()



If playing: Stop() → \_isPlaying = false, \_position = \_playStartSample

If stopped: Play() → \_isPlaying = true, \_position = \_playStartSample

Each WASAPI callback (\~10ms):

AudioEngine.OnMicDataAvailable()

└── SoundboardManager.ReadMixed()

└── For each SoundClip:

└── If \_isPlaying:

└── SoundClip.ReadSamples()

└── Copy \_fullAudioData\[\_position] \* Volume to buffer

└── \_position++

└── If \_position >= \_playEndSample:

└── If Loop: \_position = \_playStartSample

└── Else: \_isPlaying = false

└── Accumulate into mixed buffer (additive mixing)

└── Soft clipping via tanh() to prevent overflow



text





\### Clip Data Model



```json

{

&#x20; "id": "guid",

&#x20; "name": "original-filename",

&#x20; "displayName": "My Custom Name",

&#x20; "emoji": "😂",

&#x20; "filePath": "C:/Users/.../AppData/.../Clips/guid.mp3",

&#x20; "originalFilePath": "D:/Downloads/sound.mp3",

&#x20; "volume": 1.0,

&#x20; "hotKey": "Ctrl+F1",

&#x20; "trimStart": 1.5,

&#x20; "trimEnd": 4.2,

&#x20; "loop": false,

&#x20; "color": "#FF4CAF50"

}

Storage \& Persistence

Filesystem Layout

text



%AppData%/SoundMixer/

├── settings.json         # Application settings + clip metadata

└── Clips/

&#x20;   ├── guid-1.mp3        # Stored audio file

&#x20;   ├── guid-2.wav

&#x20;   └── guid-3.ogg

Settings File (settings.json)

Contains all application state:



Selected audio device IDs

Volume levels

DSP parameters

Theme selection

Full SoundClipInfo array with file paths

Auto-Save Triggers

Settings are saved to disk on:



Every 10 seconds (timer in MainViewModel)

Adding a clip

Removing a clip

Closing clip settings (edit mode)

Applying trim

Changing hotkey

Application exit

Clip Storage Guarantees

Files are copied (not moved) on import

Original files can be deleted without breaking the app

Clip IDs link the metadata entry to the stored file

On load, the app attempts to locate clips by ID + extension in the Clips folder

Fallback: if OriginalFilePath is available and file still exists, re-imports

Theme System

Architecture

Themes are ResourceDictionary XAML files loaded dynamically at runtime:



text



Resources/Themes/

├── DarkPurple.xaml      # Default

├── DarkBlue.xaml

├── DarkGreen.xaml

├── DarkRed.xaml

├── LightClean.xaml

└── LightWarm.xaml

Theme Application Process

ThemeManager.ApplyTheme(themeName) loads the XAML file

Old theme is removed from App.Current.Resources.MergedDictionaries

New theme is inserted at index 0 (before Styles.xaml)

DynamicResource bindings in XAML pick up the new colors immediately

Theme name is persisted in AudioSettings.Theme

Color Keys

Each theme defines these SolidColorBrush resources:



Key	Purpose

WindowBackground	Main window background

PanelBackground	Header/footer/status bar

CardBackground	Card containers

InputBackground	TextBox, ComboBox backgrounds

PrimaryBrush	Play buttons, level bars

AccentBrush	Default button backgrounds

DangerBrush	Delete/stop buttons

TextPrimary	Main text

TextSecondary	Secondary text

TextMuted	Storage info, hints

TextOnAccent	Text on colored buttons

ClipPlayingBrush	Background of playing clips

ClipStoppedBrush	Background of stopped clips

Hotkey System

Implementation

Uses Win32.RegisterHotKey via P/Invoke through the GlobalHotKeyManager helper class.



csharp



\[DllImport("user32.dll")]

private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

Key Features

Works when the application is not focused (system-wide)

Uses MOD\_NOREPEAT to prevent key-repeat spam

Hotkey string format: Ctrl+Shift+F1, Alt+Q, F5, etc.

Parsed into Win32 modifiers and virtual key codes

Registration stored in SoundClipInfo.HotKey

Re-registration on app restart

Toggle behavior: first press plays, second press stops

Hotkey Registration Flow

User clicks hotkey field in clip settings

Field enters "recording" mode

Next key combination is captured via PreviewKeyDown

GlobalHotKeyManager.KeyEventToString() converts to readable string

Old registration unregistered, new registered with callback

Callback: Dispatcher.BeginInvoke(() => Engine.Soundboard.ToggleClip(clipId))

System Tray \& Auto-Start

System Tray Integration

Uses Hardcodet.NotifyIcon.Wpf NuGet package:



Minimize to tray: Clicking the window close button hides to tray instead of closing

Double-click tray icon: Restores window

Right-click tray menu:

Show window

Start/Stop audio engine

Autostart toggle (checkbox)

Exit (fully closes and saves)

Auto-Start

Implemented via Windows Registry:



text



HKEY\_CURRENT\_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run

&#x20; "SoundMixerPro" = "C:\\path\\to\\SoundMixerPro.exe --minimized"

The --minimized flag causes the app to start minimized to tray.



Technical Stack

Component	Technology	Purpose

Language	C# 12	Application logic

Runtime	.NET 8.0	Cross-platform framework

UI	WPF (XAML)	Desktop user interface

MVVM Toolkit	Custom RelayCommand, INotifyPropertyChanged	UI binding

Audio Capture	NAudio WasapiCapture	Low-latency microphone input

Audio Playback	NAudio WasapiOut	Output to virtual cable and monitor

Audio Resampling	NAudio MediaFoundationResampler	Format conversion for clips

JSON	Newtonsoft.Json	Settings serialization

System Tray	Hardcodet.NotifyIcon.Wpf	Tray icon and context menu

Hotkeys	Win32 RegisterHotKey (P/Invoke)	Global keyboard shortcuts

NuGet Packages

Package	Version	Project

NAudio	2.2.1	Core

Newtonsoft.Json	13.0.3	Core

Hardcodet.NotifyIcon.Wpf	1.1.0	App

Project Structure

text



SoundMixer/

├── SoundMixer.sln

├── README.md

├── LICENSE

├── .gitignore

├── SOUNDMIXER\_PRO.md

├── export\_code.ps1

├── build.bat

├── installer.iss

├── src/

│   ├── SoundMixer.Core/

│   │   ├── SoundMixer.Core.csproj

│   │   ├── Audio/

│   │   │   ├── AudioDeviceInfo.cs

│   │   │   ├── AudioDeviceManager.cs

│   │   │   ├── AudioEngine.cs

│   │   │   ├── AudioMixer.cs

│   │   │   ├── MicrophoneCapture.cs

│   │   │   └── VirtualOutputWriter.cs

│   │   ├── DSP/

│   │   │   ├── BiQuadFilter.cs

│   │   │   ├── CompressorProcessor.cs

│   │   │   ├── EqualizerProcessor.cs

│   │   │   ├── GainProcessor.cs

│   │   │   ├── IDSPProcessor.cs

│   │   │   ├── NoiseGateProcessor.cs

│   │   │   └── NoiseSuppressionProcessor.cs

│   │   ├── Models/

│   │   │   ├── AudioSettings.cs

│   │   │   ├── EqualizerBand.cs

│   │   │   └── SoundClipInfo.cs

│   │   └── Soundboard/

│   │       ├── SoundClip.cs

│   │       ├── SoundClipEditor.cs

│   │       ├── SoundClipStorage.cs

│   │       └── SoundboardManager.cs

│   │

│   └── SoundMixer.App/

│       ├── SoundMixer.App.csproj

│       ├── App.xaml

│       ├── App.xaml.cs

│       ├── MainWindow.xaml

│       ├── MainWindow.xaml.cs

│       ├── ViewModels/

│       │   ├── EqualizerBandViewModel.cs

│       │   ├── MainViewModel.cs

│       │   ├── RelayCommand.cs

│       │   └── SoundClipViewModel.cs

│       ├── Views/

│       │   ├── ClipSettingsWindow.xaml

│       │   ├── ClipSettingsWindow.xaml.cs

│       │   ├── EmojiPickerWindow.xaml

│       │   ├── EmojiPickerWindow.xaml.cs

│       │   ├── TrimEditorWindow.xaml

│       │   └── TrimEditorWindow.xaml.cs

│       ├── Helpers/

│       │   ├── GlobalHotKeyManager.cs

│       │   ├── ThemeManager.cs

│       │   └── ThemeDisplayConverter.cs

│       ├── Converters/

│       │   ├── BoolToColorConverter.cs

│       │   ├── BoolToVisibilityConverter.cs

│       │   ├── LevelToWidthConverter.cs

│       │   └── PlayingToColorConverter.cs

│       └── Resources/

│           ├── Styles.xaml

│           └── Themes/

│               ├── DarkPurple.xaml

│               ├── DarkBlue.xaml

│               ├── DarkGreen.xaml

│               ├── DarkRed.xaml

│               ├── LightClean.xaml

│               └── LightWarm.xaml

Build \& Publish

Build Requirements

Visual Studio 2022 with .NET Desktop Development workload

.NET 8.0 SDK

Windows 10/11 64-bit

Publish Configuration

XML



<PublishSingleFile>true</PublishSingleFile>

<SelfContained>true</SelfContained>

<RuntimeIdentifier>win-x64</RuntimeIdentifier>

<PublishTrimmed>false</PublishTrimmed>

<IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>

Output

Single SoundMixerPro.exe file (\~70 MB self-contained).



Known Limitations

VB-Audio Virtual Cable dependency: The app cannot function without this third-party driver

Windows-only: Uses Win32 APIs (RegisterHotKey, Registry) and WASAPI

Single virtual device: Only one virtual cable supported; cannot create custom virtual devices

No VST plugin support: DSP is limited to built-in processors

No recording: App does not record audio; it only routes in real-time

Single microphone input: Cannot mix multiple physical microphones

No audio ducking: Soundboard sounds play at full volume alongside voice (no automatic voice-over compression)

