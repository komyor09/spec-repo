using TravelAgency.Domain.Common;

namespace TravelAgency.Domain.Entities;

public sealed class Review : BaseEntity
{
    public const int MinRating = 1;
    public const int MaxRating = 5;
    public const int CommentMaxLength = 1000;

    private Review() { }

    public Guid TourId { get; private set; }
    public Guid UserId { get; private set; }
    public string AuthorName { get; private set; } = string.Empty;
    public int Rating { get; private set; }
    public string Comment { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public static Result<Review> Create(Guid tourId, Guid userId, string authorName, int rating, string? comment, DateTime utcNow)
    {
        if (rating is < MinRating or > MaxRating)
            return Error.Validation("Review.InvalidRating", $"Оценка должна быть от {MinRating} до {MaxRating}.");

        var trimmedComment = comment?.Trim() ?? string.Empty;
        if (trimmedComment.Length > CommentMaxLength)
            return Error.Validation("Review.CommentTooLong", $"Комментарий не должен превышать {CommentMaxLength} символов.");

        return new Review
        {
            TourId = tourId,
            UserId = userId,
            AuthorName = string.IsNullOrWhiteSpace(authorName) ? "Турист" : authorName.Trim(),
            Rating = rating,
            Comment = trimmedComment,
            CreatedAtUtc = utcNow
        };
    }
}
