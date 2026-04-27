using Microsoft.EntityFrameworkCore;
using vanlife_backend.Api.Data;
using vanlife_backend.Api.DTOs.Vans;
using vanlife_backend.Api.Services.Interfaces;

namespace vanlife_backend.Api.Services;

public class VansService(AppDbContext dbContext) : IVansService
{
    public async Task<IReadOnlyList<VanListItemDto>> GetVansAsync(string? category, decimal? maxPrice, CancellationToken cancellationToken)
    {
        var query = dbContext.Vans.AsNoTracking().Where(v => v.IsVisible);

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(v => v.Category == category);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(v => v.PricePerDay <= maxPrice.Value);
        }

        return await query
            .OrderBy(v => v.Name)
            .Select(v => new VanListItemDto(v.Uuid, v.Name, v.Category, v.PricePerDay))
            .ToListAsync(cancellationToken);
    }

    public async Task<VanDetailsDto> GetVanByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var vanId = id.ToString();
        var van = await dbContext.Vans
            .AsNoTracking()
            .Include(v => v.Images)
            .SingleOrDefaultAsync(v => v.Uuid == vanId, cancellationToken);

        if (van is null)
        {
            throw new KeyNotFoundException($"Van '{vanId}' was not found.");
        }

        var images = van.Images
            .OrderByDescending(i => i.IsDefault)
            .ThenBy(i => i.Id)
            .Select(i => new VanImageDto(i.Uuid, i.ImageUrl, i.IsDefault))
            .ToList();

        return new VanDetailsDto(
            van.Uuid,
            van.Name,
            van.Category,
            van.PricePerDay,
            van.IsVisible,
            van.IsVisible,
            images);
    }
}
