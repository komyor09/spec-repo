namespace Poliklinika.Core.Models;

/// <summary>Пациент поликлиники.</summary>
public sealed class Patient : Person
{
    private string _phone = "";
    private DateOnly _birthDate;

    /// <summary>
    /// Телефон хранится только цифрами. Инкапсуляция:
    /// проверка и очистка выполняются внутри свойства.
    /// </summary>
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

    /// <summary>Возраст считается автоматически, хранить его не нужно.</summary>
    public int Age
    {
        get
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - _birthDate.Year;
            if (today < _birthDate.AddYears(age))
            {
                age--;
            }

            return age;
        }
    }

    /// <summary>Оставляет в телефоне только цифры.</summary>
    public static string NormalizePhone(string phone) =>
        new string((phone ?? "").Where(char.IsDigit).ToArray());

    public override string GetDisplayInfo() => $"{FullName} ({Age} лет), тел. {Phone}";
}
