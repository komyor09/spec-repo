using VetMed.Api.Models;

namespace VetMed.Api.Storage;

// Интерфейс хранилища данных: можно сохранять в JSON-файл, а в тестах — в память (InMemory)
public interface IClinicStorage
{
    ClinicState Load();
    void Save(ClinicState state);
    ClinicState Reset();
}
