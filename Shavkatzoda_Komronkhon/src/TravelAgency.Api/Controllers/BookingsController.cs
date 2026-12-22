using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelAgency.Api.Extensions;
using TravelAgency.Application.Bookings;
using TravelAgency.Application.Common;

namespace TravelAgency.Api.Controllers;

[ApiVersion(1.0)]
[Authorize]
public sealed class BookingsController(IBookingApplicationService bookingService) : ApiControllerBase
{
    /// <summary>Создание брони. Клиент бронирует на свой аккаунт, сотрудник — на любой Email.</summary>
    [HttpPost]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request, CancellationToken ct)
    {
        var result = await bookingService.CreateBookingAsync(request, CurrentUser, ct);
        if (result.IsFailure)
            return Problem(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id, version = "1" }, result.Value);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        FromResult(await bookingService.GetByIdAsync(id, CurrentUser, ct));

    /// <summary>Брони текущего пользователя.</summary>
    [HttpGet("my")]
    [ProducesResponseType<IReadOnlyList<BookingResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMy(CancellationToken ct) =>
        Ok(await bookingService.GetMyBookingsAsync(CurrentUser, ct));

    /// <summary>Все брони с фильтрами (для сотрудников агентства).</summary>
    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [ProducesResponseType<PagedResult<BookingResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] BookingQuery query, CancellationToken ct) =>
        FromResult(await bookingService.SearchAsync(query, ct));

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct) =>
        FromResult(await bookingService.CancelAsync(id, CurrentUser, ct));

    [HttpPost("{id:guid}/confirm")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken ct) =>
        FromResult(await bookingService.ConfirmAsync(id, ct));
}
