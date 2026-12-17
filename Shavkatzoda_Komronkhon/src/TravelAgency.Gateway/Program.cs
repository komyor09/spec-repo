using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Ограничение частоты запросов к API на каждый IP-адрес клиента (защита от спама и перебора).
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    var permitLimit = builder.Configuration.GetValue("RateLimiting:PermitLimitPerMinute", 120);

    options.AddPolicy("per-ip", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

// Маршруты YARP описаны в appsettings.json (секция ReverseProxy).
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseRateLimiter();
app.MapHealthChecks("/gateway/health");
app.MapReverseProxy();

app.Run();
