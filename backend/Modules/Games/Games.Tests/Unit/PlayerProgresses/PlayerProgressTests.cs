using FluentAssertions;
using Games.Domain.PlayerProgresses;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.PlayerProgresses;

public class PlayerProgressTests
{
    private const string Source = "location challenge";

    private static readonly DateTime Now = new(2026, 12, 6, 12, 0, 0, DateTimeKind.Utc);

    private static PlayerProgress CreateProgressWith(int xp)
    {
        var progress = new PlayerProgress(Guid.NewGuid());
        progress.EarnXp(Source, Guid.NewGuid(), xp, Now.AddDays(-1));
        return progress;
    }

    [Fact]
    public void One_gain_that_crosses_two_thresholds_records_both_titles_with_the_time_of_that_gain()
    {
        var progress = CreateProgressWith(50);

        progress.EarnXp(Source, Guid.NewGuid(), 550, Now);

        progress.AchievedTitles.Select(achieved => (achieved.Title, achieved.AchievedAt))
            .Should().Equal((Title.Explorer, Now), (Title.Tracker, Now));
    }

    [Fact]
    public void A_second_gain_from_the_same_source_is_rejected_and_the_total_xp_stays_the_same()
    {
        var progress = new PlayerProgress(Guid.NewGuid());
        var sourceId = Guid.NewGuid();
        progress.EarnXp(Source, sourceId, 70, Now.AddMinutes(-5));

        var earning = () => progress.EarnXp(Source, sourceId, 70, Now);

        earning.Should().Throw<DomainException>();
        progress.TotalXp.Should().Be(70);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void A_gain_of_zero_or_less_xp_is_rejected(int xp)
    {
        var progress = new PlayerProgress(Guid.NewGuid());

        var earning = () => progress.EarnXp(Source, Guid.NewGuid(), xp, Now);

        earning.Should().Throw<DomainException>();
        progress.XpGains.Should().BeEmpty();
    }

    [Theory]
    [InlineData(100, "Istraživač")]
    [InlineData(500, "Tragač")]
    [InlineData(1500, "Avanturista")]
    [InlineData(5000, "Legenda")]
    public void A_player_with_exactly_the_threshold_xp_holds_that_title(int xp, string expectedTitle)
    {
        var progress = CreateProgressWith(xp);

        var currentTitle = progress.CurrentTitle;

        currentTitle.Name.Should().Be(expectedTitle);
    }

    [Fact]
    public void A_player_with_the_highest_title_has_no_next_title()
    {
        var progress = CreateProgressWith(5000);

        var nextTitle = progress.NextTitle;

        nextTitle.Should().BeNull();
    }
}
