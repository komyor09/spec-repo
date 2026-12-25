using System.Globalization;
using System.Text;
using PostalDesk;
using PostalDesk.Services;
using PostalDesk.Storage;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

const string help = """
    PostalDesk — консольный почтовый журнал
    Запуск: dotnet run -- [--data-file ПУТЬ] [--no-demo]
    --data-file ПУТЬ   Использовать указанный JSON вместо data/shipments.json
    --no-demo          Создать пустой журнал, если файл ещё не существует
    --help             Показать справку
    """;

var dataFile = Path.Combine("data", "shipments.json");
var useDemoData = true;
for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--data-file" when i + 1 < args.Length &&
            !string.IsNullOrWhiteSpace(args[i + 1]) &&
            !args[i + 1].StartsWith("--", StringComparison.Ordinal):
            dataFile = args[++i];
            break;
        case "--no-demo":
            useDemoData = false;
            break;
        case "--help":
        case "-h":
            Console.WriteLine(help);
            return 0;
        default:
            Console.Error.WriteLine($"Проверьте параметр «{args[i]}».\n{help}");
            return 2;
    }
}

try
{
    var store = new JsonShipmentStore(Path.GetFullPath(dataFile), useDemoData);
    new ConsoleMenu(new ShipmentService(store, TimeProvider.System)).Run();
    return 0;
}
catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException or NotSupportedException)
{
    Console.Error.WriteLine($"Ошибка запуска: {error.Message}");
    return 1;
}
