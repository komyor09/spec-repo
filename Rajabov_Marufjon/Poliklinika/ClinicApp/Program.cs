using Poliklinika.Core.Services;

namespace ClinicApp;

internal static class Program
{
    /// <summary>Точка входа приложения.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Хранилище и логику создаём один раз и передаём в главную форму.
        IClinicRepository repository = new JsonClinicRepository(JsonClinicRepository.DefaultFilePath);
        IClinicService service = new ClinicService(repository);

        Application.Run(new MainForm(service));
    }
}