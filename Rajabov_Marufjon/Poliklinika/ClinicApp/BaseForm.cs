namespace ClinicApp;

// Базовый класс всех окон программы (тема 7.2: общее поведение пишется один раз).
// MainForm, PatientForm, AppointmentForm и StatisticsForm наследуются от него
// и не повторяют оформление окна и показ сообщений.
public abstract class BaseForm : Form
{
    // Приводит окно к единому виду (вызывается после InitializeComponent).
    protected void ApplyTheme() => UiTheme.ApplyForm(this);

    protected void ShowInfo(string text) =>
        MessageBox.Show(text, "Поликлиника", MessageBoxButtons.OK, MessageBoxIcon.Information);

    protected bool Confirm(string question) =>
        MessageBox.Show(question, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        == DialogResult.Yes;

    // Короткое предупреждение, например «выберите строку в таблице».
    protected void ShowWarning(string text) =>
        MessageBox.Show(text, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    // Одна точка показа ошибок (тема 8.1: полиморфизм по типу ошибки).
    // Каждое исключение-наследник ClinicException само выбирает заголовок и значок,
    // а неизвестные ошибки показываются как обычная ошибка.
    protected void ShowError(Exception exception)
    {
        if (exception is ClinicException clinicError)
        {
            MessageBox.Show(clinicError.Message, clinicError.Title, MessageBoxButtons.OK, clinicError.Icon);
            return;
        }

        MessageBox.Show(
            "Не удалось выполнить действие: " + exception.Message,
            "Ошибка",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
