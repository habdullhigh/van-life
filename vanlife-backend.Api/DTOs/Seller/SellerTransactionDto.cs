namespace vanlife_backend.Api.DTOs.Seller;

public sealed record SellerTransactionDto(
    string Id,
    string TransactionReference,
    string BuyerUuid,
    string BuyerEmail,
    DateTimeOffset CreatedAt,
    decimal? Amount
);
