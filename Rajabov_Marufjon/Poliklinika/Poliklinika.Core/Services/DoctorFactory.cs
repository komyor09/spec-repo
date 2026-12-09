using Poliklinika.Core.Models;

namespace Poliklinika.Core.Services;

/// <summary>
/// Создаёт нужный подкласс врача по специальности.
/// Одна фабрика — и код не разбрасывает new Therapist() по всему проекту.
/// </summary>
public static class DoctorFactory
{
    public static Doctor Create(DoctorKind kind) => kind switch
    {
        DoctorKind.Therapist => new Therapist(),
        DoctorKind.Surgeon => new Surgeon(),
        DoctorKind.Cardiologist => new Cardiologist(),
        DoctorKind.Pediatrician => new Pediatrician(),
        _ => throw new ArgumentException("Неизвестная специальность врача.")
    };

    /// <summary>Русское название специальности — для выпадающего списка.</summary>
    public static string GetTitle(DoctorKind kind) => Create(kind).Specialty;
}
