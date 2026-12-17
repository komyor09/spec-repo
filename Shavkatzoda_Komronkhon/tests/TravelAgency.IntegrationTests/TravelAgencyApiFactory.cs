using System.Collections.Concurrent;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;
using TravelAgency.Infrastructure.Persistence;

namespace TravelAgency.IntegrationTests;

/// <summary>
/// Поднимает API целиком (DI, middleware, авторизация, контроллеры) поверх InMemory-БД,
/// кеша в памяти и in-memory транспорта MassTransit — без внешних зависимостей.
/// </summary>
public sealed class TravelAgencyApiFactory : WebApplicationFactory<Program>
{
    public const string Password = "Password123";

    private readonly string _databaseName = "TravelAgencyTests-" + Guid.NewGuid().ToString("N");
    private readonly string _storagePath = Path.Combine(Path.GetTempPath(), "ta-it-" + Guid.NewGuid().ToString("N"));

    public RecordingEventBus EventBus { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=unused;Database=unused");
        builder.UseSetting("ConnectionStrings:Redis", "");
        builder.UseSetting("JwtSettings:SecretKey", "integration-tests-secret-key-0123456789-abcdef");
        builder.UseSetting("Messaging:Transport", "InMemory");
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Database:SeedDemoData", "false");
        builder.UseSetting("StorageSettings:BucketPath", _storagePath);
        builder.UseSetting("Observability:LokiUrl", "");
        builder.UseSetting("RateLimiting:AuthPermitLimitPerMinute", "10000");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<TravelAgencyDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<TravelAgencyDbContext>>();
            services.AddDbContext<TravelAgencyDbContext>(options => options.UseInMemoryDatabase(_databaseName));

            services.RemoveAll<IEventBus>();
            services.AddSingleton<IEventBus>(EventBus);
        });
    }

    public async Task<Tour> SeedTourAsync(
        string title = "Огни Дубая",
        string destination = "ОАЭ",
        decimal price = 1000m,
        int seats = 10,
        int startsInDays = 30,
        bool isActive = true,
        string? description = "Описание")
    {
        var start = DateTime.UtcNow.Date.AddDays(startsInDays);
        var tour = Tour.Create(title, destination, price, seats, start, start.AddDays(7), description).Value;
        if (!isActive)
            tour.Deactivate();

        await WithDbAsync(async db =>
        {
            db.Tours.Add(tour);
            await db.SaveChangesAsync();
        });
        return tour;
    }

    public async Task<User> SeedUserAsync(UserRole role, string? email = null)
    {
        using var scope = Services.CreateScope();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var user = new User($"{role} User", email ?? $"{role.ToString().ToLowerInvariant()}-{Guid.NewGuid():N}@test.local", hasher.Hash(Password), role);

        var db = scope.ServiceProvider.GetRequiredService<TravelAgencyDbContext>();
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public async Task WithDbAsync(Func<TravelAgencyDbContext, Task> action)
    {
        using var scope = Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<TravelAgencyDbContext>());
    }

    public async Task<T> WithDbAsync<T>(Func<TravelAgencyDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<TravelAgencyDbContext>());
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(_storagePath))
            Directory.Delete(_storagePath, recursive: true);
    }
}

public sealed class RecordingEventBus : IEventBus
{
    public ConcurrentQueue<object> Published { get; } = new();

    public Task PublishAsync<TEvent>(TEvent message, CancellationToken ct = default) where TEvent : class
    {
        Published.Enqueue(message);
        return Task.CompletedTask;
    }
}
