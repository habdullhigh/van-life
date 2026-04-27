using Microsoft.EntityFrameworkCore;
using vanlife_backend.Api.Data;
using vanlife_backend.Api.DTOs.Seller;
using vanlife_backend.Api.DTOs.Vans;
using vanlife_backend.Api.Services.Interfaces;

namespace vanlife_backend.Api.Services;

public class SellerDashboardService(AppDbContext dbContext, ICurrentUserContext currentUserContext) : ISellerDashboardService
{
    public async Task<IReadOnlyList<VanDetailsDto>> GetSellerVansAsync(CancellationToken cancellationToken)
    {
        var sellerUuid = currentUserContext.GetSellerUuid();

        var vans = await dbContext.Vans
            .AsNoTracking()
            .Include(v => v.Images)
            .Where(v => v.SellerUuid == sellerUuid)
            .OrderBy(v => v.Name)
            .ToListAsync(cancellationToken);

        return vans
            .Select(v => new VanDetailsDto(
                v.Uuid,
                v.Name,
                v.Category,
                v.PricePerDay,
                v.IsVisible,
                v.IsVisible,
                v.Images
                    .OrderByDescending(i => i.IsDefault)
                    .ThenBy(i => i.Id)
                    .Select(i => new VanImageDto(i.Uuid, i.ImageUrl, i.IsDefault))
                    .ToList()))
            .ToList();
    }

    public async Task<VanDetailsDto> GetSellerVanByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var sellerUuid = currentUserContext.GetSellerUuid();
        var vanId = id.ToString();

        var van = await dbContext.Vans
            .AsNoTracking()
            .Include(v => v.Images)
            .SingleOrDefaultAsync(v => v.Uuid == vanId && v.SellerUuid == sellerUuid, cancellationToken);

        if (van is null)
        {
            throw new KeyNotFoundException($"Seller van '{vanId}' was not found.");
        }

        return new VanDetailsDto(
            van.Uuid,
            van.Name,
            van.Category,
            van.PricePerDay,
            van.IsVisible,
            van.IsVisible,
            van.Images
                .OrderByDescending(i => i.IsDefault)
                .ThenBy(i => i.Id)
                .Select(i => new VanImageDto(i.Uuid, i.ImageUrl, i.IsDefault))
                .ToList());
    }

    public async Task<IReadOnlyList<SellerTransactionDto>> GetSellerTransactionsAsync(
        int? durationDays,
        decimal? minPrice,
        decimal? maxPrice,
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken)
    {
        var sellerUuid = currentUserContext.GetSellerUuid();
        var query = dbContext.Transactions.AsNoTracking().Where(t => t.SellerUuid == sellerUuid);

        if (durationDays.HasValue && durationDays.Value > 0)
        {
            var from = DateTimeOffset.UtcNow.AddDays(-durationDays.Value);
            query = query.Where(t => t.CreatedAt >= from);
        }

        if (fromDate.HasValue)
        {
            var from = new DateTimeOffset(fromDate.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            query = query.Where(t => t.CreatedAt >= from);
        }

        if (toDate.HasValue)
        {
            var toExclusive = new DateTimeOffset(toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            query = query.Where(t => t.CreatedAt < toExclusive);
        }

        var transactions = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new SellerTransactionDto(
                t.Uuid,
                t.TransactionReference,
                t.BuyerUuid,
                t.BuyerEmail,
                t.CreatedAt,
                null))
            .ToListAsync(cancellationToken);

        if (minPrice.HasValue || maxPrice.HasValue)
        {
            // Price filtering is deferred until a transaction amount/line-item model is added.
            return transactions;
        }

        return transactions;
    }

    public async Task<IReadOnlyList<SellerIncomePointDto>> GetSellerIncomeGraphAsync(int year, CancellationToken cancellationToken)
    {
        var sellerUuid = currentUserContext.GetSellerUuid();
        var yearStart = new DateTimeOffset(new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var yearEnd = yearStart.AddYears(1);

        var grouped = await dbContext.Transactions
            .AsNoTracking()
            .Where(t => t.SellerUuid == sellerUuid && t.CreatedAt >= yearStart && t.CreatedAt < yearEnd)
            .GroupBy(t => t.CreatedAt.Month)
            .Select(g => new SellerIncomePointDto(
                g.Key,
                g.Count(),
                0m))
            .OrderBy(x => x.Month)
            .ToListAsync(cancellationToken);

        return grouped;
    }
}
