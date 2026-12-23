namespace ClinicApp;

// Список врачей поликлиники.
// Тема 7.3: наследование обобщённого класса List<Doctor> — это обычный список,
// который дополнительно умеет находить врача по номеру и считать его свободные часы.
public sealed class DoctorList : List<Doctor>
{
    // Врач по номеру (или null, если такого нет).
    public Doctor? Find(int id) => this.FirstOrDefault(doctor => doctor.Id == id);

    // Свободные часы врача на дату: с 9 до 15, кроме прошедших и занятых.
    public List<int> FreeHours(Doctor doctor, DateOnly date, IEnumerable<Appointment> appointments, IClock clock)
    {
        List<int> freeHours = new List<int>();
        DateOnly today = clock.Today;

        for (int hour = ClinicService.FirstHour; hour <= ClinicService.LastHour; hour++)
        {
            // Прошедшие часы (и вся прошедшая дата) не предлагаются.
            if (date < today || (date == today && hour <= clock.Now.Hour))
            {
                continue;
            }

            bool busy = appointments.Any(item =>
                item.IsActive && item.DoctorId == doctor.Id && item.Date == date && item.Hour == hour);

            if (!busy)
            {
                freeHours.Add(hour);
            }
        }

        return freeHours;
    }
}

// Справочник врачей: постоянный, задан в коде (в файл не сохраняется).
public static class DoctorCatalog
{
    // Восемь врачей. Наследование: все они — Doctor, но разных специальностей.
    public static DoctorList All { get; } = new DoctorList
    {
        new Therapist { Id = 1, FullName = "Иванов Иван Иванович", Cabinet = 101 },
        new Surgeon { Id = 2, FullName = "Петров Пётр Петрович", Cabinet = 102 },
        new Cardiologist { Id = 3, FullName = "Сидоров Сидор Сидорович", Cabinet = 103 },
        new Pediatrician { Id = 4, FullName = "Кузнецова Анна Сергеевна", Cabinet = 104 },
        new Neurologist { Id = 5, FullName = "Морозова Ольга Викторовна", Cabinet = 105 },
        new Oculist { Id = 6, FullName = "Волков Андрей Николаевич", Cabinet = 106 },
        new LorDoctor { Id = 7, FullName = "Соколова Ирина Дмитриевна", Cabinet = 107 },
        new Dentist { Id = 8, FullName = "Зайцев Максим Олегович", Cabinet = 108 }
    };
}
