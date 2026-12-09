using Exploration.Application.TourReviewing;
using Exploration.Application.TourReviews;
using Exploration.Application.UploadedImages;
using Microsoft.EntityFrameworkCore;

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
}
