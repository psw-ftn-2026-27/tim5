using Exploration.Contracts;
using Games.Application.DeadlineReminders;
using Games.Application.DeadlineTracking;
using Games.Application.GoalSetting;
using Games.Application.PlayerProgresses;
using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHunts;
using Games.Domain.DeadlineReminders;
using Games.Domain.PlayerProgresses;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Notifications.Contracts;
using Payment.Contracts;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.TreasureHuntPlaying;

public sealed class TreasureHuntPlayingService
{
    private const int MaxExtraMeters = 100;

    private readonly ITreasureHuntAttemptRepository _attemptRepository;
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IDeadlineReminderRepository _reminderRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IPaymentApi _paymentApi;
    private readonly IJobScheduler _jobScheduler;
    private readonly INotificationsApi _notificationsApi;
    private readonly IUnitOfWork _unitOfWork;

    public TreasureHuntPlayingService(
        ITreasureHuntAttemptRepository attemptRepository,
        ITreasureHuntRepository huntRepository,
        IPlayerProgressRepository progressRepository,
        IDeadlineReminderRepository reminderRepository,
        IExplorationApi explorationApi,
        IPaymentApi paymentApi,
        IJobScheduler jobScheduler,
        INotificationsApi notificationsApi,
        IUnitOfWork unitOfWork)
    {
        _attemptRepository = attemptRepository;
        _huntRepository = huntRepository;
        _progressRepository = progressRepository;
        _reminderRepository = reminderRepository;
        _explorationApi = explorationApi;
        _paymentApi = paymentApi;
        _jobScheduler = jobScheduler;
        _notificationsApi = notificationsApi;
        _unitOfWork = unitOfWork;
    }

    public async Task StartAsync(Guid userId, Guid huntId)
    {
        var position = await _explorationApi.GetCurrentPositionAsync(userId);
        if (position is null)
        {
            throw new NotFoundException("Set your position in the position simulator before starting a treasure hunt.");
        }

        var canAccess = await CanPlayAsync(userId, huntId);

        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        var userAttempts = await _attemptRepository.GetByHuntAndUserAsync(huntId, userId);
        var userPosition = new Location(position.Latitude, position.Longitude);

        var attempt = TreasureHuntStarter.Start(hunt, userAttempts, canAccess, userId, userPosition, DateTime.UtcNow);
        _attemptRepository.Add(attempt);
        await _jobScheduler.ScheduleJobAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id, attempt.ExpiresAt);
        await _unitOfWork.SaveChangesAsync();
    }

    // An abandoned attempt no longer expires, so its expiry job is cancelled.
    public async Task AbandonAsync(Guid userId, Guid huntId)
    {
        var attempt = await _attemptRepository.GetStartedAsync(huntId, userId);
        if (attempt is null)
        {
            throw new NotFoundException("You have no started attempt of this treasure hunt.");
        }

        attempt.Abandon();
        await _jobScheduler.CancelJobAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id);
        await _unitOfWork.SaveChangesAsync();
    }

    // The expiry job and the attempt's reminder are moved to the attempt's deadline after every submission;
    // a failed one leaves the deadline as it was, so the reminder does not move.
    public async Task<QuizResultDto> SubmitQuizAnswersAsync(Guid userId, Guid huntId, QuizSubmissionDto submission)
    {
        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        var attempt = await _attemptRepository.GetStartedAsync(huntId, userId);
        if (attempt is null)
        {
            throw new NotFoundException("You have no started attempt of this treasure hunt.");
        }

        var extraMeters = Random.Shared.NextDouble() * MaxExtraMeters;
        var now = DateTime.UtcNow;

        var result = HuntQuizSolver.Submit(hunt, attempt, submission.SelectedAnswers, extraMeters, now);
        await _jobScheduler.ScheduleJobAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id, attempt.ExpiresAt);
        await MoveReminderAsync(userId, attempt, now);
        await _unitOfWork.SaveChangesAsync();
        return new QuizResultDto(result.CorrectCount, result.QuestionCount, result.IsSolved);
    }

    // The expiry job and the attempt's reminder are moved to the attempt's deadline after every check, and the expiry
    // job is cancelled once the attempt is completed; the reminder of a completed attempt is then never sent.
    // Only a completed attempt can change the leaderboard, so only then are the other players' completed attempts
    // loaded; the player it pushes off the podium is notified after the save, in Notifications' own transaction.
    public async Task<HuntLocationCheckResultDto> CheckHuntLocationAsync(Guid userId, Guid huntId)
    {
        var position = await _explorationApi.GetCurrentPositionAsync(userId);
        if (position is null)
        {
            throw new NotFoundException("Set your position in the position simulator before checking your location.");
        }

        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        var attempt = await _attemptRepository.GetStartedAsync(huntId, userId);
        if (attempt is null)
        {
            throw new NotFoundException("You have no started attempt of this treasure hunt.");
        }

        // A player gets a progress the first time they check; the attempt and the progress are saved together.
        var progress = await _progressRepository.GetByUserAsync(userId);
        if (progress is null)
        {
            progress = new PlayerProgress(userId);
            _progressRepository.Add(progress);
        }

        var activeGoalIds = progress.Goals
            .Where(goal => goal.Status == GoalStatus.Active)
            .Select(goal => goal.Id)
            .ToList();

        var userPosition = new Location(position.Latitude, position.Longitude);
        var extraMeters = Random.Shared.NextDouble() * MaxExtraMeters;
        var now = DateTime.UtcNow;
        HuntLocationChecker.Check(hunt, attempt, progress, userPosition, extraMeters, now);

        var isHuntCompleted = attempt.Status == AttemptStatus.Completed;
        TreasureHuntAttempt? pushedOffPodium = null;
        if (isHuntCompleted)
        {
            await _jobScheduler.CancelJobAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id);
            var otherCompletedAttempts = await _attemptRepository.GetCompletedByOtherPlayersAsync(huntId, userId);
            pushedOffPodium = TreasureHuntLeaderboard.FindPushedOffPodium(otherCompletedAttempts, attempt);
        }
        else
        {
            await _jobScheduler.ScheduleJobAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id, attempt.ExpiresAt);
            await MoveReminderAsync(userId, attempt, now);
        }

        // A goal fulfilled by the hunt's XP no longer expires, so its expiry job is cancelled.
        var fulfilledGoalIds = progress.Goals
            .Where(goal => activeGoalIds.Contains(goal.Id) && goal.Status == GoalStatus.Fulfilled)
            .Select(goal => goal.Id)
            .ToList();
        foreach (var goalId in fulfilledGoalIds)
        {
            await _jobScheduler.CancelJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goalId);
        }
        await _unitOfWork.SaveChangesAsync();

        if (pushedOffPodium is not null)
        {
            await _notificationsApi.SendAsync(
                pushedOffPodium.UserId,
                NotificationType.Challenge,
                "You dropped out of the top three",
                $"Another player completed the treasure hunt {hunt.Name} faster, so you are no longer in the first three places of its leaderboard.",
                $"/games/hunts/{hunt.Id}/leaderboard");
        }
        return new HuntLocationCheckResultDto(isHuntCompleted);
    }

    // A moved reminder gets a new send job; the job of its old schedule no longer finds it. MoveTo changes nothing
    // while the deadline stays the same, and a new deadline is 24h away, so a reminder of at most 6h is never removed.
    private async Task MoveReminderAsync(Guid userId, TreasureHuntAttempt attempt, DateTime now)
    {
        var reminder = await _reminderRepository.GetByDeadlineAsync(userId, DeadlineKind.HuntAttempt, attempt.Id);
        if (reminder is null)
        {
            return;
        }

        var scheduleIdBefore = reminder.ScheduleId;
        reminder.MoveTo(attempt.ExpiresAt, now);
        if (reminder.ScheduleId is not null && reminder.ScheduleId != scheduleIdBefore)
        {
            await _jobScheduler.ScheduleJobAsync(
                DeadlineReminderJobHandler.ReminderKind, reminder.ScheduleId.Value, reminder.SendAt!.Value);
        }
    }

    // A free hunt is never listed in Payment, so it has no price there and needs no purchase.
    private async Task<bool> CanPlayAsync(Guid userId, Guid huntId)
    {
        var prices = await _paymentApi.GetTourPricesAsync([huntId]);
        return !prices.ContainsKey(huntId) || await _paymentApi.HasPurchasedAsync(userId, huntId);
    }
}
