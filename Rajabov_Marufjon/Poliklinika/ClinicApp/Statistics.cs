namespace ClinicApp;

// Итоги по одному врачу: сколько у него записей и на какую сумму (record, тема 5.3).
public sealed record DoctorStat(Doctor Doctor, int Count, Money Revenue);

// Отчёт статистики: общие числа и список врачей, отсортированный по выручке.
public sealed record StatisticsReport(
    int Total,
    int Planned,
    int Completed,
    int Cancelled,
    Money TotalRevenue,
    IReadOnlyList<DoctorStat> ByDoctor,
    DoctorStat? Leader);

// Статистика (тема 14.3: единственная ответственность и маленький интерфейс с одним методом).
public interface IStatisticsService
{
    StatisticsReport Build();
}

// Считает статистику через LINQ: группировка GroupBy, суммы Sum, сортировка (тема 11.2).
public sealed class ClinicStatistics : IStatisticsService
{
    private readonly ClinicService _clinic;

    public ClinicStatistics(ClinicService clinic)
    {
        _clinic = clinic;
    }

    public StatisticsReport Build()
    {
        IClock clock = _clinic.Clock;
        List<Appointment> all = _clinic.Appointments.ToList();

        // Сколько записей в каждом статусе.
        Dictionary<AppointmentStatus, int> byStatus = all
            .GroupBy(item => item.GetStatus(clock))
            .ToDictionary(group => group.Key, group => group.Count());

        // По врачам: только не отменённые записи.
        // GroupBy собирает записи одного врача в группу, Sum считает выручку (тема 11.2).
        List<DoctorStat> byDoctor = all
            .Where(item => item.IsActive)
            .GroupBy(item => item.Doctor)
            .Select(group => new DoctorStat(group.Key, group.Count(), new Money(group.Sum(item => item.Price))))
            .OrderByDescending(stat => stat.Revenue.Amount)
            .ThenBy(stat => stat.Doctor.FullName)
            .ToList();

        // Общая выручка складывается оператором + из Money (тема 8.3).
        Money totalRevenue = new Money(0);
        foreach (DoctorStat stat in byDoctor)
        {
            totalRevenue = totalRevenue + stat.Revenue;
        }

        // Лидер — врач с самой большой выручкой (оператор > из Money).
        DoctorStat? leader = null;
        foreach (DoctorStat stat in byDoctor)
        {
            if (leader == null || stat.Revenue > leader.Revenue)
            {
                leader = stat;
            }
        }

        return new StatisticsReport(
            all.Count,
            CountStatus(byStatus, AppointmentStatus.Planned),
            CountStatus(byStatus, AppointmentStatus.Completed),
            CountStatus(byStatus, AppointmentStatus.Cancelled),
            totalRevenue,
            byDoctor,
            leader);
    }

    private static int CountStatus(Dictionary<AppointmentStatus, int> byStatus, AppointmentStatus status) =>
        byStatus.TryGetValue(status, out int count) ? count : 0;
}
