using FluentAssertions;
using Games.Domain.HuntRaces;
using Games.Domain.Quizzes;
using Games.Domain.TeamRuns;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TeamRuns;

// RaceQuizSolver and RaceLocationChecker, which change a team's run while the race runs.
public class RacePlayingTests
{
    // One degree of latitude on the sphere Location.DistanceTo uses.
    private const double MetersPerDegreeOfLatitude = 6_371_000 * Math.PI / 180;
    private const double ExtraMeters = 10;

    private static readonly Location QuizLocation = new(45.2517, 19.8628);
    private static readonly Location GatesStart = new(45.2522, 19.8615);
    private static readonly Location TunnelsStart = new(45.2509, 19.8641);
    private static readonly DateTime ScheduledAt = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StartsAt = ScheduledAt.AddDays(1);

    // The gates (order number 1) and the tunnels (order number 2) have one hidden point each.
    private static TreasureHunt CreatePublishedHunt()
    {
        var hunt = new TreasureHunt("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", QuizLocation,
            [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])]);
        hunt.AddLocationChallenge("Kapije tvrđave", GatesStart);
        hunt.AddLocationChallenge("Podzemni hodnici", TunnelsStart);
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), NorthOf(GatesStart, 30));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), NorthOf(TunnelsStart, 80));
        hunt.Publish();
        return hunt;
    }

    // Two teams of two members; the first team's run is returned.
    private static TeamRun StartRace(TreasureHunt hunt, HuntRace race)
    {
        race.RegisterTeam(Guid.NewGuid(), "Lavovi", ScheduledAt);
        race.JoinTeam(race.Teams[0].Code, Guid.NewGuid(), ScheduledAt);
        race.RegisterTeam(Guid.NewGuid(), "Vukovi", ScheduledAt);
        race.JoinTeam(race.Teams[1].Code, Guid.NewGuid(), ScheduledAt);
        return RaceStarter.Start(race, hunt, StartsAt)[0];
    }

    private static HuntRace CreateRace(TreasureHunt hunt)
    {
        return RaceScheduler.Schedule(hunt, [], "Trka tvrđave", new RaceSchedule(StartsAt, 120), 6, ScheduledAt);
    }

    private static Location NorthOf(Location location, double meters)
    {
        return new Location(location.Latitude + meters / MetersPerDegreeOfLatitude, location.Longitude);
    }

    [Fact]
    public void Step_solved_by_one_member_counts_for_the_whole_team_and_records_the_member_and_the_time()
    {
        var hunt = CreatePublishedHunt();
        var race = CreateRace(hunt);
        var run = StartRace(hunt, race);
        RaceQuizSolver.Submit(hunt, race, run, run.MemberIds[0], QuizLocation, [0], ExtraMeters, StartsAt.AddMinutes(10));
        var solvedAt = StartsAt.AddMinutes(25);

        RaceLocationChecker.Check(
            hunt, race, run, run.MemberIds[1], hunt.LocationChallenges[0].HiddenPoints[0].Location, ExtraMeters, solvedAt);

        run.SolvedChallengeCount.Should().Be(2);
        run.AreaRadius.Should().BeApproximately(80 + ExtraMeters, 0.001);
        run.DiscoveredPointIds.Should().BeEmpty();
        run.Steps.Should().Equal(
            new SolvedStep(1, run.MemberIds[0], StartsAt.AddMinutes(10)),
            new SolvedStep(2, run.MemberIds[1], solvedAt));
    }

    [Fact]
    public void Member_far_from_the_quiz_cannot_solve_it()
    {
        var hunt = CreatePublishedHunt();
        var race = CreateRace(hunt);
        var run = StartRace(hunt, race);

        var submitting = () => RaceQuizSolver.Submit(
            hunt, race, run, run.MemberIds[0], NorthOf(QuizLocation, 51), [0], ExtraMeters, StartsAt.AddMinutes(10));

        submitting.Should().Throw<DomainException>();
        run.SolvedChallengeCount.Should().Be(0);
        run.Steps.Should().BeEmpty();
    }

    [Fact]
    public void Step_is_rejected_after_the_race_has_finished()
    {
        var hunt = CreatePublishedHunt();
        var race = CreateRace(hunt);
        var run = StartRace(hunt, race);
        RaceQuizSolver.Submit(hunt, race, run, run.MemberIds[0], QuizLocation, [0], ExtraMeters, StartsAt.AddMinutes(10));
        race.Finish(race.Schedule.EndsAt);

        var checking = () => RaceLocationChecker.Check(
            hunt, race, run, run.MemberIds[0], hunt.LocationChallenges[0].HiddenPoints[0].Location, ExtraMeters,
            race.Schedule.EndsAt.AddMinutes(1));

        checking.Should().Throw<DomainException>();
        run.SolvedChallengeCount.Should().Be(1);
        run.Steps.Should().HaveCount(1);
    }
}
