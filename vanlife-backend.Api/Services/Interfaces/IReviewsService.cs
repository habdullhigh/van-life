using vanlife_backend.Api.DTOs.Reviews;

namespace vanlife_backend.Api.Services.Interfaces;

public interface IReviewsService
{
    Task<IReadOnlyList<ReviewDto>> GetUserReviewsAsync(Guid userId, string? reviewType, DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken);
    Task<ReviewStatsDto> GetUserReviewStatsAsync(Guid userId, DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken);
}
