using Games.Application;
using Games.Application.ChallengeOverview;
using Games.Application.DeadlineReminders;
using Games.Application.DeadlineTracking;
using Games.Application.GoalSetting;
using Games.Application.HiddenPointAuthoring;
using Games.Application.HuntRaces;
using Games.Application.HuntChallengeAuthoring;
using Games.Application.HuntHiddenPointAuthoring;
using Games.Application.ImageViewing;
using Games.Application.LeaderboardViewing;
using Games.Application.LocationChallengeActivation;
using Games.Application.LocationChallengeActivations;
using Games.Application.LocationChallengeAuthoring;
using Games.Application.LocationChallengeBrowsing;
using Games.Application.LocationChallengeLifecycle;
using Games.Application.LocationChallenges;
using Games.Application.PlayerProgresses;
using Games.Application.ProgressViewing;
using Games.Application.QuizAuthoring;
using Games.Application.QuizLifecycle;
using Games.Application.RacePlaying;
using Games.Application.RaceRegistration;
using Games.Application.RaceScheduling;
using Games.Application.Quizzes;
using Games.Application.SocialChallengeAuthoring;
using Games.Application.SocialChallengeLifecycle;
using Games.Application.SocialChallenges;
using Games.Application.TeamRuns;
using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHuntAuthoring;
using Games.Application.TreasureHuntBrowsing;
using Games.Application.TreasureHuntLifecycle;
using Games.Application.TreasureHuntPlaying;
using Games.Application.TreasureHunts;
using Games.Application.UploadedImages;
using Games.Contracts;
using Games.Infrastructure.Persistence;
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
using Games.Infrastructure.Persistence.UploadedImages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure;
using Shared.Jobs.Contracts;

namespace Games.Infrastructure;

public static class GamesModuleExtensions
{
    public static IServiceCollection AddGamesModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<GamesDbContext>(configuration, "games");
        services.AddHostedService<GamesModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<GamesMapperProfile>());

        services.AddScoped<ISocialChallengeRepository, SocialChallengeRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<GamesDbContext>());
        services.AddScoped<ISocialChallengeReadRepository, SocialChallengeReadRepository>();
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<IQuizReadRepository, QuizReadRepository>();
        services.AddScoped<ILocationChallengeRepository, LocationChallengeRepository>();
        services.AddScoped<ILocationChallengeReadRepository, LocationChallengeReadRepository>();
        services.AddScoped<ILocationChallengeActivationRepository, LocationChallengeActivationRepository>();
        services.AddScoped<ILocationChallengeActivationReadRepository, LocationChallengeActivationReadRepository>();
        services.AddScoped<IPlayerProgressRepository, PlayerProgressRepository>();
        services.AddScoped<IPlayerProgressReadRepository, PlayerProgressReadRepository>();
        services.AddScoped<IUploadedImageRepository, UploadedImageRepository>();
        services.AddScoped<IUploadedImageReadRepository, UploadedImageReadRepository>();
        services.AddScoped<ITreasureHuntRepository, TreasureHuntRepository>();
        services.AddScoped<ITreasureHuntReadRepository, TreasureHuntReadRepository>();
        services.AddScoped<ITreasureHuntAttemptRepository, TreasureHuntAttemptRepository>();
        services.AddScoped<ITreasureHuntAttemptReadRepository, TreasureHuntAttemptReadRepository>();
        services.AddScoped<IHuntRaceRepository, HuntRaceRepository>();
        services.AddScoped<IHuntRaceReadRepository, HuntRaceReadRepository>();
        services.AddScoped<ITeamRunRepository, TeamRunRepository>();
        services.AddScoped<ITeamRunReadRepository, TeamRunReadRepository>();
        services.AddScoped<IDeadlineReminderRepository, DeadlineReminderRepository>();
        services.AddScoped<IDeadlineReminderReadRepository, DeadlineReminderReadRepository>();

        services.AddScoped<SocialChallengeAuthoringService>();
        services.AddScoped<SocialChallengeAuthoringQueries>();
        services.AddScoped<SocialChallengeLifecycleService>();
        services.AddScoped<QuizAuthoringService>();
        services.AddScoped<QuizAuthoringQueries>();
        services.AddScoped<QuizLifecycleService>();
        services.AddScoped<ChallengeOverviewQueries>();
        services.AddScoped<LocationChallengeAuthoringService>();
        services.AddScoped<LocationChallengeAuthoringQueries>();
        services.AddScoped<LocationChallengeLifecycleService>();
        services.AddScoped<HiddenPointAuthoringService>();
        services.AddScoped<ImageViewingQueries>();
        services.AddScoped<LocationChallengeBrowsingQueries>();
        services.AddScoped<LocationChallengeActivationService>();
        services.AddScoped<LocationChallengeActivationQueries>();
        services.AddScoped<ProgressViewingQueries>();
        services.AddScoped<TreasureHuntAuthoringService>();
        services.AddScoped<TreasureHuntAuthoringQueries>();
        services.AddScoped<HuntChallengeAuthoringService>();
        services.AddScoped<HuntHiddenPointAuthoringService>();
        services.AddScoped<TreasureHuntLifecycleService>();
        services.AddScoped<TreasureHuntBrowsingQueries>();
        services.AddScoped<TreasureHuntPlayingService>();
        services.AddScoped<TreasureHuntPlayingQueries>();
        services.AddScoped<LeaderboardViewingQueries>();
        services.AddScoped<GoalSettingService>();
        services.AddScoped<GoalSettingQueries>();
        services.AddScoped<RaceSchedulingService>();
        services.AddScoped<RaceSchedulingQueries>();
        services.AddScoped<RaceRegistrationService>();
        services.AddScoped<RaceRegistrationQueries>();
        services.AddScoped<RacePlayingService>();
        services.AddScoped<RacePlayingQueries>();
        services.AddScoped<DeadlineTrackingService>();
        services.AddScoped<DeadlineTrackingQueries>();

        services.AddScoped<IGamesApi, GamesApi>();

        services.AddScoped<IJobHandler, GoalExpiryJobHandler>();
        services.AddScoped<IJobHandler, TreasureHuntAttemptExpiryJobHandler>();
        services.AddScoped<IJobHandler, RaceStartJobHandler>();
        services.AddScoped<IJobHandler, RaceFinishJobHandler>();
        services.AddScoped<IJobHandler, DeadlineReminderJobHandler>();

        return services;
    }
}
