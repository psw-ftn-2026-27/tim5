using FluentAssertions;
using Games.Domain.PlayerProgresses;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TreasureHuntAttempts;

public class HuntLocationCheckerTests
{
    // One degree of latitude on the sphere Location.DistanceTo uses.
    private const double MetersPerDegreeOfLatitude = 6_371_000 * Math.PI / 180;
    private const double ExtraMeters = 10;

    private static readonly Location QuizLocation = new(45.2517, 19.8628);
    private static readonly Location GatesStart = new(45.2522, 19.8615);
    private static readonly Location TunnelsStart = new(45.2509, 19.8641);
    private static readonly DateTime StartedAt = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime QuizSolvedAt = StartedAt.AddHours(1);

    // The gates (order number 1) have two hidden points, the tunnels (order number 2) one,
    // 80 m from their start.
    private static TreasureHunt CreatePublishedHunt()
    {
        var hunt = new TreasureHunt("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", QuizLocation,
            [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])]);
        hunt.AddLocationChallenge("Kapije tvrđave", GatesStart);
        hunt.AddLocationChallenge("Podzemni hodnici", TunnelsStart);
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), NorthOf(GatesStart, 30));
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), NorthOf(GatesStart, 60));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), NorthOf(TunnelsStart, 80));
        hunt.Publish();
        return hunt;
    }

    private static TreasureHuntAttempt StartWithTheQuizSolved(TreasureHunt hunt)
    {
        var attempt = hunt.Start(Guid.NewGuid(), QuizLocation, StartedAt);
        attempt.SolveQuiz(hunt.AreaRadiusOf(1, ExtraMeters), QuizSolvedAt);
        return attempt;
    }

    private static PlayerProgress CreateProgress()
    {
        return new PlayerProgress(Guid.NewGuid());
    }

    private static HuntHiddenPoint GatesPoint(TreasureHunt hunt, int index)
    {
        return hunt.LocationChallenges[0].HiddenPoints[index];
    }

    private static HuntHiddenPoint TunnelsPoint(TreasureHunt hunt)
    {
        return hunt.LocationChallenges[1].HiddenPoints[0];
    }

    private static Location NorthOf(Location location, double meters)
    {
        return new Location(location.Latitude + meters / MetersPerDegreeOfLatitude, location.Longitude);
    }

    // 4.99 m instead of exactly 5 m: the distance is computed in floating point, so a position placed
    // exactly 5 m away may come out a fraction of a nanometer over the limit.
    [Fact]
    public void Point_just_within_5_meters_of_the_position_is_discovered()
    {
        var hunt = CreatePublishedHunt();
        var attempt = StartWithTheQuizSolved(hunt);
        var point = GatesPoint(hunt, 0);

        HuntLocationChecker.Check(hunt, attempt, CreateProgress(), NorthOf(point.Location, 4.99), ExtraMeters, QuizSolvedAt.AddMinutes(10));

        attempt.DiscoveredPointIds.Should().Equal(point.Id);
    }

    [Fact]
    public void Point_6_meters_from_the_position_is_not_discovered()
    {
        var hunt = CreatePublishedHunt();
        var attempt = StartWithTheQuizSolved(hunt);

        var checking = () => HuntLocationChecker.Check(
            hunt, attempt, CreateProgress(), NorthOf(GatesPoint(hunt, 0).Location, 6), ExtraMeters, QuizSolvedAt.AddMinutes(10));

        checking.Should().Throw<DomainException>();
        attempt.DiscoveredPointIds.Should().BeEmpty();
    }

    [Fact]
    public void Point_of_a_challenge_that_is_not_active_is_not_discovered()
    {
        var hunt = CreatePublishedHunt();
        var attempt = StartWithTheQuizSolved(hunt);

        var checking = () => HuntLocationChecker.Check(
            hunt, attempt, CreateProgress(), TunnelsPoint(hunt).Location, ExtraMeters, QuizSolvedAt.AddMinutes(10));

        checking.Should().Throw<DomainException>();
        attempt.DiscoveredPointIds.Should().BeEmpty();
        attempt.SolvedChallengeCount.Should().Be(1);
    }

    [Fact]
    public void Point_already_discovered_is_not_discovered_again()
    {
        var hunt = CreatePublishedHunt();
        var attempt = StartWithTheQuizSolved(hunt);
        var point = GatesPoint(hunt, 0);
        HuntLocationChecker.Check(hunt, attempt, CreateProgress(), point.Location, ExtraMeters, QuizSolvedAt.AddMinutes(10));

        var checking = () => HuntLocationChecker.Check(
            hunt, attempt, CreateProgress(), point.Location, ExtraMeters, QuizSolvedAt.AddMinutes(20));

        checking.Should().Throw<DomainException>();
        attempt.DiscoveredPointIds.Should().Equal(point.Id);
        attempt.SolvedChallengeCount.Should().Be(1);
    }

    [Fact]
    public void Discovering_the_last_point_of_a_challenge_that_is_not_the_last_activates_the_next_challenge_with_its_area_and_a_deadline_24_hours_after_the_check_without_xp()
    {
        var hunt = CreatePublishedHunt();
        var attempt = StartWithTheQuizSolved(hunt);
        var progress = CreateProgress();
        HuntLocationChecker.Check(hunt, attempt, progress, GatesPoint(hunt, 0).Location, ExtraMeters, QuizSolvedAt.AddMinutes(10));
        var checkedAt = QuizSolvedAt.AddMinutes(30);

        HuntLocationChecker.Check(hunt, attempt, progress, GatesPoint(hunt, 1).Location, ExtraMeters, checkedAt);

        attempt.Status.Should().Be(AttemptStatus.Started);
        attempt.SolvedChallengeCount.Should().Be(2);
        attempt.AreaRadius.Should().BeApproximately(80 + ExtraMeters, 0.001);
        attempt.ExpiresAt.Should().Be(checkedAt.AddHours(24));
        attempt.DiscoveredPointIds.Should().BeEmpty();
        progress.XpGains.Should().BeEmpty();
    }

    [Fact]
    public void Discovering_the_last_point_of_the_last_challenge_completes_the_attempt_and_adds_the_hunt_xp_to_the_progress()
    {
        var hunt = CreatePublishedHunt();
        var attempt = StartWithTheQuizSolved(hunt);
        var progress = CreateProgress();
        HuntLocationChecker.Check(hunt, attempt, progress, GatesPoint(hunt, 0).Location, ExtraMeters, QuizSolvedAt.AddMinutes(10));
        HuntLocationChecker.Check(hunt, attempt, progress, GatesPoint(hunt, 1).Location, ExtraMeters, QuizSolvedAt.AddMinutes(30));
        var checkedAt = QuizSolvedAt.AddHours(2);

        HuntLocationChecker.Check(hunt, attempt, progress, TunnelsPoint(hunt).Location, ExtraMeters, checkedAt);

        attempt.Status.Should().Be(AttemptStatus.Completed);
        attempt.CompletedAt.Should().Be(checkedAt);
        attempt.Duration.Should().Be(checkedAt - StartedAt);
        var gain = progress.XpGains.Should().ContainSingle().Subject;
        gain.Source.Should().Be(HuntLocationChecker.XpSource);
        gain.SourceId.Should().Be(hunt.Id);
        gain.Xp.Should().Be(hunt.Xp);
        gain.EarnedAt.Should().Be(checkedAt);
    }

    [Fact]
    public void Point_is_discovered_in_a_hunt_retired_after_the_attempt_started()
    {
        var hunt = CreatePublishedHunt();
        var attempt = StartWithTheQuizSolved(hunt);
        hunt.Retire();
        var point = GatesPoint(hunt, 0);

        HuntLocationChecker.Check(hunt, attempt, CreateProgress(), point.Location, ExtraMeters, QuizSolvedAt.AddMinutes(10));

        attempt.DiscoveredPointIds.Should().Equal(point.Id);
    }
}
