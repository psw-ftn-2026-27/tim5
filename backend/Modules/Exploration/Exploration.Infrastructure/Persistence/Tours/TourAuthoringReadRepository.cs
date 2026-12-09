using Exploration.Application.TourAuthoring;
using Exploration.Application.Tours;
using Exploration.Application.UploadedImages;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Tours;

internal sealed class TourAuthoringReadRepository : ITourAuthoringReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourAuthoringReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Every execution of the tour counts in the total, only completed ones in the completion percentage.
    // The average rating covers all of the tour's reviews.
    // A draft tour has no indicator, a tour without executions has no percentage, and a tour without reviews no average.
    public Task<List<TourWithIndicatorsDto>> GetByAuthorAsync(Guid authorId)
    {
        return _dbContext.Tours
            .Where(tour => tour.AuthorId == authorId)
            .Select(tour => new TourWithIndicatorsDto(
                tour.Id,
                tour.AuthorId,
                tour.Name,
                tour.Description,
                tour.Difficulty,
                tour.Tags,
                tour.Status,
                tour.PublishedAt,
                tour.ArchivedAt,
                tour.RecommendedGroupSize == null
                    ? null
                    : new GroupSizeDto(tour.RecommendedGroupSize.Min, tour.RecommendedGroupSize.Max),
                tour.TransportTimes
                    .Select(time => new TransportTimeDto(time.Transport, time.Minutes))
                    .ToList(),
                tour.Status == TourStatus.Draft
                    ? null
                    : _dbContext.TourExecutions.Count(execution => execution.TourId == tour.Id),
                tour.Status == TourStatus.Draft || !_dbContext.TourExecutions.Any(execution => execution.TourId == tour.Id)
                    ? null
                    : _dbContext.TourExecutions.Count(execution => execution.TourId == tour.Id && execution.Status == TourExecutionStatus.Completed) * 100.0
                        / _dbContext.TourExecutions.Count(execution => execution.TourId == tour.Id),
                tour.Status == TourStatus.Draft
                    ? null
                    : _dbContext.TourReviews
                        .Where(review => review.TourId == tour.Id)
                        .Average(review => (double?)review.Rating.Value)))
            .ToListAsync();
    }

    public Task<TourWithKeyPointsDto?> GetOwnedWithKeyPointsAsync(Guid tourId, Guid authorId)
    {
        return _dbContext.Tours
            .Where(tour => tour.Id == tourId && tour.AuthorId == authorId)
            .Select(tour => new TourWithKeyPointsDto(
                tour.Id,
                tour.Name,
                tour.Status,
                tour.LengthInKm,
                tour.KeyPoints
                    .OrderBy(keyPoint => keyPoint.Order)
                    .Select(keyPoint => new KeyPointDto(
                        keyPoint.Id,
                        keyPoint.Name,
                        keyPoint.Description,
                        keyPoint.ImageId,
                        ImageAddress.For(keyPoint.ImageId),
                        keyPoint.Secret,
                        keyPoint.IsPublic,
                        keyPoint.Order,
                        new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude)))
                    .ToList()))
            .FirstOrDefaultAsync();
    }
}
