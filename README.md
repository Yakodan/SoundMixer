# SoundMixer Pro

**English** · [**中文说明**](#中文说明)

**SoundMixer Pro** is a free, open-source virtual microphone mixer with a built-in soundboard for Windows.

It captures your real microphone, lets you apply audio effects (EQ, noise gate, compressor), and mix in sound clips — all output through a virtual audio cable. Your chat partners in Discord, Zoom, or Teams hear both your voice and the sounds you play.

Think of it as a free alternative to Soundpad.

> **Based on** the open-source project [Yakodan/SoundMixer](https://github.com/Yakodan/SoundMixer). Forked and developed further by **D BOY**.

---

## Features

**Virtual Microphone**
- Routes your real microphone through the app and outputs to a virtual audio device
- Works with Discord, Zoom, Teams, and any app that accepts a microphone input

**Soundboard**
- Load audio files (MP3, WAV, FLAC, OGG, WMA, AAC)
- Play sounds over your voice — your chat partner hears both
- Assign global hotkeys to trigger sounds even when the app is in the background
- Trim clips visually with a waveform editor and precision auto-zoom
- Customize each sound with an emoji icon and a display name
- Drag and drop to reorder sounds
- Loop mode, per-clip volume control
- All sounds are stored locally — deleting the original file won't break anything

**Audio Processing**
- 10-band equalizer
- Noise gate (removes background noise when you're silent)
- Noise suppression
- Compressor (evens out volume)
- Gain control
- Voice-changing effects (11 real-time effects)

**Monitoring**
- Listen to your own processed voice in headphones (optional)
- Listen to soundboard sounds independently from your voice

**Interface**
- **Multilingual UI — Chinese, Russian, English (switch anytime from the toolbar)**
- 6 color themes (4 dark, 2 light)
- System tray with minimize-to-tray
- Optional Windows auto-start
- Settings auto-save

---

## Requirements

| Requirement | Details |
|---|---|
| OS | Windows 10 or 11, 64-bit |
| Virtual Cable | **[VB-Audio Virtual Cable](https://vb-audio.com/Cable/)** (free) — **must be installed** |
| Runtime | .NET 8.0 (included in the downloadable exe) |

---

## Installation

### Step 1 — Install VB-Audio Virtual Cable

This is required. Without it, the app has no virtual microphone to output to.

1. Go to **https://vb-audio.com/Cable/**
2. Download **VBCABLE_Driver_Pack** (the big Download button)
3. Extract the zip
4. **Right-click** `VBCABLE_Setup_x64.exe` → **Run as administrator**
5. Follow the installer
6. **Restart your computer**

After restart, open **Control Panel → Sound → Recording tab** and confirm that **CABLE Output (VB-Audio Virtual Cable)** appears in the list.

### Step 2 — Download and run SoundMixer Pro

1. Go to the [Releases](../../releases) page
2. Download **`SoundMixerPro.exe`** from the latest release
3. Run it (no installation needed — it's a single portable exe)

### Step 3 — Configure

1. In SoundMixer Pro:
   - **Microphone**: select your real microphone
   - **Virtual Cable**: select `CABLE Input (VB-Audio Virtual Cable)`
   - **Headphones**: select your headphones/speakers (for monitoring)
   - Click **Start**

2. In your voice chat app (Discord, Zoom, Teams, etc.):
   - Go to **Settings → Voice / Audio**
   - Set **Input Device** to **`CABLE Output (VB-Audio Virtual Cable)`**

3. Done. Your chat partner now hears your voice + any sounds you play.

---

## How to use the Soundboard

1. Click **+ Add** to load an audio file
2. Click the **emoji button** on a sound card to play it (click again to stop)
3. Click the **gear icon** on a card to open settings:
   - Rename the sound
   - Change the emoji icon
   - Adjust volume
   - Assign a global hotkey
   - Trim the clip
   - Export or delete
4. Drag and drop cards to reorder them

---

## Audio Signal Flow

```
Real Microphone ──▶ DSP (EQ, Gate, Compressor) ──▶ Mixer ──▶ Virtual Cable ──▶ Discord/Zoom
                                                     ▲
                                                     │
                             Soundboard sounds ──────┘
                                                     │
                                                     ▼
                                              Headphones (optional monitoring)
```

---

## Building from source

### Prerequisites

- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **.NET Desktop Development** workload
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build

1. Clone the repository
   ```
   git clone https://github.com/dboycht/SoundMixer.git
   ```
2. Open `SoundMixer.sln` in Visual Studio
3. Set **SoundMixer.App** as the startup project
4. Press **F5** to build and run

### Publish a release build

Right-click **SoundMixer.App** → **Publish** → Folder, Release, win-x64, Self-contained, Single file.

Or via terminal:
```
dotnet publish SoundMixer.App\SoundMixer.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

---

## Technologies

- C# / .NET 8.0
- WPF
- NAudio (WASAPI audio capture and playback)
- VB-Audio Virtual Cable
- Newtonsoft.Json
- Hardcodet.NotifyIcon.Wpf (system tray)
- Win32 RegisterHotKey API (global hotkeys)

---

## License

MIT — see [LICENSE](LICENSE).

---

---

# 中文说明

## SoundMixer Pro —— 免费的 Windows 虚拟麦克风混音器

**SoundMixer Pro** 是一款免费开源的 Windows 虚拟麦克风混音器，内置音效板（Soundboard）。

它采集你的真实麦克风声音，实时应用音频效果（均衡器、噪声门、压缩器），并混入音效片段，最终通过虚拟声卡输出。你在 Discord、Zoom、Teams 中的聊天对象可以同时听到你的声音和播放的音效。

可以把它理解为 Soundpad 的免费替代品。

> **基于**开源项目 [Yakodan/SoundMixer](https://github.com/Yakodan/SoundMixer) 进行开发，由 **D BOY** fork 并继续维护。

---

## 功能特性

**虚拟麦克风**
- 将真实麦克风路由到虚拟音频设备输出
- 兼容 Discord、Zoom、Teams 以及任何支持麦克风输入的程序

**音效板**
- 支持加载音频文件（MP3、WAV、FLAC、OGG、WMA、AAC）
- 在语音上叠加播放声音——对方能同时听到两者
- 全局热键：即使程序在后台也能触发声音
- 可视化裁剪：波形编辑器 + 精确自动缩放
- 每个声音可自定义表情图标与显示名称
- 拖拽排序
- 循环播放、单片段音量控制
- 所有声音保存在本地——删除原始文件不影响使用

**音频处理**
- 10 段均衡器
- 噪声门（静音时消除背景噪声）
- 噪声抑制
- 压缩器（平衡音量）
- 增益控制
- 11 种实时变声效果

**监听**
- 耳机中监听自己处理后的声音（可选）
- 独立监听音效板声音

**界面**
- **多语言界面——中文 / 俄语 / 英语，随时在工具栏切换，无需重启**
- 6 套配色主题（4 深色 + 2 浅色）
- 系统托盘，最小化到托盘
- 可选开机自启
- 设置自动保存

---

## 运行要求

| 要求 | 说明 |
|---|---|
| 系统 | Windows 10 或 11，64 位 |
| 虚拟声卡 | **[VB-Audio Virtual Cable](https://vb-audio.com/Cable/)**（免费，**必须安装**） |
| 运行时 | .NET 8.0（随发布版 exe 内置） |

---

## 安装步骤

### 第 1 步 —— 安装 VB-Audio Virtual Cable

这是必需的。没有它，程序就没有可输出到的虚拟麦克风。

1. 打开 **https://vb-audio.com/Cable/**
2. 下载 **VBCABLE_Driver_Pack**（大按钮 Download）
3. 解压 zip
4. **右键** `VBCABLE_Setup_x64.exe` → **以管理员身份运行**
5. 按提示完成安装
6. **重启电脑**

重启后，打开 **控制面板 → 声音 → 录制 选项卡**，确认列表中出现了 **CABLE Output (VB-Audio Virtual Cable)**。

### 第 2 步 —— 下载并运行 SoundMixer Pro

1. 打开 [Releases](../../releases) 页面
2. 从最新版本下载 **`SoundMixerPro.exe`**
3. 直接运行（无需安装——它是单个便携 exe）

### 第 3 步 —— 配置

1. 在 SoundMixer Pro 中：
   - **麦克风**：选择你的真实麦克风
   - **虚拟声卡**：选择 `CABLE Input (VB-Audio Virtual Cable)`
   - **耳机**：选择用于监听的耳机/音箱
   - 点击 **▶ 启动**

2. 在语音软件（Discord、Zoom、Teams 等）中：
   - 打开 **设置 → 语音/音频**
   - 将 **输入设备** 设置为 **`CABLE Output (VB-Audio Virtual Cable)`**

3. 完成。对方现在能听到你的声音和播放的音效。

---

## 音效板使用方法

1. 点击 **＋ 添加** 加载音频文件
2. 点击声音卡片上的**表情按钮**播放（再次点击停止）
3. 点击卡片上的**齿轮图标**打开设置：
   - 重命名声音
   - 更换表情图标
   - 调整音量
   - 设置全局热键
   - 裁剪片段
   - 导出或删除
4. 拖拽卡片调整顺序

---

## 音频信号流

```
真实麦克风 ──▶ DSP（EQ、噪声门、压缩）──▶ 混音器 ──▶ 虚拟声卡 ──▶ Discord/Zoom
                                                      ▲
                                                      │
                            音效板声音 ──────────────┘
                                                      │
                                                      ▼
                                               耳机（可选监听）
```

---

## 从源码构建

### 前置要求

- 安装 **.NET 桌面开发**工作负载的 [Visual Studio 2022](https://visualstudio.microsoft.com/)
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### 构建

1. 克隆仓库
   ```
   git clone https://github.com/dboycht/SoundMixer.git
   ```
2. 用 Visual Studio 打开 `SoundMixer.sln`
3. 将 **SoundMixer.App** 设为启动项目
4. 按 **F5** 构建并运行

### 发布 Release 构建

右键 **SoundMixer.App** → **发布** → 文件夹、Release、win-x64、自包含、单文件。

或在终端执行：
```
dotnet publish SoundMixer.App\SoundMixer.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

---

## 技术栈

- C# / .NET 8.0
- WPF
- NAudio（WASAPI 音频采集与播放）
- VB-Audio Virtual Cable
- Newtonsoft.Json
- Hardcodet.NotifyIcon.Wpf（系统托盘）
- Win32 RegisterHotKey API（全局热键）

---

## 许可证

MIT —— 见 [LICENSE](LICENSE)。