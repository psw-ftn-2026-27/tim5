using FluentAssertions;
using Games.Domain.HuntRaces;
using Games.Domain.PlayerProgresses;
using Games.Domain.Quizzes;
using Games.Domain.TeamRuns;
using Games.Domain.TreasureHunts;
using Xunit;

namespace Games.Tests.Unit.TeamRuns;

public class RaceFinisherTests
{
    private const double AreaRadius = 50;

    private static readonly DateTime ScheduledAt = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StartsAt = ScheduledAt.AddDays(1);
    private static readonly DateTime EndsAt = StartsAt.AddMinutes(120);

    // Two location challenges with one hidden point each, so a team solves three steps to reach the treasure.
    private static TreasureHunt CreatePublishedHunt()
    {
        var location = new Location(45.2517, 19.8628);
        var hunt = new TreasureHunt("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", location,
            [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])]);
        hunt.AddLocationChallenge("Kapije tvrđave", location);
        hunt.AddLocationChallenge("Podzemni hodnici", location);
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), new Location(45.2522, 19.8615));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), new Location(45.2509, 19.8641));
        hunt.Publish();
        return hunt;
    }

    // Five running teams of two members, in the order of their registration.
    private static (HuntRace Race, IReadOnlyList<TeamRun> Runs) StartRaceWithFiveTeams(TreasureHunt hunt)
    {
        var race = RaceScheduler.Schedule(hunt, [], "Trka tvrđave", new RaceSchedule(StartsAt, 120), 6, ScheduledAt);
        foreach (var name in new[] { "Lavovi", "Vukovi", "Sove", "Sokolovi", "Medvedi" })
        {
            race.RegisterTeam(Guid.NewGuid(), name, ScheduledAt);
            race.JoinTeam(race.Teams[^1].Code, Guid.NewGuid(), ScheduledAt);
        }
        return (race, RaceStarter.Start(race, hunt, StartsAt));
    }

    // Lavovi arrive at 11:00 and Vukovi earlier, at 10:50. Sove and Sokolovi solve two steps, Sokolovi earlier,
    // and Medvedi only the quiz.
    private static void PlayTheRace(TreasureHunt hunt, IReadOnlyList<TeamRun> runs)
    {
        SolveSteps(hunt, runs[0], 3, StartsAt.AddMinutes(60));
        SolveSteps(hunt, runs[1], 3, StartsAt.AddMinutes(50));
        SolveSteps(hunt, runs[2], 2, StartsAt.AddMinutes(40));
        SolveSteps(hunt, runs[3], 2, StartsAt.AddMinutes(30));
        SolveSteps(hunt, runs[4], 1, StartsAt.AddMinutes(20));
    }

    // The last of the steps is solved at lastSolvedAt, the earlier ones a minute apart before it.
    private static void SolveSteps(TreasureHunt hunt, TeamRun run, int stepCount, DateTime lastSolvedAt)
    {
        var memberId = run.MemberIds[0];
        var firstSolvedAt = lastSolvedAt.AddMinutes(1 - stepCount);
        run.SolveQuiz(memberId, AreaRadius, firstSolvedAt);
        if (stepCount > 1)
        {
            run.DiscoverPoint(memberId, hunt.LocationChallenges[0].HiddenPoints[0].Id, 1, AreaRadius, firstSolvedAt.AddMinutes(1));
        }
        if (stepCount > 2)
        {
            run.DiscoverPoint(memberId, hunt.LocationChallenges[1].HiddenPoints[0].Id, 1, null, firstSolvedAt.AddMinutes(2));
        }
    }

    private static List<PlayerProgress> CreateProgresses(IReadOnlyList<TeamRun> runs)
    {
        return runs.SelectMany(run => run.MemberIds).Select(memberId => new PlayerProgress(memberId)).ToList();
    }

    [Fact]
    public void Teams_that_reached_the_treasure_are_ranked_by_arrival_and_the_others_by_solved_steps_and_then_by_their_last_step()
    {
        var hunt = CreatePublishedHunt();
        var (race, runs) = StartRaceWithFiveTeams(hunt);
        PlayTheRace(hunt, runs);

        RaceFinisher.Finish(race, hunt, runs, CreateProgresses(runs), EndsAt);

        race.Status.Should().Be(RaceStatus.Finished);
        runs.Select(run => run.Place).Should().Equal(2, 1, 4, 3, 5);
    }

    [Fact]
    public void Only_the_first_three_teams_get_the_race_badge()
    {
        var hunt = CreatePublishedHunt();
        var (race, runs) = StartRaceWithFiveTeams(hunt);
        PlayTheRace(hunt, runs);

        RaceFinisher.Finish(race, hunt, runs, CreateProgresses(runs), EndsAt);

        runs.Select(run => run.Badge?.Place).Should().Equal(2, 1, null, 3, null);
        runs.Where(run => run.Badge is not null).Should().OnlyContain(run =>
            run.Badge!.HuntName == hunt.Name && run.Badge.AwardedAt == EndsAt);
    }

    [Fact]
    public void Only_the_members_of_the_teams_that_reached_the_treasure_earn_the_hunt_xp_and_each_gets_the_change_of_their_own_progress()
    {
        var hunt = CreatePublishedHunt();
        var (race, runs) = StartRaceWithFiveTeams(hunt);
        PlayTheRace(hunt, runs);
        var progresses = CreateProgresses(runs);
        var memberWithAGoalId = runs[0].MemberIds[1];
        var goal = progresses.Single(progress => progress.UserId == memberWithAGoalId)
            .SetGoal(GoalType.CollectXp, hunt.Xp, EndsAt.AddDays(1), ScheduledAt);

        var changes = RaceFinisher.Finish(race, hunt, runs, progresses, EndsAt);

        var arrivedMemberIds = runs[0].MemberIds.Concat(runs[1].MemberIds).ToList();
        progresses.Where(progress => arrivedMemberIds.Contains(progress.UserId))
            .Should().OnlyContain(progress => progress.TotalXp == hunt.Xp);
        progresses.Where(progress => !arrivedMemberIds.Contains(progress.UserId))
            .Should().OnlyContain(progress => progress.XpGains.Count == 0);
        changes.Select(change => change.UserId).Should().BeEquivalentTo(arrivedMemberIds);
        changes.Should().OnlyContain(change => change.AchievedTitles.Single().Title == Title.Explorer);
        changes.Single(change => change.UserId == memberWithAGoalId).FulfilledGoals.Should().Equal(goal);
        changes.Where(change => change.UserId != memberWithAGoalId)
            .Should().OnlyContain(change => change.FulfilledGoals.Count == 0);
    }
}
