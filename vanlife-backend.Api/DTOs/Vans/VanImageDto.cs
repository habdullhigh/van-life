namespace vanlife_backend.Api.DTOs.Vans;

public sealed record VanImageDto(
    string Id,
    string ImageUrl,
    bool IsDefault
);
