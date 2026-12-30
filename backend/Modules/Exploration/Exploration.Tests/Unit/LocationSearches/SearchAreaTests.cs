using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class SearchAreaTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1.5)]
    public void Search_area_requires_a_radius_greater_than_zero(double radiusInKm)
    {
        var creation = () => new SearchArea(new Location(45.2551, 19.8451), radiusInKm);

        creation.Should().Throw<DomainException>();
    }
}
