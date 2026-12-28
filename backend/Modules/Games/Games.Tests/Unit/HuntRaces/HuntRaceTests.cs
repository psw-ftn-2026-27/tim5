using FluentAssertions;
using Games.Domain.HuntRaces;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.HuntRaces;

public class HuntRaceTests
{
    private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Tomorrow = Now.AddDays(1);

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

    private static HuntRace CreateScheduledRace()
    {
        return RaceScheduler.Schedule(CreatePublishedHunt(), [], "Trka tvrđave", new RaceSchedule(Tomorrow, 120), 6, Now);
    }

    private static HuntRace CreateCancelledRace()
    {
        var race = CreateScheduledRace();
        race.Cancel();
        return race;
    }

    private static HuntRace CreateScheduledRaceWithATeam(Guid captainId)
    {
        var race = CreateScheduledRace();
        race.RegisterTeam(captainId, "Lavovi", Now);
        return race;
    }

    [Theory]
    [InlineData(59, 6)]
    [InlineData(181, 6)]
    [InlineData(120, 1)]
    [InlineData(120, 11)]
    public void Race_with_a_duration_or_a_team_limit_out_of_range_is_rejected(int durationInMinutes, int maxTeams)
    {
        var hunt = CreatePublishedHunt();

        var scheduling = () => RaceScheduler.Schedule(hunt, [], "Trka tvrđave", new RaceSchedule(Tomorrow, durationInMinutes), maxTeams, Now);

        scheduling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Race_without_a_name_is_rejected()
    {
        var hunt = CreatePublishedHunt();

        var scheduling = () => RaceScheduler.Schedule(hunt, [], " ", new RaceSchedule(Tomorrow, 120), 6, Now);

        scheduling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Race_starting_in_the_past_is_rejected()
    {
        var hunt = CreatePublishedHunt();

        var scheduling = () => RaceScheduler.Schedule(hunt, [], "Trka tvrđave", new RaceSchedule(Now.AddHours(-1), 120), 6, Now);

        scheduling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Scheduled_race_takes_its_new_values()
    {
        var race = CreateScheduledRace();
        var schedule = new RaceSchedule(Tomorrow.AddDays(1), 90);

        race.Change("Nova trka tvrđave", schedule, 8, Now);

        race.Name.Should().Be("Nova trka tvrđave");
        race.Schedule.Should().Be(schedule);
        race.MaxTeams.Should().Be(8);
        race.Status.Should().Be(RaceStatus.Scheduled);
    }

    [Fact]
    public void Scheduled_race_is_cancelled()
    {
        var race = CreateScheduledRace();

        race.Cancel();

        race.Status.Should().Be(RaceStatus.Cancelled);
    }

    [Fact]
    public void Cancelled_race_cannot_be_changed()
    {
        var race = CreateCancelledRace();

        var changing = () => race.Change("Nova trka tvrđave", new RaceSchedule(Tomorrow, 120), 6, Now);

        changing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelled_race_cannot_be_cancelled_again()
    {
        var race = CreateCancelledRace();

        var cancelling = () => race.Cancel();

        cancelling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Race_cannot_allow_fewer_teams_than_are_registered()
    {
        var race = RaceScheduler.Schedule(CreatePublishedHunt(), [], "Trka tvrđave", new RaceSchedule(Tomorrow, 120), 3, Now);
        race.RegisterTeam(Guid.NewGuid(), "Lavovi", Now);
        race.RegisterTeam(Guid.NewGuid(), "Orlovi", Now);
        race.RegisterTeam(Guid.NewGuid(), "Vukovi", Now);

        var changing = () => race.Change("Trka tvrđave", new RaceSchedule(Tomorrow, 120), 2, Now);

        changing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Team_cannot_be_registered_in_a_race_that_is_not_scheduled()
    {
        var race = CreateCancelledRace();

        var registering = () => race.RegisterTeam(Guid.NewGuid(), "Lavovi", Now);

        registering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Team_cannot_be_joined_in_a_race_that_is_not_scheduled()
    {
        var race = CreateScheduledRaceWithATeam(Guid.NewGuid());
        var code = race.Teams[0].Code;
        race.Cancel();

        var joining = () => race.JoinTeam(code, Guid.NewGuid(), Now);

        joining.Should().Throw<DomainException>();
    }

    [Fact]
    public void Team_cannot_be_left_in_a_race_that_is_not_scheduled()
    {
        var captainId = Guid.NewGuid();
        var race = CreateScheduledRaceWithATeam(captainId);
        race.Cancel();

        var leaving = () => race.LeaveTeam(captainId);

        leaving.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("Lavovi")]
    [InlineData("LAVOVI")]
    public void Second_team_with_the_same_name_in_the_race_is_rejected(string name)
    {
        var race = CreateScheduledRaceWithATeam(Guid.NewGuid());

        var registering = () => race.RegisterTeam(Guid.NewGuid(), name, Now);

        registering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Team_beyond_the_race_team_limit_is_rejected()
    {
        var race = RaceScheduler.Schedule(CreatePublishedHunt(), [], "Trka tvrđave", new RaceSchedule(Tomorrow, 120), 2, Now);
        race.RegisterTeam(Guid.NewGuid(), "Lavovi", Now);
        race.RegisterTeam(Guid.NewGuid(), "Orlovi", Now);

        var registering = () => race.RegisterTeam(Guid.NewGuid(), "Vukovi", Now);

        registering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Fifth_member_of_a_team_is_rejected()
    {
        var race = CreateScheduledRaceWithATeam(Guid.NewGuid());
        var code = race.Teams[0].Code;
        race.JoinTeam(code, Guid.NewGuid(), Now);
        race.JoinTeam(code, Guid.NewGuid(), Now);
        race.JoinTeam(code, Guid.NewGuid(), Now);

        var joining = () => race.JoinTeam(code, Guid.NewGuid(), Now);

        joining.Should().Throw<DomainException>();
    }

    [Fact]
    public void Player_in_a_team_cannot_register_another_team_in_the_same_race()
    {
        var captainId = Guid.NewGuid();
        var race = CreateScheduledRaceWithATeam(captainId);

        var registering = () => race.RegisterTeam(captainId, "Orlovi", Now);

        registering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Player_in_a_team_cannot_join_another_team_in_the_same_race()
    {
        var captainId = Guid.NewGuid();
        var race = CreateScheduledRaceWithATeam(captainId);
        race.RegisterTeam(Guid.NewGuid(), "Orlovi", Now);
        var otherCode = race.Teams[1].Code;

        var joining = () => race.JoinTeam(otherCode, captainId, Now);

        joining.Should().Throw<DomainException>();
    }

    [Fact]
    public void Member_who_joined_the_earliest_becomes_captain_when_the_captain_leaves_and_the_code_stays()
    {
        var captainId = Guid.NewGuid();
        var earliestMemberId = Guid.NewGuid();
        var race = CreateScheduledRaceWithATeam(captainId);
        var team = race.Teams[0];
        var code = team.Code;
        race.JoinTeam(code, earliestMemberId, Now.AddMinutes(10));
        race.JoinTeam(code, Guid.NewGuid(), Now.AddMinutes(20));

        race.LeaveTeam(captainId);

        team.CaptainId.Should().Be(earliestMemberId);
        team.Code.Should().Be(code);
        team.Members.Should().NotContain(member => member.UserId == captainId);
    }

    [Fact]
    public void Team_that_its_last_member_leaves_is_removed_from_the_race()
    {
        var captainId = Guid.NewGuid();
        var race = CreateScheduledRaceWithATeam(captainId);

        race.LeaveTeam(captainId);

        race.Teams.Should().BeEmpty();
    }
}
