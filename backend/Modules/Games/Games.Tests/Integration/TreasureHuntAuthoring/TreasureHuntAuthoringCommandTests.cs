using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TreasureHuntAuthoring;
using Games.Domain.SocialChallenges;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TreasureHuntAuthoring;

public class TreasureHuntAuthoringCommandTests : BaseIntegrationTest
{
    public TreasureHuntAuthoringCommandTests(GamesApiFactory factory) : base(factory) { }

    private static TreasureHuntInputDto CreateValidInput() =>
        new("Blago Petrovaradina", "Pratite tragove kroz Petrovaradin do skrivenog blaga.", 120);

    [Fact]
    public async Task Administrator_creates_a_hunt_that_is_stored_as_a_draft_without_challenges()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = CreateValidInput();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.TreasureHunts.Count();

        var response = await client.PostAsJsonAsync("/api/games/treasure-hunts", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var created = await response.Content.ReadFromJsonAsync<TreasureHuntDto>(JsonOptions);
        created!.Status.Should().Be(ChallengeStatus.Draft);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Count().Should().Be(huntCountBefore + 1);
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == created.Id);
        stored.Status.Should().Be(ChallengeStatus.Draft);
        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Xp.Should().Be(request.Xp);
        stored.Quiz.Should().BeNull();
        stored.LocationChallenges.Should().BeEmpty();
    }

    [Fact]
    public async Task Hunt_with_invalid_data_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = CreateValidInput() with { Xp = 0 };
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.TreasureHunts.Count();

        var response = await client.PostAsJsonAsync("/api/games/treasure-hunts", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Count().Should().Be(huntCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_create_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/games/treasure-hunts", CreateValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_create_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync("/api/games/treasure-hunts", CreateValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_changes_the_basic_data_of_a_draft_hunt_and_the_new_values_are_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id;
        var request = CreateValidInput();

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{huntId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId);
        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Xp.Should().Be(request.Xp);
    }

    [Fact]
    public async Task Changing_a_hunt_that_does_not_exist_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var missingId = Guid.NewGuid();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.TreasureHunts.Count();

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{missingId}", CreateValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Count().Should().Be(huntCountBefore);
        assertContext.TreasureHunts.Should().NotContain(hunt => hunt.Id == missingId);
    }

    [Fact]
    public async Task Changing_a_hunt_with_invalid_data_is_rejected_and_nothing_changes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftDanubeHuntWithoutChallenges;
        var request = CreateValidInput() with { Description = "   " };

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id);
        stored.Name.Should().Be(seeded.Name);
        stored.Description.Should().Be(seeded.Description);
        stored.Xp.Should().Be(seeded.Xp);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id}", CreateValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_change_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id}", CreateValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
