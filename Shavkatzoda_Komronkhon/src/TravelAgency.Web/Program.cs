using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.Extensions.WebEncoders;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using TravelAgency.Web.Infrastructure;
using TravelAgency.Web.Services;

var builder = WebApplication.CreateBuilder(args);

var apiBaseUrl = builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Не задан адрес API (Api:BaseUrl).");

builder.Services.AddSingleton(TimeProvider.System);

// Не экранировать кириллицу в разметке: HTML легче и читаемее (спецсимволы по-прежнему кодируются).
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<BearerTokenHandler>();

builder.Services
    .AddHttpClient<TravelAgencyApiClient>(client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
        client.Timeout = TimeSpan.FromSeconds(30);
    })
    .AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddHttpClient(TokenRefreshCookieEvents.AnonymousClientName, client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddScoped<TokenRefreshCookieEvents>();
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "travelagency.session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.EventsType = typeof(TokenRefreshCookieEvents);
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(AuthSession.StaffPolicy, policy => policy.RequireRole("Agent", "Admin"))
    .AddPolicy(AuthSession.AdminPolicy, policy => policy.RequireRole("Admin"));

builder.Services
    .AddRazorPages(options =>
    {
        options.Conventions.AuthorizeFolder("/Bookings");
        options.Conventions.AuthorizeFolder("/Admin", AuthSession.StaffPolicy);
        options.Conventions.AuthorizePage("/Admin/Users", AuthSession.AdminPolicy);
    })
    .AddMvcOptions(options => options.Filters.Add<ApiUnauthorizedPageFilter>());

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("ru-RU"),
    SupportedCultures = [CultureInfo.GetCultureInfo("ru-RU")],
    SupportedUICultures = [CultureInfo.GetCultureInfo("ru-RU")]
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Error", "?statusCode={0}");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/web/health");
app.MapRazorPages();

app.Run();

