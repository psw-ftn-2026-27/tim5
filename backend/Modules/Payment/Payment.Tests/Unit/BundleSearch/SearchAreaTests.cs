using FluentAssertions;
using Payment.Domain.BundleSearch;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.BundleSearch;

public class SearchAreaTests
{
    [Theory]
    [InlineData(45.2550, 19.8508, true)]
    [InlineData(45.2010, 19.9310, false)]
    public void A_point_is_in_the_area_only_when_it_is_within_the_radius_of_the_center(double latitude, double longitude, bool expected)
    {
        var area = new SearchArea(new Location(45.2551, 19.8451), 1);

        var contains = area.Contains(new Location(latitude, longitude));

        contains.Should().Be(expected);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void An_area_with_a_radius_not_above_zero_cannot_be_created(double radiusKm)
    {
        var create = () => new SearchArea(new Location(45.2551, 19.8451), radiusKm);

        create.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(90.5, 19.8451)]
    [InlineData(-91, 19.8451)]
    [InlineData(45.2551, 180.5)]
    [InlineData(45.2551, -181)]
    public void A_point_outside_the_valid_latitude_or_longitude_range_cannot_be_created(double latitude, double longitude)
    {
        var create = () => new Location(latitude, longitude);

        create.Should().Throw<DomainException>();
    }
}
