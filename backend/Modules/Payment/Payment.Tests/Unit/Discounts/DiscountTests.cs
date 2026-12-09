using FluentAssertions;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountTests
{
    private static readonly Guid OwnerId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly DateOnly Today = new(2026, 12, 7);
    private static readonly DateOnly StartDate = Today.AddDays(1);
    private static readonly DateOnly EndDate = Today.AddDays(5);

    [Fact]
    public void A_discount_without_products_is_rejected()
    {
        var create = () => new Discount(OwnerId, [], new DiscountPercentage(20), new DiscountPeriod(StartDate, EndDate), Today);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_discount_that_starts_today_is_rejected()
    {
        var create = () => new Discount(OwnerId, [OwnedProduct()], new DiscountPercentage(20), new DiscountPeriod(Today, EndDate), Today);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_discount_that_starts_tomorrow_is_accepted()
    {
        var product = OwnedProduct();

        var discount = new Discount(OwnerId, [product], new DiscountPercentage(20), new DiscountPeriod(Today.AddDays(1), EndDate), Today);

        discount.ProductIds.Should().Equal(product.ProductId);
        discount.Period.StartDate.Should().Be(Today.AddDays(1));
    }

    [Fact]
    public void A_discount_with_another_owners_product_is_rejected()
    {
        var foreignProduct = new DiscountProduct(Guid.NewGuid(), Guid.NewGuid(), new Price(100));

        var create = () => new Discount(OwnerId, [foreignProduct], new DiscountPercentage(20), new DiscountPeriod(StartDate, EndDate), Today);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_discount_with_a_free_product_is_rejected()
    {
        var freeProduct = new DiscountProduct(Guid.NewGuid(), OwnerId, new Price(0));

        var create = () => new Discount(OwnerId, [freeProduct], new DiscountPercentage(20), new DiscountPeriod(StartDate, EndDate), Today);

        create.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0, DiscountState.Scheduled)]
    [InlineData(1, DiscountState.Active)]
    [InlineData(5, DiscountState.Active)]
    [InlineData(6, DiscountState.Ended)]
    public void A_discount_is_scheduled_before_its_start_active_through_its_last_day_and_ended_after_it(
        int daysFromToday,
        DiscountState expectedState)
    {
        var discount = CreateDiscount();

        var state = discount.GetState(Today.AddDays(daysFromToday));

        state.Should().Be(expectedState);
    }

    [Fact]
    public void An_active_discount_that_is_ended_early_records_the_moment_and_is_ended()
    {
        var discount = CreateDiscount();
        var now = new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

        discount.EndEarly(now);

        discount.EndedEarlyAt.Should().Be(now);
        discount.GetState(DateOnly.FromDateTime(now)).Should().Be(DiscountState.Ended);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void A_scheduled_or_ended_discount_cannot_be_ended_early(int daysFromToday)
    {
        var discount = CreateDiscount();
        var now = Today.AddDays(daysFromToday).ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc);

        var endEarly = () => discount.EndEarly(now);

        endEarly.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_scheduled_discount_can_be_changed()
    {
        var discount = CreateDiscount();
        var newProduct = OwnedProduct();
        var newPeriod = new DiscountPeriod(Today.AddDays(3), Today.AddDays(8));

        discount.Change([newProduct], new DiscountPercentage(35), newPeriod, Today);

        discount.ProductIds.Should().Equal(newProduct.ProductId);
        discount.Percentage.Should().Be(new DiscountPercentage(35));
        discount.Period.Should().Be(newPeriod);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    public void An_active_or_ended_discount_cannot_be_changed(int daysFromToday)
    {
        var discount = CreateDiscount();
        var today = Today.AddDays(daysFromToday);

        var change = () => discount.Change(
            [OwnedProduct()], new DiscountPercentage(35), new DiscountPeriod(today.AddDays(1), today.AddDays(3)), today);

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_change_that_leaves_no_products_is_rejected()
    {
        var discount = CreateDiscount();

        var change = () => discount.Change([], new DiscountPercentage(35), new DiscountPeriod(StartDate, EndDate), Today);

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_scheduled_discount_can_be_deleted()
    {
        var discount = CreateDiscount();

        var delete = () => discount.EnsureCanBeDeleted(Today);

        delete.Should().NotThrow();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    public void An_active_or_ended_discount_cannot_be_deleted(int daysFromToday)
    {
        var discount = CreateDiscount();

        var delete = () => discount.EnsureCanBeDeleted(Today.AddDays(daysFromToday));

        delete.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_discount_that_is_not_ended_early_actually_lasts_through_its_end_date()
    {
        var discount = CreateDiscount();

        var period = discount.GetActualPeriod();

        period.Should().Be(new DateRange(StartDate, EndDate));
    }

    [Fact]
    public void A_discount_ended_early_actually_lasts_through_the_day_it_was_ended()
    {
        var discount = CreateDiscount();
        discount.EndEarly(Today.AddDays(3).ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc));

        var period = discount.GetActualPeriod();

        period.Should().Be(new DateRange(StartDate, Today.AddDays(3)));
    }

    [Fact]
    public void The_current_price_during_an_active_discount_is_the_discounted_price()
    {
        var percentage = new DiscountPercentage(25);

        var price = Discount.GetCurrentPrice(new Price(300), percentage, StartDate, EndDate, null, StartDate);

        price.Should().Be(percentage.ApplyTo(new Price(300)));
    }

    [Fact]
    public void The_current_price_after_a_discount_was_ended_early_before_its_end_date_is_the_full_price()
    {
        var endedEarlyAt = StartDate.AddDays(1).ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc);

        var price = Discount.GetCurrentPrice(
            new Price(300), new DiscountPercentage(25), StartDate, EndDate, endedEarlyAt, StartDate.AddDays(2));

        price.Should().Be(new Price(300));
    }

    private static DiscountProduct OwnedProduct()
    {
        return new DiscountProduct(Guid.NewGuid(), OwnerId, new Price(100));
    }

    private static Discount CreateDiscount()
    {
        return new Discount(OwnerId, [OwnedProduct()], new DiscountPercentage(20), new DiscountPeriod(StartDate, EndDate), Today);
    }
}
