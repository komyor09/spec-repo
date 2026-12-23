namespace ClinicApp;

// Уведомления пациента о записи (тема 9.3: интерфейс скрывает, куда именно пишется талон).
public interface INotificationService
{
    void AppointmentBooked(Appointment appointment);

    void AppointmentCancelled(Appointment appointment);
}

// Простая реализация: каждая запись и отмена добавляется строкой в файл clinic-notifications.log.
// В настоящей поликлинике на этом месте были бы СМС или печать талона — сервис бы не изменился.
public sealed class FileNotificationService : INotificationService
{
    private readonly string _filePath;
    private readonly IClock _clock;

    public FileNotificationService(string folder, IClock clock)
    {
        _filePath = Path.Combine(folder, "clinic-notifications.log");
        _clock = clock;
    }

    public void AppointmentBooked(Appointment appointment) => Write("ЗАПИСЬ", appointment);

    public void AppointmentCancelled(Appointment appointment) => Write("ОТМЕНА", appointment);

    private void Write(string action, Appointment appointment)
    {
        string line =
            $"[{_clock.Now:dd.MM.yyyy HH:mm}] {action}: {appointment.Patient.FullName} — " +
            $"{appointment.Doctor.FullName} ({appointment.Doctor.Specialty}), " +
            $"{Formats.Date(appointment.Date)} в {Formats.Slot(appointment.Hour)}{Environment.NewLine}";

        try
        {
            File.AppendAllText(_filePath, line);
        }
        catch (IOException)
        {
            // не смогли записать талон — приём от этого не отменяется
        }
    }
}
