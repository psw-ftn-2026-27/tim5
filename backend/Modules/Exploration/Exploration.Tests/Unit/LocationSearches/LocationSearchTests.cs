using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class LocationSearchTests
{
    [Fact]
    public void Location_search_cannot_have_a_negative_result_count()
    {
        var creation = () => CreateWithResultCount(-1);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Location_search_without_results_is_kept_with_a_count_of_zero()
    {
        var search = CreateWithResultCount(0);

        search.ResultCount.Should().Be(0);
    }

    private static LocationSearch CreateWithResultCount(int resultCount)
    {
        return new LocationSearch(
            Guid.NewGuid(), new SearchArea(new Location(45.2551, 19.8451), 2), new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc),
            [], [], null, resultCount, false);
    }
}
