using Exploration.Application.TourExecutions;
using Exploration.Application.TouristPositions;
using Exploration.Application.TourReviews;
using Exploration.Application.Tours;
using Exploration.Contracts;

namespace Exploration.Application;

public sealed class ExplorationApi : IExplorationApi
{
    private readonly ITouristPositionReadRepository _positionReadRepository;
    private readonly ITourReadRepository _tourReadRepository;
    private readonly ITourExecutionReadRepository _executionReadRepository;
    private readonly ITourReviewReadRepository _reviewReadRepository;

    public ExplorationApi(
        ITouristPositionReadRepository positionReadRepository,
        ITourReadRepository tourReadRepository,
        ITourExecutionReadRepository executionReadRepository,
        ITourReviewReadRepository reviewReadRepository)
    {
        _positionReadRepository = positionReadRepository;
        _tourReadRepository = tourReadRepository;
        _executionReadRepository = executionReadRepository;
        _reviewReadRepository = reviewReadRepository;
    }

    public async Task<UserPositionDto?> GetCurrentPositionAsync(Guid userId)
    {
        var position = await _positionReadRepository.GetByUserAsync(userId);
        if (position is null)
        {
            return null;
        }

        return new UserPositionDto(position.Latitude, position.Longitude, position.MarkedAt);
    }

    public async Task<IReadOnlyCollection<Guid>> GetPublishedAsync(IReadOnlyCollection<Guid> tourIds)
    {
        if (tourIds.Count == 0)
        {
            return [];
        }

        return await _tourReadRepository.GetPublishedIdsAsync(tourIds);
    }

    public async Task<IReadOnlyCollection<Guid>> GetUnavailableToursAsync(IReadOnlyCollection<Guid> tourIds)
    {
        if (tourIds.Count == 0)
        {
            return [];
        }

        return await _tourReadRepository.GetArchivedIdsAsync(tourIds);
    }

    public async Task<IReadOnlyDictionary<Guid, TourStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> tourIds)
    {
        if (tourIds.Count == 0)
        {
            return new Dictionary<Guid, TourStartLocation>();
        }

        var startLocations = await _tourReadRepository.GetStartLocationsAsync(tourIds);
        return startLocations.ToDictionary(startLocation => startLocation.TourId);
    }

    public async Task<IReadOnlyList<TourUsageDto>> GetTourUsageAsync(IReadOnlyCollection<Guid> tourIds)
    {
        if (tourIds.Count == 0)
        {
            return [];
        }

        var startedTours = await _executionReadRepository.GetStartedAsync(tourIds);
        var ratings = await _reviewReadRepository.GetRatingsAsync(tourIds);

        // A review can be written only after starting the tour, so every rating belongs to a started tour.
        return startedTours
            .Select(started => new TourUsageDto(
                started.TourId,
                started.TouristId,
                started.Completed,
                ratings.SingleOrDefault(rating => rating.TourId == started.TourId && rating.TouristId == started.TouristId)?.Rating))
            .ToList();
    }
}
