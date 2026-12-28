using Payment.Domain.PlatformCommissions;

namespace Payment.Application.PlatformCommissions;

public interface IPlatformCommissionRepository
{
    Task<PlatformCommission?> GetAsync();
    void Add(PlatformCommission commission);
}
