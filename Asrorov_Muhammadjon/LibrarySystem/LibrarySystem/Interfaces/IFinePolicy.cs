namespace LibrarySystem;

/// <summary>Правило расчёта штрафа за просрочку.</summary>
public interface IFinePolicy
{
    decimal Calculate(int overdueDays);
}
