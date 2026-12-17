using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TravelAgency.Web.Services;

/// <summary>Типизированный HTTP-клиент REST API TravelAgency.</summary>
public sealed class TravelAgencyApiClient(HttpClient http, ILogger<TravelAgencyApiClient> logger)
{
    private const string V1 = "api/v1";

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    // ---------- Аутентификация ----------

    public Task<ApiResult<AuthResponse>> LoginAsync(string email, string password, CancellationToken ct) =>
        SendAsync<AuthResponse>(HttpMethod.Post, $"{V1}/auth/login", new { email, password }, ct);

    public Task<ApiResult<AuthResponse>> RegisterAsync(string fullName, string email, string password, CancellationToken ct) =>
        SendAsync<AuthResponse>(HttpMethod.Post, $"{V1}/auth/register", new { fullName, email, password }, ct);

    public Task<ApiResult<AuthResponse>> RefreshAsync(string refreshToken, CancellationToken ct) =>
        SendAsync<AuthResponse>(HttpMethod.Post, $"{V1}/auth/refresh", new { refreshToken }, ct);

    public Task<ApiResult<object>> LogoutAsync(CancellationToken ct) =>
        SendAsync<object>(HttpMethod.Post, $"{V1}/auth/logout", null, ct);

    // ---------- Туры ----------

    public Task<ApiResult<PagedResult<TourDto>>> SearchToursAsync(TourSearchQuery query, CancellationToken ct) =>
        SendAsync<PagedResult<TourDto>>(HttpMethod.Get, $"{V1}/tours{BuildQuery(query)}", null, ct);

    public Task<ApiResult<TourDto>> GetTourAsync(Guid id, CancellationToken ct) =>
        SendAsync<TourDto>(HttpMethod.Get, $"{V1}/tours/{id}", null, ct);

    public Task<ApiResult<List<string>>> GetDestinationsAsync(CancellationToken ct) =>
        SendAsync<List<string>>(HttpMethod.Get, $"{V1}/tours/destinations", null, ct);

    public Task<ApiResult<TourDto>> CreateTourAsync(TourUpsertRequest request, CancellationToken ct) =>
        SendAsync<TourDto>(HttpMethod.Post, $"{V1}/tours", request, ct);

    public Task<ApiResult<TourDto>> UpdateTourAsync(Guid id, TourUpsertRequest request, CancellationToken ct) =>
        SendAsync<TourDto>(HttpMethod.Put, $"{V1}/tours/{id}", request, ct);

    public Task<ApiResult<TourDto>> SetTourActiveAsync(Guid id, bool active, CancellationToken ct) =>
        SendAsync<TourDto>(HttpMethod.Post, $"{V1}/tours/{id}/{(active ? "activate" : "deactivate")}", null, ct);

    public Task<ApiResult<PagedResult<ReviewDto>>> GetReviewsAsync(Guid tourId, int page, CancellationToken ct) =>
        SendAsync<PagedResult<ReviewDto>>(HttpMethod.Get, $"{V1}/tours/{tourId}/reviews?page={page}&pageSize=5", null, ct);

    public Task<ApiResult<ReviewEligibilityDto>> GetReviewEligibilityAsync(Guid tourId, CancellationToken ct) =>
        SendAsync<ReviewEligibilityDto>(HttpMethod.Get, $"{V1}/tours/{tourId}/reviews/eligibility", null, ct);

    public Task<ApiResult<ReviewDto>> AddReviewAsync(Guid tourId, int rating, string? comment, CancellationToken ct) =>
        SendAsync<ReviewDto>(HttpMethod.Post, $"{V1}/tours/{tourId}/reviews", new { rating, comment }, ct);

    // ---------- Бронирования ----------

    public Task<ApiResult<BookingDto>> CreateBookingAsync(CreateBookingRequest request, CancellationToken ct) =>
        SendAsync<BookingDto>(HttpMethod.Post, $"{V1}/bookings", request, ct);

    public Task<ApiResult<List<BookingDto>>> GetMyBookingsAsync(CancellationToken ct) =>
        SendAsync<List<BookingDto>>(HttpMethod.Get, $"{V1}/bookings/my", null, ct);

    public Task<ApiResult<BookingDto>> GetBookingAsync(Guid id, CancellationToken ct) =>
        SendAsync<BookingDto>(HttpMethod.Get, $"{V1}/bookings/{id}", null, ct);

    public Task<ApiResult<PagedResult<BookingDto>>> SearchBookingsAsync(string? status, string? search, int page, CancellationToken ct) =>
        SendAsync<PagedResult<BookingDto>>(
            HttpMethod.Get,
            $"{V1}/bookings{Query(("status", status), ("search", search), ("page", page.ToString(CultureInfo.InvariantCulture)), ("pageSize", "15"))}",
            null,
            ct);

    public Task<ApiResult<BookingDto>> CancelBookingAsync(Guid id, CancellationToken ct) =>
        SendAsync<BookingDto>(HttpMethod.Post, $"{V1}/bookings/{id}/cancel", null, ct);

    public Task<ApiResult<BookingDto>> ConfirmBookingAsync(Guid id, CancellationToken ct) =>
        SendAsync<BookingDto>(HttpMethod.Post, $"{V1}/bookings/{id}/confirm", null, ct);

    // ---------- Документы ----------

    public Task<ApiResult<List<DocumentDto>>> GetBookingDocumentsAsync(Guid bookingId, CancellationToken ct) =>
        SendAsync<List<DocumentDto>>(HttpMethod.Get, $"{V1}/documents/bookings/{bookingId}", null, ct);

    public Task<ApiResult<DocumentDto>> GenerateVoucherAsync(Guid bookingId, CancellationToken ct) =>
        SendAsync<DocumentDto>(HttpMethod.Post, $"{V1}/documents/bookings/{bookingId}/generate-voucher", null, ct);

    public async Task<ApiResult<DocumentDto>> UploadDocumentAsync(
        Guid bookingId,
        IFormFile file,
        string category,
        CancellationToken ct)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(file.OpenReadStream());
        fileContent.Headers.ContentType = MediaTypeHeaderValue.TryParse(file.ContentType, out var mediaType)
            ? mediaType
            : new MediaTypeHeaderValue("application/octet-stream");
        content.Add(fileContent, "file", file.FileName);

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{V1}/documents/bookings/{bookingId}/upload{Query(("category", category))}")
        {
            Content = content
        };
        return await SendCoreAsync<DocumentDto>(request, ct);
    }

    public async Task<ApiResult<FileDownload>> DownloadDocumentAsync(Guid documentId, CancellationToken ct)
    {
        var response = await http.GetAsync($"{V1}/documents/{documentId}/download", HttpCompletionOption.ResponseHeadersRead, ct);
        if (!response.IsSuccessStatusCode)
        {
            var failure = await ToFailureAsync<FileDownload>(response, ct);
            response.Dispose();
            return failure;
        }

        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
            ?? "document";
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
        return ApiResult<FileDownload>.Success(new FileDownload(await response.Content.ReadAsStreamAsync(ct), contentType, fileName));
    }

    // ---------- Администрирование ----------

    public Task<ApiResult<DashboardDto>> GetDashboardAsync(CancellationToken ct) =>
        SendAsync<DashboardDto>(HttpMethod.Get, $"{V1}/dashboard", null, ct);

    public Task<ApiResult<PagedResult<UserDto>>> SearchUsersAsync(string? search, int page, CancellationToken ct) =>
        SendAsync<PagedResult<UserDto>>(
            HttpMethod.Get,
            $"{V1}/users{Query(("search", search), ("page", page.ToString(CultureInfo.InvariantCulture)), ("pageSize", "20"))}",
            null,
            ct);

    public Task<ApiResult<UserDto>> ChangeUserRoleAsync(Guid userId, string role, CancellationToken ct) =>
        SendAsync<UserDto>(HttpMethod.Put, $"{V1}/users/{userId}/role", new { role }, ct);

    // ---------- Инфраструктура ----------

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, url);
        if (body is not null)
            request.Content = JsonContent.Create(body, options: JsonOptions);

        return await SendCoreAsync<T>(request, ct);
    }

    private async Task<ApiResult<T>> SendCoreAsync<T>(HttpRequestMessage request, CancellationToken ct)
    {
        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request, ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "API недоступно: {Method} {Url}", request.Method, request.RequestUri);
            return ApiResult<T>.Failure("Сервис временно недоступен. Попробуйте обновить страницу через минуту.", HttpStatusCode.ServiceUnavailable);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
                return await ToFailureAsync<T>(response, ct);

            if (response.StatusCode == HttpStatusCode.NoContent || response.Content.Headers.ContentLength == 0)
                return ApiResult<T>.Success(default!, response.StatusCode);

            var value = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
            return ApiResult<T>.Success(value!, response.StatusCode);
        }
    }

    private static async Task<ApiResult<T>> ToFailureAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized && response.RequestMessage?.Headers.Authorization is not null)
            throw new ApiUnauthorizedException();

        string? detail = null;
        string? code = null;
        try
        {
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                detail = root.TryGetProperty("detail", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() : null;
                code = root.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.String ? c.GetString() : null;

                // Ошибки модели ASP.NET Core ([ApiController]) приходят в поле errors.
                if (detail is null && root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    detail = string.Join(" ", errors.EnumerateObject()
                        .SelectMany(p => p.Value.EnumerateArray().Select(v => v.GetString())));
                }
            }
        }
        catch (JsonException)
        {
            // Тело ответа не JSON — используем стандартное сообщение ниже.
        }

        detail ??= response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Требуется вход в систему.",
            HttpStatusCode.Forbidden => "Недостаточно прав для этого действия.",
            HttpStatusCode.NotFound => "Запрошенные данные не найдены.",
            HttpStatusCode.TooManyRequests => "Слишком много попыток. Подождите минуту и повторите.",
            _ => "Не удалось выполнить операцию. Попробуйте ещё раз."
        };

        return ApiResult<T>.Failure(detail, response.StatusCode, code);
    }

    private static string BuildQuery(TourSearchQuery q) => Query(
        ("search", q.Search),
        ("destination", q.Destination),
        ("minPrice", q.MinPrice?.ToString(CultureInfo.InvariantCulture)),
        ("maxPrice", q.MaxPrice?.ToString(CultureInfo.InvariantCulture)),
        ("startFrom", q.StartFrom?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        ("startTo", q.StartTo?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        ("minSeats", q.MinSeats?.ToString(CultureInfo.InvariantCulture)),
        ("includeInactive", q.IncludeInactive ? "true" : null),
        ("includePast", q.IncludePast ? "true" : null),
        ("sortBy", q.SortBy),
        ("page", q.Page.ToString(CultureInfo.InvariantCulture)),
        ("pageSize", q.PageSize.ToString(CultureInfo.InvariantCulture)));

    private static string Query(params (string Key, string? Value)[] parameters)
    {
        var parts = parameters
            .Where(p => !string.IsNullOrWhiteSpace(p.Value))
            .Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value!)}")
            .ToList();
        return parts.Count == 0 ? string.Empty : "?" + string.Join('&', parts);
    }
}
