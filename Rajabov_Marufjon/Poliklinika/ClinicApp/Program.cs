namespace ClinicApp;

/// <summary>Точка входа приложения.</summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Файл данных лежит рядом с программой (в папке с exe-файлом).
        string dataFile = Path.Combine(AppContext.BaseDirectory, "clinic-data.json");
        ClinicService clinic = new ClinicService(dataFile);

        Application.Run(new MainForm(clinic));
    }
}
