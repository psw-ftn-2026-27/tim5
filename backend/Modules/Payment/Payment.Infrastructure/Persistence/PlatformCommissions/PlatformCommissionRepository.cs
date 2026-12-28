using Microsoft.EntityFrameworkCore;
using Payment.Application.PlatformCommissions;
using Payment.Domain.PlatformCommissions;

namespace Payment.Infrastructure.Persistence.PlatformCommissions;

internal sealed class PlatformCommissionRepository : IPlatformCommissionRepository
{
    private readonly PaymentDbContext _dbContext;

    public PlatformCommissionRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PlatformCommission?> GetAsync()
    {
        return _dbContext.PlatformCommissions.FirstOrDefaultAsync();
    }

    public void Add(PlatformCommission commission)
    {
        _dbContext.PlatformCommissions.Add(commission);
    }
}
