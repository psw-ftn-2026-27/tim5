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

    // Ten searches in one zone of the demand grid, without any in the week of 9 November. Together they
    // found fewer than three tours on average, so the zone is highlighted only with all of them.
    public static readonly LocationSearch FirstWeekFirstSearchInTheSouthWest = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.2985, 19.8015), 2), new DateTime(2026, 11, 3, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["salaš"], new PriceRange(0, 300), 0, false);

    public static readonly LocationSearch FirstWeekSecondSearchInTheSouthWest = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.2988, 19.8018), 2), new DateTime(2026, 11, 4, 10, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["salaš"], new PriceRange(0, 300), 1, false);

    public static readonly LocationSearch FirstWeekFirstSearchInTheNorthEast = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3045, 19.8100), 2), new DateTime(2026, 11, 5, 11, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Hard], ["jezero"], null, 2, false);

    public static readonly LocationSearch FirstWeekSecondSearchInTheNorthEast = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3046, 19.8101), 2), new DateTime(2026, 11, 8, 22, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Hard], ["jezero"], null, 2, false);

    public static readonly LocationSearch ThirdWeekFirstSearchInTheSouthWest = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.2983, 19.8012), 2), new DateTime(2026, 11, 16, 8, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Moderate], ["salaš"], new PriceRange(100, 400), 1, false);

    public static readonly LocationSearch ThirdWeekFirstSearchInTheNorthEast = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3047, 19.8102), 2), new DateTime(2026, 11, 17, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Hard], ["jezero"], null, 3, false);

    public static readonly LocationSearch ThirdWeekSecondSearchInTheNorthEast = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3048, 19.8103), 2), new DateTime(2026, 11, 18, 10, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Hard], ["jezero"], null, 0, false);

    public static readonly LocationSearch ThirdWeekThirdSearchInTheNorthEast = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3049, 19.8104), 2), new DateTime(2026, 11, 19, 11, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Hard], ["biciklizam"], null, 1, false);

    public static readonly LocationSearch ThirdWeekFourthSearchInTheNorthEast = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3050, 19.8105), 2), new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["biciklizam"], null, 2, false);

    public static readonly LocationSearch ThirdWeekLateSundaySearchInTheNorthEast = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3051, 19.8106), 2), new DateTime(2026, 11, 22, 23, 30, 0, DateTimeKind.Utc),
        [TourDifficulty.Moderate], ["jezero"], null, 4, false);

    // Searches in the zone where TourSeed.PublishedMidNovemberFarmsteads starts, before and after its publishing;
    // too few to highlight the zone.
    public static readonly LocationSearch FirstSearchBeforeTheFarmsteadsTour = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3615, 19.8135), 2), new DateTime(2026, 11, 9, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["salaš"], null, 0, false);

    public static readonly LocationSearch SecondSearchBeforeTheFarmsteadsTour = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3670, 19.8230), 2), new DateTime(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["salaš"], null, 0, false);

    public static readonly LocationSearch ThirdSearchBeforeTheFarmsteadsTour = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3672, 19.8232), 2), new DateTime(2026, 11, 11, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["salaš"], null, 1, false);

    public static readonly LocationSearch FirstSearchAfterTheFarmsteadsTour = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3617, 19.8137), 2), new DateTime(2026, 11, 14, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["salaš"], null, 1, false);

    public static readonly LocationSearch SecondSearchAfterTheFarmsteadsTour = new(
        WellKnownUsers.SecondExplorer, new SearchArea(new Location(45.3674, 19.8233), 2), new DateTime(2026, 11, 18, 9, 0, 0, DateTimeKind.Utc),
        [TourDifficulty.Easy], ["salaš"], null, 2, false);

    public static LocationSearch[] All =>
    [
        ExplorersEarlierSearchAroundDanubePark, ExplorersLastSearchAroundLibertySquare, SecondExplorersSearchAroundTheFortress,
        FirstWeekFirstSearchInTheSouthWest, FirstWeekSecondSearchInTheSouthWest,
        FirstWeekFirstSearchInTheNorthEast, FirstWeekSecondSearchInTheNorthEast,
        ThirdWeekFirstSearchInTheSouthWest, ThirdWeekFirstSearchInTheNorthEast,
        ThirdWeekSecondSearchInTheNorthEast, ThirdWeekThirdSearchInTheNorthEast,
        ThirdWeekFourthSearchInTheNorthEast, ThirdWeekLateSundaySearchInTheNorthEast,
        FirstSearchBeforeTheFarmsteadsTour, SecondSearchBeforeTheFarmsteadsTour, ThirdSearchBeforeTheFarmsteadsTour,
        FirstSearchAfterTheFarmsteadsTour, SecondSearchAfterTheFarmsteadsTour
    ];
}
