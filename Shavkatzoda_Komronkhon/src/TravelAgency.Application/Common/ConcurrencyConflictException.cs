namespace TravelAgency.Application.Common;

/// <summary>
/// Выбрасывается слоем хранения, когда данные были изменены параллельно (оптимистическая блокировка).
/// Позволяет прикладному слою не зависеть от EF Core.
/// </summary>
public sealed class ConcurrencyConflictException(string message, Exception? innerException = null)
    : Exception(message, innerException);
