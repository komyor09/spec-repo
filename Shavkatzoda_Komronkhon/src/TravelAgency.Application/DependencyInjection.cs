using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TravelAgency.Application.Auth;
using TravelAgency.Application.Bookings;
using TravelAgency.Application.Common.Diagnostics;
using TravelAgency.Application.Dashboard;
using TravelAgency.Application.Documents;
using TravelAgency.Application.Reviews;
using TravelAgency.Application.Tours;
using TravelAgency.Application.Users;

namespace TravelAgency.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<TravelAgencyMetrics>();

        services.AddScoped<IAuthApplicationService, AuthApplicationService>();
        services.AddScoped<ITourApplicationService, TourApplicationService>();
        services.AddScoped<IBookingApplicationService, BookingApplicationService>();
        services.AddScoped<IReviewApplicationService, ReviewApplicationService>();
        services.AddScoped<IDocumentApplicationService, DocumentApplicationService>();
        services.AddScoped<IUserApplicationService, UserApplicationService>();
        services.AddScoped<IDashboardApplicationService, DashboardApplicationService>();

        return services;
    }
}
