using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TravelAgency.Infrastructure.Persistence;

/// <summary>Используется только инструментом <c>dotnet ef</c> для создания миграций.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TravelAgencyDbContext>
{
    public TravelAgencyDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=localhost,1433;Database=TravelAgencyDb;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<TravelAgencyDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new TravelAgencyDbContext(options);
    }
}
