namespace ClinicApp;

// Базовое исключение поликлиники (тема 8.1: поведение зависит от типа ошибки).
// Каждый вид ошибки сам знает, как его показать пользователю: заголовок окна и значок.
public abstract class ClinicException : Exception
{
    protected ClinicException(string message) : base(message)
    {
    }

    public abstract string Title { get; }

    public abstract MessageBoxIcon Icon { get; }
}

// Данные не прошли проверку (неверный телефон, прошедшая дата и т. п.).
public sealed class ValidationException : ClinicException
{
    public ValidationException(string message) : base(message)
    {
    }

    public override string Title => "Проверьте данные";

    public override MessageBoxIcon Icon => MessageBoxIcon.Warning;
}

// Нужная запись не найдена (пациент, врач, приём).
public sealed class NotFoundException : ClinicException
{
    public NotFoundException(string message) : base(message)
    {
    }

    public override string Title => "Не найдено";

    public override MessageBoxIcon Icon => MessageBoxIcon.Warning;
}

// Время у врача уже занято или пациент уже записан на это время.
public sealed class SlotBusyException : ClinicException
{
    public SlotBusyException(string message) : base(message)
    {
    }

    public override string Title => "Время занято";

    public override MessageBoxIcon Icon => MessageBoxIcon.Warning;
}

// Пациент с таким телефоном уже есть в базе.
public sealed class DuplicatePhoneException : ClinicException
{
    public DuplicatePhoneException(string message) : base(message)
    {
    }

    public override string Title => "Пациент уже есть";

    public override MessageBoxIcon Icon => MessageBoxIcon.Information;
}
