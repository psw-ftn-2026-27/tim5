namespace Exploration.Application.TourAuthoring;

public interface ITourAuthoringReadRepository
{
    Task<List<TourWithIndicatorsDto>> GetByAuthorAsync(Guid authorId);
    Task<TourWithKeyPointsDto?> GetOwnedWithKeyPointsAsync(Guid tourId, Guid authorId);
}
