using FluentAssertions;
using Games.Domain.TeamRuns;
using Xunit;

namespace Games.Tests.Unit.TeamRuns;

public class RaceStatisticsTests
{
    private static readonly DateTime StartsAt = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    private static DateTime At(int minutesAfterStart)
    {
        return StartsAt.AddMinutes(minutesAfterStart);
    }

    // The winner arrives after 30 minutes and the second team after 50; the third solves one step, after 12 minutes.
    // The winner's second step, 5 minutes after its first, is the fastest. The teams come in out of order.
    [Fact]
    public void Statistics_of_a_small_race_have_the_order_arrival_steps_average_gap_steps_per_member_and_fastest_step()
    {
        Guid winner = Guid.NewGuid(), second = Guid.NewGuid(), third = Guid.NewGuid();
        Guid a1 = Guid.NewGuid(), a2 = Guid.NewGuid(), b1 = Guid.NewGuid(), b2 = Guid.NewGuid(), c1 = Guid.NewGuid(), c2 = Guid.NewGuid();
        var teams = new List<TeamSteps>
        {
            new(third, 3, null, [c1, c2], [new SolvedStep(1, c2, At(12))]),
            new(winner, 1, At(30), [a1, a2],
                [new SolvedStep(1, a1, At(10)), new SolvedStep(2, a2, At(15)), new SolvedStep(3, a1, At(30))]),
            new(second, 2, At(50), [b1, b2],
                [new SolvedStep(1, b1, At(20)), new SolvedStep(2, b1, At(40)), new SolvedStep(3, b2, At(50))])
        };

        var statistics = RaceStatistics.Compute(StartsAt, teams);

        statistics.Teams.Select(team => team.TeamId).Should().Equal(winner, second, third);
        statistics.Teams.Select(team => team.ArrivedAt).Should().Equal(At(30), At(50), null);
        statistics.Teams.Select(team => team.SolvedStepCount).Should().Equal(3, 3, 1);
        statistics.Teams.Select(team => team.AverageStepTime).Should().Equal(
            TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(50) / 3, TimeSpan.FromMinutes(12));
        statistics.Teams.Select(team => team.GapToWinner).Should().Equal(TimeSpan.Zero, TimeSpan.FromMinutes(20), null);
        statistics.Teams[0].StepsByMember.Should().Equal(new MemberSteps(a1, 2), new MemberSteps(a2, 1));
        statistics.Teams[1].StepsByMember.Should().Equal(new MemberSteps(b1, 2), new MemberSteps(b2, 1));
        statistics.Teams[2].StepsByMember.Should().Equal(new MemberSteps(c1, 0), new MemberSteps(c2, 1));
        statistics.FastestStep.Should().Be(new FastestStep(winner, a2, 2, TimeSpan.FromMinutes(5)));
    }
}
