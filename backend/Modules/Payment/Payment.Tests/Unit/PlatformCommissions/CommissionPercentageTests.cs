using FluentAssertions;
using Payment.Domain.PlatformCommissions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.PlatformCommissions;

public class CommissionPercentageTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(51)]
    public void A_commission_outside_zero_to_fifty_is_rejected(int value)
    {
        var create = () => new CommissionPercentage(value);

        create.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    public void A_commission_at_either_boundary_is_accepted(int value)
    {
        var percentage = new CommissionPercentage(value);

        percentage.Value.Should().Be(value);
    }
}
