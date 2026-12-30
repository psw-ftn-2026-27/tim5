using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

// Whole days in UTC, both the first and the last one included.
public sealed record Period
{
    public DateOnly From { get; private init; }
    public DateOnly To { get; private init; }

    public Period(DateOnly from, DateOnly to)
    {
        if (from > to)
        {
            throw new DomainException("A period cannot start after it ends.");
        }
        // Both ends count, so a period of exactly one year ends the day before the same date next year.
        if (to >= from.AddYears(1))
        {
            throw new DomainException("A period cannot be longer than one year.");
        }

        From = from;
        To = to;
    }

    public bool Contains(DateTime moment)
    {
        var day = DateOnly.FromDateTime(moment);
        return day >= From && day <= To;
    }

    // Weeks start on Monday; the first and the last one are cut to the period, so they may be incomplete.
    public List<Period> Weeks()
    {
        var weeks = new List<Period>();
        var start = From;
        while (DaysUntilSunday(start) < To.DayNumber - start.DayNumber)
        {
            var sunday = start.AddDays(DaysUntilSunday(start));
            weeks.Add(new Period(start, sunday));
            start = sunday.AddDays(1);
        }
        weeks.Add(new Period(start, To));

        return weeks;
    }

    private static int DaysUntilSunday(DateOnly day)
    {
        return (7 - (int)day.DayOfWeek) % 7;
    }
}
