namespace ClinicApp;

// Точка входа приложения и сборка всех частей программы (тема 14.1: инверсия зависимостей).
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Один экземпляр программы: два окна одновременно затирали бы файл данных друг друга.
        using Mutex mutex = new Mutex(initiallyOwned: true, "ClinicApp_SingleInstance", out bool createdNew);
        if (!createdNew)
        {
            MessageBox.Show(
                "Программа «Поликлиника» уже запущена.",
                "Поликлиника",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        ApplicationConfiguration.Initialize();

        // Композиционный корень: только здесь видно, какие именно классы стоят за интерфейсами.
        // Сервис получает готовые части через конструктор и не знает, откуда они взялись.
        string folder = AppContext.BaseDirectory;

        IClock clock = new SystemClock();
        string dataFile = Path.Combine(folder, JsonClinicStorage.FileName);
        IClinicStorage storage = new BackupClinicStorage(new JsonClinicStorage(dataFile), dataFile);
        INotificationService notifications = new FileNotificationService(folder, clock);

        ClinicService clinic = new ClinicService(storage, clock, notifications);
        IStatisticsService statistics = new ClinicStatistics(clinic);

        Application.Run(new MainForm(clinic, statistics));
    }
}
