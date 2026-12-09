namespace Zoo;

/// <summary>Весь интерфейс программы: приветствие, меню и показ животных.</summary>
public class ZooApp
{
    private const int TextWidth = 70;   // ширина переноса описаний
    private const int ColumnWidth = 32; // ширина одной колонки списка
    private const int ArtGap = 3;        // отступ между рамкой рисунка и текстом
    private const int MinSideWidth = 35; // если справа места меньше, текст идет под рисунком

    private readonly IReadOnlyList<Animal> _animals;

    public ZooApp(IReadOnlyList<Animal> animals) => _animals = animals;

    public void Run()
    {
        ShowWelcome();

        while (true)
        {
            Clear();
            WriteTitle("ГЛАВНОЕ МЕНЮ");
            Console.WriteLine("  1. Выбор животного");
            Console.WriteLine("  2. Выход");
            Console.WriteLine();

            switch (Prompt("Ваш выбор: "))
            {
                case "1":
                    ChooseAnimal();
                    break;
                case "2":
                case null: // поток ввода закрыт (Ctrl+Z / Ctrl+D)
                    ShowGoodbye();
                    return;
                default:
                    Pause("Такого пункта нет. Введите 1 или 2.");
                    break;
            }
        }
    }

    // ---------- Экраны ----------

    private void ShowWelcome()
    {
        Clear();
        WriteColored("""
             _____   ___    ___   ____      _     ____   _  __
            |__  /  / _ \  / _ \ |  _ \    / \   |  _ \ | |/ /
              / /  | | | || | | || |_) |  / _ \  | |_) || ' /
             / /_  | |_| || |_| ||  __/  / ___ \ |  _ < | . \
            /____|  \___/  \___/ |_|    /_/   \_\|_| \_\|_|\_\

                   __          .--.            _      _
                  /  \        ( oo )          ( \____/ )
             /\__/ /\ \__      |__|            ( o  o )
            (____ /  \___)    /|  |\            \ vv /
                 ||  ||      (_|  |_)            '--'
            """, ConsoleColor.Green);
        Console.WriteLine();
        WriteColored("          ДОБРО ПОЖАЛОВАТЬ В НАШ ЗООПАРК!", ConsoleColor.Yellow);
        Console.WriteLine();
        WriteWrapped(
            "Здесь собраны сто животных со всех уголков планеты: от маленькой лягушки " +
            "до гигантской китовой акулы. У каждого есть своя карточка " +
            "с рисунком, латинским названием, местом обитания и интересными фактами.");
        Console.WriteLine();
        WriteWrapped(
            "А встречает гостей Музафар - любимец зоопарка. " +
            "Обязательно загляните к нему: он живет под номером 1.");
        Console.WriteLine();
        Pause("Нажмите Enter, чтобы войти...");
    }

    private void ChooseAnimal()
    {
        while (true)
        {
            Clear();
            PrintAnimalList();

            string? input = Prompt($"Номер животного (1-{_animals.Count}), 0 - назад: ");
            if (input is null || input == "0")
                return;

            if (int.TryParse(input, out int number) && number >= 1 && number <= _animals.Count)
                ShowAnimal(number);
            else
                Pause($"Нужно ввести число от 0 до {_animals.Count}.");
        }
    }

    /// <summary>Печатает список в несколько колонок (сколько поместится в окне).</summary>
    private void PrintAnimalList()
    {
        WriteTitle("ВЫБОР ЖИВОТНОГО");

        int columns = Math.Clamp(GetWindowWidth() / ColumnWidth, 1, 4);
        int rows = (_animals.Count + columns - 1) / columns;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                int index = col * rows + row; // нумерация идет сверху вниз
                if (index >= _animals.Count)
                    continue;

                string item = $"{index + 1,3}. {_animals[index].Name}";
                Console.Write(item.PadRight(ColumnWidth));
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    private void ShowAnimal(int number)
    {
        Animal animal = _animals[number - 1];

        Clear();
        WriteTitle($"№{number}. {animal.Name.ToUpper()}");

        // Рисунок из папки Art заменяет встроенный; оба приводятся к одному размеру
        string[] art = ArtFrame.Build(ArtLoader.Load(number) ?? animal.Art);
        List<Row> text = BuildCardText(animal);

        int artWidth = ArtFrame.Width + 2;
        int sideWidth = Math.Min(GetWindowWidth() - artWidth - ArtGap - 1, TextWidth);

        if (sideWidth >= MinSideWidth)
        {
            // Рисунок слева, текст справа
            List<Row> lines = Wrap(text, sideWidth);
            int height = Math.Max(art.Length, lines.Count);
            for (int i = 0; i < height; i++)
            {
                if (i < art.Length)
                    WriteArtLine(art[i]);
                else
                    Console.Write(new string(' ', artWidth));

                if (i < lines.Count)
                {
                    Console.Write(new string(' ', ArtGap));
                    WriteRow(lines[i]);
                }
                Console.WriteLine();
            }
        }
        else
        {
            // Окно узкое: рисунок над текстом
            foreach (string line in art)
            {
                WriteArtLine(line);
                Console.WriteLine();
            }
            Console.WriteLine();
            foreach (Row row in Wrap(text, Math.Min(GetWindowWidth() - 1, TextWidth)))
            {
                WriteRow(row);
                Console.WriteLine();
            }
        }

        Console.WriteLine();
        Pause("Нажмите Enter, чтобы вернуться к списку...");
    }

    /// <summary>Строки карточки справа от рисунка (еще без переноса).</summary>
    private static List<Row> BuildCardText(Animal animal)
    {
        var rows = new List<Row>
        {
            Field("Латинское название", animal.Latin),
            Field("Класс", animal.Group),
            Field("Обитает", animal.Habitat),
            Field("Размеры", animal.Size),
        };

        AnimalFacts? facts = animal.Facts;
        if (facts is not null)
        {
            rows.Add(Field("Питание", facts.Diet));
            rows.Add(Field("Продолжительность жизни", facts.Lifespan));
            rows.Add(Field("Охранный статус", facts.Status));
        }

        rows.Add(Row.Empty);
        rows.Add(new Row(animal.Description, ConsoleColor.White));

        if (facts is { Interesting.Length: > 0 })
        {
            rows.Add(Row.Empty);
            rows.Add(new Row("Интересные факты:", ConsoleColor.Yellow));
            foreach (string fact in facts.Interesting)
                rows.Add(new Row("• " + fact, ConsoleColor.Gray, Indent: 2));
        }

        if (animal.WikiUrl is not null)
        {
            rows.Add(Row.Empty);
            rows.Add(new Row("Подробнее: " + animal.WikiUrl, ConsoleColor.DarkGray, NoWrap: true));
        }
        return rows;
    }

    private static Row Field(string label, string value) =>
        new($"{label}: {value}", ConsoleColor.Gray, LabelLength: label.Length + 1);

    /// <summary>Переносит строки по словам; продолжение строки получает отступ Indent.</summary>
    private static List<Row> Wrap(List<Row> rows, int width)
    {
        var result = new List<Row>();
        foreach (Row row in rows)
        {
            if (row.NoWrap || row.Text.Length <= width)
            {
                result.Add(row);
                continue;
            }

            string line = "";
            bool first = true;
            foreach (string word in row.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (line.Length > 0 && line.Length + 1 + word.Length > width)
                {
                    result.Add(first ? row with { Text = line } : row with { Text = line, LabelLength = 0 });
                    first = false;
                    line = new string(' ', row.Indent);
                }
                line += (line.Trim().Length > 0 ? " " : "") + word;
            }
            result.Add(first ? row with { Text = line } : row with { Text = line, LabelLength = 0 });
        }
        return result;
    }

    /// <summary>Строка рисунка: рамка белая, сам рисунок серый.</summary>
    private static void WriteArtLine(string line)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(line[0]);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write(line[1..^1]);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(line[^1]);
        Console.ResetColor();
    }

    /// <summary>Строка текста: подпись голубая, значение своим цветом.</summary>
    private static void WriteRow(Row row)
    {
        int label = Math.Min(row.LabelLength, row.Text.Length);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(row.Text[..label]);
        Console.ForegroundColor = row.Color;
        Console.Write(row.Text[label..]);
        Console.ResetColor();
    }

    /// <summary>Одна строка текста карточки.</summary>
    /// <param name="LabelLength">Сколько первых символов выделить как подпись</param>
    /// <param name="Indent">Отступ для перенесенных строк</param>
    /// <param name="NoWrap">Не переносить (например, ссылку)</param>
    private record Row(string Text, ConsoleColor Color, int LabelLength = 0, int Indent = 0, bool NoWrap = false)
    {
        public static readonly Row Empty = new("", ConsoleColor.Gray);
    }

    private static void ShowGoodbye()
    {
        Clear();
        WriteColored("""
               /\_/\
              ( ^.^ )    Спасибо за визит!
               > " <     Музафар и все остальные ждут вас снова.
            """, ConsoleColor.Yellow);
    }

    // ---------- Вспомогательные методы ----------

    private static string? Prompt(string message)
    {
        Console.Write(message);
        return Console.ReadLine()?.Trim();
    }

    private static void Pause(string message)
    {
        Console.WriteLine(message);
        Console.ReadLine();
    }

    private static void WriteTitle(string title)
    {
        string line = new('=', TextWidth);
        WriteColored(line, ConsoleColor.DarkYellow);
        WriteColored("  " + title, ConsoleColor.Yellow);
        WriteColored(line, ConsoleColor.DarkYellow);
        Console.WriteLine();
    }

    private static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    /// <summary>Перенос текста по словам.</summary>
    private static void WriteWrapped(string text)
    {
        int length = 0;
        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (length > 0 && length + 1 + word.Length > TextWidth)
            {
                Console.WriteLine();
                length = 0;
            }
            if (length > 0)
            {
                Console.Write(' ');
                length++;
            }
            Console.Write(word);
            length += word.Length;
        }
        Console.WriteLine();
    }

    private static void Clear()
    {
        // Console.Clear() падает, если вывод перенаправлен в файл
        if (!Console.IsOutputRedirected)
            Console.Clear();
    }

    private static int GetWindowWidth()
    {
        if (Console.IsOutputRedirected)
            return 100;
        return Console.WindowWidth;
    }
}
