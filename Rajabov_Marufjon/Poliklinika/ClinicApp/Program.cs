namespace ClinicApp;

// Точка входа приложения.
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

        // Файл данных лежит рядом с программой (в папке с exe-файлом).
        string dataFile = Path.Combine(AppContext.BaseDirectory, "clinic-data.json");
        ClinicService clinic = new ClinicService(dataFile);

        Application.Run(new MainForm(clinic));
    }
}
