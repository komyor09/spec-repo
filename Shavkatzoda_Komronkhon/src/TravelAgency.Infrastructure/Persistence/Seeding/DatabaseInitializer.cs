using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Common;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Infrastructure.Persistence.Seeding;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var settings = scope.ServiceProvider.GetRequiredService<IOptions<SeedSettings>>().Value;
        var context = scope.ServiceProvider.GetRequiredService<TravelAgencyDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DatabaseInitializer));

        if (settings.MigrateOnStartup)
        {
            if (context.Database.IsRelational())
            {
                logger.LogInformation("Применение миграций базы данных...");
                await context.Database.MigrateAsync(ct);
            }
            else
            {
                await context.Database.EnsureCreatedAsync(ct);
            }
        }

        if (!settings.SeedDemoData)
            return;

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();

        await SeedUserAsync(context, hasher, settings.Admin, UserRole.Admin, ct);
        await SeedUserAsync(context, hasher, settings.Agent, UserRole.Agent, ct);
        await SeedUserAsync(context, hasher, settings.Customer, UserRole.Customer, ct);

        await SeedToursAsync(context, timeProvider, logger, ct);

        await context.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Добавляет демо-туры, которых ещё нет в каталоге (сравнение по названию).
    /// Если тур с таким названием уже есть, но у него нет ни описания, ни фото, — дополняет его
    /// описанием и фото из демо-каталога. Туры, которые редактировали вручную, не изменяются.
    /// </summary>
    private static async Task SeedToursAsync(TravelAgencyDbContext context, TimeProvider timeProvider, ILogger logger, CancellationToken ct)
    {
        var existing = await context.Tours.ToListAsync(ct);
        var today = timeProvider.GetUtcNow().UtcDateTime.Date;
        int added = 0, enriched = 0;

        foreach (var demo in DemoTours.Create(today))
        {
            var match = existing.FirstOrDefault(t => string.Equals(t.Title, demo.Title, StringComparison.OrdinalIgnoreCase));
            if (match is null)
            {
                context.Tours.Add(demo);
                added++;
                continue;
            }

            if (!string.IsNullOrWhiteSpace(match.Description) || !string.IsNullOrWhiteSpace(match.ImageUrl))
                continue;

            var result = match.Update(match.Title, match.Destination, match.Price, match.AvailableSeats,
                match.StartDate, match.EndDate, demo.Description, demo.ImageUrl);
            if (result.IsSuccess)
                enriched++;
            else
                logger.LogWarning("Не удалось дополнить тур «{Title}»: {Error}", match.Title, result.Error.Description);
        }

        if (added + enriched > 0)
            logger.LogInformation("Демо-каталог: добавлено туров — {Added}, дополнено описанием и фото — {Enriched}.", added, enriched);
    }

    private static async Task SeedUserAsync(
        TravelAgencyDbContext context,
        IPasswordHasher hasher,
        SeedAccount? account,
        UserRole role,
        CancellationToken ct)
    {
        if (account is null || string.IsNullOrWhiteSpace(account.Email) || string.IsNullOrWhiteSpace(account.Password))
            return;

        var email = EmailAddress.Normalize(account.Email);
        if (await context.Users.AnyAsync(u => u.Email == email, ct))
            return;

        context.Users.Add(new User(account.FullName, email, hasher.Hash(account.Password), role));
    }
}
