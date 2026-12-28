using Games.Application;
using Games.Domain.DeadlineReminders;
using Games.Domain.HuntRaces;
using Games.Domain.LocationChallengeActivations;
using Games.Domain.LocationChallenges;
using Games.Domain.PlayerProgresses;
using Games.Domain.Quizzes;
using Games.Domain.SocialChallenges;
using Games.Domain.TeamRuns;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Games.Infrastructure.Persistence.DeadlineReminders;
using Games.Infrastructure.Persistence.HuntRaces;
using Games.Infrastructure.Persistence.LocationChallengeActivations;
using Games.Infrastructure.Persistence.LocationChallenges;
using Games.Infrastructure.Persistence.PlayerProgresses;
using Games.Infrastructure.Persistence.Quizzes;
using Games.Infrastructure.Persistence.SocialChallenges;
using Games.Infrastructure.Persistence.TeamRuns;
using Games.Infrastructure.Persistence.TreasureHuntAttempts;
using Games.Infrastructure.Persistence.TreasureHunts;
using Microsoft.EntityFrameworkCore;
using Shared.Domain.Images;
using Shared.Infrastructure;

namespace Games.Infrastructure.Persistence;

internal sealed class GamesDbContext : DbContext, IUnitOfWork
{
    public GamesDbContext(DbContextOptions<GamesDbContext> options) : base(options) { }

    public DbSet<SocialChallenge> SocialChallenges => Set<SocialChallenge>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<LocationChallenge> LocationChallenges => Set<LocationChallenge>();
    public DbSet<LocationChallengeActivation> LocationChallengeActivations => Set<LocationChallengeActivation>();
    public DbSet<PlayerProgress> PlayerProgresses => Set<PlayerProgress>();
    public DbSet<TreasureHunt> TreasureHunts => Set<TreasureHunt>();
    public DbSet<TreasureHuntAttempt> TreasureHuntAttempts => Set<TreasureHuntAttempt>();
    public DbSet<HuntRace> HuntRaces => Set<HuntRace>();
    public DbSet<TeamRun> TeamRuns => Set<TeamRun>();
    public DbSet<DeadlineReminder> DeadlineReminders => Set<DeadlineReminder>();
    public DbSet<UploadedImage> UploadedImages => Set<UploadedImage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("games");
        builder.ConfigureSocialChallenges();
        builder.ConfigureQuizzes();
        builder.ConfigureLocationChallenges();
        builder.ConfigureLocationChallengeActivations();
        builder.ConfigurePlayerProgresses();
        builder.ConfigureTreasureHunts();
        builder.ConfigureTreasureHuntAttempts();
        builder.ConfigureHuntRaces();
        builder.ConfigureTeamRuns();
        builder.ConfigureDeadlineReminders();
        builder.ConfigureUploadedImages();
    }
}
