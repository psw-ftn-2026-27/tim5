using Games.Application.PlayerProgresses;
using Notifications.Contracts;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.GoalSetting;

public sealed class GoalExpiryJobHandler : IJobHandler
{
    public const string GoalExpiryKind = "games.goal-expiry";

    private readonly IPlayerProgressRepository _progressRepository;
    private readonly INotificationsApi _notificationsApi;
    private readonly IUnitOfWork _unitOfWork;

    public GoalExpiryJobHandler(
        IPlayerProgressRepository progressRepository,
        INotificationsApi notificationsApi,
        IUnitOfWork unitOfWork)
    {
        _progressRepository = progressRepository;
        _notificationsApi = notificationsApi;
        _unitOfWork = unitOfWork;
    }

    public string Kind => GoalExpiryKind;

    // The subject is the goal. A late or repeated run is safe, because ExpireGoal changes only an active goal past its deadline
    // and otherwise returns an empty change, for which nothing is sent.
    public async Task ExecuteAsync(Guid subjectId)
    {
        var progress = await _progressRepository.GetByGoalAsync(subjectId);
        if (progress is null)
        {
            throw new NotFoundException("The goal no longer exists.");
        }

        var change = progress.ExpireGoal(subjectId, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();

        await ProgressNotifications.SendAsync(_notificationsApi, change);
    }
}
