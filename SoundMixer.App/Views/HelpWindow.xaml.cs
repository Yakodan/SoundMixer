using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace SoundMixer.App.Views;

public partial class HelpWindow : Window
{
    public HelpWindow()
    {
        InitializeComponent();
        // Выбираем первый раздел ПОСЛЕ InitializeComponent, иначе SelectionChanged
        // сработает во время парсинга XAML, когда ContentPanel ещё не создан (краш).
        NavList.SelectedIndex = 0;
    }

    private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (NavList.SelectedItem is ListBoxItem item && item.Tag is string tag)
            ShowSection(tag);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    // ==================== КОНТЕНТ РАЗДЕЛОВ ====================

    private void ShowSection(string tag)
    {
        ContentPanel.Children.Clear();
        switch (tag)
        {
            case "start":      BuildStart(); break;
            case "audio":      BuildAudio(); break;
            case "soundboard": BuildSoundboard(); break;
            case "effects":    BuildEffects(); break;
            case "dsp":        BuildDsp(); break;
            case "overlay":    BuildOverlay(); break;
            case "hotkeys":    BuildHotkeys(); break;
            case "themes":     BuildThemes(); break;
            case "faq":        BuildFaq(); break;
        }
    }

    // Вспомогательные методы для построения UI
    private TextBlock H1(string text) => new()
    {
        Text = text, FontSize = 20, FontWeight = FontWeights.Bold,
        Foreground = (System.Windows.Media.Brush)FindResource("TextPrimary"),
        Margin = new Thickness(0, 0, 0, 6)
    };

    private TextBlock Lead(string text) => new()
    {
        Text = text, FontSize = 13,
        Foreground = (System.Windows.Media.Brush)FindResource("TextSecondary"),
        Margin = new Thickness(0, 0, 0, 16), TextWrapping = TextWrapping.Wrap
    };

    private TextBlock H2(string text) => new()
    {
        Text = text, FontSize = 15, FontWeight = FontWeights.SemiBold,
        Foreground = (System.Windows.Media.Brush)FindResource("TextPrimary"),
        Margin = new Thickness(0, 14, 0, 8)
    };

    private TextBlock P(string text) => new()
    {
        Text = text, FontSize = 13,
        Foreground = (System.Windows.Media.Brush)FindResource("TextPrimary"),
        Margin = new Thickness(0, 0, 0, 10), TextWrapping = TextWrapping.Wrap
    };

    private Border Tip(string text)
    {
        var tb = new TextBlock
        {
            Text = "💡 " + text, FontSize = 12.5, TextWrapping = TextWrapping.Wrap,
            Foreground = (System.Windows.Media.Brush)FindResource("TextPrimary")
        };
        return new Border
        {
            Background = (System.Windows.Media.Brush)FindResource("ComboBoxHoverBackground"),
            BorderBrush = (System.Windows.Media.Brush)FindResource("AccentBrush"),
            BorderThickness = new Thickness(0, 0, 0, 0),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(14, 10, 14, 10),
            Margin = new Thickness(0, 4, 0, 14),
            Child = tb
        };
    }

    private Border Step(int n, string title, string desc)
    {
        var grid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(32) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var num = new Border
        {
            Width = 26, Height = 26, CornerRadius = new CornerRadius(13),
            Background = (System.Windows.Media.Brush)FindResource("AccentBrush"),
            Child = new TextBlock
            {
                Text = n.ToString(), FontWeight = FontWeights.Bold, FontSize = 13,
                Foreground = (System.Windows.Media.Brush)FindResource("TextOnAccent"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        Grid.SetColumn(num, 0);
        grid.Children.Add(num);

        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold,
            Foreground = (System.Windows.Media.Brush)FindResource("TextPrimary"),
            Margin = new Thickness(0, 0, 0, 2)
        });
        sp.Children.Add(new TextBlock
        {
            Text = desc, FontSize = 12.5, TextWrapping = TextWrapping.Wrap,
            Foreground = (System.Windows.Media.Brush)FindResource("TextSecondary")
        });
        Grid.SetColumn(sp, 1);
        grid.Children.Add(sp);

        return new Border { Child = grid };
    }

    private void BuildStart()
    {
        ContentPanel.Children.Add(H1("🚀 Начало работы"));
        ContentPanel.Children.Add(Lead("SoundMixer Pro — виртуальный микрофонный микшер со встроенным саундбордом. Приложение захватывает ваш голос, обрабатывает его в реальном времени, подмешивает звуки и выводит через виртуальный аудиокабель в Discord, Zoom, OBS и любые другие программы."));

        ContentPanel.Children.Add(H2("Что нужно для работы"));
        ContentPanel.Children.Add(P("Приложение работает только на Windows 10/11 (64-бит) и требует установленного драйвера VB-Audio Virtual Cable — это виртуальное аудиоустройство, через которое обработанный звук попадает в другие программы."));

        ContentPanel.Children.Add(H2("Первый запуск — 4 шага"));
        ContentPanel.Children.Add(Step(1, "Установите VB-Audio Virtual Cable", "Скачайте с vb-audio.com/Cable, запустите VBCABLE_Setup_x64.exe от администратора и перезагрузите компьютер."));
        ContentPanel.Children.Add(Step(2, "Выберите устройства", "Во вкладке «🔊 Микшер» укажите ваш микрофон, виртуальный кабель (CABLE Input) и наушники для мониторинга."));
        ContentPanel.Children.Add(Step(3, "Нажмите «▶ Запустить»", "Движок начнёт захватывать и обрабатывать звук. В статус-баре появится индикатор «Движок: вкл»."));
        ContentPanel.Children.Add(Step(4, "Настройте Discord/Zoom", "В настройках голоса выберите «CABLE Output» как микрофон — собеседники услышат обработанный голос и звуки."));

        ContentPanel.Children.Add(Tip("Если звука нет — проверьте, что движок запущен и в Discord выбран именно CABLE Output, а не ваш физический микрофон."));

        ContentPanel.Children.Add(H2("Что дальше"));
        ContentPanel.Children.Add(P("• Добавьте звуки в саундборд — вкладка справа, кнопка «＋ Добавить»."));
        ContentPanel.Children.Add(P("• Включите голосовые эффекты — вкладка «🎚 Эффекты» (робот, демон, эхо и др.)."));
        ContentPanel.Children.Add(P("• Настройте эквалайзер и шумоподавление для чистого голоса."));
        ContentPanel.Children.Add(P("• Включите оверлей для управления прямо во время игры."));
    }

    private void BuildAudio()
    {
        ContentPanel.Children.Add(H1("🎙 Микрофон и вывод"));
        ContentPanel.Children.Add(Lead("Настройка маршрутизации звука и мониторинга."));

        ContentPanel.Children.Add(H2("Три устройства"));
        ContentPanel.Children.Add(P("• Микрофон — ваш физический вход (HyperX, Blue Yeti, веб-камера и т.д.)."));
        ContentPanel.Children.Add(P("• Виртуальный кабель — CABLE Input (VB-Audio). Сюда выводится готовый микс для других программ."));
        ContentPanel.Children.Add(P("• Наушники (мониторинг) — куда вы будете слушать себя и звуки (опционально)."));

        ContentPanel.Children.Add(H2("Мониторинг"));
        ContentPanel.Children.Add(P("Включите чекбокс «🎧 Включить мониторинг», чтобы слышать себя через наушники. Это помогает оценить, как звучит ваш голос после обработки."));
        ContentPanel.Children.Add(P("Два режима мониторинга:"));
        ContentPanel.Children.Add(P("   • «🎙 Слышать свой голос» — обработанный микрофон в наушниках."));
        ContentPanel.Children.Add(P("   • «🔊 Слышать звуки» — звуки саундборда в наушниках."));
        ContentPanel.Children.Add(P("Громкость мониторинга настраивается отдельно и не влияет на вывод в виртуальный кабель."));

        ContentPanel.Children.Add(Tip("Мониторинг включается/выключается на лету без перезапуска движка. Смена наушников тоже работает в реальном времени."));

        ContentPanel.Children.Add(H2("Индикаторы уровня"));
        ContentPanel.Children.Add(P("Зелёная полоса «Вход» — уровень сигнала с микрофона. Фиолетовая «Выход» — готовый микс, уходящий в виртуальный кабель. Если зелёная полоса не двигается — микрофон не захватывается."));
    }

    private void BuildSoundboard()
    {
        ContentPanel.Children.Add(H1("🎵 Саундборд"));
        ContentPanel.Children.Add(Lead("Коллекция звуков, которые можно проигрывать поверх голоса одним кликом."));

        ContentPanel.Children.Add(H2("Добавление звуков"));
        ContentPanel.Children.Add(P("Нажмите «＋ Добавить» или просто перетащите аудиофайлы мышкой в область саундборда. Поддерживаются WAV, MP3, FLAC, OGG, WMA, AAC."));
        ContentPanel.Children.Add(P("Файлы копируются в папку приложения (%AppData%/SoundMixer/Clips), поэтому удаление оригиналов ничего не сломает."));

        ContentPanel.Children.Add(H2("Управление карточками"));
        ContentPanel.Children.Add(P("• Клик по эмодзи — проиграть/остановить звук."));
        ContentPanel.Children.Add(P("• Слайдер под названием — громкость клипа (0–200%)."));
        ContentPanel.Children.Add(P("• Кнопка 🔁 — зациклить воспроизведение."));
        ContentPanel.Children.Add(P("• Кнопка ⚙ — открыть настройки клипа (имя, эмодзи, хоткей, обрезка, экспорт, удаление)."));

        ContentPanel.Children.Add(H2("Перетаскивание"));
        ContentPanel.Children.Add(P("Зажмите карточку и перетащите — остальные раздвинутся, показывая синюю линию места вставки. Порядок сохраняется при перезапуске приложения."));

        ContentPanel.Children.Add(Tip("Двойной клик по эмодзи в настройках открывает выбор из 200+ эмодзи по категориям с поиском."));

        ContentPanel.Children.Add(H2("Обрезка клипов"));
        ContentPanel.Children.Add(P("В настройках клипа (⚙) нажмите «✂️ Обрезать». Откроется визуальный редактор с волной звука и двумя маркерами. Если задержать маркер на месте на 2 секунды — включится авто-зум для точной обрезки."));
    }

    private void BuildEffects()
    {
        ContentPanel.Children.Add(H1("🎤 Голосовые эффекты"));
        ContentPanel.Children.Add(Lead("11 эффектов реального времени, меняющих ваш голос. Для игр, розыгрышей, стримов."));

        ContentPanel.Children.Add(H2("Как включить"));
        ContentPanel.Children.Add(P("Вкладка «🎚 Эффекты» → секция «🎤 Голосовые эффекты». Нажмите кнопку нужного эффекта — он применится мгновенно. Активный эффект подсвечен цветом темы. Кнопка «✕ Выкл» отключает все эффекты."));

        ContentPanel.Children.Add(H2("Слайдер интенсивности"));
        ContentPanel.Children.Add(P("Под кнопками находится слайдер «Интенсивность». Он по-разному влияет на каждый эффект:"));
        ContentPanel.Children.Add(P("   • Писклявый/Бас — насколько сильно меняется высота тона."));
        ContentPanel.Children.Add(P("   • Робот — частота модуляции и глубина."));
        ContentPanel.Children.Add(P("   • Эхо — сила обратной связи."));
        ContentPanel.Children.Add(P("   • Космос — «влажность» реверберации."));
        ContentPanel.Children.Add(P("   • Демон — глубина понижения и искажения."));

        ContentPanel.Children.Add(Tip("Эффекты можно комбинировать с эквалайзером и компрессором — они работают независимо."));

        ContentPanel.Children.Add(H2("Все эффекты (11)"));
        var effectsGrid = new System.Windows.Controls.Grid();
        for (int i = 0; i < 2; i++) effectsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var fx = new[] {
            ("🐿", "Писклявый", "повышение тона"),
            ("🔊", "Бас", "понижение тона"),
            ("🤖", "Робот", "металлический голос"),
            ("📡", "Эхо", "отзвук с повторами"),
            ("🌌", "Космос", "пространственная реверберация"),
            ("☎", "Телефон", "узкая полоса как в трубке"),
            ("〰", "Тремоло", "пульсация громкости"),
            ("🌊", "Под водой", "приглушённое бульканье"),
            ("📣", "Мегафон", "резкий громкий звук"),
            ("🎵", "Вибрато", "качание высоты тона"),
            ("😈", "Демон", "низкий злой голос"),
        };
        for (int i = 0; i < fx.Length; i++)
        {
            var (emoji, name, desc) = fx[i];
            var border = new Border
            {
                Background = (System.Windows.Media.Brush)FindResource("ComboBoxHoverBackground"),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(4)
            };
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = emoji + " " + name, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = (System.Windows.Media.Brush)FindResource("TextPrimary") });
            sp.Children.Add(new TextBlock { Text = desc, FontSize = 11, Foreground = (System.Windows.Media.Brush)FindResource("TextSecondary") });
            border.Child = sp;
            Grid.SetColumn(border, i % 2);
            Grid.SetRow(border, i / 2);
            if (effectsGrid.RowDefinitions.Count <= i / 2)
                effectsGrid.RowDefinitions.Add(new RowDefinition());
            effectsGrid.Children.Add(border);
        }
        ContentPanel.Children.Add(effectsGrid);
    }

    private void BuildDsp()
    {
        ContentPanel.Children.Add(H1("🎚 Эквалайзер и обработка"));
        ContentPanel.Children.Add(Lead("Инструменты для чистого, профессионального звучания голоса."));

        ContentPanel.Children.Add(H2("Шумовой гейт"));
        ContentPanel.Children.Add(P("Автоматически приглушает микрофон, когда вы молчите. Устраняет фоновый шум (вентиляторы, клавиатура, эхо комнаты). Порог — уровень, ниже которого звук считается тишиной. Типичные значения: −40 дБ (мягко) до −25 дБ (агрессивно)."));

        ContentPanel.Children.Add(H2("Шумоподавление"));
        ContentPanel.Children.Add(P("Адаптивный фильтр, который оценивает шумовой фон и подавляет его. Степень регулируется слайдером. Хорошо убирает постоянные шумы (кондиционер, кулеры)."));

        ContentPanel.Children.Add(H2("Компрессор"));
        ContentPanel.Children.Add(P("Выравнивает громкость: тихие звуки становятся слышнее, громкие — мягче. Голос звучит плотнее и профессиональнее."));
        ContentPanel.Children.Add(P("• Порог — уровень, с которого начинается сжатие (−30 до −10 дБ)."));
        ContentPanel.Children.Add(P("• Степень сжатия (ratio) — насколько сильно сжимать (2:1 мягко, 8:1 лимитер)."));

        ContentPanel.Children.Add(H2("Эквалайзер (10 полос)"));
        ContentPanel.Children.Add(P("Тонкая коррекция тембра. Частоты: 31, 62, 125, 250, 500 Гц, 1, 2, 4, 8, 16 кГц. ±15 дБ на полосу."));
        ContentPanel.Children.Add(Tip("Тёплый голос: поднимите 100–250 Гц. Ясность речи: поднимите 2–4 кГц. Воздух: поднимите 8–16 кГц."));

        ContentPanel.Children.Add(H2("Громкость микрофона"));
        ContentPanel.Children.Add(P("Общий коэффициент усиления до обработки. Полезно для тихих микрофонов. Диапазон 0–200%."));
    }

    private void BuildOverlay()
    {
        ContentPanel.Children.Add(H1("🖥 Игровой оверлей"));
        ContentPanel.Children.Add(Lead("Полупрозрачная панель звуков поверх любых программ — управляйте саундбордом не сворачивая игру."));

        ContentPanel.Children.Add(H2("Включение"));
        ContentPanel.Children.Add(P("Нажмите «🖥 Оверлей» в шапке приложения или выберите пункт в контекстном меню трея. Оверлей появится в правом нижнем углу экрана."));

        ContentPanel.Children.Add(H2("Управление"));
        ContentPanel.Children.Add(P("• Перетаскивание — зажмите оверлей в любом месте и тащите."));
        ContentPanel.Children.Add(P("• Колесо мыши — регулирует прозрачность (25–100%)."));
        ContentPanel.Children.Add(P("• 📌 — закрепить/открепить поверх всех окон."));
        ContentPanel.Children.Add(P("• ✕ — скрыть оверлей (не закрывать)."));
        ContentPanel.Children.Add(P("• Уголок — изменить размер окна."));

        ContentPanel.Children.Add(H2("Кнопки звуков"));
        ContentPanel.Children.Add(P("Каждый клип из саундборда показан как эмодзи-кнопка. Клик проигрывает/останавливает. Играющие кнопки подсвечены зелёным с индикатором-точкой. Изменения в основном окне (новые звуки, переименование) сразу видны в оверлее."));

        ContentPanel.Children.Add(Tip("Оверлей не появляется в панели задач и Alt+Tab — он работает как виджет. Для игр в полноэкранном режиме может потребоваться оконный или borderless-режим."));
    }

    private void BuildHotkeys()
    {
        ContentPanel.Children.Add(H1("⌨ Горячие клавиши"));
        ContentPanel.Children.Add(Lead("Глобальные комбинации, работающие даже когда окно свёрнуто."));

        ContentPanel.Children.Add(H2("Два типа"));
        ContentPanel.Children.Add(P("• На отдельные звуки — назначается в настройках клипа (⚙)."));
        ContentPanel.Children.Add(P("• Глобальные (управление) — во вкладке «🔊 Микшер» → «⚡ Глобальные горячие клавиши»."));

        ContentPanel.Children.Add(H2("Глобальные клавиши"));
        ContentPanel.Children.Add(P("• ▶/⏸ Запуск/стоп движка — включает/выключает обработку."));
        ContentPanel.Children.Add(P("• ⏹ Остановить все звуки — мгновенно останавливает все проигрываемые клипы."));

        ContentPanel.Children.Add(H2("Назначение"));
        ContentPanel.Children.Add(P("1. Кликните по полю клавиши — появится «Нажмите комбинацию...»."));
        ContentPanel.Children.Add(P("2. Нажмите нужную комбинацию (например Ctrl+F9)."));
        ContentPanel.Children.Add(P("3. Esc — отменить, не меняя."));
        ContentPanel.Children.Add(P("4. «Очистить» — убрать назначение."));

        ContentPanel.Children.Add(Tip("Используйте модификаторы (Ctrl/Alt/Shift) — обычные клавиши вроде букв могут перехватываться другими программами во время набора текста."));

        ContentPanel.Children.Add(H2("Хоткеи на звуки"));
        ContentPanel.Children.Add(P("В настройках клипа (⚙) есть поле «Горячая клавиша». Назначьте уникальную комбинацию — теперь звук можно проигрывать из любой программы, не открывая SoundMixer Pro. Повторное нажатие останавливает звук."));
    }

    private void BuildThemes()
    {
        ContentPanel.Children.Add(H1("🎨 Темы оформления"));
        ContentPanel.Children.Add(Lead("10 встроенных тем — 5 тёмных и 5 светлых. Выберите в шапке приложения."));

        ContentPanel.Children.Add(H2("Тёмные темы"));
        ContentPanel.Children.Add(P("• Фиолетовая (по умолчанию) — мятно-зелёный + фиолетовый."));
        ContentPanel.Children.Add(P("• Синяя — бирюзовый + синий."));
        ContentPanel.Children.Add(P("• Зелёная — лайм + изумруд."));
        ContentPanel.Children.Add(P("• Бордовая — роза + красный."));
        ContentPanel.Children.Add(P("• Графит — нейтральная, профессиональная."));

        ContentPanel.Children.Add(H2("Светлые темы"));
        ContentPanel.Children.Add(P("• Минимал — чистые холодные тона."));
        ContentPanel.Children.Add(P("• Песочная — тёплые бежевые."));
        ContentPanel.Children.Add(P("• Розовая — нежная пастель."));
        ContentPanel.Children.Add(P("• Мятная — свежая, спокойная."));
        ContentPanel.Children.Add(P("• Облачная — нейтральная серо-голубая."));

        ContentPanel.Children.Add(Tip("Тема применяется мгновенно ко всем элементам, включая карточки звуков и оверлей. Выбор сохраняется между запусками."));
    }

    private void BuildFaq()
    {
        ContentPanel.Children.Add(H1("❓ Частые вопросы"));

        var qa = new[] {
            ("Собеседники не слышат мой голос", "Проверьте: 1) движок запущен (статус «вкл»); 2) в Discord/Zoom выбран «CABLE Output» как микрофон; 3) установлен VB-Audio Virtual Cable; 4) уровень микрофона не на нуле."),
            ("Звук роботизированный/с задержкой", "Убедитесь, что включено не слишком много тяжёлых эффектов одновременно. Шумоподавление и голосовые эффекты — самые ресурсоёмкие."),
            ("Звуков нет, но движок работает", "Проверьте индикатор «Вход» — он должен реагировать на ваш голос. Если нет, выберите другой микрофон в настройках."),
            ("Как удалить звук?", "Откройте настройки клипа (⚙) → «🗑 Удалить звук». Файл удалится из хранилища без возможности восстановления."),
            ("Изменения не сохраняются", "Настройки сохраняются автоматически каждые 10 секунд и при выходе. Принудительно — кнопка 💾 в шапке или Ctrl+S (если назначен хоткей)."),
            ("Как экспортировать звук?", "В настройках клипа (⚙) → «💾 Экспортировать». Файл сохранится в исходном формате."),
            ("Оверлей не поверх игры", "Полноэкранные эксклюзивные игры скрывают оверлеи. Переведите игру в оконный или borderless-режим."),
            ("Горячая клавиша не работает", "Возможно, она занята другой программой. Попробуйте другую комбинацию, желательно с модификатором (Ctrl/Alt/Shift)."),
        };

        foreach (var (q, a) in qa)
        {
            ContentPanel.Children.Add(new TextBlock
            {
                Text = "❓ " + q, FontSize = 13.5, FontWeight = FontWeights.SemiBold,
                Foreground = (System.Windows.Media.Brush)FindResource("TextPrimary"),
                Margin = new Thickness(0, 12, 0, 4)
            });
            ContentPanel.Children.Add(new TextBlock
            {
                Text = a, FontSize = 12.5, TextWrapping = TextWrapping.Wrap,
                Foreground = (System.Windows.Media.Brush)FindResource("TextSecondary"),
                Margin = new Thickness(0, 0, 0, 6)
            });
        }
    }
}
