using System.Text.Encodings.Web;
using System.Text.Json;
using Poliklinika.Core.Models;

namespace Poliklinika.Core.Services;

/// <summary>Хранилище в JSON-файле.</summary>
public sealed class JsonClinicRepository : IClinicRepository
{
    private readonly string _filePath;

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,

        // Чтобы русский текст в файле был читаемым, а не \u0410\u043b...
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,

        // Помогает сохранять и загружать врачей вместе со специальностью.
        Converters = { new DoctorJsonConverter() }
    };

    public JsonClinicRepository(string filePath)
    {
        _filePath = filePath;
    }

    /// <summary>
    /// Файл данных лежит в папке пользователя, поэтому не пропадает
    /// при пересборке проекта.
    /// </summary>
    public static string DefaultFilePath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Poliklinika",
            "clinic-data.json");

    public ClinicData Load()
    {
        if (!File.Exists(_filePath))
        {
            return new ClinicData();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            ClinicData? data = JsonSerializer.Deserialize<ClinicData>(json, Options);
            if (data == null)
            {
                return new ClinicData();
            }

            // На случай, если в файле списки записаны как null.
            data.Patients ??= new List<Patient>();
            data.Doctors ??= new List<Doctor>();
            data.Appointments ??= new List<Appointment>();
            return data;
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException)
        {
            // Файл повреждён — начинаем с пустой базы.
            return new ClinicData();
        }
    }

    public void Save(ClinicData data)
    {
        string? folder = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        File.WriteAllText(_filePath, JsonSerializer.Serialize(data, Options));
    }
}
