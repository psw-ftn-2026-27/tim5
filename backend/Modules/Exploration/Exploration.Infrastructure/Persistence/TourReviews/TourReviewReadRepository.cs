using Exploration.Application.TourReviewing;
using Exploration.Application.TourReviews;
using Exploration.Application.TourStatistics;
using Exploration.Application.UploadedImages;
using Exploration.Domain.TourReviews;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Exploration.Infrastructure.Persistence.TourReviews;

internal sealed class TourReviewReadRepository : ITourReviewReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourReviewReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TourReviewDto?> GetByTourAndTouristAsync(Guid tourId, Guid touristId)
    {
        return _dbContext.TourReviews
            .Where(review => review.TourId == tourId && review.TouristId == touristId)
            .Select(review => new TourReviewDto(
                review.Id,
                review.Rating.Value,
                review.Comment,
                review.ImageIds
                    .Select(imageId => new UploadedImageDto(imageId, ImageAddress.For(imageId)))
                    .ToList(),
                review.CreatedAt,
                review.CompletionPercentage,
                review.LastModifiedAt))
            .FirstOrDefaultAsync();
    }

    // Every rating from 1 to 5 is listed, with 0 for a rating no review has.
    public async Task<TourReviewStatisticsDto> GetStatisticsAsync(Guid tourId)
    {
        var countsByRating = await _dbContext.TourReviews
            .Where(review => review.TourId == tourId)
            .GroupBy(review => review.Rating.Value)
            .Select(group => new { Rating = group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Rating, group => group.Count);

        var ratingCounts = Enumerable.Range(1, 5)
            .Select(rating => new RatingCountDto(rating, countsByRating.GetValueOrDefault(rating)))
            .ToList();
        var totalCount = ratingCounts.Sum(ratingCount => ratingCount.Count);
        double? averageRating = totalCount == 0
            ? null
            : ratingCounts.Sum(ratingCount => ratingCount.Rating * ratingCount.Count) / (double)totalCount;

        return new TourReviewStatisticsDto(averageRating, totalCount, ratingCounts);
    }

    // The order is applied before the page is cut, so it holds across all of the tour's reviews.
    // The username is left empty here; it comes from Identity.
    public async Task<PageResult<PublicTourReviewDto>> GetPageAsync(Guid tourId, TourReviewSortOrder sort, int page, int pageSize)
    {
        var reviews = _dbContext.TourReviews.Where(review => review.TourId == tourId);

        var totalCount = await reviews.CountAsync();
        var items = await Sort(reviews, sort)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(review => new PublicTourReviewDto(
                review.Id,
                review.TouristId,
                null,
                review.Rating.Value,
                review.Comment,
                review.ImageIds
                    .Select(imageId => new UploadedImageDto(imageId, ImageAddress.For(imageId)))
                    .ToList(),
                review.CreatedAt,
                review.LastModifiedAt,
                review.CompletionPercentage))
            .ToListAsync();

        return new PageResult<PublicTourReviewDto>(items, totalCount);
    }

    // A review counts in the month it was first given, with its current rating; a month without reviews has no row.
    public Task<List<TourRatingDto>> GetRatingsAsync(IReadOnlyCollection<Guid> tourIds)
    {
        return _dbContext.TourReviews
            .Where(review => tourIds.Contains(review.TourId))
            .Select(review => new TourRatingDto(review.TourId, review.TouristId, review.Rating.Value))
            .ToListAsync();
    }

    public Task<List<MonthlyRatingDto>> GetMonthlyAveragesAsync(Guid tourId)
    {
        return _dbContext.TourReviews
            .Where(review => review.TourId == tourId)
            .GroupBy(review => new { review.CreatedAt.Year, review.CreatedAt.Month })
            .OrderBy(group => group.Key.Year)
            .ThenBy(group => group.Key.Month)
            .Select(group => new MonthlyRatingDto(
                group.Key.Year,
                group.Key.Month,
                group.Average(review => (double)review.Rating.Value)))
            .ToListAsync();
    }

    // Reviews with the same rating go newest first; the ID keeps the order stable across pages.
    private static IQueryable<TourReview> Sort(IQueryable<TourReview> reviews, TourReviewSortOrder sort)
    {
        return sort switch
        {
            TourReviewSortOrder.Oldest => reviews
                .OrderBy(review => review.CreatedAt)
                .ThenBy(review => review.Id),
            TourReviewSortOrder.HighestRating => reviews
                .OrderByDescending(review => review.Rating.Value)
                .ThenByDescending(review => review.CreatedAt)
                .ThenByDescending(review => review.Id),
            TourReviewSortOrder.LowestRating => reviews
                .OrderBy(review => review.Rating.Value)
                .ThenByDescending(review => review.CreatedAt)
                .ThenByDescending(review => review.Id),
            _ => reviews
                .OrderByDescending(review => review.CreatedAt)
                .ThenByDescending(review => review.Id)
        };
    }
}
