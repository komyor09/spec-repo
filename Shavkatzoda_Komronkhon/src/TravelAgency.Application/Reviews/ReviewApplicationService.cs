using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Common;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Reviews;

public sealed record CreateReviewRequest(int Rating, string? Comment);

public sealed record ReviewResponse(Guid Id, Guid TourId, string AuthorName, int Rating, string Comment, DateTime CreatedAtUtc);

public sealed record ReviewEligibilityResponse(bool CanReview, string? Reason);

public interface IReviewApplicationService
{
    Task<Result<PagedResult<ReviewResponse>>> GetForTourAsync(Guid tourId, int? page, int? pageSize, CancellationToken ct = default);
    Task<Result<ReviewEligibilityResponse>> CheckEligibilityAsync(Guid tourId, RequestingUser user, CancellationToken ct = default);
    Task<Result<ReviewResponse>> AddAsync(Guid tourId, CreateReviewRequest request, RequestingUser user, CancellationToken ct = default);
}

public sealed class ReviewApplicationService(
    ITourRepository tourRepository,
    IBookingRepository bookingRepository,
    IReviewRepository reviewRepository,
    TimeProvider timeProvider) : IReviewApplicationService
{
    public async Task<Result<PagedResult<ReviewResponse>>> GetForTourAsync(
        Guid tourId,
        int? page,
        int? pageSize,
        CancellationToken ct = default)
    {
        var tour = await tourRepository.GetByIdAsync(tourId, ct);
        if (tour is null)
            return TourNotFound(tourId);

        var (p, size) = Paging.Normalize(page, pageSize);
        var reviews = await reviewRepository.GetByTourAsync(tourId, p, size, ct);
        return reviews.Map(ToResponse);
    }

    public async Task<Result<ReviewEligibilityResponse>> CheckEligibilityAsync(
        Guid tourId,
        RequestingUser user,
        CancellationToken ct = default)
    {
        var tour = await tourRepository.GetByIdAsync(tourId, ct);
        if (tour is null)
            return TourNotFound(tourId);

        var error = await GetIneligibilityReasonAsync(tourId, user, ct);
        return new ReviewEligibilityResponse(error is null, error?.Description);
    }

    public async Task<Result<ReviewResponse>> AddAsync(
        Guid tourId,
        CreateReviewRequest request,
        RequestingUser user,
        CancellationToken ct = default)
    {
        var tour = await tourRepository.GetByIdAsync(tourId, ct);
        if (tour is null)
            return TourNotFound(tourId);

        var ineligible = await GetIneligibilityReasonAsync(tourId, user, ct);
        if (ineligible is not null)
            return ineligible;

        var reviewResult = Review.Create(
            tourId,
            user.Id,
            user.FullName,
            request.Rating,
            request.Comment,
            timeProvider.GetUtcNow().UtcDateTime);

        if (reviewResult.IsFailure)
            return reviewResult.Error;

        var review = reviewResult.Value;
        tour.AddRating(review.Rating);

        try
        {
            await reviewRepository.AddAsync(review, ct);
            await tourRepository.UpdateAsync(tour, ct);
        }
        catch (ConcurrencyConflictException)
        {
            return Error.Conflict("Review.ConcurrencyConflict", "Не удалось сохранить отзыв из-за параллельного изменения. Повторите попытку.");
        }

        return ToResponse(review);
    }

    private async Task<Error?> GetIneligibilityReasonAsync(Guid tourId, RequestingUser user, CancellationToken ct)
    {
        if (await reviewRepository.ExistsAsync(tourId, user.Id, ct))
            return Error.Conflict("Review.AlreadyExists", "Вы уже оставили отзыв об этом туре.");

        if (!await bookingRepository.HasConfirmedBookingAsync(tourId, user.Id, user.Email, ct))
            return Error.Forbidden("Review.NoConfirmedBooking", "Оставить отзыв могут только туристы с подтверждённой бронью этого тура.");

        return null;
    }

    private static Error TourNotFound(Guid id) => Error.NotFound("Tour.NotFound", $"Тур с ID '{id}' не найден.");

    private static ReviewResponse ToResponse(Review r) =>
        new(r.Id, r.TourId, r.AuthorName, r.Rating, r.Comment, r.CreatedAtUtc);
}
