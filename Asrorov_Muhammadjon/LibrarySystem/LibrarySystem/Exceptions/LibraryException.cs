namespace LibrarySystem;

/// <summary>Базовая ошибка предметной области.</summary>
public class LibraryException(string message) : Exception(message);

public sealed class NotFoundException(string what, int id)
    : LibraryException($"{what} с номером {id} не найден(а).");

public sealed class ItemNotAvailableException(string title)
    : LibraryException($"Издание «{title}» уже выдано.");

public sealed class LoanLimitException(string reader, int limit)
    : LibraryException($"{reader}: достигнут лимит выдачи ({limit}).");
