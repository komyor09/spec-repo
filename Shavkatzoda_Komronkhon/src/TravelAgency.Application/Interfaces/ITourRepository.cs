using TravelAgency.Application.Common;
using TravelAgency.Application.Tours;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Interfaces;

public interface ITourRepository
{
    /// <summary>Возвращает отслеживаемую сущность тура (для изменения).</summary>
    Task<Tour?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<Tour>> SearchAsync(TourSearchCriteria criteria, CancellationToken ct = default);

    Task<IReadOnlyList<string>> GetDestinationsAsync(CancellationToken ct = default);

    Task AddAsync(Tour tour, CancellationToken ct = default);

    /// <summary>
    /// Сохраняет изменения тура вместе со всеми изменениями текущей единицы работы
    /// (общий DbContext на запрос) и сбрасывает кеш каталога.
    /// </summary>
    /// <exception cref="ConcurrencyConflictException">Тур был изменён параллельно.</exception>
    Task UpdateAsync(Tour tour, CancellationToken ct = default);
}
