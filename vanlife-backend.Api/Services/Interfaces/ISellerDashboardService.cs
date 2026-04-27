using vanlife_backend.Api.DTOs.Seller;
using vanlife_backend.Api.DTOs.Vans;

namespace vanlife_backend.Api.Services.Interfaces;

public interface ISellerDashboardService
{
    Task<IReadOnlyList<VanDetailsDto>> GetSellerVansAsync(CancellationToken cancellationToken);
    Task<VanDetailsDto> GetSellerVanByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<SellerTransactionDto>> GetSellerTransactionsAsync(int? durationDays, decimal? minPrice, decimal? maxPrice, DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken);
    Task<IReadOnlyList<SellerIncomePointDto>> GetSellerIncomeGraphAsync(int year, CancellationToken cancellationToken);
}
