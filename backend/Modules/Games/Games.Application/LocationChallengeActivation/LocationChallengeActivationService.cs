using Exploration.Contracts;
using Games.Application.GoalSetting;
using Games.Application.LocationChallengeActivations;
using Games.Application.LocationChallenges;
using Games.Application.PlayerProgresses;
using Games.Domain.LocationChallengeActivations;
using Games.Domain.PlayerProgresses;
using Games.Domain.Quizzes;
using Notifications.Contracts;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.LocationChallengeActivation;

public sealed class LocationChallengeActivationService
{
    private const int MaxExtraMeters = 100;

    private readonly ILocationChallengeActivationRepository _activationRepository;
    private readonly ILocationChallengeRepository _challengeRepository;
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IJobScheduler _jobScheduler;
    private readonly INotificationsApi _notificationsApi;
    private readonly IUnitOfWork _unitOfWork;

    public LocationChallengeActivationService(
        ILocationChallengeActivationRepository activationRepository,
        ILocationChallengeRepository challengeRepository,
        IPlayerProgressRepository progressRepository,
        IExplorationApi explorationApi,
        IJobScheduler jobScheduler,
        INotificationsApi notificationsApi,
        IUnitOfWork unitOfWork)
    {
        _activationRepository = activationRepository;
        _challengeRepository = challengeRepository;
        _progressRepository = progressRepository;
        _explorationApi = explorationApi;
        _jobScheduler = jobScheduler;
        _notificationsApi = notificationsApi;
        _unitOfWork = unitOfWork;
    }

    public async Task ActivateAsync(Guid userId, Guid challengeId)
    {
        var position = await _explorationApi.GetCurrentPositionAsync(userId);
        if (position is null)
        {
            throw new NotFoundException("Set your position in the position simulator before activating a challenge.");
        }

        var challenge = await _challengeRepository.GetByIdAsync(challengeId);
        if (challenge is null)
        {
            throw new NotFoundException("The location challenge no longer exists.");
        }

        var existingActivation = await _activationRepository.GetByChallengeAndUserAsync(challengeId, userId);
        var userPosition = new Location(position.Latitude, position.Longitude);
        var extraMeters = Random.Shared.NextDouble() * MaxExtraMeters;

        var activation = LocationChallengeActivator.Activate(challenge, existingActivation, userId, userPosition, extraMeters);
        _activationRepository.Add(activation);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CheckLocationAsync(Guid userId, Guid challengeId)
    {
        var position = await _explorationApi.GetCurrentPositionAsync(userId);
        if (position is null)
        {
            throw new NotFoundException("Set your position in the position simulator before checking your location.");
        }

        var challenge = await _challengeRepository.GetByIdAsync(challengeId);
        if (challenge is null)
        {
            throw new NotFoundException("The location challenge no longer exists.");
        }

        var activation = await _activationRepository.GetByChallengeAndUserAsync(challengeId, userId);
        if (activation is null)
        {
            throw new NotFoundException("You have not activated this location challenge.");
        }

        // A player gets a progress the first time they check; both aggregates are saved together.
        var progress = await _progressRepository.GetByUserAsync(userId);
        if (progress is null)
        {
            progress = new PlayerProgress(userId);
            _progressRepository.Add(progress);
        }

        var userPosition = new Location(position.Latitude, position.Longitude);
        var change = LocationChecker.Check(challenge, activation, progress, userPosition, DateTime.UtcNow);

        // A goal fulfilled by this check no longer expires, so its expiry job is cancelled.
        foreach (var goal in change.FulfilledGoals)
        {
            await _jobScheduler.CancelJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goal.Id);
        }
        await _unitOfWork.SaveChangesAsync();

        await ProgressNotifications.SendAsync(_notificationsApi, change);
    }
}
