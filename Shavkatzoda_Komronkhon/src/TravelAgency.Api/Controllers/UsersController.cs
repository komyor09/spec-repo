using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelAgency.Api.Extensions;
using TravelAgency.Application.Common;
using TravelAgency.Application.Users;

namespace TravelAgency.Api.Controllers;

[ApiVersion(1.0)]
[Authorize(Policy = AuthorizationPolicies.Admin)]
public sealed class UsersController(IUserApplicationService userService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<UserResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] string? search, [FromQuery] int? page, [FromQuery] int? pageSize, CancellationToken ct) =>
        Ok(await userService.SearchAsync(search, page, pageSize, ct));

    [HttpPut("{id:guid}/role")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeRole(Guid id, [FromBody] ChangeUserRoleRequest request, CancellationToken ct) =>
        FromResult(await userService.ChangeRoleAsync(id, request, CurrentUser, ct));
}
