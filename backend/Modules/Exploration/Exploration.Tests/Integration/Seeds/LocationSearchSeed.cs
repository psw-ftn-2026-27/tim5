using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using Shared.Tests;

namespace Exploration.Tests.Integration.Seeds;

internal static class LocationSearchSeed
{
    public static readonly LocationSearch ExplorersEarlierSearchAroundDanubePark = new(
        WellKnownUsers.Explorer, new SearchArea(new Location(45.2550, 19.8508), 3), new DateTime(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc),
        [], [], null, 2, false);

    public static readonly LocationSearch ExplorersLastSearchAroundLibertySquare = new(
        WellKnownUsers.Explorer, new SearchArea(new Location(45.2551, 19.8451), 2), new DateTime(2026, 11, 21, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["grad"], new PriceRange(0, 200), 1, false);

    public static readonly LocationSearch SecondExplorersSearchAroundTheFortress = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.2517, 19.8620), 5), new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Moderate], ["tvrđava"], null, 1, true);

    public static LocationSearch[] All =>
        [ExplorersEarlierSearchAroundDanubePark, ExplorersLastSearchAroundLibertySquare, SecondExplorersSearchAroundTheFortress];
}
