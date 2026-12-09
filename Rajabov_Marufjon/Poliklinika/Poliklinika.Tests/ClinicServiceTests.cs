using Poliklinika.Core.Models;
using Poliklinika.Core.Services;
using Xunit;

namespace Poliklinika.Tests;

/// <summary>Проверка записи на приём и свободных часов.</summary>
public class ClinicServiceTests
{
    private static readonly DateOnly Tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    /// <summary>Сервис без демо-данных — только то, что создаст сам тест.</summary>
    private static ClinicService CreateService()
    {
        return new ClinicService(new InMemoryClinicRepository(), addExampleData: false);
    }

    [Fact]
    public void GetFreeSlots_ReturnsAllHours_WhenDayIsEmpty()
    {
        ClinicService service = CreateService();
        Doctor doctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);

        List<int> slots = service.GetFreeSlots(doctor.Id, Tomorrow);

        Assert.Equal(new List<int> { 9, 10, 11, 12, 13, 14, 15 }, slots);
    }

    [Fact]
    public void Book_MakesSlotBusy()
    {
        ClinicService service = CreateService();
        Doctor doctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        Patient patient = service.RegisterPatient("Петров Пётр Петрович", "1112223334", new DateOnly(1990, 1, 1));

        service.Book(patient.Id, doctor.Id, Tomorrow, 10);

        Assert.DoesNotContain(10, service.GetFreeSlots(doctor.Id, Tomorrow));
    }

    [Fact]
    public void Book_Throws_WhenSlotIsBusy()
    {
        ClinicService service = CreateService();
        Doctor doctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        Patient first = service.RegisterPatient("Петров Пётр Петрович", "1112223334", new DateOnly(1990, 1, 1));
        Patient second = service.RegisterPatient("Сидоров Сидор Сидорович", "2223334445", new DateOnly(1991, 2, 2));

        service.Book(first.Id, doctor.Id, Tomorrow, 10);

        Assert.Throws<ArgumentException>(() => service.Book(second.Id, doctor.Id, Tomorrow, 10));
    }

    [Fact]
    public void Book_Throws_WhenPatientIsAlreadyBusy()
    {
        ClinicService service = CreateService();
        Doctor firstDoctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        Doctor secondDoctor = service.AddDoctor("Петров Пётр Петрович", DoctorKind.Surgeon, 102);
        Patient patient = service.RegisterPatient("Сидоров Сидор Сидорович", "3334445556", new DateOnly(1990, 1, 1));

        service.Book(patient.Id, firstDoctor.Id, Tomorrow, 12);

        ArgumentException error = Assert.Throws<ArgumentException>(
            () => service.Book(patient.Id, secondDoctor.Id, Tomorrow, 12));

        Assert.Contains("уже записан", error.Message);
    }

    [Fact]
    public void Book_Throws_ForPastDate()
    {
        ClinicService service = CreateService();
        Doctor doctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        Patient patient = service.RegisterPatient("Петров Пётр Петрович", "4445556667", new DateOnly(1990, 1, 1));
        DateOnly yesterday = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

        Assert.Throws<ArgumentException>(() => service.Book(patient.Id, doctor.Id, yesterday, 9));
    }

    [Fact]
    public void GetFreeSlots_SkipsPastHoursToday()
    {
        ClinicService service = CreateService();
        Doctor doctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        List<int> slots = service.GetFreeSlots(doctor.Id, today);

        // Прошедшие часы не предлагаются, даже если врач свободен.
        Assert.All(slots, hour => Assert.True(hour > DateTime.Now.Hour));
    }

    [Fact]
    public void Cancel_FreesSlot()
    {
        ClinicService service = CreateService();
        Doctor doctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        Patient patient = service.RegisterPatient("Петров Пётр Петрович", "5556667778", new DateOnly(1990, 1, 1));
        Appointment appointment = service.Book(patient.Id, doctor.Id, Tomorrow, 11);

        service.Cancel(appointment.Id);

        Assert.Contains(11, service.GetFreeSlots(doctor.Id, Tomorrow));
    }

    [Fact]
    public void Cancel_Throws_WhenAppointmentAlreadyCancelled()
    {
        ClinicService service = CreateService();
        Doctor doctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        Patient patient = service.RegisterPatient("Петров Пётр Петрович", "6667778889", new DateOnly(1990, 1, 1));
        Appointment appointment = service.Book(patient.Id, doctor.Id, Tomorrow, 11);

        service.Cancel(appointment.Id);

        Assert.Throws<ArgumentException>(() => service.Cancel(appointment.Id));
    }

    [Fact]
    public void Book_UsesPriceOfConcreteDoctor()
    {
        ClinicService service = CreateService();
        Doctor therapist = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        Doctor surgeon = service.AddDoctor("Петров Пётр Петрович", DoctorKind.Surgeon, 102);
        Patient first = service.RegisterPatient("Сидоров Сидор Сидорович", "7778889990", new DateOnly(1990, 1, 1));
        Patient second = service.RegisterPatient("Кузнецова Анна Сергеевна", "8889990001", new DateOnly(1991, 2, 2));

        Appointment therapistVisit = service.Book(first.Id, therapist.Id, Tomorrow, 9);
        Appointment surgeonVisit = service.Book(second.Id, surgeon.Id, Tomorrow, 9);

        Assert.Equal(1500m, therapistVisit.Price);
        Assert.Equal(2500m, surgeonVisit.Price);
    }

    [Fact]
    public void RemoveDoctor_Throws_WhenDoctorHasActiveAppointments()
    {
        ClinicService service = CreateService();
        Doctor doctor = service.AddDoctor("Иванов Иван Иванович", DoctorKind.Therapist, 101);
        Patient patient = service.RegisterPatient("Петров Пётр Петрович", "9990001112", new DateOnly(1990, 1, 1));
        service.Book(patient.Id, doctor.Id, Tomorrow, 13);

        Assert.Throws<ArgumentException>(() => service.RemoveDoctor(doctor.Id));
    }
}
