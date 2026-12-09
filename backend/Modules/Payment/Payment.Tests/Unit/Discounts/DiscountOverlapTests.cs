using FluentAssertions;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountOverlapTests
{
    private static readonly Guid OwnerId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly DateOnly Today = new(2026, 12, 7);
    private static readonly Product FirstProduct = new(Guid.NewGuid(), "First tour", OwnerId, new Price(100), Today);
    private static readonly Product SecondProduct = new(Guid.NewGuid(), "Second tour", OwnerId, new Price(200), Today);

    [Fact]
    public void The_same_product_in_a_discount_with_an_overlapping_period_is_rejected()
    {
        var existing = CreateDiscount(FirstProduct, 1, 5);
        var discount = CreateDiscount(FirstProduct, 5, 9);

        var check = () => new DiscountOverlap().EnsureNoOverlap(discount, [FirstProduct], [existing]);

        check.Should().Throw<DomainException>();
    }

    [Fact]
    public void The_same_product_in_a_discount_whose_period_only_touches_is_accepted()
    {
        var existing = CreateDiscount(FirstProduct, 1, 5);
        var discount = CreateDiscount(FirstProduct, 6, 9);

        var check = () => new DiscountOverlap().EnsureNoOverlap(discount, [FirstProduct], [existing]);

        check.Should().NotThrow();
    }

    [Fact]
    public void The_same_product_after_the_day_an_overlapping_discount_was_ended_early_is_accepted()
    {
        var existing = CreateDiscount(FirstProduct, 1, 10);
        existing.EndEarly(Today.AddDays(3).ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc));
        var discount = CreateDiscount(FirstProduct, 4, 8);

        var check = () => new DiscountOverlap().EnsureNoOverlap(discount, [FirstProduct], [existing]);

        check.Should().NotThrow();
    }

    [Fact]
    public void Another_product_in_a_discount_with_the_same_period_is_accepted()
    {
        var existing = CreateDiscount(SecondProduct, 1, 5);
        var discount = CreateDiscount(FirstProduct, 1, 5);

        var check = () => new DiscountOverlap().EnsureNoOverlap(discount, [FirstProduct], [existing]);

        check.Should().NotThrow();
    }

    [Fact]
    public void A_changed_discount_is_not_in_conflict_with_itself()
    {
        var discount = CreateDiscount(FirstProduct, 1, 5);

        var check = () => new DiscountOverlap().EnsureNoOverlap(discount, [FirstProduct], [discount]);

        check.Should().NotThrow();
    }

    private static Discount CreateDiscount(Product product, int startDay, int endDay)
    {
        return new Discount(
            OwnerId,
            [new DiscountProduct(product.EntityId, product.OwnerId, product.Price)],
            new DiscountPercentage(20),
            new DiscountPeriod(Today.AddDays(startDay), Today.AddDays(endDay)),
            Today);
    }
}
