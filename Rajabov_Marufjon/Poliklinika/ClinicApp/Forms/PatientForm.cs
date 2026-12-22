namespace ClinicApp;

// Окно добавления и изменения пациента.
public partial class PatientForm : Form
{
    private readonly ClinicService _clinic;
    private readonly Patient? _patient;

    public PatientForm(ClinicService clinic, Patient? patient)
    {
        _clinic = clinic;
        _patient = patient;
        InitializeComponent();

        UiTheme.ApplyForm(this);
        UiTheme.ApplyPrimaryButton(btnOk);
        UiTheme.ApplyButton(btnCancel);
        UiTheme.PlaceDialogButtons(this, btnOk, btnCancel, btnOk.Top);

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
                _clinic.AddPatient(txtFullName.Text, txtPhone.Text, birthDate);
            }
            else
            {
                _clinic.UpdatePatient(_patient.Id, txtFullName.Text, txtPhone.Text, birthDate);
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
