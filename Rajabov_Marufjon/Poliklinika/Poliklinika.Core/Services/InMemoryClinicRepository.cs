using Poliklinika.Core.Models;

namespace Poliklinika.Core.Services;

/// <summary>
/// Хранилище в памяти. Нужно для тестов: файл не используется.
/// </summary>
public sealed class InMemoryClinicRepository : IClinicRepository
{
    private ClinicData _data = new();

    public ClinicData Load() => _data;

    public void Save(ClinicData data) => _data = data;
}
