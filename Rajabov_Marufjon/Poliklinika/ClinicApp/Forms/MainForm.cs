namespace ClinicApp;

// Главное окно: вкладки с врачами, пациентами и записями.
public partial class MainForm : Form
{
    private readonly ClinicService _clinic;

    public MainForm(ClinicService clinic)
    {
        _clinic = clinic;
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        RefreshAll();
    }

    // Обновляет все таблицы и строку состояния.
    private void RefreshAll()
    {
        RefreshDoctors();
        RefreshPatients();
        RefreshAppointments();

        int activeAppointments = _clinic.Appointments.Count(item => item.IsActive);
        lblStatus.Text =
            $"Пациентов: {_clinic.Patients.Count}   Врачей: {_clinic.Doctors.Count}   Активных записей: {activeAppointments}";
    }

    private void RefreshDoctors()
    {
        // Полиморфизм: цена и длительность берутся у конкретного врача.
        dgvDoctors.DataSource = _clinic.Doctors
            .Select(doctor => new
            {
                Номер = doctor.Id,
                ФИО = doctor.FullName,
                Специальность = doctor.Specialty,
                Кабинет = doctor.Cabinet,
                Цена = doctor.VisitPrice,
                Приём = doctor.VisitMinutes + " мин"
            })
            .ToList();
    }

    private void RefreshPatients()
    {
        dgvPatients.DataSource = _clinic.SearchPatients(txtSearch.Text)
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
        IEnumerable<Appointment> appointments = _clinic.Appointments;
        if (chkOnlyActive.Checked)
        {
            appointments = appointments.Where(item => item.IsActive);
        }

        dgvAppointments.DataSource = appointments
            .OrderBy(item => item.Date)
            .ThenBy(item => item.Hour)
            .Select(item =>
            {
                // Врача ищем один раз на строку, а не три.
                Doctor? doctor = _clinic.FindDoctor(item.DoctorId);
                return new
                {
                    Номер = item.Id,
                    Дата = item.Date.ToString("dd.MM.yyyy"),
                    Время = item.Hour + ":00",
                    Пациент = _clinic.FindPatient(item.PatientId)?.FullName ?? "—",
                    Врач = doctor?.FullName ?? "—",
                    Кабинет = doctor?.Cabinet,
                    Цена = item.Price,
                    Статус = item.IsCancelled ? "отменена" : "активна"
                };
            })
            .ToList();
    }

    // Номер выбранной строки (первая колонка таблицы).
    private static int GetSelectedId(DataGridView grid)
    {
        if (grid.CurrentRow == null)
        {
            return 0;
        }

        return Convert.ToInt32(grid.CurrentRow.Cells[0].Value);
    }

    private void ShowMessage(string text)
    {
        MessageBox.Show(text, "Поликлиника", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ShowError(string text)
    {
        MessageBox.Show(text, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private bool Confirm(string question)
    {
        return MessageBox.Show(question, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            == DialogResult.Yes;
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        RefreshPatients();
    }

    private void chkOnlyActive_CheckedChanged(object sender, EventArgs e)
    {
        RefreshAppointments();
    }

    private void miSave_Click(object sender, EventArgs e)
    {
        _clinic.Save();
        ShowMessage("Данные сохранены.");
    }

    private void miExit_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void miAbout_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Поликлиника — учебный проект на C# (Windows Forms).\n\n" +
            "ООП:\n" +
            "инкапсуляция — свойства сами проверяют данные;\n" +
            "наследование — Person -> Patient / Doctor;\n" +
            "полиморфизм — у каждого врача своя цена;\n" +
            "абстракция — Person нельзя создать напрямую.\n\n" +
            "Данные хранятся в файле clinic-data.json",
            "О программе",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void btnAddPatient_Click(object sender, EventArgs e)
    {
        using PatientForm form = new PatientForm(_clinic, null);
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
            ShowMessage("Выберите пациента в таблице.");
            return;
        }

        using PatientForm form = new PatientForm(_clinic, _clinic.FindPatient(patientId));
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
            ShowMessage("Выберите пациента в таблице.");
            return;
        }

        if (!Confirm("Удалить выбранного пациента?"))
        {
            return;
        }

        try
        {
            _clinic.RemovePatient(patientId);
            RefreshAll();
        }
        catch (ArgumentException exception)
        {
            ShowError(exception.Message);
        }
    }

    private void btnBook_Click(object sender, EventArgs e)
    {
        if (_clinic.Patients.Count == 0)
        {
            ShowMessage("Сначала добавьте пациента.");
            return;
        }

        using AppointmentForm form = new AppointmentForm(_clinic);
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
            ShowMessage("Выберите запись в таблице.");
            return;
        }

        if (!Confirm("Отменить выбранную запись?"))
        {
            return;
        }

        try
        {
            _clinic.Cancel(appointmentId);
            RefreshAll();
        }
        catch (ArgumentException exception)
        {
            ShowError(exception.Message);
        }
    }
}
