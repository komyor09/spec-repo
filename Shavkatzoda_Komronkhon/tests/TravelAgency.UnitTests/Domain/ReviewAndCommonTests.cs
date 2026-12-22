using TravelAgency.Domain.Common;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.UnitTests.Domain;

public class ReviewTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Create_WithRatingOutOfRange_ReturnsError(int rating)
    {
        var result = Review.Create(Guid.NewGuid(), Guid.NewGuid(), "Иван", rating, "ok", TestData.Now);

        result.Error.Code.Should().Be("Review.InvalidRating");
    }

    [Fact]
    public void Create_WithTooLongComment_ReturnsError()
    {
        var result = Review.Create(Guid.NewGuid(), Guid.NewGuid(), "Иван", 5, new string('x', Review.CommentMaxLength + 1), TestData.Now);

        result.Error.Code.Should().Be("Review.CommentTooLong");
    }

    [Fact]
    public void Create_WithValidData_TrimsComment()
    {
        var result = Review.Create(Guid.NewGuid(), Guid.NewGuid(), "  ", 4, "  Отлично!  ", TestData.Now);

        result.IsSuccess.Should().BeTrue();
        result.Value.Comment.Should().Be("Отлично!");
        result.Value.AuthorName.Should().Be("Турист");
    }
}

public class EmailAddressTests
{
    [Theory]
    [InlineData("user@example.com", true)]
    [InlineData("  User@Example.COM ", true)]
    [InlineData("user@example", false)]
    [InlineData("user example.com", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_ChecksFormat(string? email, bool expected) =>
        EmailAddress.IsValid(email).Should().Be(expected);

    [Fact]
    public void Normalize_TrimsAndLowercases() =>
        EmailAddress.Normalize("  User@Example.COM ").Should().Be("user@example.com");
}

public class ResultTests
{
    [Fact]
    public void Value_OnFailure_Throws()
    {
        Result<int> result = Error.Validation("X", "y");

        var act = () => result.Value;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ImplicitConversion_FromValue_IsSuccess()
    {
        Result<string> result = "ok";

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("ok");
    }
}

public class UserTests
{
    [Fact]
    public void Constructor_NormalizesEmail()
    {
        var user = new User(" Иван ", " Ivan@Mail.RU ", "hash", UserRole.Customer);

        user.Email.Should().Be("ivan@mail.ru");
        user.FullName.Should().Be("Иван");
    }

    [Fact]
    public void RevokeRefreshToken_ClearsToken()
    {
        var user = new User("Иван", "ivan@mail.ru", "hash", UserRole.Customer);
        user.SetRefreshToken("hash", TestData.Now.AddDays(1));

        user.RevokeRefreshToken();

        user.RefreshToken.Should().BeNull();
        user.RefreshTokenExpiryTimeUtc.Should().BeNull();
    }
}
