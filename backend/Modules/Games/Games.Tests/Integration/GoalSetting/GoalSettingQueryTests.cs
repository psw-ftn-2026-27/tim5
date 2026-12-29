using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.GoalSetting;
using Games.Domain.PlayerProgresses;
using Games.Tests.Integration.Seeds;
using Shared.Domain;
using Xunit;

namespace Games.Tests.Integration.GoalSetting;

public class GoalSettingQueryTests : BaseIntegrationTest
{
    public GoalSettingQueryTests(GamesApiFactory factory) : base(factory) { }

    private static GoalDto ToDto(Goal goal) =>
        new(goal.Id, goal.Type, goal.TargetValue, goal.Progress, goal.Deadline, goal.SetAt, goal.Status, goal.FulfilledAt, goal.ExpiredAt);

    [Fact]
    public async Task Goals_show_only_the_players_active_goals()
    {
        var seeded = PlayerProgressSeed.PlayerWithActiveFulfilledAndExpiredGoals;
        var expected = seeded.Goals.Where(goal => goal.Status == GoalStatus.Active).Select(ToDto);
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");

        var goals = await client.GetFromJsonAsync<List<GoalDto>>("/api/games/goals", JsonOptions);

        goals.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Goal_history_shows_the_players_fulfilled_and_expired_goals_most_recently_finished_first()
    {
        var seeded = PlayerProgressSeed.PlayerWithActiveFulfilledAndExpiredGoals;
        var expected = seeded.Goals
            .Where(goal => goal.Status != GoalStatus.Active)
            .OrderByDescending(goal => goal.FulfilledAt ?? goal.ExpiredAt)
            .Select(ToDto)
            .ToList();
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");

        var page = await client.GetFromJsonAsync<PageResult<GoalDto>>(
            "/api/games/goals/history?page=1&pageSize=20",
            JsonOptions);

        page!.TotalCount.Should().Be(expected.Count);
        page.Items.Should().Equal(expected);
    }

    [Fact]
    public async Task A_player_opens_their_fulfilled_goal_and_sees_its_status_and_the_time_it_was_fulfilled()
    {
        var seeded = PlayerProgressSeed.PlayerWithActiveFulfilledAndExpiredGoals;
        var fulfilled = seeded.Goals.Single(goal => goal.Status == GoalStatus.Fulfilled);
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");

        var goal = await client.GetFromJsonAsync<GoalDto>($"/api/games/goals/{fulfilled.Id}", JsonOptions);

        goal.Should().Be(ToDto(fulfilled));
    }
}
