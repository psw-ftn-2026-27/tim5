using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.DeadlineTracking;
using Games.Tests.Integration.Seeds;
using Xunit;

namespace Games.Tests.Integration.DeadlineTracking;

public class DeadlineTrackingQueryTests : BaseIntegrationTest
{
    public DeadlineTrackingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_sees_only_their_active_goals_and_started_attempts_the_least_time_left_first()
    {
        var progress = PlayerProgressSeed.PlayerWithAnActiveAndAFulfilledGoalAndAStartedHunt;
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedKarlovciAttempt;
        var activeGoal = progress.Goals[0];
        var client = Factory.CreateClientFor(progress.UserId, "explorer");

        var deadlines = await client.GetFromJsonAsync<List<DeadlineDto>>("/api/games/deadlines", JsonOptions);

        deadlines!.Select(deadline => deadline.DeadlineId).Should().Equal(attempt.Id, activeGoal.Id);
    }
}
