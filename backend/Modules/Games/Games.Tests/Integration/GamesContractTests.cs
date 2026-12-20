using FluentAssertions;
using Games.Contracts;
using Games.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Games.Tests.Integration;

public class GamesContractTests : BaseIntegrationTest
{
    public GamesContractTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Only_hunts_that_are_not_published_are_unavailable_among_the_requested_ones()
    {
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var unavailable = await gamesApi.GetUnavailableHuntsAsync(
            [TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id, TreasureHuntSeed.PublishedCityCenterHunt.Id, Guid.NewGuid()]);

        unavailable.Should().BeEquivalentTo([TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id]);
    }

    [Fact]
    public async Task A_hunt_starts_at_its_quiz()
    {
        var hunt = TreasureHuntSeed.PublishedCityCenterHunt;
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var startLocations = await gamesApi.GetStartLocationsAsync([hunt.Id]);

        startLocations.Should().BeEquivalentTo(new Dictionary<Guid, HuntStartLocation>
        {
            [hunt.Id] = new(hunt.Id, hunt.Quiz!.Location.Latitude, hunt.Quiz.Location.Longitude)
        });
    }

    [Fact]
    public async Task Hunts_without_a_quiz_and_unknown_hunts_have_no_start_location()
    {
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var startLocations = await gamesApi.GetStartLocationsAsync([TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id, Guid.NewGuid()]);

        startLocations.Should().BeEmpty();
    }
}
