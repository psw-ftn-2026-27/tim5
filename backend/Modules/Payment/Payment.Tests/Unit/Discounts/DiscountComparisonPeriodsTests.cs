using FluentAssertions;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountComparisonPeriodsTests
{
    private static readonly Guid OwnerId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly Guid ProductId = Guid.Parse("00000000-0000-0000-0000-000000000010");
    private static readonly DateOnly Today = new(2026, 12, 7);
    private static readonly DateOnly LongAgo = Today.AddDays(-100);

    [Theory]
    [InlineData(19)]
    [InlineData(20)]
    [InlineData(24)]
    public void Comparing_a_scheduled_or_active_discount_is_rejected(int daysFromToday)
    {
        var discount = CreateDiscount(20, 24);

        var getPeriods = () => new DiscountComparisonPeriods().GetPeriods(
            discount, [], ListedOn(LongAgo), Today.AddDays(daysFromToday));

        getPeriods.Should().Throw<DomainException>();
    }

    [Fact]
    public void Without_limits_the_period_before_has_as_many_days_as_the_discount_and_ends_the_day_before_it_starts()
    {
        var discount = CreateDiscount(20, 24);

        var periods = new DiscountComparisonPeriods().GetPeriods(discount, [], ListedOn(LongAgo), Today.AddDays(30));

        var product = periods.Single();
        product.During.Should().Be(new DateRange(Today.AddDays(20), Today.AddDays(24)));
        product.Before.Should().Be(new DateRange(Today.AddDays(15), Today.AddDays(19)));
        product.IsBeforeShorter.Should().BeFalse();
    }

    [Fact]
    public void The_period_before_is_shortened_to_the_day_the_product_was_listed_and_marked_as_shorter()
    {
        var discount = CreateDiscount(20, 24);

        var periods = new DiscountComparisonPeriods().GetPeriods(discount, [], ListedOn(Today.AddDays(17)), Today.AddDays(30));

        var product = periods.Single();
        product.Before.Should().Be(new DateRange(Today.AddDays(17), Today.AddDays(19)));
        product.IsBeforeShorter.Should().BeTrue();
    }

    [Fact]
    public void The_period_before_is_shortened_to_the_day_after_a_previous_discount_actually_ended_early_and_marked_as_shorter()
    {
        var previous = CreateDiscount(10, 19);
        previous.EndEarly(Today.AddDays(16).ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc));
        var discount = CreateDiscount(20, 24);

        var periods = new DiscountComparisonPeriods().GetPeriods(discount, [previous, discount], ListedOn(LongAgo), Today.AddDays(30));

        var product = periods.Single();
        product.Before.Should().Be(new DateRange(Today.AddDays(17), Today.AddDays(19)));
        product.IsBeforeShorter.Should().BeTrue();
    }

    [Fact]
    public void For_a_product_without_a_listing_date_the_period_before_is_shortened_only_by_a_previous_discount()
    {
        var previous = CreateDiscount(10, 17);
        var discount = CreateDiscount(20, 24);

        var periods = new DiscountComparisonPeriods().GetPeriods(discount, [previous], ListedOn(null), Today.AddDays(30));

        periods.Single().Before.Should().Be(new DateRange(Today.AddDays(18), Today.AddDays(19)));
    }

    [Fact]
    public void For_a_discount_ended_early_the_period_before_has_as_many_days_as_the_discount_actually_lasted()
    {
        var discount = CreateDiscount(20, 29);
        discount.EndEarly(Today.AddDays(22).ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc));

        var periods = new DiscountComparisonPeriods().GetPeriods(discount, [], ListedOn(LongAgo), Today.AddDays(30));

        var product = periods.Single();
        product.During.Should().Be(new DateRange(Today.AddDays(20), Today.AddDays(22)));
        product.Before.Should().Be(new DateRange(Today.AddDays(17), Today.AddDays(19)));
    }

    private static Dictionary<Guid, DateOnly?> ListedOn(DateOnly? listedAt)
    {
        return new Dictionary<Guid, DateOnly?> { [ProductId] = listedAt };
    }

    private static Discount CreateDiscount(int startDay, int endDay)
    {
        return new Discount(
            OwnerId,
            [new DiscountProduct(ProductId, OwnerId, new Price(100))],
            new DiscountPercentage(20),
            new DiscountPeriod(Today.AddDays(startDay), Today.AddDays(endDay)),
            Today);
    }
}
