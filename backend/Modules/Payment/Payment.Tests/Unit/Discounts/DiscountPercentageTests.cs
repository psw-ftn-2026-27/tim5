using FluentAssertions;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountPercentageTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void A_discount_percentage_outside_one_to_ninety_nine_is_rejected(int value)
    {
        var create = () => new DiscountPercentage(value);

        create.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(99)]
    public void A_discount_percentage_at_either_boundary_is_accepted(int value)
    {
        var percentage = new DiscountPercentage(value);

        percentage.Value.Should().Be(value);
    }

    [Theory]
    [InlineData(200, 25, 150)]
    [InlineData(150, 15, 128)]
    [InlineData(199, 30, 140)]
    public void A_discounted_price_is_the_full_price_less_the_discount_amount_rounded_down_to_a_whole_EC(
        int fullPrice, int percentage, int expectedPrice)
    {
        var discountPercentage = new DiscountPercentage(percentage);

        var discountedPrice = discountPercentage.ApplyTo(new Price(fullPrice));

        discountedPrice.Value.Should().Be(expectedPrice);
    }
}
