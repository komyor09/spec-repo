namespace Poliklinika.Core.Models;

/// <summary>Всё содержимое поликлиники — именно это сохраняется в файл.</summary>
public sealed class ClinicData
{
    public int SchemaVersion { get; set; } = 2;

    public List<Patient> Patients { get; set; } = new();

    public List<Doctor> Doctors { get; set; } = new();

    public List<Appointment> Appointments { get; set; } = new();
}
