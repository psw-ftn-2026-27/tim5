using Games.Application.PlayerProgresses;
using Games.Domain.PlayerProgresses;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.GoalSetting;

public sealed class GoalSettingService
{
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IJobScheduler _jobScheduler;
    private readonly IUnitOfWork _unitOfWork;

    public GoalSettingService(
        IPlayerProgressRepository progressRepository,
        IJobScheduler jobScheduler,
        IUnitOfWork unitOfWork)
    {
        _progressRepository = progressRepository;
        _jobScheduler = jobScheduler;
        _unitOfWork = unitOfWork;
    }

    // A player who has not earned XP yet gets a progress with their first goal.
    public async Task SetGoalAsync(Guid userId, GoalInputDto dto)
    {
        var progress = await _progressRepository.GetByUserAsync(userId);
        if (progress is null)
        {
            progress = new PlayerProgress(userId);
            _progressRepository.Add(progress);
        }

        var goal = progress.SetGoal(dto.Type, dto.TargetValue, dto.Deadline, DateTime.UtcNow);
        await _jobScheduler.ScheduleJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goal.Id, goal.Deadline);
        await _unitOfWork.SaveChangesAsync();
    }

    // A goal fulfilled by the change no longer expires, so its job is cancelled instead of moved.
    public async Task ChangeGoalAsync(Guid userId, Guid goalId, GoalChangeDto dto)
    {
        var progress = await GetProgressAsync(userId);

        progress.ChangeGoal(goalId, dto.TargetValue, dto.Deadline, DateTime.UtcNow);
        var goal = progress.Goals.Single(goal => goal.Id == goalId);
        if (goal.Status == GoalStatus.Fulfilled)
        {
            await _jobScheduler.CancelJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goalId);
        }
        else
        {
            await _jobScheduler.ScheduleJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goalId, goal.Deadline);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveGoalAsync(Guid userId, Guid goalId)
    {
        var progress = await GetProgressAsync(userId);

        progress.RemoveGoal(goalId);
        await _jobScheduler.CancelJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goalId);
        await _unitOfWork.SaveChangesAsync();
    }

    // A player without progress has no goals, so the goal does not exist for them.
    private async Task<PlayerProgress> GetProgressAsync(Guid userId)
    {
        var progress = await _progressRepository.GetByUserAsync(userId);
        if (progress is null)
        {
            throw new NotFoundException("The goal does not exist.");
        }
        return progress;
    }
}
