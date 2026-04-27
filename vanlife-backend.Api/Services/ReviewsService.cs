using Microsoft.EntityFrameworkCore;
using vanlife_backend.Api.Data;
using vanlife_backend.Api.DTOs.Reviews;
using vanlife_backend.Api.Services.Interfaces;

namespace vanlife_backend.Api.Services;

public class ReviewsService(AppDbContext dbContext) : IReviewsService
{
    public async Task<IReadOnlyList<ReviewDto>> GetUserReviewsAsync(Guid userId, string? reviewType, DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken)
    {
        var userUuid = userId.ToString();
        var normalizedType = reviewType?.Trim().ToLowerInvariant();

        var query = dbContext.Reviews.AsNoTracking();

        query = normalizedType switch
        {
            "written" => query.Where(r => r.ReviewerUuid == userUuid),
            "received" => query.Where(r => r.RevieweeUuid == userUuid),
            null or "" => query.Where(r => r.ReviewerUuid == userUuid || r.RevieweeUuid == userUuid),
            _ => throw new ArgumentException("reviewType must be 'written' or 'received'.")
        };

        if (fromDate.HasValue)
        {
            var from = new DateTimeOffset(fromDate.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            query = query.Where(r => r.CreatedAt >= from);
        }

        if (toDate.HasValue)
        {
            var toExclusive = new DateTimeOffset(toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            query = query.Where(r => r.CreatedAt < toExclusive);
        }

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(
                r.Uuid,
                r.VanUuid,
                r.Rating,
                r.Comment,
                r.ReviewerUuid,
                r.RevieweeUuid,
                r.TransactionRef,
                r.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<ReviewStatsDto> GetUserReviewStatsAsync(Guid userId, DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken)
    {
        var userUuid = userId.ToString();
        var query = dbContext.Reviews
            .AsNoTracking()
            .Where(r => r.ReviewerUuid == userUuid || r.RevieweeUuid == userUuid);

        if (fromDate.HasValue)
        {
            var from = new DateTimeOffset(fromDate.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            query = query.Where(r => r.CreatedAt >= from);
        }

        if (toDate.HasValue)
        {
            var toExclusive = new DateTimeOffset(toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            query = query.Where(r => r.CreatedAt < toExclusive);
        }

        var ratings = await query
            .Where(r => r.Rating.HasValue)
            .Select(r => r.Rating!.Value)
            .ToListAsync(cancellationToken);

        var total = ratings.Count;
        if (total == 0)
        {
            return new ReviewStatsDto(0, 0, 0, 0, null);
        }

        var positive = ratings.Count(r => r >= 4);
        var neutral = ratings.Count(r => r == 3);
        var negative = ratings.Count(r => r <= 2);
        var average = ratings.Average();

        return new ReviewStatsDto(
            total,
            Math.Round((positive * 100d) / total, 2),
            Math.Round((neutral * 100d) / total, 2),
            Math.Round((negative * 100d) / total, 2),
            Math.Round(average, 2));
    }
}
