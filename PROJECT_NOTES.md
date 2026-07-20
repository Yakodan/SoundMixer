# SoundMixer Pro — Состояние проекта и заметки для разработки

> Документ создан после полного восстановления исходников из `code_export.txt` / `SOUNDMIXER_PRO.md`.
> Дата: 2026-07-13

---

## 1. Статус восстановления

| | |
|---|---|
| Решение | `SoundMixer.sln` — 2 проекта (Core + App) |
| SoundMixer.Core | 18 файлов: Audio (6), DSP (7), Models (3), Soundboard (4) |
| SoundMixer.App | 33 файла: Views (6), ViewModels (4), Converters (4), Helpers (3), Resources (8), корень App/MainWindow/csproj |
| Корень | .gitignore, LICENSE, README.md, SOUNDMIXER_PRO.md, export_code.ps1 |
| Иконка | `app.ico` — сгенерирована заново (микрофон + звуковые волны, тема DarkPurple), 7 размеров 16–256px |
| Всего | 57 файлов (в оригинальном экспорте было 55; добавлены `.sln` и `app.ico`, которых не было в выгрузке) |

**Проект готов к сборке на Windows** (VS 2022 / .NET 8 SDK / WPF).
На Linux/сэндбоксе сборка невозможна — целевой фреймворк `net8.0-windows` + WASAPI + Win32.

---

## 2. Архитектура (MVVM)

```
SoundMixer.Core  (Model: аудио-движок, DSP, soundboard, данные)
        ▲
        │ ProjectReference
SoundMixer.App  (ViewModel + View: WPF/XAML)
```

### Звуковой тракт (реальный путь данных)
```
Микрофон ──WasapiCapture(5ms)──▶ float[] buffer
   │  ApplyVolume(MicrophoneVolume)
   ▼
DSP-цепочка (по Order): Gain(0) → NoiseGate(1) → NoiseSuppression(2) → EQ(3) → Compressor(4)
   │
   ▼  processedMic[]
Микшер ──(+)── soundboardBuffer[] × (SoundboardVolume × 0.10)  ──▶ mixedOutput[]
   │                                              (tanh-софт-клиппинг)
   ├──▶ VirtualOutputWriter ──WasapiOut(10ms)──▶ CABLE Input (вирт. кабель) ──▶ Discord/Zoom
   └──▶ Monitor (опц.): mic и/или soundboard × MonitorVolume ──▶ наушники
```

### Ключевые классы
- `AudioEngine` — центральный оркестратор: capture → DSP → mix → virtual out + monitor. Все события (уровни, ошибки, состояние) наверх.
- `SoundboardManager` — коллекция клипов, `ReadMixed()` каждый ~5-10ms, additive mixing + tanh.
- `SoundClip` — один файл: загрузка через `AudioFileReader` (+`MediaFoundationResampler` при необходимости), границы трима в сэмплах, цикл/громкость.
- `MainViewModel` — состояние UI, команды, таймеры (обновление UI 100ms + автосейв 10s).
- `GlobalHotKeyManager` — Win32 `RegisterHotKey` + `MOD_NOREPEAT`, хук `WM_HOTKEY`.

---

## 3. Настройки и хранилище
- `%AppData%/SoundMixer/settings.json` — ВСЁ состояние (устройства, громкости, DSP, тема, массив SoundClipInfo).
- `%AppData%/SoundMixer/Clips/{guid}.ext` — копии аудиофайлов (оригинал можно удалять).
- Автосейв: каждые 10с + при добавлении/удалении клипа + трим + хоткей + выход.

---

## 4. Замечания при ревью кода (кандидаты на доработку)

> Помечено приоритетом: 🔴 баг/риск · 🟡 качество/перф · 🔵 фича

### 🔴 Потокобезопасность / гонки
- `AudioEngine.OnMicDataAvailable` выполняется в потоке захвата NAudio, а `_settings`/properties меняются из UI-потока. Чтение `float`/`bool` атомарно на практике, но составные изменения могут быть считаны наполовину. Буферы пересоздаются защитно — ок, но стоит продумать явную синхронизацию настроек.
- `EqualizerProcessor` уже защищён (volatile + lock + локальная ссылка) — хороший паттерн, можно распространить на остальные процессоры при смене параметров на лету.

### 🔴 Формат ресемплинга клипов
- В `SoundClip.Load()` при ресампле создаётся `WaveFormat(sr, 16, channels)` (16-bit PCM промежуточный), затем читается через `ToSampleProvider()`. Работает, но 16-битный промежуточный слой = лёгкая потеря качества. Лучше ресамплить в IEEE float напрямую.

### 🟡 Аллокации в горячем пути (GC pressure)
- `VirtualOutputWriter.WriteSamples`: `new byte[count*4]` каждый выз (~каждые 5–10мс) → переиспользовать буфер.
- `SoundboardManager.ReadMixed`: `new float[count]` каждый выз → вынести в поле.
- `SoundClip.ReadAllSamples`: `List<float>.Add` в цикле → `MemoryStream`/Array-pool.
- `MicrophoneCapture.OnDataAvailable`: `new float[sampleCount]` каждый блок → пул буферов.

### 🟡 Мёртвый код в MainWindow.xaml.cs
- `HotKeyBox_GotFocus`, `HotKeyBox_PreviewKeyDown`, `ClearHotKey_Click`, `PickEmoji_Click` — не привязаны в XAML главного окна (обработка хоткеев перенесена в `ClipSettingsWindow`). Безопасно удалить.

### 🟡 NoiseSuppressionProcessor «спрятан»
- Зарегистрирован в DSP-цепочке (Order=2), но в UI нет управления им — всегда `IsEnabled=false`. Либо добавить UI-контрол, либо убрать из цепочки. Аналогично `GainProcessor`: Gain=0dB по умолчанию и не выставляется из UI (фактический gain микрофона применяется через `ApplyVolume` до DSP).

### 🟡 Level meters
- Используют peak (max abs) — дёрганные. Добавить peak-hold с затуханием / RMS для плавности.
- `BoolToColorConverter` хардкодит цвета (#1DB954/#6C63FF) вместо биндинга к темам — индикатор «Активно» не меняется при смене темы.

### 🟡 ComboBox тем
- Показывает технические ключи (`DarkPurple`) вместо красивых имён. Есть `ThemeManager.GetDisplayName` / `ThemeDisplayConverter`, но не используется в `MainWindow.xaml`.

### 🟡 Drag & Drop индекс
- `GetDropIndex` использует жёсткие константы 138/168px. Хрупко при изменении размера карточек.

### 🔵 Документированные ограничения (из SOUNDMIXER_PRO.md)
- Только Windows (Win32/WASAPI). Зависимость от VB-Audio Virtual Cable. Один вирт. кабель. Нет VST. Нет записи. Один микрофон. Нет ducking (авто-приглушения звуков под голос).

---

## 5. Сборка (Windows)
```bash
# Восстановление + сборка
dotnet build SoundMixer.sln -c Release

# Публикация в один файл (self-contained)
dotnet publish SoundMixer.App/SoundMixer.App.csproj -c Release -r win-x64 ^
  --self-contained true -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```
Требуется установленный VB-Audio Virtual Cable для работы.

---

См. CHANGELOG.md — итерация 1 оптимизации горячего пути выполнена.

## 6. Готовые направления для дальнейшей разработки
1. Оптимизация горячего пути (пулы буферов) — 🟡 см. п.4.
2. UI для Noise Suppression / экспонирование Gain.
3. Плавные level-метры + темизация индикаторов.
4. Ducking (приглушение soundboard при речи) — закрыть limitation.
5. Запись сессии в файл.
6. Мульти-микрофонный микшер.
7. Рефакторинг мёртвого кода и tighten потокобезопасности настроек.
