using Poliklinika.Core.Models;
using Poliklinika.Core.Services;
using Xunit;

namespace Poliklinika.Tests;

/// <summary>Проверка правил для пациента (инкапсуляция в свойствах).</summary>
public class PatientValidationTests
{
    private static ClinicService CreateService()
    {
        return new ClinicService(new InMemoryClinicRepository(), addExampleData: false);
    }

    [Fact]
    public void RegisterPatient_Throws_WhenNameIsTooShort()
    {
        ClinicService service = CreateService();

        Assert.Throws<ArgumentException>(
            () => service.RegisterPatient("Иван", "1234567890", new DateOnly(1990, 1, 1)));
    }

    [Fact]
    public void RegisterPatient_Throws_WhenPhoneIsTooShort()
    {
        ClinicService service = CreateService();

        Assert.Throws<ArgumentException>(
            () => service.RegisterPatient("Иванов Иван Иванович", "123", new DateOnly(1990, 1, 1)));
    }

    [Fact]
    public void RegisterPatient_Throws_WhenBirthDateIsInFuture()
    {
        ClinicService service = CreateService();
        DateOnly future = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        Assert.Throws<ArgumentException>(
            () => service.RegisterPatient("Иванов Иван Иванович", "1234567890", future));
    }

    [Fact]
    public void RegisterPatient_Throws_WhenPhoneAlreadyExists()
    {
        ClinicService service = CreateService();
        service.RegisterPatient("Иванов Иван Иванович", "1234567890", new DateOnly(1990, 1, 1));

        // Тот же номер, но записан с разделителями — значит это дубликат.
        Assert.Throws<ArgumentException>(
            () => service.RegisterPatient("Петров Пётр Петрович", "123-45-67-890", new DateOnly(1991, 2, 2)));
    }

    [Fact]
    public void RegisterPatient_NormalizesPhone()
    {
        ClinicService service = CreateService();

        Patient patient = service.RegisterPatient("Иванов Иван Иванович", "8 (999) 123-45-67", new DateOnly(1990, 1, 1));

        Assert.Equal("89991234567", patient.Phone);
    }

    [Fact]
    public void Patient_CountsAgeCorrectly()
    {
        Patient patient = new Patient
        {
            FullName = "Иванов Иван Иванович",
            Phone = "1234567890",
            BirthDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-20))
        };

        Assert.Equal(20, patient.Age);
    }
}
