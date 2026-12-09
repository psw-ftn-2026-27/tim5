using FluentAssertions;
using Payment.Domain.Discounts;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DateRangeTests
{
    private static readonly DateOnly Start = new(2026, 12, 10);

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(13, 14)]
    public void A_date_range_counts_its_days_with_both_dates_included(int daysToEnd, int expectedDays)
    {
        var range = new DateRange(Start, Start.AddDays(daysToEnd));

        var days = range.Days;

        days.Should().Be(expectedDays);
    }
}
