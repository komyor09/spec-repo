using Poliklinika.Core.Models;
using Poliklinika.Core.Services;

namespace ClinicApp;

/// <summary>Диалог добавления и изменения пациента.</summary>
public partial class PatientEditForm : Form
{
    private readonly IClinicService _service;
    private readonly Patient? _patient;

    public PatientEditForm(IClinicService service, Patient? patient)
    {
        _service = service;
        _patient = patient;
        InitializeComponent();

        dtpBirthDate.MaxDate = DateTime.Today;

        if (patient == null)
        {
            Text = "Новый пациент";
            dtpBirthDate.Value = DateTime.Today.AddYears(-20);
        }
        else
        {
            Text = "Изменение пациента";
            txtFullName.Text = patient.FullName;
            txtPhone.Text = patient.Phone;
            dtpBirthDate.Value = patient.BirthDate.ToDateTime(TimeOnly.MinValue);
        }
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        try
        {
            DateOnly birthDate = DateOnly.FromDateTime(dtpBirthDate.Value);

            if (_patient == null)
            {
                _service.RegisterPatient(txtFullName.Text, txtPhone.Text, birthDate);
            }
            else
            {
                _service.UpdatePatient(_patient.Id, txtFullName.Text, txtPhone.Text, birthDate);
            }

            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException exception)
        {
            // Все проверки делает класс Patient — форма только показывает сообщение.
            MessageBox.Show(exception.Message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
