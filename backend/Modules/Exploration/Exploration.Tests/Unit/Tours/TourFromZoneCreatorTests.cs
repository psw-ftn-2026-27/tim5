using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Tours;

public class TourFromZoneCreatorTests
{
    private static readonly DateTime SearchedAt = new(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime SearchedAfterThePeriod = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
    private static readonly Period November = new(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30));
    private static readonly Zone ChosenZone = Zone.Containing(new Location(45.3015, 19.8056));
    private static readonly Zone NeighbouringZone = new(ChosenZone.Row + 1, ChosenZone.Column);

    [Fact]
    public void Tour_cannot_be_created_from_a_zone_that_only_searches_that_do_not_count_would_bring_to_ten()
    {
        List<LocationSearch> searches =
        [
            .. Enumerable.Range(0, 9).Select(_ => SearchIn(ChosenZone, SearchedAt, false)),
            SearchIn(ChosenZone, SearchedAt, true),
            SearchIn(NeighbouringZone, SearchedAt, false),
            SearchIn(ChosenZone, SearchedAfterThePeriod, false)
        ];

        var create = () => TourFromZoneCreator.Create(ChosenZone, November, searches,
            WellKnownUsers.Explorer, "Nova tura", "Opis nove ture.", TourDifficulty.Easy, ["salaš"], new GroupSize(2, 6));

        create.Should().Throw<DomainException>();
    }

    private static LocationSearch SearchIn(Zone zone, DateTime searchedAt, bool usedTitle)
    {
        var bounds = zone.Bounds();
        var center = new Location((bounds.MinLatitude + bounds.MaxLatitude) / 2, (bounds.MinLongitude + bounds.MaxLongitude) / 2);
        return new LocationSearch(WellKnownUsers.Explorer, new SearchArea(center, 1), searchedAt, [], [], null, 0, usedTitle);
    }
}
