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
    public void One_gain_that_crosses_two_thresholds_records_and_reports_both_titles_with_the_time_of_that_gain_but_no_earlier_title()
    {
        var progress = CreateProgressWith(150);

        var change = progress.EarnXp(Source, Guid.NewGuid(), 1450, Now);

        progress.AchievedTitles.Select(achieved => (achieved.Title, achieved.AchievedAt))
            .Should().Equal((Title.Explorer, Now.AddDays(-1)), (Title.Tracker, Now), (Title.Adventurer, Now));
        change.UserId.Should().Be(progress.UserId);
        change.AchievedTitles.Select(achieved => (achieved.Title, achieved.AchievedAt))
            .Should().Equal((Title.Tracker, Now), (Title.Adventurer, Now));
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

    private static readonly DateTime Deadline = Now.AddDays(7);

    private static PlayerProgress CreateProgressWithGoal(GoalType type, int targetValue)
    {
        var progress = new PlayerProgress(Guid.NewGuid());
        progress.SetGoal(type, targetValue, Deadline, Now);
        return progress;
    }

    private static PlayerProgress CreateProgressWithFulfilledGoal()
    {
        var progress = CreateProgressWithGoal(GoalType.CollectXp, 50);
        progress.EarnXp(Source, Guid.NewGuid(), 50, Now.AddHours(1));
        return progress;
    }

    [Fact]
    public void A_sixth_active_goal_is_rejected()
    {
        var progress = new PlayerProgress(Guid.NewGuid());
        for (var i = 0; i < 5; i++)
        {
            progress.SetGoal(GoalType.CollectXp, 100, Deadline, Now);
        }

        var setting = () => progress.SetGoal(GoalType.CollectXp, 100, Deadline, Now);

        setting.Should().Throw<DomainException>();
        progress.Goals.Should().HaveCount(5);
    }

    [Fact]
    public void A_fulfilled_or_expired_goal_does_not_take_an_active_place()
    {
        var progress = CreateProgressWithFulfilledGoal();
        var expiring = progress.SetGoal(GoalType.SolveLocationChallenges, 3, Now.AddDays(1), Now);
        progress.ExpireGoal(expiring.Id, Now.AddDays(2));
        for (var i = 0; i < 4; i++)
        {
            progress.SetGoal(GoalType.CollectXp, 100, Deadline, Now);
        }

        var goal = progress.SetGoal(GoalType.CollectXp, 100, Deadline, Now);

        goal.Status.Should().Be(GoalStatus.Active);
        progress.Goals.Count(active => active.Status == GoalStatus.Active).Should().Be(5);
    }

    [Theory]
    [InlineData(0, 24)]
    [InlineData(-5, 24)]
    [InlineData(100, -1)]
    [InlineData(100, 0)]
    public void A_goal_with_a_target_of_zero_or_less_or_a_deadline_not_in_the_future_is_rejected(int targetValue, int deadlineHoursFromNow)
    {
        var progress = new PlayerProgress(Guid.NewGuid());

        var setting = () => progress.SetGoal(GoalType.CollectXp, targetValue, Now.AddHours(deadlineHoursFromNow), Now);

        setting.Should().Throw<DomainException>();
        progress.Goals.Should().BeEmpty();
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(24 * 7 + 1, 0)]
    [InlineData(1, 30)]
    public void Only_a_gain_between_setting_the_goal_and_its_deadline_counts_toward_it(int hoursAfterSetting, int expectedProgress)
    {
        var progress = CreateProgressWithGoal(GoalType.CollectXp, 100);

        progress.EarnXp(Source, Guid.NewGuid(), 30, Now.AddHours(hoursAfterSetting));

        progress.Goals.Single().Progress.Should().Be(expectedProgress);
    }

    [Theory]
    [InlineData(Source, 1)]
    [InlineData("quiz", 0)]
    public void A_location_challenge_goal_grows_by_one_only_for_a_location_challenge_while_an_xp_goal_grows_by_the_xp(string source, int expectedLocationProgress)
    {
        var progress = new PlayerProgress(Guid.NewGuid());
        var xpGoal = progress.SetGoal(GoalType.CollectXp, 100, Deadline, Now);
        var locationGoal = progress.SetGoal(GoalType.SolveLocationChallenges, 3, Deadline, Now);

        progress.EarnXp(source, Guid.NewGuid(), 30, Now.AddHours(1));

        xpGoal.Progress.Should().Be(30);
        locationGoal.Progress.Should().Be(expectedLocationProgress);
    }

    [Fact]
    public void A_goal_whose_progress_reaches_the_target_is_fulfilled_at_the_time_of_that_gain_which_does_not_report_a_goal_fulfilled_earlier()
    {
        var progress = CreateProgressWithFulfilledGoal();
        var goal = progress.SetGoal(GoalType.CollectXp, 50, Deadline, Now.AddHours(1));
        progress.EarnXp(Source, Guid.NewGuid(), 20, Now.AddHours(2));

        var change = progress.EarnXp(Source, Guid.NewGuid(), 40, Now.AddHours(3));

        goal.Status.Should().Be(GoalStatus.Fulfilled);
        goal.FulfilledAt.Should().Be(Now.AddHours(3));
        change.FulfilledGoals.Should().Equal(goal);
    }

    [Fact]
    public void A_new_target_lower_than_the_progress_is_rejected()
    {
        var progress = CreateProgressWithGoal(GoalType.CollectXp, 100);
        progress.EarnXp(Source, Guid.NewGuid(), 40, Now.AddHours(1));
        var goal = progress.Goals.Single();

        var changing = () => progress.ChangeGoal(goal.Id, 39, Deadline, Now.AddHours(2));

        changing.Should().Throw<DomainException>();
        goal.TargetValue.Should().Be(100);
    }

    [Fact]
    public void A_new_target_equal_to_the_progress_fulfils_the_goal_right_away()
    {
        var progress = CreateProgressWithGoal(GoalType.CollectXp, 100);
        progress.EarnXp(Source, Guid.NewGuid(), 40, Now.AddHours(1));
        var goal = progress.Goals.Single();

        var change = progress.ChangeGoal(goal.Id, 40, Deadline, Now.AddHours(2));

        goal.Status.Should().Be(GoalStatus.Fulfilled);
        goal.FulfilledAt.Should().Be(Now.AddHours(2));
        change.FulfilledGoals.Should().Equal(goal);
    }

    [Fact]
    public void A_fulfilled_goal_cannot_be_changed()
    {
        var progress = CreateProgressWithFulfilledGoal();
        var goal = progress.Goals.Single();

        var changing = () => progress.ChangeGoal(goal.Id, 80, Deadline, Now.AddHours(2));

        changing.Should().Throw<DomainException>();
        goal.TargetValue.Should().Be(50);
    }

    [Fact]
    public void A_fulfilled_goal_cannot_be_removed()
    {
        var progress = CreateProgressWithFulfilledGoal();
        var goal = progress.Goals.Single();

        var removing = () => progress.RemoveGoal(goal.Id);

        removing.Should().Throw<DomainException>();
        progress.Goals.Should().ContainSingle();
    }

    [Fact]
    public void An_active_goal_past_its_deadline_expires()
    {
        var progress = CreateProgressWithGoal(GoalType.CollectXp, 100);
        var goal = progress.Goals.Single();

        var change = progress.ExpireGoal(goal.Id, Deadline.AddMinutes(1));

        goal.Status.Should().Be(GoalStatus.Expired);
        goal.ExpiredAt.Should().Be(Deadline.AddMinutes(1));
        change.ExpiredGoals.Should().Equal(goal);
    }

    [Fact]
    public void Expiring_an_expired_goal_again_reports_no_change()
    {
        var progress = CreateProgressWithGoal(GoalType.CollectXp, 100);
        var goal = progress.Goals.Single();
        progress.ExpireGoal(goal.Id, Deadline.AddMinutes(1));

        var change = progress.ExpireGoal(goal.Id, Deadline.AddMinutes(2));

        change.ExpiredGoals.Should().BeEmpty();
        goal.ExpiredAt.Should().Be(Deadline.AddMinutes(1));
    }

    [Fact]
    public void Expiring_a_fulfilled_goal_changes_nothing()
    {
        var progress = CreateProgressWithFulfilledGoal();
        var goal = progress.Goals.Single();

        var change = progress.ExpireGoal(goal.Id, Deadline.AddMinutes(1));

        goal.Status.Should().Be(GoalStatus.Fulfilled);
        goal.ExpiredAt.Should().BeNull();
        change.ExpiredGoals.Should().BeEmpty();
        change.FulfilledGoals.Should().BeEmpty();
    }

    [Fact]
    public void Statistics_count_only_fulfilled_and_expired_goals_per_type_and_average_the_time_to_fulfilment()
    {
        var progress = new PlayerProgress(Guid.NewGuid());
        progress.SetGoal(GoalType.CollectXp, 10, Deadline, Now);
        progress.EarnXp(Source, Guid.NewGuid(), 10, Now.AddHours(2));
        progress.SetGoal(GoalType.CollectXp, 10, Deadline, Now.AddHours(2));
        progress.EarnXp(Source, Guid.NewGuid(), 10, Now.AddHours(6));
        var firstExpiring = progress.SetGoal(GoalType.CollectXp, 1000, Now.AddDays(1), Now);
        var secondExpiring = progress.SetGoal(GoalType.CollectXp, 1000, Now.AddDays(1), Now);
        progress.ExpireGoal(firstExpiring.Id, Now.AddDays(2));
        progress.ExpireGoal(secondExpiring.Id, Now.AddDays(2));
        progress.SetGoal(GoalType.CollectXp, 1000, Deadline, Now);
        progress.SetGoal(GoalType.SolveLocationChallenges, 3, Deadline, Now);

        var statistics = progress.GoalStatistics();

        statistics.ByType.Should().BeEquivalentTo(new[]
        {
            new GoalTypeStatistics(GoalType.CollectXp, 50),
            new GoalTypeStatistics(GoalType.SolveLocationChallenges, null)
        });
        statistics.AverageFulfillmentHours.Should().Be(3);
    }
}
