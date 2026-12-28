using Payment.Application.PlatformCommissions;
using Payment.Domain.PlatformCommissions;

namespace Payment.Application.Commissioning;

public sealed class CommissioningQueries
{
    private readonly IPlatformCommissionRepository _platformCommissionRepository;

    public CommissioningQueries(IPlatformCommissionRepository platformCommissionRepository)
    {
        _platformCommissionRepository = platformCommissionRepository;
    }

    public async Task<CommissionDto> GetCommissionAsync()
    {
        var commission = await _platformCommissionRepository.GetAsync() ?? PlatformCommission.CreateDefault();

        return new CommissionDto(commission.Rate.Value, commission.EffectiveFrom);
    }
}
