using TravelAgency.Application.Interfaces;
using TravelAgency.Application.Users;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.UnitTests.Application;

public class UserApplicationServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly UserApplicationService _service;

    public UserApplicationServiceTests() => _service = new UserApplicationService(_users);

    [Fact]
    public async Task ChangeRole_PromotesUserAndRevokesRefreshToken()
    {
        var user = new User("Иван", "ivan@example.com", "pwd", UserRole.Customer);
        user.SetRefreshToken("hash", TestData.Now.AddDays(1));
        _users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var result = await _service.ChangeRoleAsync(user.Id, new ChangeUserRoleRequest("agent"), TestData.Admin());

        result.Value.Role.Should().Be("Agent");
        user.RefreshToken.Should().BeNull();
    }

    [Fact]
    public async Task ChangeRole_OfSelf_ReturnsConflict()
    {
        var admin = TestData.Admin();

        var result = await _service.ChangeRoleAsync(admin.Id, new ChangeUserRoleRequest("Customer"), admin);

        result.Error.Code.Should().Be("User.CannotChangeOwnRole");
    }

    [Theory]
    [InlineData("SuperAdmin")]
    [InlineData("42")]
    public async Task ChangeRole_WithUnknownRole_ReturnsValidationError(string role)
    {
        var result = await _service.ChangeRoleAsync(Guid.NewGuid(), new ChangeUserRoleRequest(role), TestData.Admin());

        result.Error.Code.Should().Be("User.InvalidRole");
    }
}
