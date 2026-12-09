using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.LeaderboardViewing;
using Games.Domain.TreasureHuntAttempts;
using Games.Tests.Integration.Seeds;
using Identity.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.LeaderboardViewing;

public class LeaderboardViewingQueryTests : BaseIntegrationTest
{
    public LeaderboardViewingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Leaderboard_shows_the_completed_attempts_with_usernames_shortest_first_without_the_started_and_interrupted_ones()
    {
        var hunt = TreasureHuntSeed.PublishedGalleriesHunt;
        var expected = TreasureHuntAttemptSeed.All
            .Where(attempt => attempt.HuntId == hunt.Id && attempt.Status == AttemptStatus.Completed)
            .OrderBy(attempt => attempt.Duration)
            .ThenBy(attempt => attempt.CompletedAt)
            .ToList();
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var leaderboard = await client.GetFromJsonAsync<LeaderboardDto>(
            $"/api/games/treasure-hunts/{hunt.Id}/leaderboard?page=1&pageSize=20", JsonOptions);

        leaderboard!.HuntName.Should().Be(hunt.Name);
        leaderboard.Entries.TotalCount.Should().Be(expected.Count);
        leaderboard.Entries.Items.Select(entry => (entry.UserId, entry.DurationInMinutes, entry.CompletedAt)).Should().Equal(
            expected.Select(attempt => (attempt.UserId, attempt.Duration!.Value.TotalMinutes, attempt.CompletedAt!.Value)));
        leaderboard.Entries.Items.Single(entry => entry.UserId == UserSeed.ExplorerWithDeposit.Id)
            .Username.Should().Be(UserSeed.ExplorerWithDeposit.UserName);
    }
}
