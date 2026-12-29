using Shared.Domain.Exceptions;

namespace Payment.Domain.EarningEntries;

// The days, both included, over which an author reviews their sales.
public sealed record SalesPeriod
{
    public DateOnly From { get; private init; }
    public DateOnly To { get; private init; }

    public SalesPeriod(DateOnly from, DateOnly to, DateOnly today)
    {
        if (from < today.AddMonths(-12))
        {
            throw new DomainException("A sales period can start at most 12 months before today.");
        }

        if (from > to)
        {
            throw new DomainException("A sales period cannot start after it ends.");
        }

        if (to > today)
        {
            throw new DomainException("A sales period cannot end after today.");
        }

        From = from;
        To = to;
    }
}
