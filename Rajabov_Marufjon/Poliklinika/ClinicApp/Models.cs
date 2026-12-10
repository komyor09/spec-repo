using System.Text.Json.Serialization;

namespace ClinicApp;

// ============================================================
//  МОДЕЛИ: что программа хранит (люди, врач, запись)
// ============================================================

/// <summary>
/// Общие данные человека (пациента или врача).
/// Класс абстрактный: нельзя создать "человека вообще" — только пациента или врача.
/// </summary>
public abstract class Person
{
    public int Id { get; set; }

    private string _fullName = "";

    /// <summary>ФИО. Инкапсуляция: свойство само проверяет данные.</summary>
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

    /// <summary>Полиморфизм: каждый наследник выводит себя по-своему.</summary>
    public abstract string GetDisplayInfo();

    /// <summary>Благодаря этому список в форме показывает человека красиво.</summary>
    public override string ToString() => GetDisplayInfo();
}

/// <summary>Пациент поликлиники.</summary>
public sealed class Patient : Person
{
    private string _phone = "";
    private DateOnly _birthDate;

    /// <summary>Телефон хранится только цифрами, проверка — внутри свойства.</summary>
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

    /// <summary>Возраст считается сам, хранить его не нужно.</summary>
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

    /// <summary>Оставляет в телефоне только цифры.</summary>
    public static string NormalizePhone(string phone) =>
        new string((phone ?? "").Where(char.IsDigit).ToArray());

    public override string GetDisplayInfo() => $"{FullName} ({Age} лет), тел. {Phone}";
}

/// <summary>Врач. Специальность задают наследники.</summary>
public abstract class Doctor : Person
{
    public int Cabinet { get; set; }

    public abstract string Specialty { get; }

    /// <summary>Полиморфизм: у каждой специальности своя цена приёма.</summary>
    public virtual decimal VisitPrice => 1500m;

    /// <summary>Полиморфизм: и своя длительность приёма.</summary>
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

/// <summary>Запись пациента на приём к врачу.</summary>
public sealed class Appointment
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public DateOnly Date { get; set; }

    /// <summary>Час приёма (с 9 до 15).</summary>
    public int Hour { get; set; }

    /// <summary>Цена на момент записи.</summary>
    public decimal Price { get; set; }

    public bool IsCancelled { get; set; }

    [JsonIgnore]
    public bool IsActive => !IsCancelled;
}

/// <summary>Именно это сохраняется в файл: пациенты и записи.</summary>
public sealed class ClinicData
{
    public List<Patient> Patients { get; set; } = new();

    public List<Appointment> Appointments { get; set; } = new();
}
