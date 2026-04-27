using Microsoft.AspNetCore.Mvc;
using vanlife_backend.Api.Services.Interfaces;

namespace vanlife_backend.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController(IReviewsService reviewsService) : ControllerBase
{
    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetUserReviews(
        [FromRoute] Guid userId,
        [FromQuery] string? reviewType,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken cancellationToken)
    {
        var reviews = await reviewsService.GetUserReviewsAsync(userId, reviewType, fromDate, toDate, cancellationToken);
        return Ok(reviews);
    }

    [HttpGet("user/{userId:guid}/stats")]
    public async Task<IActionResult> GetUserReviewStats(
        [FromRoute] Guid userId,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken cancellationToken)
    {
        var stats = await reviewsService.GetUserReviewStatsAsync(userId, fromDate, toDate, cancellationToken);
        return Ok(stats);
    }
}
