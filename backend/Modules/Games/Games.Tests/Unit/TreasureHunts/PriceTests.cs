using FluentAssertions;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TreasureHunts;

public class PriceTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Paid_price_requires_an_amount_greater_than_zero(int amount)
    {
        var creation = () => new Price(false, amount);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Free_price_cannot_have_an_amount()
    {
        var creation = () => new Price(true, 500);

        creation.Should().Throw<DomainException>();
    }
}
