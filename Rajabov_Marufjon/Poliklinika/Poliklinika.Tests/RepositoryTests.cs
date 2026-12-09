using Poliklinika.Core.Models;
using Poliklinika.Core.Services;
using Xunit;

namespace Poliklinika.Tests;

/// <summary>Проверка сохранения и загрузки JSON-файла.</summary>
public class RepositoryTests
{
    [Fact]
    public void SaveAndLoad_KeepsDataAndDoctorSubclasses()
    {
        string filePath = TempFile();

        try
        {
            ClinicService service = new ClinicService(new JsonClinicRepository(filePath), addExampleData: false);
            Doctor surgeon = service.AddDoctor("Петров Пётр Петрович", DoctorKind.Surgeon, 102);
            Patient patient = service.RegisterPatient("Сидоров Сидор Сидорович", "1234567890", new DateOnly(1990, 1, 1));
            service.Book(patient.Id, surgeon.Id, DateOnly.FromDateTime(DateTime.Today.AddDays(1)), 10);

            // Загружаем заново — как при следующем запуске программы.
            ClinicService loaded = new ClinicService(new JsonClinicRepository(filePath), addExampleData: false);

            Assert.Single(loaded.Doctors);
            Assert.IsType<Surgeon>(loaded.Doctors[0]);
            Assert.Equal("Петров Пётр Петрович", loaded.Doctors[0].FullName);
            Assert.Single(loaded.Patients);
            Assert.Single(loaded.Appointments);
            Assert.Equal(2500m, loaded.Appointments[0].Price);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Load_ReturnsEmptyData_WhenFileIsBroken()
    {
        string filePath = TempFile();

        try
        {
            File.WriteAllText(filePath, "{ это не JSON }");

            ClinicData data = new JsonClinicRepository(filePath).Load();

            Assert.Empty(data.Patients);
            Assert.Empty(data.Doctors);
            Assert.Empty(data.Appointments);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    private static string TempFile()
    {
        return Path.Combine(Path.GetTempPath(), "poliklinika-test-" + Guid.NewGuid() + ".json");
    }
}
