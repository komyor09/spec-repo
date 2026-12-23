namespace ClinicApp;

// Окно добавления и изменения пациента.
// Наследуется от BaseForm: оформление и показ сообщений уже есть там.
public partial class PatientForm : BaseForm
{
    private readonly ClinicService _clinic;
    private readonly Patient? _patient;

    public PatientForm(ClinicService clinic, Patient? patient)
    {
        _clinic = clinic;
        _patient = patient;
        InitializeComponent();

        ApplyTheme();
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
        catch (ClinicException exception)
        {
            // Все проверки делают классы Patient и ClinicService — форма только показывает сообщение.
            ShowError(exception);
        }
    }
}
