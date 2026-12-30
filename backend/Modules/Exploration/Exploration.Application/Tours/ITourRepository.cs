using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.Tours;

public interface ITourRepository
{
    Task<Tour?> GetByIdAsync(Guid id);
    Task<List<Tour>> GetByIdsAsync(IReadOnlyCollection<Guid> ids);
    Task<List<Tour>> GetInBoundsAsync(GeoBounds bounds, Period period);
    void Add(Tour tour);
}
