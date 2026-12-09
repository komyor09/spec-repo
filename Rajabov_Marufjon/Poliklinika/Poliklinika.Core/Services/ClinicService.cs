using Poliklinika.Core.Models;

namespace Poliklinika.Core.Services;

/// <summary>
/// Вся логика поликлиники: пациенты, врачи, запись на приём.
/// Формы не меняют списки напрямую — только через этот класс.
/// </summary>
public sealed class ClinicService : IClinicService
{
    /// <summary>Рабочий день начинается в 9:00.</summary>
    public const int FirstHour = 9;

    /// <summary>Последний приём начинается в 15:00.</summary>
    public const int LastHour = 15;

    private readonly IClinicRepository _repository;
    private readonly ClinicData _data;
    private int _nextPatientId;
    private int _nextDoctorId;
    private int _nextAppointmentId;

    public ClinicService(IClinicRepository repository, bool addExampleData = true)
    {
        _repository = repository;
        _data = repository.Load();

        _nextPatientId = NextId(_data.Patients.Select(item => item.Id));
        _nextDoctorId = NextId(_data.Doctors.Select(item => item.Id));
        _nextAppointmentId = NextId(_data.Appointments.Select(item => item.Id));

        // База пустая — значит это первый запуск, заполняем примером.
        // В тестах пример не нужен, поэтому его можно отключить.
        if (addExampleData && _data.Patients.Count == 0 && _data.Doctors.Count == 0 && _data.Appointments.Count == 0)
        {
            AddDefaultData();
        }

        FillLegacyPrices();
    }

    public IReadOnlyList<Patient> Patients => _data.Patients;

    public IReadOnlyList<Doctor> Doctors => _data.Doctors;

    public IReadOnlyList<Appointment> Appointments => _data.Appointments;

    public Patient? FindPatient(int id) => _data.Patients.FirstOrDefault(item => item.Id == id);

    public Doctor? FindDoctor(int id) => _data.Doctors.FirstOrDefault(item => item.Id == id);

    public IEnumerable<Patient> SearchPatients(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return _data.Patients;
        }

        string text = query.Trim();
        return _data.Patients.Where(patient =>
            patient.FullName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            patient.Phone.Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    public Patient RegisterPatient(string fullName, string phone, DateOnly birthDate)
    {
        // Свойства Patient сами проверят ФИО, телефон и дату.
        Patient patient = new Patient
        {
            FullName = fullName,
            Phone = phone,
            BirthDate = birthDate
        };

        EnsurePhoneIsFree(patient.Phone, ignorePatientId: 0);

        patient.Id = _nextPatientId++;
        _data.Patients.Add(patient);
        Save();
        return patient;
    }

    public void UpdatePatient(int patientId, string fullName, string phone, DateOnly birthDate)
    {
        Patient patient = RequirePatient(patientId);
        EnsurePhoneIsFree(phone, patientId);

        patient.FullName = fullName;
        patient.Phone = phone;
        patient.BirthDate = birthDate;
        Save();
    }

    public void RemovePatient(int patientId)
    {
        Patient patient = RequirePatient(patientId);
        if (HasActiveAppointments(appointment => appointment.PatientId == patientId))
        {
            throw new ArgumentException("У пациента есть активные записи — сначала отмените их.");
        }

        _data.Patients.Remove(patient);
        Save();
    }

    public Doctor AddDoctor(string fullName, DoctorKind kind, int cabinet)
    {
        if (cabinet <= 0)
        {
            throw new ArgumentException("Номер кабинета должен быть больше нуля.");
        }

        Doctor doctor = DoctorFactory.Create(kind);
        doctor.FullName = fullName;
        doctor.Cabinet = cabinet;
        doctor.Id = _nextDoctorId++;
        _data.Doctors.Add(doctor);
        Save();
        return doctor;
    }

    public void UpdateDoctor(int doctorId, string fullName, int cabinet)
    {
        if (cabinet <= 0)
        {
            throw new ArgumentException("Номер кабинета должен быть больше нуля.");
        }

        Doctor doctor = RequireDoctor(doctorId);
        doctor.FullName = fullName;
        doctor.Cabinet = cabinet;
        Save();
    }

    public void RemoveDoctor(int doctorId)
    {
        Doctor doctor = RequireDoctor(doctorId);
        if (HasActiveAppointments(appointment => appointment.DoctorId == doctorId))
        {
            throw new ArgumentException("У врача есть активные записи — сначала отмените их.");
        }

        _data.Doctors.Remove(doctor);
        Save();
    }

    public List<int> GetFreeSlots(int doctorId, DateOnly date)
    {
        RequireDoctor(doctorId);

        List<int> freeSlots = new List<int>();
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (date < today)
        {
            return freeSlots;
        }

        for (int hour = FirstHour; hour <= LastHour; hour++)
        {
            // На сегодня уже прошедшие часы не предлагаем.
            if (date == today && hour <= DateTime.Now.Hour)
            {
                continue;
            }

            bool busy = _data.Appointments.Any(appointment =>
                appointment.IsActive &&
                appointment.DoctorId == doctorId &&
                appointment.Date == date &&
                appointment.Hour == hour);

            if (!busy)
            {
                freeSlots.Add(hour);
            }
        }

        return freeSlots;
    }

    public Appointment Book(int patientId, int doctorId, DateOnly date, int hour)
    {
        RequirePatient(patientId);
        Doctor doctor = RequireDoctor(doctorId);

        if (date < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException("Нельзя записаться на прошедшую дату.");
        }

        if (!GetFreeSlots(doctorId, date).Contains(hour))
        {
            throw new ArgumentException("Это время недоступно.");
        }

        bool patientIsBusy = _data.Appointments.Any(appointment =>
            appointment.IsActive &&
            appointment.PatientId == patientId &&
            appointment.Date == date &&
            appointment.Hour == hour);

        if (patientIsBusy)
        {
            throw new ArgumentException("Пациент уже записан на это время.");
        }

        Appointment newAppointment = new Appointment
        {
            Id = _nextAppointmentId++,
            PatientId = patientId,
            DoctorId = doctorId,
            Date = date,
            Hour = hour,

            // Полиморфизм: у каждого врача своя цена приёма.
            Price = doctor.CalculateVisitPrice()
        };

        _data.Appointments.Add(newAppointment);
        Save();
        return newAppointment;
    }

    public void Cancel(int appointmentId)
    {
        Appointment? appointment = _data.Appointments
            .FirstOrDefault(item => item.Id == appointmentId && item.IsActive);

        if (appointment == null)
        {
            throw new ArgumentException("Активная запись не найдена.");
        }

        appointment.IsCancelled = true;
        Save();
    }

    public void Save() => _repository.Save(_data);

    /// <summary>Пример данных для самого первого запуска.</summary>
    private void AddDefaultData()
    {
        AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        AddDoctor("Петров Пётр Петрович", DoctorKind.Surgeon, 102);
        AddDoctor("Сидоров Сидор Сидорович", DoctorKind.Cardiologist, 103);
        AddDoctor("Кузнецова Анна Сергеевна", DoctorKind.Pediatrician, 104);

        RegisterPatient("Александров Александр Александрович", "1234567890", new DateOnly(2000, 1, 10));
        RegisterPatient("Смирнова Мария Ивановна", "0987654321", new DateOnly(1990, 6, 21));
        RegisterPatient("Козлов Дмитрий Сергеевич", "1112223333", new DateOnly(1999, 7, 5));
        RegisterPatient("Васильева Елена Петровна", "4445556666", new DateOnly(1995, 12, 3));

        DateOnly tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        Book(_data.Patients[0].Id, _data.Doctors[0].Id, tomorrow, 9);
        Book(_data.Patients[1].Id, _data.Doctors[2].Id, tomorrow, 10);
    }

    /// <summary>В старых записях не было цены — заполняем её.</summary>
    private void FillLegacyPrices()
    {
        bool changed = false;
        foreach (Appointment appointment in _data.Appointments.Where(item => item.Price <= 0))
        {
            Doctor? doctor = FindDoctor(appointment.DoctorId);
            if (doctor != null)
            {
                appointment.Price = doctor.CalculateVisitPrice();
                changed = true;
            }
        }

        if (changed)
        {
            Save();
        }
    }

    private void EnsurePhoneIsFree(string phone, int ignorePatientId)
    {
        string digits = Patient.NormalizePhone(phone);
        bool exists = _data.Patients.Any(patient =>
            patient.Id != ignorePatientId && patient.Phone == digits);

        if (exists)
        {
            throw new ArgumentException("Пациент с таким телефоном уже зарегистрирован.");
        }
    }

    private bool HasActiveAppointments(Func<Appointment, bool> condition) =>
        _data.Appointments.Any(appointment => appointment.IsActive && condition(appointment));

    private Patient RequirePatient(int patientId) =>
        FindPatient(patientId) ?? throw new ArgumentException("Пациент не найден.");

    private Doctor RequireDoctor(int doctorId) =>
        FindDoctor(doctorId) ?? throw new ArgumentException("Врач не найден.");

    private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;
}


