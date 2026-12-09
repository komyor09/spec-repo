namespace Poliklinika.Core.Models;

/// <summary>
/// Общие данные человека (пациента или врача).
/// Наследование: Entity -> Person -> Patient / Doctor.
/// </summary>
public abstract class Person : Entity
{
    private string _fullName = "";

    /// <summary>
    /// ФИО. Инкапсуляция: свойство само проверяет данные,
    /// поэтому испортить объект снаружи нельзя.
    /// </summary>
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

    /// <summary>Благодаря этому ComboBox сам показывает человека правильно.</summary>
    public override string ToString() => GetDisplayInfo();
}
