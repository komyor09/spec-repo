namespace ClinicApp;

// Как упорядочить список записей на вкладке «Записи» (тема 11.1).
public enum AppointmentSort
{
    ByDate,    // по дате и времени приёма
    ByPrice,   // по цене
    ByDoctor   // по фамилии врача
}

// Вся работа поликлиники: пациенты, запись на приём, отмена, поиск.
// Формы меняют данные только через этот класс.
public sealed class ClinicService
{
    public const int FirstHour = 9;
    public const int LastHour = 15;

    private readonly IClinicStorage _storage;
    private readonly IClock _clock;
    private readonly INotificationService _notifications;
    private readonly ClinicData _data;
    private int _nextPatientId;
    private int _nextAppointmentId;

    // Композиция (тема 10.1): сервис получает готовые части через конструктор,
    // а не создаёт их сам. Что именно подставлено — решается в Program.cs.
    public ClinicService(IClinicStorage storage, IClock clock, INotificationService notifications)
    {
        _storage = storage;
        _clock = clock;
        _notifications = notifications;

        _data = _storage.Load(out string? warning);
        StartupMessage = warning;

        _nextPatientId = NextId(_data.Patients.Select(item => item.Id));
        _nextAppointmentId = NextId(_data.Appointments.Select(item => item.Id));

        // Демо-данные — только при самом первом запуске или когда файл потерян.
        // Если файл есть, а пациентов в нём нет, значит их удалил пользователь:
        // возвращать демо-людей нельзя.
        if (!_storage.Exists || (warning != null && _data.Patients.Count == 0))
        {
            AddDefaultData();
        }
    }

    // Сообщение для пользователя после запуска (например, файл данных был испорчен).
    public string? StartupMessage { get; }

    // Справочник врачей всегда один и тот же.
    public DoctorList Doctors => DoctorCatalog.All;

    // Часы программы: формы берут «сегодня» и «сейчас» отсюда.
    public IClock Clock => _clock;

    // Снаружи списки можно только читать (инкапсуляция).
    public IReadOnlyList<Patient> Patients => _data.Patients;

    public IReadOnlyList<Appointment> Appointments => _data.Appointments;

    public Patient? FindPatient(int id) => _data.Patients.FirstOrDefault(item => item.Id == id);

    public Doctor? FindDoctor(int id) => Doctors.Find(id);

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

    // Записи с фильтрами и сортировкой (тема 11.1: LINQ + switch).
    // doctorId = 0 — все врачи; status = null — все статусы.
    public List<Appointment> SearchAppointments(int doctorId, AppointmentStatus? status, AppointmentSort sort)
    {
        IEnumerable<Appointment> query = _data.Appointments;

        // Условие добавляется, только если фильтр заполнен.
        if (doctorId != 0)
        {
            query = query.Where(item => item.DoctorId == doctorId);
        }

        if (status != null)
        {
            query = query.Where(item => item.GetStatus(_clock) == status);
        }

        // Вид сортировки выбирается в switch.
        switch (sort)
        {
            case AppointmentSort.ByPrice:
                return query.OrderBy(item => item.Price).ThenBy(item => item.Date).ToList();

            case AppointmentSort.ByDoctor:
                return query
                    .OrderBy(item => item.Doctor.FullName)
                    .ThenBy(item => item.Date)
                    .ThenBy(item => item.Hour)
                    .ToList();

            default:
                return query.OrderBy(item => item.Date).ThenBy(item => item.Hour).ToList();
        }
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

        EnsurePhoneIsFree(patient.Phone, 0);

        patient.Id = _nextPatientId++;
        _data.Patients.Add(patient);
        Save();
        return patient;
    }

    public void UpdatePatient(int patientId, string fullName, string phone, DateOnly birthDate)
    {
        Patient patient = FindPatient(patientId) ?? throw new NotFoundException("Пациент не найден.");
        EnsurePhoneIsFree(phone, patientId);

        patient.FullName = fullName;
        patient.Phone = phone;
        patient.BirthDate = birthDate;
        Save();
    }

    public void RemovePatient(int patientId)
    {
        Patient patient = FindPatient(patientId) ?? throw new NotFoundException("Пациент не найден.");

        // Удалять можно только пациента без записей. Даже отменённая запись — часть истории:
        // без пациента в ней остался бы прочерк вместо ФИО.
        bool hasAppointments = _data.Appointments.Any(item => item.PatientId == patientId);
        if (hasAppointments)
        {
            throw new ValidationException(
                "У пациента есть записи (даже отменённые) — удалить его нельзя, история приёмов сохраняется.");
        }

        _data.Patients.Remove(patient);
        Save();
    }

    // Свободные часы врача на выбранную дату.
    public List<int> GetFreeSlots(int doctorId, DateOnly date)
    {
        Doctor doctor = FindDoctor(doctorId) ?? throw new NotFoundException("Врач не найден.");
        return Doctors.FreeHours(doctor, date, _data.Appointments, _clock);
    }

    // Записать пациента на приём. При ошибке выбрасывается исключение одного из видов ClinicException.
    public Appointment Book(int patientId, int doctorId, DateOnly date, int hour)
    {
        Patient patient = FindPatient(patientId) ?? throw new NotFoundException("Пациент не найден.");
        Doctor doctor = FindDoctor(doctorId) ?? throw new NotFoundException("Врач не найден.");

        ValidateBooking(patient, doctor, date, hour);

        Appointment appointment = new Appointment(
            _nextAppointmentId++,
            patient,
            doctor,
            date,
            hour,

            // Полиморфизм: у каждого врача своя цена приёма.
            doctor.VisitPrice);

        _data.Appointments.Add(appointment);
        Save();
        _notifications.AppointmentBooked(appointment);
        return appointment;
    }

    // То же самое, но без исключений (тема 12.2, приём Try-паттерна, как у int.TryParse):
    // можно = true — запись создана, иначе причина в error.
    public bool TryBook(int patientId, int doctorId, DateOnly date, int hour, out Appointment? appointment, out string? error)
    {
        try
        {
            appointment = Book(patientId, doctorId, date, hour);
            error = null;
            return true;
        }
        catch (ClinicException exception)
        {
            appointment = null;
            error = exception.Message;
            return false;
        }
    }

    // Все правила записи собраны в одном закрытом методе (тема 4.2: декомпозиция проверки).
    private void ValidateBooking(Patient patient, Doctor doctor, DateOnly date, int hour)
    {
        if (date < _clock.Today)
        {
            throw new ValidationException("Нельзя записаться на прошедшую дату.");
        }

        if (hour < FirstHour || hour > LastHour)
        {
            throw new ValidationException($"Приём возможен с {FirstHour} до {LastHour} часов.");
        }

        if (date == _clock.Today && hour <= _clock.Now.Hour)
        {
            throw new ValidationException("Это время уже прошло.");
        }

        bool doctorIsBusy = _data.Appointments.Any(item =>
            item.IsActive && item.DoctorId == doctor.Id && item.Date == date && item.Hour == hour);

        if (doctorIsBusy)
        {
            throw new SlotBusyException("Это время у врача уже занято.");
        }

        bool patientIsBusy = _data.Appointments.Any(item =>
            item.IsActive && item.PatientId == patient.Id && item.Date == date && item.Hour == hour);

        if (patientIsBusy)
        {
            throw new SlotBusyException("Пациент уже записан на это время.");
        }
    }

    // Отменить запись. Правила отмены проверяет сама запись (Appointment.Cancel).
    public void Cancel(int appointmentId)
    {
        Appointment appointment = _data.Appointments.FirstOrDefault(item => item.Id == appointmentId)
            ?? throw new NotFoundException("Запись не найдена.");

        appointment.Cancel(_clock);
        Save();
        _notifications.AppointmentCancelled(appointment);
    }

    // Сохраняет пациентов и записи в хранилище.
    public void Save() => _storage.Save(_data);

    // Телефон должен быть свободен: иначе в базе появятся два пациента с одним номером.
    private void EnsurePhoneIsFree(string phone, int ignorePatientId)
    {
        string digits = Patient.NormalizePhone(phone);
        bool exists = _data.Patients.Any(patient =>
            patient.Id != ignorePatientId && patient.Phone == digits);

        if (exists)
        {
            throw new DuplicatePhoneException("Пациент с таким телефоном уже зарегистрирован.");
        }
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

        DateOnly tomorrow = _clock.Today.AddDays(1);
        Book(_data.Patients[0].Id, Doctors[0].Id, tomorrow, 9);
        Book(_data.Patients[1].Id, Doctors[2].Id, tomorrow, 10);
    }

    // Следующий свободный номер: самый большой найденный + 1 (цикл foreach).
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
