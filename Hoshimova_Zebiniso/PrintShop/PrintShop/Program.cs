using PrintShop.Data;

namespace PrintShop;

/// <summary>Точка входа программы: отсюда начинается работа.</summary>
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();   // стандартные настройки окон (шрифты, масштаб)

        // Подключаемся к базе и при первом запуске добавляем демо-данные.
        Database db = new Database("typography.db");
        DemoData.AddIfEmpty(db);

        // Сначала окно входа. Если вход успешный — открываем главное окно.
        LoginForm login = new LoginForm(db);
        if (login.ShowDialog() == DialogResult.OK)
            Application.Run(new MainForm(db, login.LoggedUser!));
    }
}
