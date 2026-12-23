using System.Text.Json.Serialization;

namespace ClinicApp;

// ============================================================================
// МОДЕЛИ ПРЕДМЕТНОЙ ОБЛАСТИ: пациенты, врачи, записи на приём.
// Здесь только данные и правила над ними; работу с файлом делает ClinicService.
// ============================================================================

// Общие данные человека (пациента или врача).
// Класс абстрактный: нельзя создать «человека вообще» — только пациента или врача.
public abstract class Person
{
    // Номер присваивает ClinicService при добавлении, поэтому set — internal.
    public int Id { get; internal set; }

    private string _fullName = "";

    // ФИО. Инкапсуляция: свойство само проверяет данные (тема 6.1).
    public string FullName
    {
        get => _fullName;
        set
        {
            string name = (value ?? "").Trim();
            if (name.Length < 5)
            {
                throw new ValidationException("Укажите ФИО полностью.");
            }

            _fullName = name;
        }
    }

    // Полиморфизм: каждый наследник выводит себя по-своему (тема 8).
    public abstract string GetDisplayInfo();

    // Благодаря этому списки показывают человека красиво.
    public override string ToString() => GetDisplayInfo();
}

// Пациент поликлиники.
public sealed class Patient : Person
{
    private string _phone = "";
    private DateOnly _birthDate;

    // Телефон хранится только цифрами, проверка — внутри свойства.
    public string Phone
    {
        get => _phone;
        set
        {
            string digits = NormalizePhone(value);
            if (digits.Length < 9 || digits.Length > 15)
            {
                throw new ValidationException("Телефон должен содержать от 9 до 15 цифр.");
            }

            _phone = digits;
        }
    }

    public DateOnly BirthDate
    {
        get => _birthDate;
        set
        {
            if (value > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ValidationException("Дата рождения не может быть в будущем.");
            }

            _birthDate = value;
        }
    }

    // Возраст считается сам, хранить его не нужно (вычисляемое свойство, тема 5.2).
    [JsonIgnore]
    public int Age
    {
        get
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - _birthDate.Year;
            return today < _birthDate.AddYears(age) ? age - 1 : age;
        }
    }

    // Оставляет в телефоне только цифры (алгоритм скрыт внутри метода, тема 6.2).
    public static string NormalizePhone(string phone) =>
        new string((phone ?? "").Where(char.IsDigit).ToArray());

    public override string GetDisplayInfo() => $"{FullName} ({Age} лет), тел. {Phone}";
}

// Врач. Специальность задают наследники.
public abstract class Doctor : Person
{
    public int Cabinet { get; set; }

    public abstract string Specialty { get; }

    // Полиморфизм: у каждой специальности своя цена приёма.
    public virtual decimal VisitPrice => 1500m;

    // Полиморфизм: и своя длительность приёма.
    public virtual int VisitMinutes => 30;

    public override string GetDisplayInfo() => $"{FullName} — {Specialty}, кабинет {Cabinet}";
}

public sealed class Therapist : Doctor
{
    public override string Specialty => "Терапевт";
}

public sealed class Surgeon : Doctor
{
    public override string Specialty => "Хирург";

    public override decimal VisitPrice => 2500m;

    public override int VisitMinutes => 45;
}

public sealed class Cardiologist : Doctor
{
    public override string Specialty => "Кардиолог";

    public override decimal VisitPrice => 2000m;

    public override int VisitMinutes => 40;
}

public sealed class Pediatrician : Doctor
{
    public override string Specialty => "Педиатр";

    public override decimal VisitPrice => 1200m;
}

// Ниже — ещё четыре специальности.
// Цену и длительность приёма можно не писать: тогда берутся значения из Doctor (1500 руб. / 30 мин).
public sealed class Neurologist : Doctor
{
    public override string Specialty => "Невролог";

    public override decimal VisitPrice => 1800m;
}

public sealed class Oculist : Doctor
{
    public override string Specialty => "Окулист";

    public override decimal VisitPrice => 1600m;

    public override int VisitMinutes => 20;
}

public sealed class LorDoctor : Doctor
{
    public override string Specialty => "ЛОР";

    public override decimal VisitPrice => 1700m;

    public override int VisitMinutes => 25;
}

public sealed class Dentist : Doctor
{
    public override string Specialty => "Стоматолог";

    public override decimal VisitPrice => 3000m;

    public override int VisitMinutes => 45;
}

// Статус записи (тема 2.3: перечисление вместо набора строк и флажков).
public enum AppointmentStatus
{
    Planned,     // запланирована (приём ещё впереди)
    Completed,   // приём уже прошёл
    Cancelled    // отменена
}

// Запись пациента на приём к врачу.
// Все свойства снаружи только читаются: состояние меняется только методами.
public sealed class Appointment
{
    // Конструктор вызывается из ClinicService (после проверок) и из хранилища (при чтении файла).
    // Цена запоминается на момент записи: если врач потом поднимет цену, старая запись не изменится.
    public Appointment(
        int id,
        Patient patient,
        Doctor doctor,
        DateOnly date,
        int hour,
        decimal price,
        bool isCancelled = false)
    {
        Id = id;
        Patient = patient;
        Doctor = doctor;
        PatientId = patient.Id;
        DoctorId = doctor.Id;
        Date = date;
        Hour = hour;
        Price = price;
        IsCancelled = isCancelled;
    }

    public int Id { get; }

    public int PatientId { get; }

    public int DoctorId { get; }

    public DateOnly Date { get; }

    // Час приёма (с 9 до 15).
    public int Hour { get; }

    // Цена на момент записи.
    public decimal Price { get; }

    // Отменена ли запись. Меняется только методом Cancel (тема 6.1).
    public bool IsCancelled { get; private set; }

    // Ссылки на пациента и врача (тема 10.2: связь «запись — врач»).
    // В файл они не пишутся: там хранятся только номера PatientId и DoctorId.
    [JsonIgnore]
    public Patient Patient { get; }

    [JsonIgnore]
    public Doctor Doctor { get; }

    [JsonIgnore]
    public bool IsActive => !IsCancelled;

    // Вычисляемое свойство: во сколько закончится приём.
    // Длительность берётся у конкретного врача (полиморфизм).
    [JsonIgnore]
    public TimeOnly EndTime => new TimeOnly(Hour, 0).AddMinutes(Doctor.VisitMinutes);

    // Статус записи: отменена / приём прошёл / запланирована.
    public AppointmentStatus GetStatus(IClock clock)
    {
        if (IsCancelled)
        {
            return AppointmentStatus.Cancelled;
        }

        return IsPast(clock) ? AppointmentStatus.Completed : AppointmentStatus.Planned;
    }

    // Отменить запись. Правила проверяются внутри, снаружи их не обойти.
    public void Cancel(IClock clock)
    {
        CanCancel(clock);
        IsCancelled = true;
    }

    // Правила отмены спрятаны в закрытом методе (тема 6.3).
    private void CanCancel(IClock clock)
    {
        if (IsCancelled)
        {
            throw new ValidationException("Эта запись уже отменена.");
        }

        if (IsPast(clock))
        {
            throw new ValidationException("Приём уже прошёл — отменять его нельзя.");
        }
    }

    // Время приёма уже прошло?
    private bool IsPast(IClock clock)
    {
        DateOnly today = clock.Today;
        return Date < today || (Date == today && Hour <= clock.Now.Hour);
    }
}

// База в памяти: пациенты и записи. Врачи лежат отдельно — в справочнике DoctorCatalog.
public sealed class ClinicData
{
    public List<Patient> Patients { get; } = new();

    public List<Appointment> Appointments { get; } = new();
}
