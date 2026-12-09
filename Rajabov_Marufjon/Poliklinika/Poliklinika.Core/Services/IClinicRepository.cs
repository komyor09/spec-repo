using Poliklinika.Core.Models;

namespace Poliklinika.Core.Services;

/// <summary>
/// Абстракция хранилища: сервис не знает, куда именно сохраняются данные
/// (в файл, в память или ещё куда-то).
/// </summary>
public interface IClinicRepository
{
    ClinicData Load();

    void Save(ClinicData data);
}
