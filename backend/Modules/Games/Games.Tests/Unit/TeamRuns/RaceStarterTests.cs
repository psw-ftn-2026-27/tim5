using FluentAssertions;
using Games.Domain.HuntRaces;
using Games.Domain.Quizzes;
using Games.Domain.TeamRuns;
using Games.Domain.TreasureHunts;
using Xunit;

namespace Games.Tests.Unit.TeamRuns;

public class RaceStarterTests
{
    private static readonly DateTime ScheduledAt = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StartsAt = ScheduledAt.AddDays(1);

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

    private static HuntRace CreateRace(TreasureHunt hunt)
    {
        return RaceScheduler.Schedule(hunt, [], "Trka tvrđave", new RaceSchedule(StartsAt, 120), 6, ScheduledAt);
    }

    private static void RegisterTeam(HuntRace race, string name, int memberCount)
    {
        race.RegisterTeam(Guid.NewGuid(), name, ScheduledAt);
        var code = race.Teams.Single(team => team.Name == name).Code;
        for (var i = 1; i < memberCount; i++)
        {
            race.JoinTeam(code, Guid.NewGuid(), ScheduledAt);
        }
    }

    [Fact]
    public void Team_with_one_member_does_not_take_part_and_gets_no_run()
    {
        var hunt = CreatePublishedHunt();
        var race = CreateRace(hunt);
        RegisterTeam(race, "Lavovi", 2);
        RegisterTeam(race, "Vukovi", 3);
        RegisterTeam(race, "Sove", 1);

        var runs = RaceStarter.Start(race, hunt, StartsAt);

        race.Status.Should().Be(RaceStatus.Running);
        race.Teams.Single(team => team.Name == "Sove").IsExcluded.Should().BeTrue();
        runs.Select(run => run.TeamId).Should().BeEquivalentTo(
            race.Teams.Where(team => team.Name != "Sove").Select(team => team.Id));
        runs.Should().OnlyContain(run => run.RaceId == race.Id && run.HuntId == hunt.Id);
    }

    [Fact]
    public void Race_left_with_fewer_than_two_teams_is_cancelled_without_runs()
    {
        var hunt = CreatePublishedHunt();
        var race = CreateRace(hunt);
        RegisterTeam(race, "Lavovi", 2);
        RegisterTeam(race, "Sove", 1);

        var runs = RaceStarter.Start(race, hunt, StartsAt);

        race.Status.Should().Be(RaceStatus.Cancelled);
        runs.Should().BeEmpty();
    }

    [Fact]
    public void Race_on_a_hunt_that_is_not_published_at_its_start_is_cancelled_without_runs()
    {
        var hunt = CreatePublishedHunt();
        var race = CreateRace(hunt);
        RegisterTeam(race, "Lavovi", 2);
        RegisterTeam(race, "Vukovi", 2);
        hunt.Retire();

        var runs = RaceStarter.Start(race, hunt, StartsAt);

        race.Status.Should().Be(RaceStatus.Cancelled);
        runs.Should().BeEmpty();
    }
}
