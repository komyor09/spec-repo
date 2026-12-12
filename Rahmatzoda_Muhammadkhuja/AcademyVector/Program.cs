using System.Text;
using AcademyVector.Data;
using AcademyVector.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// При первом запуске в PostgreSQL создаётся база academy и заполняется демо-данными
using (var db = new AcademyContext())
{
    SeedData.EnsureCreated(db);
}

new MainMenu().Run();
Console.WriteLine("До свидания!");
