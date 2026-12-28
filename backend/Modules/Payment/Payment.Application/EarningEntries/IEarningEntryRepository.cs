using Payment.Domain.EarningEntries;
using Payment.Domain.EarningsStatements;

namespace Payment.Application.EarningEntries;

public interface IEarningEntryRepository
{
    Task<List<EarningEntry>> GetByPeriodAsync(Period period);
    void Add(EarningEntry entry);
}
