namespace Payment.Domain.Discounts;

public sealed record DateRange
{
    public DateOnly Start { get; }
    public DateOnly End { get; }

    // Both dates are included, so a range from a day to the same day has one day.
    public int Days => End.DayNumber - Start.DayNumber + 1;

    public DateRange(DateOnly start, DateOnly end)
    {
        Start = start;
        End = end;
    }
}
