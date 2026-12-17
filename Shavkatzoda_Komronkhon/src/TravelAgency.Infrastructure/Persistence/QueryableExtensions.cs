using Microsoft.EntityFrameworkCore;
using TravelAgency.Application.Common;

namespace TravelAgency.Infrastructure.Persistence;

internal static class QueryableExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<T>(items, page, pageSize, total);
    }

    /// <summary>Переводит исключение EF Core о конфликте версий в исключение прикладного слоя.</summary>
    public static async Task SaveChangesWithConcurrencyCheckAsync(this DbContext context, CancellationToken ct)
    {
        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException("Данные были изменены параллельно.", ex);
        }
    }

    /// <summary>Экранирует спецсимволы шаблона LIKE.</summary>
    public static string ToLikePattern(this string value) =>
        "%" + value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
}
