using System.Net;
using System.Net.Http.Json;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Games.Application.TreasureHuntBrowsing;
using Games.Tests.Integration.Seeds;
using Xunit;

namespace Games.Tests.Integration.TreasureHuntBrowsing;

public class TreasureHuntBrowsingQueryTests : BaseIntegrationTest
{
    public TreasureHuntBrowsingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Details_of_a_paid_hunt_the_explorer_has_not_bought_do_not_reveal_its_start_point()
    {
        var client = Factory.CreateClientFor(TouristPositionSeed.OldTownBuyerAtLibertySquare.UserId, "explorer");
        var hunt = TreasureHuntSeed.PublishedCityCenterHunt;

        var response = await client.GetAsync($"/api/games/treasure-hunts/{hunt.Id}/details");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var details = await response.Content.ReadFromJsonAsync<TreasureHuntDetailsDto>(JsonOptions);
        details!.Id.Should().Be(hunt.Id);
        details.CanPlay.Should().BeFalse();
        details.StartPoint.Should().BeNull();
    }
}
