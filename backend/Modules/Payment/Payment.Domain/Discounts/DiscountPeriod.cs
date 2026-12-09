using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed record DiscountPeriod
{
    private const int MaximumDays = 14;

    public DateOnly StartDate { get; private init; }
    public DateOnly EndDate { get; private init; }

    private DiscountPeriod() { }

    public DiscountPeriod(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            throw new DomainException("A discount cannot end before it starts.");
        }

        if (endDate.DayNumber - startDate.DayNumber + 1 > MaximumDays)
        {
            throw new DomainException("A discount can last at most 14 days.");
        }

        StartDate = startDate;
        EndDate = endDate;
    }

    public bool Overlaps(DiscountPeriod other)
    {
        return StartDate <= other.EndDate && other.StartDate <= EndDate;
    }
}
