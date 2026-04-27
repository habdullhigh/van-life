using Microsoft.AspNetCore.Mvc;
using vanlife_backend.Api.Services.Interfaces;

namespace vanlife_backend.Api.Controllers;

[ApiController]
[Route("api/vans")]
public class VansController(IVansService vansService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? category, [FromQuery] decimal? maxPrice, CancellationToken cancellationToken)
    {
        var vans = await vansService.GetVansAsync(category, maxPrice, cancellationToken);
        return Ok(vans);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var van = await vansService.GetVanByIdAsync(id, cancellationToken);
        return Ok(van);
    }
}
