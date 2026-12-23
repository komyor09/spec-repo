namespace ClinicApp;

// Окно записи пациента на приём.
// Наследуется от BaseForm: оформление и показ сообщений уже есть там.
public partial class AppointmentForm : BaseForm
{
    private readonly ClinicService _clinic;
    private readonly List<int> _freeSlots = new();
    private readonly Label _noSlots = new();

    // patientId — кого предварительно выбрать (0 — первого в списке).
    public AppointmentForm(ClinicService clinic, int patientId = 0)
    {
        _clinic = clinic;
        InitializeComponent();

        ApplyTheme();
        UiTheme.ApplyPrimaryButton(btnOk);
        UiTheme.ApplyButton(btnCancel);
        lblPrice.ForeColor = UiTheme.Accent;
        lblPrice.Font = UiTheme.BoldFont;

        // Поля и окно — по ширине самой длинной строки в списках (зависит от масштаба экрана).
        int widestText = 0;
        foreach (Patient item in _clinic.Patients)
        {
            widestText = Math.Max(widestText, TextRenderer.MeasureText(item.ToString(), Font).Width);
        }

        foreach (Doctor item in _clinic.Doctors)
        {
            widestText = Math.Max(widestText, TextRenderer.MeasureText(item.ToString(), Font).Width);
        }

        int comboWidth = widestText + 40;   // запас на рамку и стрелку
        ClientSize = new Size(cmbPatient.Left + comboWidth + 20, ClientSize.Height);
        cmbPatient.Width = comboWidth;
        cmbDoctor.Width = comboWidth;
        cmbPatient.DropDownWidth = comboWidth;
        cmbDoctor.DropDownWidth = comboWidth;

        // Все семь часов видны сразу, без прокрутки; список — сразу за подписью.
        lstSlots.Left = lblSlots.Right + 8;
        lstSlots.ItemHeight = 24;
        lstSlots.Height = 7 * 24 + 6;
        lblPrice.Top = lstSlots.Bottom + 10;

        // Надпись на случай, когда свободного времени нет.
        _noSlots.AutoSize = true;
        _noSlots.ForeColor = UiTheme.Muted;
        _noSlots.Location = new Point(lstSlots.Right + 10, lstSlots.Top + 4);
        _noSlots.Text = "Свободного времени нет";
        _noSlots.Visible = false;
        Controls.Add(_noSlots);

        int buttonsTop = lblPrice.Bottom + 12;
        UiTheme.PlaceDialogButtons(this, btnOk, btnCancel, buttonsTop);
        ClientSize = new Size(ClientSize.Width, buttonsTop + btnOk.Height + 20);

        cmbPatient.DataSource = _clinic.Patients.ToList();
        cmbDoctor.DataSource = _clinic.Doctors;

        if (patientId != 0)
        {
            cmbPatient.SelectedItem = _clinic.FindPatient(patientId);
        }

        dtpDate.MinDate = DateTime.Today;
        dtpDate.Value = DateTime.Today.AddDays(1);   // обычно записывают на завтра

        RefreshSlots();
    }

    // Показывает свободные часы выбранного врача на выбранную дату.
    private void RefreshSlots()
    {
        lstSlots.Items.Clear();
        _freeSlots.Clear();

        if (cmbDoctor.SelectedItem is not Doctor doctor)
        {
            lblPrice.Text = "";
            _noSlots.Visible = false;
            return;
        }

        DateOnly date = DateOnly.FromDateTime(dtpDate.Value);

        // Цикл foreach по свободным часам врача (тема 3.2).
        foreach (int hour in _clinic.GetFreeSlots(doctor.Id, date))
        {
            _freeSlots.Add(hour);
            lstSlots.Items.Add(Formats.Slot(hour));
        }

        _noSlots.Visible = _freeSlots.Count == 0;
        lblPrice.Text = "Цена приёма: " + Formats.Price(doctor.VisitPrice);
    }

    private void cmbDoctor_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshSlots();
    }

    private void dtpDate_ValueChanged(object sender, EventArgs e)
    {
        RefreshSlots();
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        if (cmbPatient.SelectedItem is not Patient patient || cmbDoctor.SelectedItem is not Doctor doctor)
        {
            ShowWarning("Выберите пациента и врача.");
            return;
        }

        if (lstSlots.SelectedIndex < 0)
        {
            ShowWarning("Выберите время приёма.");
            return;
        }

        int hour = _freeSlots[lstSlots.SelectedIndex];
        DateOnly date = DateOnly.FromDateTime(dtpDate.Value);

        // Try-паттерн (тема 12.2): ошибка возвращается как текст, без исключения.
        if (!_clinic.TryBook(patient.Id, doctor.Id, date, hour, out Appointment? appointment, out string? error)
            || appointment == null)
        {
            ShowWarning(error ?? "Не удалось записаться.");
            return;
        }

        ShowInfo(
            $"Запись №{appointment.Id} оформлена.\n\n" +
            $"Пациент: {appointment.Patient.FullName}\n" +
            $"Врач: {appointment.Doctor.FullName}, {appointment.Doctor.Specialty}, кабинет {appointment.Doctor.Cabinet}\n" +
            $"Когда: {Formats.Day(appointment.Date, _clinic.Clock)}, {Formats.Slot(appointment.Hour)}–{appointment.EndTime:HH:mm}\n" +
            $"Стоимость: {Formats.Price(appointment.Price)}");

        DialogResult = DialogResult.OK;
    }
}
