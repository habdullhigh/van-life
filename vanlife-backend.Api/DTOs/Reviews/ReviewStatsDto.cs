namespace vanlife_backend.Api.DTOs.Reviews;

public sealed record ReviewStatsDto(
    int TotalReviews,
    double PositivePercent,
    double NeutralPercent,
    double NegativePercent,
    double? AverageRating
);
