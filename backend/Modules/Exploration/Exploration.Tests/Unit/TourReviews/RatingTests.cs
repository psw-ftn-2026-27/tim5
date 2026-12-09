using Exploration.Domain.TourReviews;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.TourReviews;

public class RatingTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void Rating_outside_one_to_five_is_rejected(int value)
    {
        var creation = () => new Rating(value);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Rating_at_either_end_of_one_to_five_is_accepted(int value)
    {
        var rating = new Rating(value);

        rating.Value.Should().Be(value);
    }
}
