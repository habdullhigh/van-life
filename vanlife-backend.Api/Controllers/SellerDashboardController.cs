using Microsoft.AspNetCore.Mvc;
using vanlife_backend.Api.Services.Interfaces;

namespace vanlife_backend.Api.Controllers;

[ApiController]
[Route("api/seller")]
public class SellerDashboardController(ISellerDashboardService sellerDashboardService) : ControllerBase
{
    [HttpGet("vans")]
    public async Task<IActionResult> GetSellerVans(CancellationToken cancellationToken)
    {
        var vans = await sellerDashboardService.GetSellerVansAsync(cancellationToken);
        return Ok(vans);
    }

    [HttpGet("vans/{id:guid}")]
    public async Task<IActionResult> GetSellerVanById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var van = await sellerDashboardService.GetSellerVanByIdAsync(id, cancellationToken);
        return Ok(van);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] int? duration,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken cancellationToken)
    {
        var transactions = await sellerDashboardService.GetSellerTransactionsAsync(
            duration,
            minPrice,
            maxPrice,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(transactions);
    }

    [HttpGet("income/graph")]
    public async Task<IActionResult> GetIncomeGraph([FromQuery] int year, CancellationToken cancellationToken)
    {
        if (year < 2000 || year > 2200)
        {
            return BadRequest("Year must be between 2000 and 2200.");
        }

        var points = await sellerDashboardService.GetSellerIncomeGraphAsync(year, cancellationToken);
        return Ok(points);
    }
}
