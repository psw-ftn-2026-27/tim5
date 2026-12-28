using Payment.Application.PlatformCommissions;
using Payment.Domain.PlatformCommissions;

namespace Payment.Application.Commissioning;

public sealed class CommissioningService
{
    private readonly IPlatformCommissionRepository _platformCommissionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CommissioningService(IPlatformCommissionRepository platformCommissionRepository, IUnitOfWork unitOfWork)
    {
        _platformCommissionRepository = platformCommissionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ChangeCommissionAsync(ChangeCommissionDto dto)
    {
        var rate = new CommissionPercentage(dto.Rate);

        var commission = await _platformCommissionRepository.GetAsync();
        if (commission is null)
        {
            commission = PlatformCommission.CreateDefault();
            _platformCommissionRepository.Add(commission);
        }

        commission.ChangeRate(rate, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }
}
