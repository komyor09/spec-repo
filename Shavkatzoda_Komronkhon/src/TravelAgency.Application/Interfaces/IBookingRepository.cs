using TravelAgency.Application.Bookings;
using TravelAgency.Application.Common;
using TravelAgency.Application.Dashboard;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Interfaces;

public interface IBookingRepository
{
    /// <summary>Возвращает отслеживаемую бронь вместе с туром.</summary>
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Booking>> GetForCustomerAsync(Guid userId, string email, CancellationToken ct = default);

    Task<PagedResult<Booking>> SearchAsync(BookingSearchCriteria criteria, CancellationToken ct = default);

    Task<bool> HasConfirmedBookingAsync(Guid tourId, Guid userId, string email, CancellationToken ct = default);

    Task<BookingStatistics> GetStatisticsAsync(int topToursCount, CancellationToken ct = default);

    Task AddAsync(Booking booking, CancellationToken ct = default);

    /// <exception cref="ConcurrencyConflictException">Данные были изменены параллельно.</exception>
    Task SaveChangesAsync(CancellationToken ct = default);
}
