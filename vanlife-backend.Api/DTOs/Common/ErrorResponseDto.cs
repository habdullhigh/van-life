namespace vanlife_backend.Api.DTOs.Common;

public sealed record ErrorResponseDto(
    int Status,
    string Message,
    string? Detail = null
);
