using Payment.Application.SalesReporting;
using Payment.Domain.EarningEntries;

namespace Payment.Application.EarningEntries;

public interface IEarningEntryReadRepository
{
    Task<SalesOverviewDto> GetSalesOverviewAsync(Guid authorId, SalesPeriod period, Guid? productId);
}
