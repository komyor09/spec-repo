using Poliklinika.Core.Models;
using Poliklinika.Core.Services;

namespace ClinicApp;

/// <summary>Главное окно: вкладки с врачами, пациентами и записями.</summary>
public partial class MainForm : Form
{
    private readonly IClinicService _service;

    public MainForm(IClinicService service)
    {
        _service = service;
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        RefreshAll();
    }

    /// <summary>Обновляет все таблицы и строку состояния.</summary>
    private void RefreshAll()
    {
        RefreshDoctors();
        RefreshPatients();
        RefreshAppointments();

        int activeAppointments = _service.Appointments.Count(item => item.IsActive);
        lblStatus.Text =
            $"Пациентов: {_service.Patients.Count}   Врачей: {_service.Doctors.Count}   Активных записей: {activeAppointments}";
    }

    private void RefreshDoctors()
    {
        // Полиморфизм: цена и длительность приёма берутся у конкретного врача.
        dgvDoctors.DataSource = _service.Doctors
            .Select(doctor => new
            {
                Номер = doctor.Id,
                ФИО = doctor.FullName,
                Специальность = doctor.Specialty,
                Кабинет = doctor.Cabinet,
                Цена = doctor.CalculateVisitPrice(),
                Приём = doctor.VisitDurationMinutes + " мин"
            })
            .ToList();
    }

    private void RefreshPatients()
    {
        dgvPatients.DataSource = _service.SearchPatients(txtSearch.Text)
            .Select(patient => new
            {
                Номер = patient.Id,
                ФИО = patient.FullName,
                Телефон = patient.Phone,
                Рождение = patient.BirthDate.ToString("dd.MM.yyyy"),
                Возраст = patient.Age
            })
            .ToList();
    }

    private void RefreshAppointments()
    {
        IEnumerable<Appointment> appointments = _service.Appointments;
        if (chkOnlyActive.Checked)
        {
            appointments = appointments.Where(item => item.IsActive);
        }

        dgvAppointments.DataSource = appointments
            .OrderBy(item => item.Date)
            .ThenBy(item => item.Hour)
            .Select(item => new
            {
                Номер = item.Id,
                Дата = item.Date.ToString("dd.MM.yyyy"),
                Время = item.Hour + ":00",
                Пациент = _service.FindPatient(item.PatientId)?.FullName ?? "—",
                Врач = _service.FindDoctor(item.DoctorId)?.FullName ?? "—",
                Кабинет = _service.FindDoctor(item.DoctorId)?.Cabinet,
                Цена = item.Price,
                Статус = item.IsCancelled ? "отменена" : "активна"
            })
            .ToList();
    }

    private static int GetSelectedId(DataGridView grid)
    {
        if (grid.CurrentRow == null)
        {
            return 0;
        }

        return Convert.ToInt32(grid.CurrentRow.Cells[0].Value);
    }

    private void ShowInfo(string text) =>
        MessageBox.Show(text, "Поликлиника", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void ShowWarning(string text) =>
        MessageBox.Show(text, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private bool Confirm(string question) =>
        MessageBox.Show(question, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private void txtSearch_TextChanged(object sender, EventArgs e) => RefreshPatients();

    private void chkOnlyActive_CheckedChanged(object sender, EventArgs e) => RefreshAppointments();

    private void miSave_Click(object sender, EventArgs e)
    {
        _service.Save();
        ShowInfo("Данные сохранены.");
    }

    private void miExit_Click(object sender, EventArgs e) => Close();

    private void miAbout_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Поликлиника — учебный проект на C# (Windows Forms).\n\n" +
            "Показаны четыре принципа ООП:\n" +
            "• инкапсуляция — свойства сами проверяют данные;\n" +
            "• наследование — Person -> Patient / Doctor;\n" +
            "• полиморфизм — цена и вывод зависят от специальности;\n" +
            "• абстракция — интерфейсы и абстрактные классы.\n\n" +
            "Данные хранятся в JSON-файле.",
            "О программе",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void btnAddPatient_Click(object sender, EventArgs e)
    {
        using PatientEditForm form = new PatientEditForm(_service, null);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RefreshAll();
        }
    }

    private void btnEditPatient_Click(object sender, EventArgs e)
    {
        int patientId = GetSelectedId(dgvPatients);
        if (patientId == 0)
        {
            ShowInfo("Выберите пациента в таблице.");
            return;
        }

        using PatientEditForm form = new PatientEditForm(_service, _service.FindPatient(patientId));
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RefreshAll();
        }
    }

    private void btnRemovePatient_Click(object sender, EventArgs e)
    {
        int patientId = GetSelectedId(dgvPatients);
        if (patientId == 0)
        {
            ShowInfo("Выберите пациента в таблице.");
            return;
        }

        if (!Confirm("Удалить выбранного пациента?"))
        {
            return;
        }

        try
        {
            _service.RemovePatient(patientId);
            RefreshAll();
        }
        catch (ArgumentException exception)
        {
            ShowWarning(exception.Message);
        }
    }

    private void btnAddDoctor_Click(object sender, EventArgs e)
    {
        using DoctorEditForm form = new DoctorEditForm(_service, null);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RefreshAll();
        }
    }

    private void btnEditDoctor_Click(object sender, EventArgs e)
    {
        int doctorId = GetSelectedId(dgvDoctors);
        if (doctorId == 0)
        {
            ShowInfo("Выберите врача в таблице.");
            return;
        }

        using DoctorEditForm form = new DoctorEditForm(_service, _service.FindDoctor(doctorId));
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RefreshAll();
        }
    }

    private void btnRemoveDoctor_Click(object sender, EventArgs e)
    {
        int doctorId = GetSelectedId(dgvDoctors);
        if (doctorId == 0)
        {
            ShowInfo("Выберите врача в таблице.");
            return;
        }

        if (!Confirm("Удалить выбранного врача?"))
        {
            return;
        }

        try
        {
            _service.RemoveDoctor(doctorId);
            RefreshAll();
        }
        catch (ArgumentException exception)
        {
            ShowWarning(exception.Message);
        }
    }

    private void btnBook_Click(object sender, EventArgs e)
    {
        if (_service.Patients.Count == 0)
        {
            ShowInfo("Сначала добавьте пациента.");
            return;
        }

        if (_service.Doctors.Count == 0)
        {
            ShowInfo("Сначала добавьте врача.");
            return;
        }

        using AppointmentForm form = new AppointmentForm(_service);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RefreshAll();
        }
    }

    private void btnCancelAppointment_Click(object sender, EventArgs e)
    {
        int appointmentId = GetSelectedId(dgvAppointments);
        if (appointmentId == 0)
        {
            ShowInfo("Выберите запись в таблице.");
            return;
        }

        if (!Confirm("Отменить выбранную запись?"))
        {
            return;
        }

        try
        {
            _service.Cancel(appointmentId);
            RefreshAll();
        }
        catch (ArgumentException exception)
        {
            ShowWarning(exception.Message);
        }
    }
}
