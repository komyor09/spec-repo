namespace Poliklinika.Core.Models;

/// <summary>Запись пациента на приём к врачу.</summary>
public sealed class Appointment : Entity
{
    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public DateOnly Date { get; set; }

    /// <summary>Час приёма (с 9 до 15).</summary>
    public int Hour { get; set; }

    /// <summary>Цена на момент записи, чтобы старые записи не менялись.</summary>
    public decimal Price { get; set; }

    public bool IsCancelled { get; set; }

    public bool IsActive => !IsCancelled;
}
