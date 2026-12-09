using Payment.Domain.Bundles;

namespace Payment.Application.Bundles;

public interface IBundleRepository
{
    Task<Bundle?> GetByIdAsync(Guid id);
    void Add(Bundle bundle);
    void Remove(Bundle bundle);
}
