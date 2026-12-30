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

    [Fact]
    public void Search_area_accepts_a_radius_of_exactly_one_hundred_kilometres()
    {
        var area = new SearchArea(new Location(45.2551, 19.8451), 100);

        area.RadiusInKm.Should().Be(100);
    }

    [Fact]
    public void Search_area_cannot_have_a_radius_greater_than_one_hundred_kilometres()
    {
        var creation = () => new SearchArea(new Location(45.2551, 19.8451), 100.01);

        creation.Should().Throw<DomainException>();
    }
}
