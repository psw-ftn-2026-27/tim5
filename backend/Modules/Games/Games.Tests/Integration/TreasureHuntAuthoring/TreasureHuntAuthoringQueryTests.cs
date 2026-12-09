using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TreasureHuntAuthoring;
using Games.Application.UploadedImages;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TreasureHuntAuthoring;

public class TreasureHuntAuthoringQueryTests : BaseIntegrationTest
{
    public TreasureHuntAuthoringQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Hunt_is_shown_with_its_quiz_first_and_its_location_challenges_in_order_number_order()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var hunt = await client.GetFromJsonAsync<TreasureHuntDto>($"/api/games/treasure-hunts/{seeded.Id}", JsonOptions);

        hunt!.Id.Should().Be(seeded.Id);
        hunt.Quiz!.Id.Should().Be(seeded.Quiz!.Id);
        hunt.LocationChallenges.Select(challenge => challenge.Id)
            .Should().Equal(seeded.LocationChallenges.OrderBy(challenge => challenge.OrderNumber).Select(challenge => challenge.Id));
    }

    [Fact]
    public async Task Location_challenge_of_a_hunt_is_shown_with_its_hidden_points_and_their_photo_addresses()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var seededChallenge = seeded.LocationChallenges[0];

        var challenge = await client.GetFromJsonAsync<HuntLocationChallengeDto>(
            $"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{seededChallenge.Id}", JsonOptions);

        challenge!.Id.Should().Be(seededChallenge.Id);
        challenge.HiddenPoints.Select(point => (point.Id, point.ImageId, point.ImageUrl))
            .Should().BeEquivalentTo(seededChallenge.HiddenPoints.Select(point => (point.Id, point.ImageId, ImageAddress.For(point.ImageId))));
    }
}
