namespace vanlife_backend.Api.DTOs.Seller;

public sealed record SellerIncomePointDto(
    int Month,
    int TotalTransactions,
    decimal TotalIncome
);
