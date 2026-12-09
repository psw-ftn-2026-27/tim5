using Payment.Domain.Bundles;

namespace Payment.Application.Bundles;

public interface IBundleRepository
{
    Task<Bundle?> GetByIdAsync(Guid id);
    Task<List<Bundle>> GetByIdsAsync(IReadOnlyCollection<Guid> ids);
    Task<List<Bundle>> GetContainingProductAsync(Guid productId);
    void Add(Bundle bundle);
    void Remove(Bundle bundle);
}
