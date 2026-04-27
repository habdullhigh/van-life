using vanlife_backend.Api.DTOs.Vans;

namespace vanlife_backend.Api.Services.Interfaces;

public interface IVansService
{
    Task<IReadOnlyList<VanListItemDto>> GetVansAsync(string? category, decimal? maxPrice, CancellationToken cancellationToken);
    Task<VanDetailsDto> GetVanByIdAsync(Guid id, CancellationToken cancellationToken);
}
