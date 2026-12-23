using System.Text.Encodings.Web;
using System.Text.Json;

namespace ClinicApp;

// Хранилище данных (тема 9.1: интерфейс говорит, ЧТО умеет хранилище, но не КАК оно устроено).
public interface IClinicStorage
{
    // Есть ли уже сохранённые данные (по ним понятно, первый ли это запуск).
    bool Exists { get; }

    // Читает данные. warning — предупреждение для пользователя (например, файл был повреждён).
    ClinicData Load(out string? warning);

    // Сохраняет данные.
    void Save(ClinicData data);
}

// --- Как данные лежат в файле -------------------------------------------------
// Это простые «плоские» классы без всякой логики: только имена и значения.
// Врачи в файл не пишутся (они всегда одни и те же — см. DoctorCatalog),
// поэтому у записи в файле есть только номер врача.

internal sealed class ClinicFile
{
    public List<PatientFile> Patients { get; set; } = new List<PatientFile>();

    public List<AppointmentFile> Appointments { get; set; } = new List<AppointmentFile>();
}

internal sealed class PatientFile
{
    public int Id { get; set; }

    public string FullName { get; set; } = "";

    public string Phone { get; set; } = "";

    public DateOnly BirthDate { get; set; }
}

internal sealed class AppointmentFile
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public DateOnly Date { get; set; }

    public int Hour { get; set; }

    public decimal Price { get; set; }

    public bool IsCancelled { get; set; }
}

// Простое хранилище: читает и пишет один JSON-файл (тема 6.2: подробности формата скрыты внутри).
public sealed class JsonClinicStorage : IClinicStorage
{
    public const string FileName = "clinic-data.json";

    // Настройки сериализации — закрытые и неизменяемые: снаружи их не поменять.
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,

        // Чтобы русский текст в файле был читаемым, а не \u0410\u043b...
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _filePath;

    public JsonClinicStorage(string filePath)
    {
        _filePath = filePath;
    }

    public bool Exists => File.Exists(_filePath);

    public ClinicData Load(out string? warning)
    {
        warning = null;
        ClinicData data = new ClinicData();

        if (!File.Exists(_filePath))
        {
            return data;   // файла ещё нет — пустая база
        }

        string json = File.ReadAllText(_filePath);
        ClinicFile? file = JsonSerializer.Deserialize<ClinicFile>(json, Options);
        if (file == null)
        {
            return data;
        }

        // Файл → модель: создаём настоящих пациентов и записи.
        foreach (PatientFile item in file.Patients)
        {
            Patient patient = new Patient
            {
                Id = item.Id,
                FullName = item.FullName,
                Phone = item.Phone,
                BirthDate = item.BirthDate
            };
            data.Patients.Add(patient);
        }

        foreach (AppointmentFile item in file.Appointments)
        {
            // Запись связана с пациентом и врачом — находим их по номерам.
            Patient patient = data.Patients.FirstOrDefault(p => p.Id == item.PatientId)
                ?? throw new ValidationException("В файле есть запись неизвестного пациента.");
            Doctor doctor = DoctorCatalog.All.Find(item.DoctorId)
                ?? throw new ValidationException("В файле есть запись неизвестного врача.");

            data.Appointments.Add(new Appointment(
                item.Id, patient, doctor, item.Date, item.Hour, item.Price, item.IsCancelled));
        }

        return data;
    }

    public void Save(ClinicData data)
    {
        // Модель → файл.
        ClinicFile file = new ClinicFile();

        foreach (Patient patient in data.Patients)
        {
            file.Patients.Add(new PatientFile
            {
                Id = patient.Id,
                FullName = patient.FullName,
                Phone = patient.Phone,
                BirthDate = patient.BirthDate
            });
        }

        foreach (Appointment appointment in data.Appointments)
        {
            file.Appointments.Add(new AppointmentFile
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                Date = appointment.Date,
                Hour = appointment.Hour,
                Price = appointment.Price,
                IsCancelled = appointment.IsCancelled
            });
        }

        File.WriteAllText(_filePath, JsonSerializer.Serialize(file, Options));
    }
}

// Декоратор (темы 10.3 и 14.2): оборачивает любое хранилище и добавляет к нему
// резервную копию .bak, восстановление после сбоя и журнал ошибок.
// Само JsonClinicStorage при этом не меняется.
public sealed class BackupClinicStorage : IClinicStorage
{
    // Код ошибки Windows «файл занят другим процессом».
    private const int SharingViolation = unchecked((int)0x80070020);
    private const int LockViolation = unchecked((int)0x80070021);

    private readonly IClinicStorage _inner;
    private readonly IClinicStorage _backup;
    private readonly string _mainPath;
    private readonly string _brokenPath;
    private readonly string _logPath;

    public BackupClinicStorage(IClinicStorage inner, string filePath)
    {
        _inner = inner;
        _mainPath = filePath;
        _backup = new JsonClinicStorage(filePath + ".bak");
        _brokenPath = filePath + ".broken";
        _logPath = Path.Combine(Path.GetDirectoryName(filePath) ?? "", "clinic-errors.log");
    }

    public bool Exists => _inner.Exists;

    public ClinicData Load(out string? warning)
    {
        // 1) Пробуем основной файл.
        try
        {
            return _inner.Load(out warning);
        }
        catch (Exception ex) when (IsFileError(ex))
        {
            Log("Основной файл не читается: " + ex.Message);
        }

        // 2) Основной файл испорчен — пробуем резервную копию.
        if (_backup.Exists)
        {
            try
            {
                ClinicData restored = _backup.Load(out _);
                warning = "Основной файл данных был повреждён. " +
                          "Данные восстановлены из резервной копии (clinic-data.json.bak).";
                Log("Данные восстановлены из резервной копии.");
                return restored;
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                Log("Резервная копия тоже не читается: " + ex.Message);
            }
        }

        // 3) Не читается ничего: откладываем испорченный файл и начинаем с пустой базы.
        try
        {
            if (File.Exists(_mainPath))
            {
                File.Move(_mainPath, _brokenPath, overwrite: true);
            }
        }
        catch (IOException ex)
        {
            Log("Не удалось переименовать испорченный файл: " + ex.Message);
        }

        warning = "Файл данных был повреждён. Его копия сохранена рядом как " +
                  "«clinic-data.json.broken», база заполнена демонстрационными данными.";
        return new ClinicData();
    }

    public void Save(ClinicData data)
    {
        CopyToBackup();

        try
        {
            _inner.Save(data);
        }
        catch (IOException ex) when (IsSharingViolation(ex))
        {
            // Файл занял другой процесс (например, антивирус) — ждём и пробуем ещё раз (тема 12.3).
            Log("Файл занят, повторяем сохранение: " + ex.Message);
            Thread.Sleep(150);
            _inner.Save(data);
        }
    }

    // Перед сохранением копируем текущий файл в .bak.
    private void CopyToBackup()
    {
        if (!File.Exists(_mainPath))
        {
            return;
        }

        try
        {
            File.Copy(_mainPath, _mainPath + ".bak", overwrite: true);
        }
        catch (IOException)
        {
            // копия не удалась — не страшно, сохраняем как есть
        }
    }

    // Какие ошибки значат «файл не читается» (тема 12.3: фильтр when).
    private static bool IsFileError(Exception ex) =>
        ex is JsonException or ValidationException or IOException or FormatException;

    private static bool IsSharingViolation(IOException ex) =>
        ex.HResult == SharingViolation || ex.HResult == LockViolation;

    // Короткая запись в журнал ошибок clinic-errors.log.
    private void Log(string text)
    {
        try
        {
            File.AppendAllText(_logPath, $"[{DateTime.Now:dd.MM.yyyy HH:mm}] {text}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // журнал не смог записаться — работе программы это не мешает
        }
    }
}
