namespace vanlife_backend.Api.DTOs.Vans;

public sealed record VanListItemDto(
    string Id,
    string Name,
    string Category,
    decimal PricePerDay
);
