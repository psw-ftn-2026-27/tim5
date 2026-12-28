using Microsoft.EntityFrameworkCore;
using Payment.Application.EarningEntries;
using Payment.Domain.EarningEntries;
using Payment.Domain.EarningsStatements;

namespace Payment.Infrastructure.Persistence.EarningEntries;

internal sealed class EarningEntryRepository : IEarningEntryRepository
{
    private readonly PaymentDbContext _dbContext;

    public EarningEntryRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<EarningEntry>> GetByPeriodAsync(Period period)
    {
        var start = period.Start;
        var end = period.End;
        return _dbContext.EarningEntries
            .Where(entry => entry.PurchasedAt >= start && entry.PurchasedAt < end)
            .ToListAsync();
    }

    public void Add(EarningEntry entry)
    {
        _dbContext.EarningEntries.Add(entry);
    }
}
