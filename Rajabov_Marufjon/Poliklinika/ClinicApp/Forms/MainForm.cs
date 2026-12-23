namespace ClinicApp;

// Главное окно: вкладки с врачами, пациентами и записями.
// Наследуется от BaseForm: единый вид окна и показ сообщений уже есть там (тема 7.2).
public partial class MainForm : BaseForm
{
    private readonly ClinicService _clinic;
    private readonly IStatisticsService _statistics;

    // Фильтры вкладки «Записи». Создаются в коде, файл MainForm.Designer.cs не изменяется.
    private readonly ComboBox cmbFilterDoctor = new ComboBox();
    private readonly ComboBox cmbFilterStatus = new ComboBox();
    private readonly ComboBox cmbSort = new ComboBox();

    public MainForm(ClinicService clinic, IStatisticsService statistics)
    {
        _clinic = clinic;
        _statistics = statistics;
        InitializeComponent();

        // Окно шире, чем в конструкторе: в таблице «Записи» восемь колонок с длинными ФИО.
        ClientSize = new Size(1240, ClientSize.Height);

        // Единый вид окна: шрифт, таблицы, кнопки, вкладки.
        ApplyTheme();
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

        BuildAppointmentFilters();
        AddStatisticsMenu();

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

    // --- Фильтры вкладки «Записи» (тема 11.1) ---------------------------------

    // Панель фильтров над таблицей записей: врач, статус и вид сортировки.
    private void BuildAppointmentFilters()
    {
        // Старая галочка «Скрыть отменённые» больше не нужна — её заменил фильтр по статусу.
        chkOnlyActive.Visible = false;

        cmbFilterDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;

        cmbFilterDoctor.Items.Add("Все врачи");
        foreach (Doctor doctor in _clinic.Doctors)
        {
            cmbFilterDoctor.Items.Add(doctor.FullName + " — " + doctor.Specialty);
        }

        cmbFilterStatus.Items.Add("Все статусы");
        cmbFilterStatus.Items.Add("Запланирована");
        cmbFilterStatus.Items.Add("Приём прошёл");
        cmbFilterStatus.Items.Add("Отменена");

        cmbSort.Items.Add("По дате");
        cmbSort.Items.Add("По цене");
        cmbSort.Items.Add("По врачу");

        cmbFilterDoctor.SelectedIndex = 0;
        cmbFilterStatus.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;

        int x = 10;
        x = PlaceFilter(x, "Врач:", cmbFilterDoctor, 240);
        x = PlaceFilter(x, "Статус:", cmbFilterStatus, 150);
        PlaceFilter(x, "Сортировка:", cmbSort, 110);

        cmbFilterDoctor.SelectedIndexChanged += filter_Changed;
        cmbFilterStatus.SelectedIndexChanged += filter_Changed;
        cmbSort.SelectedIndexChanged += filter_Changed;
    }

    // Ставит подпись и список в ряд; возвращает место, с которого пойдёт следующий фильтр.
    private int PlaceFilter(int x, string title, ComboBox combo, int width)
    {
        int titleWidth = TextRenderer.MeasureText(title, Font).Width;

        Label label = new Label
        {
            Text = title,
            AutoSize = false,
            Size = new Size(titleWidth + 4, 22),
            Location = new Point(x, 12),
            ForeColor = UiTheme.TextColor
        };

        combo.Location = new Point(label.Right + 2, 8);
        combo.Width = width;

        panelAppointmentsTop.Controls.Add(label);
        panelAppointmentsTop.Controls.Add(combo);

        return combo.Right + 14;
    }

    private void filter_Changed(object? sender, EventArgs e)
    {
        RefreshAppointments();
    }

    // Выбранный врач: 0 — все врачи.
    private int SelectedFilterDoctorId()
    {
        int index = cmbFilterDoctor.SelectedIndex;
        return index <= 0 ? 0 : _clinic.Doctors[index - 1].Id;
    }

    // Выбранный статус: null — все статусы.
    private AppointmentStatus? SelectedFilterStatus() => cmbFilterStatus.SelectedIndex switch
    {
        1 => AppointmentStatus.Planned,
        2 => AppointmentStatus.Completed,
        3 => AppointmentStatus.Cancelled,
        _ => null
    };

    // Выбранный вид сортировки.
    private AppointmentSort SelectedSort() => cmbSort.SelectedIndex switch
    {
        1 => AppointmentSort.ByPrice,
        2 => AppointmentSort.ByDoctor,
        _ => AppointmentSort.ByDate
    };

    // Пункт «Статистика» в верхнем меню (тоже создаётся в коде).
    private void AddStatisticsMenu()
    {
        ToolStripMenuItem miStatistics = new ToolStripMenuItem("Статистика");
        miStatistics.Click += miStatistics_Click;
        menuStripMain.Items.Insert(1, miStatistics);
    }

    private void miStatistics_Click(object? sender, EventArgs e)
    {
        using StatisticsForm form = new StatisticsForm(_statistics);
        form.ShowDialog(this);
    }

    // --- Таблицы ----------------------------------------------------------------

    // Обновляет все таблицы и строку состояния.
    private void RefreshAll()
    {
        RefreshDoctors();
        RefreshPatients();
        RefreshAppointments();

        // Предстоящие — запланированные и ещё не прошедшие.
        int upcoming = _clinic.Appointments.Count(
            item => item.GetStatus(_clinic.Clock) == AppointmentStatus.Planned);

        lblStatus.Text =
            $"Пациентов: {_clinic.Patients.Count}   Врачей: {_clinic.Doctors.Count}   " +
            $"Предстоящих: {upcoming} {Formats.Plural(upcoming, "запись", "записи", "записей")}";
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
                Цена = Formats.Price(doctor.VisitPrice),
                Приём = doctor.VisitMinutes + " мин"
            })
            .ToList();

        // Колонки создаются заново при каждой привязке — ширины и выравнивание задаём здесь.
        UiTheme.SetColumns(dgvDoctors, (50, true), (250, false), (130, false), (75, true), (95, true), (80, false));
    }

    private void RefreshPatients()
    {
        dgvPatients.DataSource = _clinic.SearchPatients(txtSearch.Text)
            .Select(patient => new
            {
                Номер = patient.Id,
                ФИО = patient.FullName,
                Телефон = patient.Phone,
                Рождение = Formats.Date(patient.BirthDate),
                Возраст = patient.Age
            })
            .ToList();

        UiTheme.SetColumns(dgvPatients, (50, true), (280, false), (120, false), (105, false), (80, true));
    }

    private void RefreshAppointments()
    {
        // Фильтрацию и сортировку делает сервис (LINQ + switch, тема 11.1).
        List<Appointment> appointments = _clinic.SearchAppointments(
            SelectedFilterDoctorId(), SelectedFilterStatus(), SelectedSort());

        dgvAppointments.DataSource = appointments
            .Select(item => new
            {
                Номер = item.Id,
                Дата = Formats.Date(item.Date),
                Время = Formats.Slot(item.Hour),
                Пациент = item.Patient.FullName,
                Врач = item.Doctor.FullName,
                Кабинет = item.Doctor.Cabinet,
                Цена = Formats.Price(item.Price),
                Статус = Formats.Status(item.GetStatus(_clinic.Clock))
            })
            .ToList();

        UiTheme.SetColumns(dgvAppointments,
            (40, true), (87, false), (62, false), (272, false), (206, false), (75, true), (83, true), (113, false));

        // Цвет текста статуса берётся из массива StatusColors (тема 3.3).
        UiTheme.ColorStatusColumn(dgvAppointments, 7);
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

    // --- Кнопки и меню ------------------------------------------------------------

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
        ShowInfo("Данные сохранены.");
    }

    private void miExit_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void miAbout_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Поликлиника — учебный проект на C# (Windows Forms).\n\n" +
            "ООП в проекте:\n" +
            "инкапсуляция — свойства и методы сами проверяют данные;\n" +
            "наследование — Person → Patient / Doctor, окна → BaseForm;\n" +
            "полиморфизм — у каждого врача своя цена и длительность приёма;\n" +
            "абстракция — Person нельзя создать, хранилище скрыто за интерфейсом.\n\n" +
            "Данные хранятся в файле clinic-data.json (рядом — резервная копия .bak).",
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
            ShowWarning("Выберите пациента в таблице.");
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
            ShowWarning("Выберите пациента в таблице.");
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
        catch (ClinicException exception)
        {
            // Тип исключения сам решает, как показать ошибку (тема 8.1).
            ShowError(exception);
        }
    }

    private void btnBook_Click(object sender, EventArgs e)
    {
        if (_clinic.Patients.Count == 0)
        {
            ShowInfo("Сначала добавьте пациента.");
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
            ShowWarning("Выберите запись в таблице.");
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
        catch (ClinicException exception)
        {
            ShowError(exception);
        }
    }
}
