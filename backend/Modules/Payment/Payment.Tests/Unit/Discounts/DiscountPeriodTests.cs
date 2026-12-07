using FluentAssertions;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountPeriodTests
{
    private static readonly DateOnly StartDate = new(2026, 12, 10);

    [Fact]
    public void A_discount_period_that_ends_before_it_starts_is_rejected()
    {
        var create = () => new DiscountPeriod(StartDate, StartDate.AddDays(-1));

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_discount_period_of_fourteen_days_with_both_dates_included_is_accepted()
    {
        var period = new DiscountPeriod(StartDate, StartDate.AddDays(13));

        period.EndDate.Should().Be(StartDate.AddDays(13));
    }

    [Fact]
    public void A_discount_period_of_fifteen_days_is_rejected()
    {
        var create = () => new DiscountPeriod(StartDate, StartDate.AddDays(14));

        create.Should().Throw<DomainException>();
    }
}
