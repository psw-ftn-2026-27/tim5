using Shared.Domain.Exceptions;

namespace Payment.Domain.EarningsStatements;

// A calendar month in UTC.
public sealed record Period
{
    public int Year { get; private init; }
    public int Month { get; private init; }

    public DateTime Start => new(Year, Month, 1, 0, 0, 0, DateTimeKind.Utc);
    public DateTime End => Start.AddMonths(1);

    private Period() { }

    public Period(int year, int month)
    {
        if (year is < 1 or > 9999 || month is < 1 or > 12)
        {
            throw new DomainException("A period must be a valid year and month.");
        }

        Year = year;
        Month = month;
    }

    public static Period Of(DateTime moment)
    {
        return new Period(moment.Year, moment.Month);
    }

    public Period Previous()
    {
        var start = Start.AddMonths(-1);
        return new Period(start.Year, start.Month);
    }
}
