using TravelAgency.Domain.Common;

namespace TravelAgency.Domain.Entities;

public sealed class Tour : BaseEntity
{
    public const int TitleMaxLength = 200;
    public const int DestinationMaxLength = 150;
    public const int DescriptionMaxLength = 4000;
    public const int ImageUrlMaxLength = 500;

    private Tour() { }

    public string Title { get; private set; } = string.Empty;
    public string Destination { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? ImageUrl { get; private set; }
    public decimal Price { get; private set; }
    public int AvailableSeats { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public bool IsActive { get; private set; }
    public double AverageRating { get; private set; }
    public int ReviewsCount { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public int DurationDays => Math.Max(1, (int)Math.Ceiling((EndDate - StartDate).TotalDays));

    public static Result<Tour> Create(
        string title,
        string destination,
        decimal price,
        int availableSeats,
        DateTime startDate,
        DateTime endDate,
        string? description = null,
        string? imageUrl = null)
    {
        var validation = Validate(title, destination, description, imageUrl, price, availableSeats, startDate, endDate);
        if (validation.IsFailure)
            return validation.Error;

        return new Tour
        {
            Title = title.Trim(),
            Destination = destination.Trim(),
            Description = description?.Trim() ?? string.Empty,
            ImageUrl = NormalizeImageUrl(imageUrl),
            Price = price,
            AvailableSeats = availableSeats,
            StartDate = startDate,
            EndDate = endDate,
            IsActive = true
        };
    }

    public Result Update(
        string title,
        string destination,
        decimal price,
        int availableSeats,
        DateTime startDate,
        DateTime endDate,
        string? description,
        string? imageUrl)
    {
        var validation = Validate(title, destination, description, imageUrl, price, availableSeats, startDate, endDate);
        if (validation.IsFailure)
            return validation;

        Title = title.Trim();
        Destination = destination.Trim();
        Description = description?.Trim() ?? string.Empty;
        ImageUrl = NormalizeImageUrl(imageUrl);
        Price = price;
        AvailableSeats = availableSeats;
        StartDate = startDate;
        EndDate = endDate;
        return Result.Success();
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public bool HasStarted(DateTime utcNow) => StartDate <= utcNow;

    public Result ReserveSeats(int count)
    {
        if (!IsActive)
            return Error.Conflict("Tour.Inactive", "Этот тур закрыт для бронирования.");

        if (count <= 0)
            return Error.Validation("Tour.InvalidSeatCount", "Количество бронируемых мест должно быть больше нуля.");

        if (AvailableSeats < count)
            return Error.Conflict(
                "Tour.NotEnoughSeats",
                $"Недостаточно свободных мест. Запрошено: {count}, доступно: {AvailableSeats}.");

        AvailableSeats -= count;
        return Result.Success();
    }

    public Result ReleaseSeats(int count)
    {
        if (count <= 0)
            return Error.Validation("Tour.InvalidSeatCount", "Количество возвращаемых мест должно быть больше нуля.");

        AvailableSeats += count;
        return Result.Success();
    }

    /// <summary>Учитывает новую оценку в денормализованном рейтинге тура.</summary>
    public void AddRating(int rating)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rating, Review.MinRating);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rating, Review.MaxRating);

        AverageRating = (AverageRating * ReviewsCount + rating) / (ReviewsCount + 1);
        ReviewsCount++;
    }

    private static Result Validate(
        string? title,
        string? destination,
        string? description,
        string? imageUrl,
        decimal price,
        int availableSeats,
        DateTime startDate,
        DateTime endDate)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > TitleMaxLength)
            return Error.Validation("Tour.InvalidTitle", $"Название тура обязательно и не длиннее {TitleMaxLength} символов.");

        if (string.IsNullOrWhiteSpace(destination) || destination.Trim().Length > DestinationMaxLength)
            return Error.Validation("Tour.InvalidDestination", $"Направление обязательно и не длиннее {DestinationMaxLength} символов.");

        if (description is not null && description.Trim().Length > DescriptionMaxLength)
            return Error.Validation("Tour.InvalidDescription", $"Описание не должно превышать {DescriptionMaxLength} символов.");

        if (!string.IsNullOrWhiteSpace(imageUrl) && !IsValidImageUrl(imageUrl))
            return Error.Validation("Tour.InvalidImageUrl", "Ссылка на изображение должна быть абсолютным http(s)-адресом.");

        if (price <= 0)
            return Error.Validation("Tour.InvalidPrice", "Цена тура должна быть больше нуля.");

        if (availableSeats < 0)
            return Error.Validation("Tour.InvalidSeats", "Количество мест не может быть отрицательным.");

        if (startDate >= endDate)
            return Error.Validation("Tour.InvalidDates", "Дата начала тура должна быть раньше даты окончания.");

        return Result.Success();
    }

    private static bool IsValidImageUrl(string imageUrl) =>
        imageUrl.Trim().Length <= ImageUrlMaxLength
        && Uri.TryCreate(imageUrl.Trim(), UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    private static string? NormalizeImageUrl(string? imageUrl) =>
        string.IsNullOrWhiteSpace(imageUrl) ? null : imageUrl.Trim();
}
