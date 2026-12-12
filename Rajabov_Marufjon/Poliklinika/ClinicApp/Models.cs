using System.Text.Json.Serialization;

namespace ClinicApp;


// Общие данные человека (пациента или врача).
// Класс абстрактный: нельзя создать "человека вообще" — только пациента или врача.

public abstract class Person
{
    public int Id { get; set; }

    private string _fullName = "";

    // ФИО. Инкапсуляция: свойство само проверяет данные.
    public string FullName
    {
        get => _fullName;
        set
        {
            string name = (value ?? "").Trim();
            if (name.Length < 5)
            {
                throw new ArgumentException("Укажите ФИО полностью.");
            }

            _fullName = name;
        }
    }

    // Полиморфизм: каждый наследник выводит себя по-своему.
    public abstract string GetDisplayInfo();

    // Благодаря этому список в форме показывает человека красиво.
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
                throw new ArgumentException("Телефон должен содержать от 9 до 15 цифр.");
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
                throw new ArgumentException("Дата рождения не может быть в будущем.");
            }

            _birthDate = value;
        }
    }

    // Возраст считается сам, хранить его не нужно.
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

    // Оставляет в телефоне только цифры.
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

// Запись пациента на приём к врачу.
public sealed class Appointment
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public DateOnly Date { get; set; }

    // Час приёма (с 9 до 15).
    public int Hour { get; set; }

    // Цена на момент записи.
    public decimal Price { get; set; }

    public bool IsCancelled { get; set; }

    [JsonIgnore]
    public bool IsActive => !IsCancelled;
}

// Именно это сохраняется в файл: пациенты и записи.
public sealed class ClinicData
{
    public List<Patient> Patients { get; set; } = new();

    public List<Appointment> Appointments { get; set; } = new();
}
