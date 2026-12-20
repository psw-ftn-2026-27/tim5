using Games.Application.PlayerProgresses;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.GoalSetting;

public sealed class GoalExpiryJobHandler : IJobHandler
{
    public const string GoalExpiryKind = "games.goal-expiry";

    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GoalExpiryJobHandler(IPlayerProgressRepository progressRepository, IUnitOfWork unitOfWork)
    {
        _progressRepository = progressRepository;
        _unitOfWork = unitOfWork;
    }

    public string Kind => GoalExpiryKind;

    // The subject is the goal. A late or repeated run is safe, because ExpireGoal changes only an active goal past its deadline.
    public async Task ExecuteAsync(Guid subjectId)
    {
        var progress = await _progressRepository.GetByGoalAsync(subjectId);
        if (progress is null)
        {
            throw new NotFoundException("The goal no longer exists.");
        }

        progress.ExpireGoal(subjectId, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }
}
