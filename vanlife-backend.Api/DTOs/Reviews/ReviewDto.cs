namespace vanlife_backend.Api.DTOs.Reviews;

public sealed record ReviewDto(
    string Id,
    string VanId,
    int? Rating,
    string? Comment,
    string ReviewerId,
    string? RevieweeId,
    string? TransactionReference,
    DateTimeOffset CreatedAt
);
