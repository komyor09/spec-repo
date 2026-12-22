using System.Text.Encodings.Web;
using System.Text.Json;

namespace ClinicApp;



// Вся работа поликлиники: пациенты, врачи, запись на приём, сохранение в файл.
// Формы меняют данные только через этот класс.

public sealed class ClinicService
{
    public const int FirstHour = 9;
    public const int LastHour = 15;

    private readonly string _filePath;
    private readonly ClinicData _data;
    private int _nextPatientId;
    private int _nextAppointmentId;

    public ClinicService(string filePath)
    {
        _filePath = filePath;

        // Демо-данные добавляем только при самом первом запуске — когда файла ещё нет.
        // Если файл есть, а пациентов в нём нет, значит их удалил пользователь: возвращать
        // демо-людей нельзя.
        bool firstRun = !File.Exists(_filePath);

        _data = Load(out bool fileWasBroken);

        Doctors = CreateDoctors();

        _nextPatientId = NextId(_data.Patients.Select(item => item.Id));
        _nextAppointmentId = NextId(_data.Appointments.Select(item => item.Id));

        if (fileWasBroken)
        {
            // Испорченный файл не затираем молча: он сохранён рядом под именем .broken.
            StartupMessage =
                "Файл данных был повреждён. Его копия сохранена рядом как " +
                $"«{Path.GetFileName(_filePath)}.broken», база заполнена демонстрационными данными.";
        }

        if (firstRun || fileWasBroken)
        {
            AddDefaultData();
        }
    }

    // Сообщение для пользователя после запуска (например, файл данных был испорчен).
    public string? StartupMessage { get; }

    // Врачи всегда одни и те же: они заданы в коде, а не в файле.
    public List<Doctor> Doctors { get; }

    // Снаружи списки можно только читать (инкапсуляция).
    public IReadOnlyList<Patient> Patients => _data.Patients;

    public IReadOnlyList<Appointment> Appointments => _data.Appointments;

    public Patient? FindPatient(int id) => _data.Patients.FirstOrDefault(item => item.Id == id);

    public Doctor? FindDoctor(int id) => Doctors.FirstOrDefault(item => item.Id == id);

    public IEnumerable<Patient> SearchPatients(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return _data.Patients;
        }

        string text = query.Trim();

        // Если в запросе есть цифры, телефон сравниваем только по цифрам:
        // «+992 90 100…» и «900100…» найдут одного и того же пациента.
        string digits = Patient.NormalizePhone(text);

        return _data.Patients.Where(patient =>
            patient.FullName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            patient.Phone.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            (digits.Length >= 3 && patient.Phone.Contains(digits)));
    }

    public Patient AddPatient(string fullName, string phone, DateOnly birthDate)
    {
        // Свойства Patient сами проверят ФИО, телефон и дату.
        Patient patient = new Patient
        {
            FullName = fullName,
            Phone = phone,
            BirthDate = birthDate
        };

        CheckPhoneIsFree(patient.Phone, 0);

        patient.Id = _nextPatientId++;
        _data.Patients.Add(patient);
        Save();
        return patient;
    }

    public void UpdatePatient(int patientId, string fullName, string phone, DateOnly birthDate)
    {
        Patient patient = FindPatient(patientId) ?? throw new ArgumentException("Пациент не найден.");
        CheckPhoneIsFree(phone, patientId);

        patient.FullName = fullName;
        patient.Phone = phone;
        patient.BirthDate = birthDate;
        Save();
    }

    public void RemovePatient(int patientId)
    {
        Patient patient = FindPatient(patientId) ?? throw new ArgumentException("Пациент не найден.");

        // Удалять можно только пациента без записей. Даже отменённая запись — часть истории:
        // без пациента в ней остался бы прочерк вместо ФИО.
        bool hasAppointments = _data.Appointments.Any(item => item.PatientId == patientId);
        if (hasAppointments)
        {
            throw new ArgumentException(
                "У пациента есть записи (даже отменённые) — удалить его нельзя, история приёмов сохраняется.");
        }

        _data.Patients.Remove(patient);
        Save();
    }

    //Свободные часы врача на выбранную дату
    public List<int> GetFreeSlots(int doctorId, DateOnly date)
    {
        if (FindDoctor(doctorId) == null)
        {
            throw new ArgumentException("Врач не найден.");
        }

        List<int> freeSlots = new List<int>();

        for (int hour = FirstHour; hour <= LastHour; hour++)
        {
            // Прошедшие часы (и вся прошедшая дата) не предлагаются.
            if (IsPast(date, hour))
            {
                continue;
            }

            bool busy = _data.Appointments.Any(item =>
                item.IsActive && item.DoctorId == doctorId && item.Date == date && item.Hour == hour);

            if (!busy)
            {
                freeSlots.Add(hour);
            }
        }

        return freeSlots;
    }

    public Appointment Book(int patientId, int doctorId, DateOnly date, int hour)
    {
        if (FindPatient(patientId) == null)
        {
            throw new ArgumentException("Пациент не найден.");
        }

        Doctor doctor = FindDoctor(doctorId) ?? throw new ArgumentException("Врач не найден.");

        if (date < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException("Нельзя записаться на прошедшую дату.");
        }

        if (!GetFreeSlots(doctorId, date).Contains(hour))
        {
            throw new ArgumentException("Это время недоступно.");
        }

        bool patientIsBusy = _data.Appointments.Any(item =>
            item.IsActive && item.PatientId == patientId && item.Date == date && item.Hour == hour);

        if (patientIsBusy)
        {
            throw new ArgumentException("Пациент уже записан на это время.");
        }

        Appointment appointment = new Appointment
        {
            Id = _nextAppointmentId++,
            PatientId = patientId,
            DoctorId = doctorId,
            Date = date,
            Hour = hour,

            // Полиморфизм: у каждого врача своя цена приёма.
            Price = doctor.VisitPrice
        };

        _data.Appointments.Add(appointment);
        Save();
        return appointment;
    }

    // Время приёма уже прошло?
    public static bool IsPast(DateOnly date, int hour)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        return date < today || (date == today && hour <= DateTime.Now.Hour);
    }

    public void Cancel(int appointmentId)
    {
        Appointment? appointment = _data.Appointments.FirstOrDefault(item => item.Id == appointmentId);

        if (appointment == null)
        {
            throw new ArgumentException("Запись не найдена.");
        }

        if (appointment.IsCancelled)
        {
            throw new ArgumentException("Эта запись уже отменена.");
        }

        if (IsPast(appointment.Date, appointment.Hour))
        {
            throw new ArgumentException("Приём уже прошёл — отменять его нельзя.");
        }

        appointment.IsCancelled = true;
        Save();
    }

    //Сохраняет пациентов и записи в JSON-файл.
    public void Save()
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,

            // Чтобы русский текст в файле был читаемым, а не \u0410\u043b...
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        File.WriteAllText(_filePath, JsonSerializer.Serialize(_data, options));
    }

    // Читает файл при запуске. Если файла нет — пустая база.
    // Если файл испорчен — откладываем его копию рядом (.broken) и начинаем с пустой базы.
    private ClinicData Load(out bool fileWasBroken)
    {
        fileWasBroken = false;

        if (!File.Exists(_filePath))
        {
            return new ClinicData();
        }

        try
        {
            ClinicData? data = JsonSerializer.Deserialize<ClinicData>(File.ReadAllText(_filePath));
            return data ?? new ClinicData();
        }
        catch (Exception)
        {
            // Файл испорчен или не подходит по формату. Чтобы не потерять его безвозвратно,
            // переименовываем в clinic-data.json.broken — дальше пойдёт новая база.
            fileWasBroken = true;

            try
            {
                File.Move(_filePath, _filePath + ".broken", overwrite: true);
            }
            catch (Exception)
            {
                // Не смогли переименовать — просто продолжаем с пустой базы.
            }

            return new ClinicData();
        }
    }

    private void CheckPhoneIsFree(string phone, int ignorePatientId)
    {
        string digits = Patient.NormalizePhone(phone);
        bool exists = _data.Patients.Any(patient =>
            patient.Id != ignorePatientId && patient.Phone == digits);

        if (exists)
        {
            throw new ArgumentException("Пациент с таким телефоном уже зарегистрирован.");
        }
    }

    //Восемь врачей. Наследование: все они — Doctor, но разных специальностей.
    private static List<Doctor> CreateDoctors()
    {
        return new List<Doctor>
        {
            new Therapist { Id = 1, FullName = "Иванов Иван Иванович", Cabinet = 101 },
            new Surgeon { Id = 2, FullName = "Петров Пётр Петрович", Cabinet = 102 },
            new Cardiologist { Id = 3, FullName = "Сидоров Сидор Сидорович", Cabinet = 103 },
            new Pediatrician { Id = 4, FullName = "Кузнецова Анна Сергеевна", Cabinet = 104 },
            new Neurologist { Id = 5, FullName = "Морозова Ольга Викторовна", Cabinet = 105 },
            new Oculist { Id = 6, FullName = "Волков Андрей Николаевич", Cabinet = 106 },
            new LorDoctor { Id = 7, FullName = "Соколова Ирина Дмитриевна", Cabinet = 107 },
            new Dentist { Id = 8, FullName = "Зайцев Максим Олегович", Cabinet = 108 }
        };
    }

    // Пример данных для самого первого запуска.
    private void AddDefaultData()
    {
        AddPatient("Александров Александр Александрович", "1234567890", new DateOnly(2000, 1, 10));
        AddPatient("Смирнова Мария Ивановна", "0987654321", new DateOnly(1990, 6, 21));
        AddPatient("Козлов Дмитрий Сергеевич", "1112223333", new DateOnly(1999, 7, 5));
        AddPatient("Васильева Елена Петровна", "4445556666", new DateOnly(1995, 12, 3));
        AddPatient("Никитин Павел Андреевич", "9001000001", new DateOnly(1985, 3, 12));
        AddPatient("Орлова Светлана Игоревна", "9001000002", new DateOnly(2001, 9, 30));
        AddPatient("Фёдоров Артём Викторович", "9001000003", new DateOnly(1978, 11, 2));
        AddPatient("Белова Наталья Сергеевна", "9001000004", new DateOnly(1993, 5, 17));
        AddPatient("Григорьев Илья Романович", "9001000005", new DateOnly(2010, 8, 8));
        AddPatient("Тихонова Анна Павловна", "9001000006", new DateOnly(1969, 1, 25));

        DateOnly tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        Book(_data.Patients[0].Id, Doctors[0].Id, tomorrow, 9);
        Book(_data.Patients[1].Id, Doctors[2].Id, tomorrow, 10);
    }

    //Следующий свободный номер: самый большой найденный + 1.
    private static int NextId(IEnumerable<int> ids)
    {
        int maxId = 0;
        foreach (int id in ids)
        {
            if (id > maxId)
            {
                maxId = id;
            }
        }

        return maxId + 1;
    }
}
