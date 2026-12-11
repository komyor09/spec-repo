using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using VetMed.Api.Middleware;
using VetMed.Api.Services;
using VetMed.Api.Storage;

static void ConfigureJsonOptions(JsonSerializerOptions options)
{
    options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.PropertyNameCaseInsensitive = true;
    options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
}

var builder = WebApplication.CreateBuilder(args);

// Запускаем сервер на http://localhost:5080 (если порт не задан отдельно)
if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_URLS"))
    && !args.Any(a => a.StartsWith("--urls", StringComparison.OrdinalIgnoreCase)))
{
    builder.WebHost.UseUrls("http://localhost:5080");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("ViteDev", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Настраиваем JSON (camelCase, как в JavaScript/React, и русский текст без \uXXXX)
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    ConfigureJsonOptions(options.SerializerOptions);
});

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        ConfigureJsonOptions(options.JsonSerializerOptions);
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = ApiValidationErrorFormatter.CreateInvalidModelStateResponse;
        options.SuppressMapClientErrors = true;
    });

// Регистрируем хранилище (через интерфейс IClinicStorage) и наш основной сервис
builder.Services.AddSingleton<IClinicStorage, JsonClinicStorage>();
builder.Services.AddScoped<ClinicService>();

var app = builder.Build();

var apiJsonOptions = app.Services
    .GetRequiredService<IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions>>()
    .Value
    .SerializerOptions;

if (app.Environment.IsDevelopment())
{
    app.UseCors("ViteDev");
}

// Единая обработка исключений и статусных ошибок (400/404/409/500) для всего API
app.UseMiddleware<ApiExceptionMiddleware>();

app.UseStatusCodePages(async statusCodeContext =>
{
    var context = statusCodeContext.HttpContext;
    if (!context.Request.Path.StartsWithSegments("/api") || context.Response.HasStarted)
    {
        return;
    }

    var message = context.Response.StatusCode switch
    {
        StatusCodes.Status400BadRequest => "Некорректный запрос",
        StatusCodes.Status404NotFound => "Маршрут API не найден",
        StatusCodes.Status405MethodNotAllowed => "HTTP-метод не поддерживается для данного маршрута API",
        StatusCodes.Status415UnsupportedMediaType => "Неподдерживаемый тип содержимого. Ожидается application/json",
        >= 500 => ApiExceptionMiddleware.UnexpectedErrorMessage,
        _ => "Ошибка выполнения запроса"
    };

    context.Response.ContentType = "application/json; charset=utf-8";
    await context.Response.WriteAsJsonAsync(new ApiErrorResponse(message), apiJsonOptions);
});

// Если собран фронтенд (папка dist/), раздаём его напрямую с C#-сервера
var distFolder = Path.Combine(JsonClinicStorage.FindProjectRoot(), "dist");
var indexHtml = Path.Combine(distFolder, "index.html");

if (Directory.Exists(distFolder) && File.Exists(indexHtml))
{
    var files = new PhysicalFileProvider(distFolder);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = files });
}

app.MapControllers();

app.MapFallback(async context =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new ApiErrorResponse("Маршрут API не найден"), apiJsonOptions);
        return;
    }

    if (Directory.Exists(distFolder) && File.Exists(indexHtml))
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.SendFileAsync(indexHtml);
        return;
    }

    context.Response.StatusCode = 404;
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.WriteAsync(
        "<!doctype html><html lang=\"ru\"><head><meta charset=\"utf-8\"><title>ВетМед API</title></head>" +
        "<body style=\"font-family:sans-serif;padding:2rem\">" +
        "<h1>VetMed ASP.NET Core Web API запущен</h1>" +
        "<p>Собранный фронтенд (папка <code>dist/</code>) не найден.</p>" +
        "<p>Выполните <code>npm run build</code> и перезапустите сервер, либо запустите Vite в режиме разработки: <code>npm run dev</code> (http://localhost:3000).</p>" +
        "</body></html>");
});

app.Run();
