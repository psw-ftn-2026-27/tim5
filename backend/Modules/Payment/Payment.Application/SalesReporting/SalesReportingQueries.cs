using Payment.Application.EarningEntries;
using Payment.Domain.EarningEntries;

namespace Payment.Application.SalesReporting;

public sealed class SalesReportingQueries
{
    private readonly IEarningEntryReadRepository _earningEntryReadRepository;

    public SalesReportingQueries(IEarningEntryReadRepository earningEntryReadRepository)
    {
        _earningEntryReadRepository = earningEntryReadRepository;
    }

    // Without a start the period covers the last 30 days, today included; without an end it ends today.
    public async Task<SalesOverviewDto> GetSalesOverviewAsync(Guid authorId, DateOnly? from, DateOnly? to, Guid? productId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var period = new SalesPeriod(from ?? today.AddDays(-29), to ?? today, today);
        return await _earningEntryReadRepository.GetSalesOverviewAsync(authorId, period, productId);
    }
}
