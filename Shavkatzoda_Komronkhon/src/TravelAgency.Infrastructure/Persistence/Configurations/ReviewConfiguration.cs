using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Infrastructure.Persistence.Configurations;

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.AuthorName).IsRequired().HasMaxLength(150);
        builder.Property(r => r.Comment).IsRequired().HasMaxLength(Review.CommentMaxLength);
        builder.Property(r => r.Rating).IsRequired();

        builder.HasOne<Tour>()
            .WithMany()
            .HasForeignKey(r => r.TourId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Один отзыв от пользователя на тур.
        builder.HasIndex(r => new { r.TourId, r.UserId }).IsUnique();
        builder.HasIndex(r => new { r.TourId, r.CreatedAtUtc });

        builder.ToTable(t => t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5"));
    }
}
