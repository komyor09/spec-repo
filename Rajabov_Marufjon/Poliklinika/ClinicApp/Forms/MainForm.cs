namespace ClinicApp;

// Главное окно: вкладки с врачами, пациентами и записями.
public partial class MainForm : Form
{
    private readonly ClinicService _clinic;

    public MainForm(ClinicService clinic)
    {
        _clinic = clinic;
        InitializeComponent();

        // Флажок скрывает отменённые записи — название говорит то же самое.
        chkOnlyActive.Text = "Скрыть отменённые";

        // Окно шире, чем в конструкторе: в таблице «Записи» восемь колонок с длинными ФИО.
        ClientSize = new Size(1240, ClientSize.Height);

        // Единый вид окна: шрифт, таблицы, кнопки, вкладки.
        UiTheme.ApplyForm(this);
        UiTheme.ApplyGrid(dgvDoctors);
        UiTheme.ApplyGrid(dgvPatients);
        UiTheme.ApplyGrid(dgvAppointments);
        UiTheme.ApplyTabs(tabMain);
        UiTheme.ApplyPrimaryButton(btnAddPatient);
        UiTheme.ApplyButton(btnEditPatient);
        UiTheme.ApplyDangerButton(btnRemovePatient);
        UiTheme.ApplyPrimaryButton(btnBook);
        UiTheme.ApplyDangerButton(btnCancelAppointment);
        UiTheme.LayoutButtons(panelPatientsBottom);
        UiTheme.LayoutButtons(panelAppointmentsBottom);

        // Двойной клик по строке пациента — то же, что кнопка «Изменить пациента».
        dgvPatients.CellDoubleClick += dgvPatients_CellDoubleClick;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        FitWindowToScreen();
        RefreshAll();

        if (_clinic.StartupMessage != null)
        {
            MessageBox.Show(_clinic.StartupMessage, "Поликлиника", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // На ноутбуках с масштабом 125% окно выше рабочего стола — подгоняем по высоте,
    // иначе нижняя строка состояния уезжает за край экрана.
    private void FitWindowToScreen()
    {
        Rectangle area = Screen.FromControl(this).WorkingArea;

        if (Width > area.Width)
        {
            Width = area.Width;
        }

        if (Height > area.Height)
        {
            Height = area.Height;
        }

        if (Left < area.Left)
        {
            Left = area.Left;
        }

        if (Right > area.Right)
        {
            Left = area.Right - Width;
        }

        if (Top < area.Top)
        {
            Top = area.Top;
        }

        if (Bottom > area.Bottom)
        {
            Top = area.Bottom - Height;
        }
    }

    // Обновляет все таблицы и строку состояния.
    private void RefreshAll()
    {
        RefreshDoctors();
        RefreshPatients();
        RefreshAppointments();

        // Предстоящие — не отменённые и ещё не прошедшие.
        int upcomingAppointments = _clinic.Appointments
            .Count(item => item.IsActive && !ClinicService.IsPast(item.Date, item.Hour));

        lblStatus.Text =
            $"Пациентов: {_clinic.Patients.Count}   Врачей: {_clinic.Doctors.Count}   Предстоящих записей: {upcomingAppointments}";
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

        // Колонки создаются заново при каждой привязке — ширины и формат задаём здесь.
        UiTheme.SetColumns(dgvDoctors, (50, true), (250, false), (130, false), (75, true), (95, true), (80, false));
        UiTheme.FormatColumn(dgvDoctors, 4, "#,##0 \"руб.\"");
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

        UiTheme.SetColumns(dgvPatients, (50, true), (280, false), (120, false), (105, false), (80, true));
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
                    Статус = item.IsCancelled ? "отменена"
                        : ClinicService.IsPast(item.Date, item.Hour) ? "приём прошёл"
                        : "запланирована"
                };
            })
            .ToList();

        UiTheme.SetColumns(dgvAppointments,
            (40, true), (87, false), (62, false), (272, false), (206, false), (75, true), (83, true), (113, false));
        UiTheme.FormatColumn(dgvAppointments, 6, "#,##0 \"руб.\"");
        UiTheme.MuteRows(dgvAppointments, 7, "отменена");
    }

    private void dgvPatients_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;   // клик по шапке таблицы
        }

        btnEditPatient_Click(this, EventArgs.Empty);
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

        // Если открыли с вкладки «Пациенты» — выбранный пациент подставится в окне записи.
        int patientId = tabMain.SelectedTab == tabPatients ? GetSelectedId(dgvPatients) : 0;
        using AppointmentForm form = new AppointmentForm(_clinic, patientId);

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RefreshAll();
            tabMain.SelectedTab = tabAppointments;   // показать только что созданную запись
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
