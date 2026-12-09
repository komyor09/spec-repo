using System.Text;
using Zoo;

// UTF-8 нужен, чтобы русский текст корректно выводился в консоли Windows
Console.OutputEncoding = Encoding.UTF8;
ConsoleWindow.Maximize();

new ZooApp(AnimalCatalog.All()).Run();
