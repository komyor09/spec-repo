using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Application.Tours;
using TravelAgency.Domain.Entities;
using TravelAgency.Infrastructure.Caching;

namespace TravelAgency.Infrastructure.Repositories;

/// <summary>
/// Декоратор над <see cref="TourRepository"/>: кеширует результаты поиска каталога в распределённом кеше (Redis).
/// Инвалидация — через «поколение» кеша: любое изменение тура увеличивает номер поколения,
/// и все ранее сохранённые выборки перестают использоваться.
/// </summary>
public sealed class CachedTourRepository(
    TourRepository innerRepository,
    IDistributedCache cache,
    ILogger<CachedTourRepository> logger) : ITourRepository
{
    private const string GenerationKey = "tours:generation";
    private const string DestinationsKeyPrefix = "tours:destinations";

    private static readonly DistributedCacheEntryOptions EntryOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public Task<Tour?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        innerRepository.GetByIdAsync(id, ct);

    public async Task<PagedResult<Tour>> SearchAsync(TourSearchCriteria criteria, CancellationToken ct = default)
    {
        // Время в критериях («не начавшиеся») округляем до минуты, иначе ключ кеша будет уникален для каждого запроса.
        var keyCriteria = criteria with
        {
            NotStartedBeforeUtc = criteria.NotStartedBeforeUtc is { } now
                ? new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerMinute, DateTimeKind.Utc)
                : null
        };

        var generation = await GetGenerationAsync(ct);
        if (generation is null)
            return await innerRepository.SearchAsync(criteria, ct);

        var key = $"tours:search:{generation}:{JsonSerializer.Serialize(keyCriteria)}";

        var cached = await TryGetAsync<CachedPage>(key, ct);
        if (cached is not null)
            return new PagedResult<Tour>(cached.Items, cached.Page, cached.PageSize, cached.TotalCount);

        var result = await innerRepository.SearchAsync(criteria, ct);
        await TrySetAsync(key, new CachedPage(result.Items.ToList(), result.Page, result.PageSize, result.TotalCount), ct);
        return result;
    }

    public async Task<IReadOnlyList<string>> GetDestinationsAsync(CancellationToken ct = default)
    {
        var generation = await GetGenerationAsync(ct);
        if (generation is null)
            return await innerRepository.GetDestinationsAsync(ct);

        var key = $"{DestinationsKeyPrefix}:{generation}";
        var cached = await TryGetAsync<List<string>>(key, ct);
        if (cached is not null)
            return cached;

        var destinations = await innerRepository.GetDestinationsAsync(ct);
        await TrySetAsync(key, destinations, ct);
        return destinations;
    }

    public async Task AddAsync(Tour tour, CancellationToken ct = default)
    {
        await innerRepository.AddAsync(tour, ct);
        await InvalidateAsync(ct);
    }

    public async Task UpdateAsync(Tour tour, CancellationToken ct = default)
    {
        await innerRepository.UpdateAsync(tour, ct);
        await InvalidateAsync(ct);
    }

    /// <returns>Текущее поколение кеша или <c>null</c>, если кеш недоступен (тогда кеш не используется).</returns>
    private async Task<string?> GetGenerationAsync(CancellationToken ct)
    {
        try
        {
            return await cache.GetStringAsync(GenerationKey, ct) ?? "0";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Распределённый кеш недоступен, читаем туры напрямую из базы данных.");
            return null;
        }
    }

    private async Task InvalidateAsync(CancellationToken ct)
    {
        try
        {
            await cache.SetStringAsync(GenerationKey, Guid.NewGuid().ToString("N"), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Не удалось сбросить кеш каталога туров.");
        }
    }

    private async Task<T?> TryGetAsync<T>(string key, CancellationToken ct) where T : class
    {
        try
        {
            var json = await cache.GetStringAsync(key, ct);
            return json is null ? null : JsonSerializer.Deserialize<T>(json, PrivateSetterJsonResolver.Options);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Не удалось прочитать значение {CacheKey} из кеша.", key);
            return null;
        }
    }

    private async Task TrySetAsync<T>(string key, T value, CancellationToken ct)
    {
        try
        {
            var json = JsonSerializer.Serialize(value, PrivateSetterJsonResolver.Options);
            await cache.SetStringAsync(key, json, EntryOptions, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Не удалось записать значение {CacheKey} в кеш.", key);
        }
    }

    private sealed record CachedPage(List<Tour> Items, int Page, int PageSize, int TotalCount);
}
