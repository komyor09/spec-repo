using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelAgency.Api.Extensions;
using TravelAgency.Application.Common;
using TravelAgency.Application.Reviews;
using TravelAgency.Application.Tours;

namespace TravelAgency.Api.Controllers;

[ApiVersion(1.0)]
public sealed class ToursController(
    ITourApplicationService tourService,
    IReviewApplicationService reviewService) : ApiControllerBase
{
    /// <summary>Поиск туров с фильтрами, сортировкой и пагинацией.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<TourResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] TourQuery query, CancellationToken ct) =>
        FromResult(await tourService.SearchAsync(query, User.IsStaff(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TourResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        FromResult(await tourService.GetByIdAsync(id, User.IsStaff(), ct));

    /// <summary>Список направлений активных туров (для фильтров).</summary>
    [HttpGet("destinations")]
    [ProducesResponseType<IReadOnlyList<string>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDestinations(CancellationToken ct) =>
        Ok(await tourService.GetDestinationsAsync(ct));

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [ProducesResponseType<TourResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTourRequest request, CancellationToken ct)
    {
        var result = await tourService.CreateAsync(request, ct);
        if (result.IsFailure)
            return Problem(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id, version = "1" }, result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [ProducesResponseType<TourResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTourRequest request, CancellationToken ct) =>
        FromResult(await tourService.UpdateAsync(id, request, ct));

    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [ProducesResponseType<TourResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct) =>
        FromResult(await tourService.SetActiveAsync(id, isActive: true, ct));

    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [ProducesResponseType<TourResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct) =>
        FromResult(await tourService.SetActiveAsync(id, isActive: false, ct));

    [HttpGet("{id:guid}/reviews")]
    [ProducesResponseType<PagedResult<ReviewResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReviews(Guid id, [FromQuery] int? page, [FromQuery] int? pageSize, CancellationToken ct) =>
        FromResult(await reviewService.GetForTourAsync(id, page, pageSize, ct));

    /// <summary>Может ли текущий пользователь оставить отзыв (нужна подтверждённая бронь).</summary>
    [HttpGet("{id:guid}/reviews/eligibility")]
    [Authorize]
    [ProducesResponseType<ReviewEligibilityResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReviewEligibility(Guid id, CancellationToken ct) =>
        FromResult(await reviewService.CheckEligibilityAsync(id, CurrentUser, ct));

    [HttpPost("{id:guid}/reviews")]
    [Authorize]
    [ProducesResponseType<ReviewResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddReview(Guid id, [FromBody] CreateReviewRequest request, CancellationToken ct) =>
        FromResult(await reviewService.AddAsync(id, request, CurrentUser, ct));
}
