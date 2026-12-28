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
}
