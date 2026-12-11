using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using VetMed.Api.Models;

namespace VetMed.Api.Storage;

// Реализация хранилища на базе локального файла data/clinic-db.json
public class JsonClinicStorage : IClinicStorage
{
    private readonly string _dataFolder;
    private readonly string _dbFilePath;
    private readonly object _fileLock = new();

    internal string StorageKey => _dbFilePath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public JsonClinicStorage()
    {
        var rootFolder = FindProjectRoot();
        _dataFolder = Path.Combine(rootFolder, "data");
        _dbFilePath = Path.Combine(_dataFolder, "clinic-db.json");
    }

    private JsonClinicStorage(string dbFilePath)
    {
        var fullPath = Path.GetFullPath(dbFilePath);
        _dataFolder = Path.GetDirectoryName(fullPath) ?? Directory.GetCurrentDirectory();
        _dbFilePath = fullPath;
    }

    public static JsonClinicStorage CreateForFile(string dbFilePath)
    {
        if (string.IsNullOrWhiteSpace(dbFilePath))
        {
            throw new ArgumentException("Путь к файлу базы данных не может быть пустым.", nameof(dbFilePath));
        }

        return new JsonClinicStorage(dbFilePath);
    }

    public static string FindProjectRoot()
    {
        return FindRootUpwards(Directory.GetCurrentDirectory())
            ?? FindRootUpwards(AppContext.BaseDirectory)
            ?? Directory.GetCurrentDirectory();
    }

    private static string? FindRootUpwards(string? startPath)
    {
        if (string.IsNullOrWhiteSpace(startPath))
        {
            return null;
        }

        var current = new DirectoryInfo(startPath);
        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "VetMed.sln")) ||
                File.Exists(Path.Combine(current.FullName, "package.json")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        return null;
    }

    public ClinicState Load()
    {
        lock (_fileLock)
        {
            if (!Directory.Exists(_dataFolder))
            {
                Directory.CreateDirectory(_dataFolder);
            }

            if (!File.Exists(_dbFilePath))
            {
                var initial = SeedData.Create();
                WriteToFile(initial);
                return initial;
            }

            try
            {
                var json = File.ReadAllText(_dbFilePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return RecoverWithSeedData("Файл базы данных пуст");
                }

                var state = JsonSerializer.Deserialize<ClinicState>(json, JsonOptions);
                if (state == null || HasInvalidStructure(state))
                {
                    return RecoverWithSeedData("Структура JSON-файла некорректна или отсутствуют основные данные");
                }

                NormalizeCollections(state);
                return state;
            }
            catch (JsonException ex)
            {
                return RecoverWithSeedData($"Повреждённый JSON ({ex.Message})");
            }
            catch (NotSupportedException ex)
            {
                return RecoverWithSeedData($"Неподдерживаемый формат JSON ({ex.Message})");
            }
        }
    }

    public void Save(ClinicState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        lock (_fileLock)
        {
            if (!Directory.Exists(_dataFolder))
            {
                Directory.CreateDirectory(_dataFolder);
            }

            WriteToFile(state);
        }
    }

    public ClinicState Reset()
    {
        lock (_fileLock)
        {
            var fresh = SeedData.Create();
            if (!Directory.Exists(_dataFolder))
            {
                Directory.CreateDirectory(_dataFolder);
            }

            WriteToFile(fresh);
            return fresh;
        }
    }

    private static bool HasInvalidStructure(ClinicState state)
    {
        if (state.Owners == null || state.Veterinarians == null || state.Pets == null)
        {
            return true;
        }

        return state.Pets.Count == 0 && state.Owners.Count == 0;
    }

    private static void NormalizeCollections(ClinicState state)
    {
        state.Owners ??= new List<Owner>();
        state.Veterinarians ??= new List<Veterinarian>();
        state.Pets ??= new List<Pet>();
        state.Appointments ??= new List<Appointment>();
        state.MedicalRecords ??= new List<MedicalRecord>();
        state.Vaccinations ??= new List<Vaccination>();
        state.Medications ??= new List<Medication>();
        state.LabTests ??= new List<LabTest>();
        state.InpatientTasks ??= new List<InpatientTask>();
        state.Invoices ??= new List<Invoice>();

        state.Owners.RemoveAll(item => item is null);
        state.Veterinarians.RemoveAll(item => item is null);
        state.Pets.RemoveAll(item => item is null);
        state.Appointments.RemoveAll(item => item is null);
        state.MedicalRecords.RemoveAll(item => item is null);
        state.Vaccinations.RemoveAll(item => item is null);
        state.Medications.RemoveAll(item => item is null);
        state.LabTests.RemoveAll(item => item is null);
        state.InpatientTasks.RemoveAll(item => item is null);
        state.Invoices.RemoveAll(item => item is null);

        foreach (var record in state.MedicalRecords)
        {
            record.EnsurePrescriptions();
        }
    }

    private ClinicState RecoverWithSeedData(string reason)
    {
        TryBackupCorruptedFile();
        Console.Error.WriteLine($"[JsonClinicStorage] {reason}. Выполнено контролируемое восстановление данных из SeedData.");

        var fresh = SeedData.Create();
        WriteToFile(fresh);
        return fresh;
    }

    private void TryBackupCorruptedFile()
    {
        if (!File.Exists(_dbFilePath))
        {
            return;
        }

        try
        {
            var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            var backupPath = Path.Combine(_dataFolder, $"clinic-db.backup-{stamp}.json");
            if (File.Exists(backupPath))
            {
                backupPath = Path.Combine(
                    _dataFolder,
                    $"clinic-db.backup-{stamp}-{Guid.NewGuid().ToString("N")[..4]}.json");
            }

            File.Copy(_dbFilePath, backupPath, overwrite: false);
            Console.Error.WriteLine($"[JsonClinicStorage] Резервная копия повреждённого файла сохранена: {backupPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[JsonClinicStorage] Не удалось сохранить резервную копию повреждённого файла: {ex.Message}");
        }
    }

    private void WriteToFile(ClinicState state)
    {
        NormalizeCollections(state);
        var json = JsonSerializer.Serialize(state, JsonOptions);

        var tempFilePath = Path.Combine(
            _dataFolder,
            $"{Path.GetFileName(_dbFilePath)}.{Guid.NewGuid():N}.tmp");

        try
        {
            File.WriteAllText(tempFilePath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            File.Move(tempFilePath, _dbFilePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(tempFilePath))
            {
                try
                {
                    File.Delete(tempFilePath);
                }
                catch
                {
                    // Ошибка удаления временного файла не должна маскировать исходное исключение
                }
            }
        }
    }
}
