using Poliklinika.Core.Models;
using Poliklinika.Core.Services;

namespace ClinicApp;

/// <summary>Диалог записи пациента на приём.</summary>
public partial class AppointmentForm : Form
{
    private readonly IClinicService _service;
    private readonly List<int> _freeSlots = new();

    public AppointmentForm(IClinicService service)
    {
        _service = service;
        InitializeComponent();

        // ComboBox сам вызывает ToString(), а он возвращает GetDisplayInfo().
        cmbPatient.DataSource = _service.Patients.ToList();
        cmbDoctor.DataSource = _service.Doctors.ToList();

        dtpDate.MinDate = DateTime.Today;
        dtpDate.Value = DateTime.Today.AddDays(1);   // обычно записывают на завтра

        RefreshSlots();
    }

    /// <summary>Показывает свободные часы выбранного врача на выбранную дату.</summary>
    private void RefreshSlots()
    {
        lstSlots.Items.Clear();
        _freeSlots.Clear();

        if (cmbDoctor.SelectedItem is not Doctor doctor)
        {
            lblPrice.Text = "";
            return;
        }

        DateOnly date = DateOnly.FromDateTime(dtpDate.Value);
        foreach (int hour in _service.GetFreeSlots(doctor.Id, date))
        {
            _freeSlots.Add(hour);
            lstSlots.Items.Add(hour + ":00");
        }

        lblPrice.Text = "Цена приёма: " + doctor.CalculateVisitPrice().ToString("0") + " руб.";
    }

    private void cmbDoctor_SelectedIndexChanged(object sender, EventArgs e) => RefreshSlots();

    private void dtpDate_ValueChanged(object sender, EventArgs e) => RefreshSlots();

    private void btnOk_Click(object sender, EventArgs e)
    {
        if (cmbPatient.SelectedItem is not Patient patient || cmbDoctor.SelectedItem is not Doctor doctor)
        {
            MessageBox.Show("Выберите пациента и врача.", "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (lstSlots.SelectedIndex < 0)
        {
            MessageBox.Show("Выберите время приёма.", "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            int hour = _freeSlots[lstSlots.SelectedIndex];
            DateOnly date = DateOnly.FromDateTime(dtpDate.Value);
            Appointment appointment = _service.Book(patient.Id, doctor.Id, date, hour);

            MessageBox.Show(
                $"Запись оформлена. Номер: {appointment.Id}.",
                "Поликлиника",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException exception)
        {
            MessageBox.Show(exception.Message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
