using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Infrastructure.Persistence.Configurations;

public sealed class TourConfiguration : IEntityTypeConfiguration<Tour>
{
    public void Configure(EntityTypeBuilder<Tour> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).IsRequired().HasMaxLength(Tour.TitleMaxLength);
        builder.Property(t => t.Destination).IsRequired().HasMaxLength(Tour.DestinationMaxLength);
        builder.Property(t => t.Description).IsRequired().HasMaxLength(Tour.DescriptionMaxLength).HasDefaultValue(string.Empty);
        builder.Property(t => t.ImageUrl).HasMaxLength(Tour.ImageUrlMaxLength);
        builder.Property(t => t.Price).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(t => t.AvailableSeats).IsRequired();
        builder.Property(t => t.StartDate).IsRequired();
        builder.Property(t => t.EndDate).IsRequired();
        builder.Property(t => t.IsActive).IsRequired();
        builder.Property(t => t.AverageRating).HasDefaultValue(0d);
        builder.Property(t => t.ReviewsCount).HasDefaultValue(0);
        builder.Property(t => t.RowVersion).IsRowVersion();

        builder.Ignore(t => t.DurationDays);

        builder.HasIndex(t => t.Destination);
        builder.HasIndex(t => new { t.IsActive, t.StartDate });
    }
}
