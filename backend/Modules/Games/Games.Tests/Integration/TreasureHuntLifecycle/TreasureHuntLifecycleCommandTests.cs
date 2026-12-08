using System.Net;
using FluentAssertions;
using Games.Domain.TreasureHunts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TreasureHuntLifecycle;

public class TreasureHuntLifecycleCommandTests : BaseIntegrationTest
{
    public TreasureHuntLifecycleCommandTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_deletes_a_draft_hunt_and_neither_it_nor_its_challenges_are_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var seededChallengeIds = seeded.LocationChallenges.Select(challenge => challenge.Id).ToList();
        var seededPointIds = seeded.LocationChallenges.SelectMany(challenge => challenge.HiddenPoints).Select(point => point.Id).ToList();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.TreasureHunts.Count();
        var quizCountBefore = arrangeContext.Set<HuntQuiz>().Count();
        var challengeCountBefore = arrangeContext.Set<HuntLocationChallenge>().Count();
        var pointCountBefore = arrangeContext.Set<HuntHiddenPoint>().Count();

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{seeded.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Count().Should().Be(huntCountBefore - 1);
        assertContext.TreasureHunts.Should().NotContain(hunt => hunt.Id == seeded.Id);
        assertContext.Set<HuntQuiz>().Count().Should().Be(quizCountBefore - 1);
        assertContext.Set<HuntQuiz>().Should().NotContain(quiz => quiz.Id == seeded.Quiz!.Id);
        assertContext.Set<HuntLocationChallenge>().Count().Should().Be(challengeCountBefore - seededChallengeIds.Count);
        assertContext.Set<HuntLocationChallenge>().Should().NotContain(challenge => seededChallengeIds.Contains(challenge.Id));
        assertContext.Set<HuntHiddenPoint>().Count().Should().Be(pointCountBefore - seededPointIds.Count);
        assertContext.Set<HuntHiddenPoint>().Should().NotContain(point => seededPointIds.Contains(point.Id));
    }

    [Fact]
    public async Task Deleting_a_hunt_that_does_not_exist_is_rejected_and_nothing_is_deleted()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.TreasureHunts.Count();

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Count().Should().Be(huntCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_delete_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
