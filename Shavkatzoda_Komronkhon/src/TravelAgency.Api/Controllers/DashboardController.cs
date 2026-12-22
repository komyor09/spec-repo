using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelAgency.Api.Extensions;
using TravelAgency.Application.Dashboard;

namespace TravelAgency.Api.Controllers;

[ApiVersion(1.0)]
[Authorize(Policy = AuthorizationPolicies.Staff)]
public sealed class DashboardController(IDashboardApplicationService dashboardService) : ApiControllerBase
{
    /// <summary>Сводная статистика продаж для панели управления.</summary>
    [HttpGet]
    [ProducesResponseType<BookingStatistics>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken ct) =>
        Ok(await dashboardService.GetStatisticsAsync(ct));
}
