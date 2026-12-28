using System.Net.Http.Json;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Games.Application.RaceRegistration;
using Games.Tests.Integration.Seeds;
using Xunit;

namespace Games.Tests.Integration.RaceRegistration;

public class RaceRegistrationQueryTests : BaseIntegrationTest
{
    public RaceRegistrationQueryTests(GamesApiFactory factory) : base(factory) { }

    // The player is saved at the Danube park, from which 2 km reach the city center and galleries hunts but not the
    // Karlovci hunt. The player has reached the city center treasure. Of the galleries races, one is cancelled, one is
    // full and one starts after the range.
    [Fact]
    public async Task Search_lists_only_scheduled_races_in_the_range_and_reach_on_hunts_the_player_has_not_completed_with_room_in_start_order()
    {
        var player = TouristPositionSeed.TouristOnOldTownAtDanubePark;
        var client = Factory.CreateClientFor(player.UserId, "explorer");
        var url = "/api/games/open-races"
            + "?startsFrom=2030-04-01T00:00:00Z&startsTo=2030-06-30T00:00:00Z"
            + "&maxDistanceInMeters=2000&sortBy=StartTime";

        var result = await client.GetFromJsonAsync<OpenRacesDto>(url, JsonOptions);

        result!.Races.Select(race => race.Id).Should().Equal(
            HuntRaceSeed.SpringGalleriesRace.Id,
            HuntRaceSeed.MayGalleriesRace.Id);
    }
}
