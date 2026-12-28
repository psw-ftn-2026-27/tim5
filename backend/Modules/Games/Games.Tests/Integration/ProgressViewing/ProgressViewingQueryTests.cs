using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.ProgressViewing;
using Games.Domain.PlayerProgresses;
using Games.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.ProgressViewing;

public class ProgressViewingQueryTests : BaseIntegrationTest
{
    public ProgressViewingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Player_without_any_xp_gain_has_zero_xp_and_the_beginner_title()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var progress = await client.GetFromJsonAsync<PlayerProgressDto>("/api/games/progress", JsonOptions);

        progress!.TotalXp.Should().Be(0);
        progress.CurrentTitle.Should().Be(Title.Beginner.Name);
        progress.NextTitle.Should().Be(new NextTitleDto(Title.Explorer.Name, Title.Explorer.XpThreshold));
        progress.TitleHistory.Should().BeEmpty();
    }

    [Fact]
    public async Task Xp_history_shows_the_players_gains_newest_first()
    {
        var seeded = PlayerProgressSeed.ExplorerWithThreeLocationChallengeGains;
        var expected = seeded.XpGains.OrderByDescending(gain => gain.EarnedAt).ToList();
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");

        var page = await client.GetFromJsonAsync<PageResult<XpGainDto>>(
            "/api/games/progress/xp-history?page=1&pageSize=20",
            JsonOptions);

        page!.TotalCount.Should().Be(seeded.XpGains.Count);
        page.Items.Should().Equal(
            expected.Select(gain => new XpGainDto(gain.Source, gain.SourceId, gain.Xp, gain.EarnedAt)));
    }

    [Fact]
    public async Task Badges_show_the_players_own_badges_with_the_hunts_name_and_not_the_badges_of_other_players()
    {
        var player = TreasureHuntAttemptSeed.PlayerWithAGoldBadgeOnTheBridgeHunt.UserId;
        var expected = TreasureHuntAttemptSeed.All
            .Where(attempt => attempt.UserId == player && attempt.Badge != null)
            .ToList();
        var huntNamesById = TreasureHuntSeed.All.ToDictionary(hunt => hunt.Id, hunt => hunt.Name);
        var client = Factory.CreateClientFor(player, "explorer");

        var badges = await client.GetFromJsonAsync<List<BadgeDto>>("/api/games/progress/badges", JsonOptions);

        badges!.Select(badge => (badge.HuntId, badge.HuntName, badge.Name, badge.Place, badge.AwardedAt)).Should().Equal(
            expected.Select(attempt => (
                attempt.HuntId,
                huntNamesById[attempt.HuntId],
                (string?)attempt.Badge!.ComposeName(huntNamesById[attempt.HuntId]),
                attempt.Badge.Place,
                attempt.Badge.AwardedAt)));
    }
}
