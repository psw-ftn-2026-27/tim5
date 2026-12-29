using FluentAssertions;
using Payment.Domain.EarningEntries;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.EarningEntries;

public class SalesPeriodTests
{
    private static readonly DateOnly Today = new(2026, 12, 29);

    [Theory]
    [InlineData("2025-12-29", "2026-12-29")]
    [InlineData("2026-12-10", "2026-12-10")]
    public void A_period_starting_at_most_12_months_ago_and_ending_by_today_is_accepted(string from, string to)
    {
        var period = new SalesPeriod(DateOnly.Parse(from), DateOnly.Parse(to), Today);

        period.From.Should().Be(DateOnly.Parse(from));
        period.To.Should().Be(DateOnly.Parse(to));
    }

    [Theory]
    [InlineData("2025-12-28", "2026-12-29")]
    [InlineData("2026-12-11", "2026-12-10")]
    [InlineData("2026-12-01", "2026-12-30")]
    public void A_period_starting_more_than_12_months_ago_or_after_its_end_or_ending_after_today_is_rejected(string from, string to)
    {
        var create = () => new SalesPeriod(DateOnly.Parse(from), DateOnly.Parse(to), Today);

        create.Should().Throw<DomainException>();
    }
}
