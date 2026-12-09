using Exploration.Application.TourExecutions;
using Exploration.Application.TourReviews;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourStatistics;

public sealed class TourStatisticsQueries
{
    private readonly ITourRepository _tourRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly ITourReviewReadRepository _reviewReadRepository;

    public TourStatisticsQueries(
        ITourRepository tourRepository,
        ITourExecutionRepository executionRepository,
        ITourReviewReadRepository reviewReadRepository)
    {
        _tourRepository = tourRepository;
        _executionRepository = executionRepository;
        _reviewReadRepository = reviewReadRepository;
    }

    public async Task<TourExecutionStatisticsDto> GetExecutionStatisticsAsync(Guid tourId, Guid authorId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null || tour.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }

        var executions = await _executionRepository.GetByTourAsync(tourId);
        var summary = TourExecutionStatistics.Calculate(tour, executions, DateTime.UtcNow);

        return new TourExecutionStatisticsDto(
            tour.Id,
            tour.Name,
            summary.Started,
            summary.Completed,
            summary.Abandoned,
            summary.InProgress,
            summary.AverageDuration?.TotalMinutes,
            summary.Places.Select(ToDto).ToList());
    }

    public async Task<List<MonthlyRatingDto>> GetRatingsByMonthAsync(Guid tourId, Guid authorId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null || tour.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }

        return await _reviewReadRepository.GetMonthlyAveragesAsync(tourId);
    }

    private static PlaceStatisticsDto ToDto(PlaceStatistics place)
    {
        var keyPoint = place.KeyPoint;
        return new PlaceStatisticsDto(
            keyPoint?.Id,
            keyPoint?.Name,
            keyPoint?.Order,
            keyPoint is null ? null : new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude),
            place.Reached,
            place.ReachedPercentage,
            place.AverageTimeFromPrevious?.TotalMinutes,
            place.Abandonments,
            place.IsHighlighted);
    }
}
