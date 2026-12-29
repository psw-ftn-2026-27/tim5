using Exploration.Domain.Tours;

namespace Exploration.Application.Tours;

public interface ITourRepository
{
    Task<Tour?> GetByIdAsync(Guid id);
    Task<List<Tour>> GetByIdsAsync(IReadOnlyCollection<Guid> ids);
    void Add(Tour tour);
}
