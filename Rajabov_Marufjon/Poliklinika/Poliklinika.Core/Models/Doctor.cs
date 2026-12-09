namespace Poliklinika.Core.Models;

/// <summary>
/// Врач. Класс абстрактный: конкретную специальность задают наследники.
/// </summary>
public abstract class Doctor : Person
{
    public int Cabinet { get; set; }

    /// <summary>Название специальности задаёт наследник.</summary>
    public abstract string Specialty { get; }

    /// <summary>Тип врача нужен для сохранения в JSON.</summary>
    public abstract DoctorKind Kind { get; }

    /// <summary>Полиморфизм: цена приёма зависит от специальности.</summary>
    public virtual decimal CalculateVisitPrice() => 1500m;

    /// <summary>Полиморфизм: длительность приёма тоже зависит от специальности.</summary>
    public virtual int VisitDurationMinutes => 30;

    public override string GetDisplayInfo() => $"{FullName} — {Specialty}, кабинет {Cabinet}";
}
