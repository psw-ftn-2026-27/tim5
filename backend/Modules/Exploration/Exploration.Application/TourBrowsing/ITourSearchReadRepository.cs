using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Shared.Domain;

namespace Exploration.Application.TourBrowsing;

public interface ITourSearchReadRepository
{
    Task<PageResult<TourDto>> GetPublishedAsync(TourSearchCriteriaDto criteria, int page, int pageSize);

    Task<List<Guid>> GetPublishedIdsAsync(TourSearchCriteriaDto criteria, SearchArea? area);

    Task<List<TourDto>> GetByIdsAsync(IReadOnlyCollection<Guid> tourIds);
}
