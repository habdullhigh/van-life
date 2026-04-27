namespace vanlife_backend.Api.DTOs.Vans;

public sealed record VanDetailsDto(
    string Id,
    string Name,
    string Category,
    decimal PricePerDay,
    bool IsVisible,
    bool IsAvailable,
    IReadOnlyList<VanImageDto> Images
);
