namespace Poliklinika.Core.Models;

/// <summary>
/// Специальности врачей. Нужны, чтобы сохранять врача в файл
/// и создавать правильный подкласс при загрузке.
/// </summary>
public enum DoctorKind
{
    Therapist = 1,
    Surgeon = 2,
    Cardiologist = 3,
    Pediatrician = 4
}
