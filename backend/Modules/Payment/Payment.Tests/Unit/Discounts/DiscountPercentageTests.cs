using FluentAssertions;
using Payment.Domain.Discounts;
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
}
