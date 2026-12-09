using Poliklinika.Core.Models;

namespace Poliklinika.Core.Services;

/// <summary>
/// Что умеет делать поликлиника. Формы работают только через этот интерфейс,
/// поэтому им не важно, как устроено хранение данных.
/// </summary>
public interface IClinicService
{
    IReadOnlyList<Patient> Patients { get; }

    IReadOnlyList<Doctor> Doctors { get; }

    IReadOnlyList<Appointment> Appointments { get; }

    Patient? FindPatient(int id);

    Doctor? FindDoctor(int id);

    IEnumerable<Patient> SearchPatients(string query);

    Patient RegisterPatient(string fullName, string phone, DateOnly birthDate);

    void UpdatePatient(int patientId, string fullName, string phone, DateOnly birthDate);

    void RemovePatient(int patientId);

    Doctor AddDoctor(string fullName, DoctorKind kind, int cabinet);

    void UpdateDoctor(int doctorId, string fullName, int cabinet);

    void RemoveDoctor(int doctorId);

    List<int> GetFreeSlots(int doctorId, DateOnly date);

    Appointment Book(int patientId, int doctorId, DateOnly date, int hour);

    void Cancel(int appointmentId);

    void Save();
}
